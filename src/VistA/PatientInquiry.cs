using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;

namespace VistaStartup
{
    internal sealed class PatientMatch
    {
        internal int Id { get; }
        internal string Name { get; }
        internal string BirthDate { get; }

        internal PatientMatch(int id, string name, string birthDate)
        {
            Id = id;
            Name = name;
            BirthDate = birthDate;
        }
    }

    internal sealed class PatientSearchResult
    {
        internal string Status { get; }
        internal IReadOnlyList<PatientMatch> Matches { get; }
        internal bool IsHelp { get; }
        internal bool IsBrowse { get; }
        internal string NextCursor { get; }

        internal PatientSearchResult(string status, IReadOnlyList<PatientMatch> matches, bool isHelp = false,
            bool isBrowse = false, string nextCursor = "")
        {
            Status = status;
            Matches = matches;
            IsHelp = isHelp;
            IsBrowse = isBrowse;
            NextCursor = nextCursor;
        }
    }

    internal sealed class PatientInquiryDetails
    {
        internal string Name { get; }
        internal string DisplayText { get; }

        internal PatientInquiryDetails(string name, string displayText)
        {
            Name = name;
            DisplayText = displayText;
        }
    }

    internal static class PatientInquiry
    {
        private const int MaxMatches = 20;
        private static readonly Encoding Utf8 = new UTF8Encoding(false, true);

        internal static string EncodeQuery(string query)
        {
            return Convert.ToBase64String(Utf8.GetBytes(query));
        }

        internal static PatientSearchResult ReadSearch(string response)
        {
            string[] lines = ReadLines(response);
            string error = ReadError(lines);
            if (error != null)
                return new PatientSearchResult(error, Array.Empty<PatientMatch>());

            string[] header = lines[0].Split('|');
            if (lines.Length == 1 && header.Length == 4 && header[0] == "PI" && header[1] == "1" && header[2] == "HELP")
                return new PatientSearchResult(Decode(header[3], required: true), Array.Empty<PatientMatch>(), isHelp: true);

            bool browse = header.Length == 5 && header[0] == "PI" && header[1] == "1"
                && header[2] == "OK" && header[3] == "BROWSE";
            bool limited = lines[0] == "PI|1|OK|LIMITED";
            int count = lines.Length - 1;
            if ((!browse && !limited && lines[0] != "PI|1|OK|COMPLETE") || count > MaxMatches)
                throw InvalidResponse();

            string nextCursor = browse ? header[4] : string.Empty;
            if (nextCursor.Length > 240)
                throw InvalidResponse();
            if (nextCursor.Length != 0)
                ReadBase64(nextCursor);

            var matches = new PatientMatch[count];
            var ids = new HashSet<int>();
            for (int index = 0; index < count; index++)
            {
                string[] row = lines[index + 1].Split('|');
                int id = ReadPatientId(row, 4);
                if (!ids.Add(id))
                    throw InvalidResponse();
                matches[index] = new PatientMatch(id, Decode(row[2], required: true), Decode(row[3]));
            }
            string status;
            if (browse)
                status = count == 0 ? "No available patients on this page." : "Choose a patient from the list.";
            else
                status = limited ? "Enter more of the patient name to narrow the search."
                    : count == 0 ? "No available patients match that name." : "Choose a patient from the results.";
            return new PatientSearchResult(status, matches, isBrowse: browse, nextCursor: nextCursor);
        }

        internal static PatientInquiryDetails ReadDetails(string response, int patientId)
        {
            string[] lines = ReadLines(response);
            string error = ReadError(lines);
            if (error != null)
                return new PatientInquiryDetails(string.Empty, error);
            if (lines.Length != 2)
                throw InvalidResponse();

            string[] row = lines[1].Split('|');
            if (lines[0] == "PI|1|REPORT")
            {
                if (ReadPatientId(row, 4) != patientId)
                    throw InvalidResponse();
                return new PatientInquiryDetails(Decode(row[2], required: true), Decode(row[3], required: true, multiline: true));
            }

            if (lines[0] != "PI|1|OK")
                throw InvalidResponse();
            if (ReadPatientId(row, 5) != patientId)
                throw InvalidResponse();

            string name = Decode(row[2], required: true);
            string birthDate = Decode(row[3]);
            string sex = Decode(row[4]);
            return new PatientInquiryDetails(name, "Date of birth   "
                + (birthDate.Length == 0 ? "Unavailable" : birthDate) + "\r\n\r\nSex   "
                + (sex.Length == 0 ? "Unavailable" : sex));
        }

        private static string[] ReadLines(string response)
        {
            if (string.IsNullOrEmpty(response) || response.Length > 8192)
                throw InvalidResponse();

            return response.TrimEnd('\r', '\n').Split(new[] { "\r\n" }, StringSplitOptions.None);
        }

        private static string ReadError(string[] lines)
        {
            if (lines.Length != 1)
                return null;
            switch (lines[0])
            {
                case "PI|1|INVALID_QUERY": return "Enter a valid patient name.";
                case "PI|1|NO_ACCESS": return "Patient Inquiry is unavailable for this session.";
                case "PI|1|NOT_AVAILABLE": return "This patient record is unavailable.";
                case "PI|1|TOO_LARGE": return "The patient report is too large for this window.";
                case "PI|1|ERROR": return "VistA could not complete the patient request. Please try again.";
                default: return null;
            }
        }

        private static int ReadPatientId(string[] row, int length)
        {
            if (row.Length != length || row[0] != "P"
                || !int.TryParse(row[1], NumberStyles.None, CultureInfo.InvariantCulture, out int id)
                || id <= 0 || row[1][0] == '0')
                throw InvalidResponse();
            return id;
        }

        private static string Decode(string value, bool required = false, bool multiline = false)
        {
            try
            {
                string field = Utf8.GetString(ReadBase64(value));
                if (field.Length > (multiline ? 6000 : 128) || (required && string.IsNullOrWhiteSpace(field)))
                    throw InvalidResponse();
                foreach (char character in field)
                    if (char.IsControl(character) && !(multiline && (character == '\r' || character == '\n')))
                        throw InvalidResponse();
                return field;
            }
            catch (DecoderFallbackException) { throw InvalidResponse(); }
        }

        private static byte[] ReadBase64(string value)
        {
            try
            {
                byte[] bytes = Convert.FromBase64String(value);
                if (Convert.ToBase64String(bytes) != value)
                    throw InvalidResponse();
                return bytes;
            }
            catch (FormatException) { throw InvalidResponse(); }
        }

        private static InvalidDataException InvalidResponse()
        {
            return new InvalidDataException("VistA returned an invalid Patient Inquiry response.");
        }
    }
}
