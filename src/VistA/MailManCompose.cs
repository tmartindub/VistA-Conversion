using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;

namespace VistaStartup
{
    internal sealed class MailRecipientMatch
    {
        internal int Id { get; }
        internal string Name { get; }

        internal MailRecipientMatch(int id, string name)
        {
            Id = id;
            Name = name;
        }
    }

    internal sealed class MailRecipientSearch
    {
        internal IReadOnlyList<MailRecipientMatch> Matches { get; }
        internal string Status { get; }

        internal MailRecipientSearch(IReadOnlyList<MailRecipientMatch> matches, string status)
        {
            Matches = matches;
            Status = status;
        }
    }

    internal sealed class MailSendResult
    {
        internal bool Sent { get; }
        internal string Status { get; }

        internal MailSendResult(bool sent, string status)
        {
            Sent = sent;
            Status = status;
        }
    }

    internal static class MailManCompose
    {
        internal const int MaximumBodyBytes = 2700;
        private const int BodyChunkLength = 900;
        private static readonly Encoding Utf8 = new UTF8Encoding(false, true);

        internal static string EncodeRecipientQuery(string query) => Convert.ToBase64String(Utf8.GetBytes(query));

        internal static string[] SendParameters(int recipient, string subject, string body)
        {
            string payload = Convert.ToBase64String(Utf8.GetBytes(body));
            if (recipient <= 0 || subject.Length < 3 || subject.Length > 65 || string.IsNullOrWhiteSpace(body)
                || payload.Length > MaximumBodyBytes * 4 / 3)
                throw new ArgumentException("The MailMan message is incomplete or too long.");

            var parameters = new List<string>
            {
                recipient.ToString(CultureInfo.InvariantCulture),
                Guid.NewGuid().ToString("N"),
                Convert.ToBase64String(Utf8.GetBytes(subject))
            };
            for (int offset = 0; offset < payload.Length; offset += BodyChunkLength)
                parameters.Add(payload.Substring(offset, Math.Min(BodyChunkLength, payload.Length - offset)));
            return parameters.ToArray();
        }

        internal static MailRecipientSearch ReadRecipients(string response)
        {
            if (string.IsNullOrEmpty(response) || response.Length > 8192)
                throw InvalidResponse();
            string[] lines = response.TrimEnd('\r', '\n').Split(new[] { "\r\n" }, StringSplitOptions.None);
            var empty = Array.Empty<MailRecipientMatch>();
            if (lines.Length == 1)
            {
                switch (lines[0])
                {
                    case "RECIPIENTS|1|NO_ACCESS|":
                        return new MailRecipientSearch(empty, "Send a Message is unavailable for this session.");
                    case "RECIPIENTS|1|INVALID|":
                        return new MailRecipientSearch(empty, "Enter at least two letters of the recipient's name.");
                    case "RECIPIENTS|1|ERROR|":
                        return new MailRecipientSearch(empty, "MailMan could not look up recipients.");
                }
            }

            bool limited = lines[0] == "RECIPIENTS|1|OK|LIMITED";
            if ((!limited && lines[0] != "RECIPIENTS|1|OK|COMPLETE") || lines.Length > 21)
                throw InvalidResponse();
            var matches = new List<MailRecipientMatch>();
            var ids = new HashSet<int>();
            for (int index = 1; index < lines.Length; index++)
            {
                string[] row = lines[index].Split('|');
                if (row.Length != 3 || row[0] != "USER" || row[1].Length == 0 || row[1][0] == '0'
                    || !int.TryParse(row[1], NumberStyles.None, CultureInfo.InvariantCulture, out int id)
                    || id <= 0 || !ids.Add(id))
                    throw InvalidResponse();
                matches.Add(new MailRecipientMatch(id, ReadName(row[2])));
            }

            string status = limited ? "Enter more of the recipient's name to narrow the results."
                : matches.Count == 0 ? "No eligible local MailMan recipients match that name." : "Choose a recipient.";
            return new MailRecipientSearch(matches, status);
        }

        internal static MailSendResult ReadSend(string response)
        {
            if (string.IsNullOrEmpty(response) || response.Length > 128)
                throw InvalidResponse();
            string[] fields = response.TrimEnd('\r', '\n').Split('|');
            if (fields.Length != 4 || fields[0] != "SEND" || fields[1] != "1")
                throw InvalidResponse();
            if (fields[2] == "OK" && fields[3].Length != 0 && fields[3][0] != '0'
                && long.TryParse(fields[3], NumberStyles.None, CultureInfo.InvariantCulture, out long messageId)
                && messageId > 0)
                return new MailSendResult(true, "MailMan accepted message " + fields[3] + ".");

            if (fields[3].Length == 0)
            {
                switch (fields[2])
                {
                    case "NO_ACCESS": return new MailSendResult(false, "Send a Message is unavailable for this session.");
                    case "INVALID_RECIPIENT": return new MailSendResult(false, "MailMan could not accept that recipient.");
                    case "INVALID_SUBJECT": return new MailSendResult(false, "Enter a valid subject of 3 to 65 characters.");
                    case "INVALID_BODY": return new MailSendResult(false, "Enter a message within the body limit.");
                    case "INVALID_TOKEN": return new MailSendResult(false, "MailMan could not accept this send request.");
                    case "BUSY": return new MailSendResult(false, "MailMan is busy. The message was not sent.");
                }
            }
            throw InvalidResponse();
        }

        private static string ReadName(string encoded)
        {
            try
            {
                byte[] bytes = Convert.FromBase64String(encoded);
                if (Convert.ToBase64String(bytes) != encoded)
                    throw InvalidResponse();
                string name = Utf8.GetString(bytes);
                if (name.Length > 128 || string.IsNullOrWhiteSpace(name))
                    throw InvalidResponse();
                foreach (char character in name)
                    if (char.IsControl(character))
                        throw InvalidResponse();
                return name;
            }
            catch (FormatException) { throw InvalidResponse(); }
            catch (DecoderFallbackException) { throw InvalidResponse(); }
        }

        private static InvalidDataException InvalidResponse()
        {
            return new InvalidDataException("VistA returned an invalid or unconfirmed MailMan composition response.");
        }
    }
}
