using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;

namespace VistaStartup
{
    internal sealed class MailManInboxEntry
    {
        internal int Sequence { get; }
        internal long Id { get; }
        internal bool IsNew { get; }
        internal string Subject { get; }
        internal string Sender { get; }
        internal string Sent { get; }

        internal MailManInboxEntry(int sequence, long id, bool isNew, string subject, string sender, string sent)
        {
            Sequence = sequence;
            Id = id;
            IsNew = isNew;
            Subject = subject;
            Sender = sender;
            Sent = sent;
        }
    }

    internal sealed class MailManInboxPage
    {
        internal IReadOnlyList<MailManInboxEntry> Entries { get; }
        internal int NextBefore { get; }
        internal string Status { get; }

        internal MailManInboxPage(IReadOnlyList<MailManInboxEntry> entries, int nextBefore, string status = "")
        {
            Entries = entries;
            NextBefore = nextBefore;
            Status = status;
        }
    }

    internal sealed class MailManMessage
    {
        internal string Subject { get; }
        internal string Sender { get; }
        internal string Sent { get; }
        internal string Text { get; }
        internal string Status { get; }

        internal MailManMessage(string subject, string sender, string sent, string text, string status = "")
        {
            Subject = subject;
            Sender = sender;
            Sent = sent;
            Text = text;
            Status = status;
        }
    }

    internal sealed class NativeReportPage
    {
        internal string Body { get; }
        internal string After { get; }
        internal string Error { get; }

        internal NativeReportPage(string body, string after, string error = "")
        {
            Body = body;
            After = after;
            Error = error;
        }
    }

    internal static class MailManReader
    {
        private const int MaxReplyLength = 8192;
        private const int MaxMessageLength = 524288;
        private const int MaxMessagePages = 128;
        private const string MessageTooLongStatus = "This message is too long to display.";
        private static readonly Encoding Utf8 = new UTF8Encoding(false, true);

        internal static MailManInboxPage ReadInbox(string response, int before)
        {
            var lines = ReadLines(response);
            var header = lines[0].Split('|');
            if (header.Length != 4 || header[0] != "INBOX" || header[1] != "1")
                throw InvalidResponse();
            if (header[2] != "OK")
                return new MailManInboxPage(Array.Empty<MailManInboxEntry>(), 0, ReadError(lines, header, false));
            if (lines.Length > 25)
                throw InvalidResponse();

            var entries = new List<MailManInboxEntry>();
            int previous = before;
            for (int index = 1; index < lines.Length; index++)
            {
                var row = lines[index].Split('|');
                if (row.Length != 7 || row[0] != "MSG" || !PositiveInteger(row[1], out int sequence)
                    || (previous != 0 && sequence >= previous) || !ValidMessageId(row[2], out long id)
                    || (row[3] != "0" && row[3] != "1"))
                    throw InvalidResponse();

                entries.Add(new MailManInboxEntry(sequence, id, row[3] == "1",
                    Decode(row[4]), Decode(row[5]), Decode(row[6])));
                previous = sequence;
            }

            int next = ReadContinuation(header[3], entries.Count, previous);
            return new MailManInboxPage(entries, next);
        }

        internal static MailManMessage ReadMessage(MailManInboxEntry entry, Func<int, string> readPage)
        {
            var text = new StringBuilder();
            string[] metadata = null;
            int after = 0;
            bool hasLine = false;
            for (int page = 0; page < MaxMessagePages; page++)
            {
                var lines = ReadLines(readPage(after));
                var header = lines[0].Split('|');
                if (header.Length != 9 || header[0] != "BODY" || header[1] != "1")
                    throw InvalidResponse();
                if (header[2] != "OK")
                    return new MailManMessage("", "", "", "", ReadError(lines, header, true));
                if (lines.Length > 65 || !PositiveInteger(header[4], out int sequence) || sequence != entry.Sequence
                    || !ValidMessageId(header[5], out long id) || id != entry.Id)
                    throw InvalidResponse();

                var pageMetadata = new[] { Decode(header[6]), Decode(header[7]), Decode(header[8]) };
                if (metadata != null && !metadata.SequenceEqual(pageMetadata))
                    throw InvalidResponse();
                metadata = pageMetadata;

                int previous = after;
                for (int index = 1; index < lines.Length; index++)
                {
                    var row = lines[index].Split('|');
                    if (row.Length != 3 || row[0] != "LINE" || !PositiveInteger(row[1], out int lineNumber)
                        || lineNumber <= previous)
                        throw InvalidResponse();
                    if (hasLine)
                        text.Append("\r\n");
                    text.Append(Decode(row[2]));
                    if (text.Length > MaxMessageLength)
                        return MessageTooLong();
                    hasLine = true;
                    previous = lineNumber;
                }

                after = ReadContinuation(header[3], lines.Length - 1, previous);
                if (after == 0)
                    return new MailManMessage(metadata[0], metadata[1], metadata[2], text.ToString());
            }
            return MessageTooLong();
        }

        private static string[] ReadLines(string response)
        {
            if (string.IsNullOrEmpty(response) || response.Length > MaxReplyLength
                || response.Any(character => character != '\r' && character != '\n' && (character < ' ' || character > '~')))
                throw InvalidResponse();
            var lines = response.TrimEnd('\r', '\n').Split(new[] { "\r\n" }, StringSplitOptions.None);
            if (lines.Any(line => line.IndexOf('\r') >= 0 || line.IndexOf('\n') >= 0))
                throw InvalidResponse();
            return lines;
        }

        private static int ReadContinuation(string field, int rowCount, int lastNumber)
        {
            if (field.Length == 0)
                return 0;
            if (rowCount == 0 || !PositiveInteger(field, out int next) || next != lastNumber)
                throw InvalidResponse();
            return next;
        }

        private static bool PositiveInteger(string value, out int number)
        {
            return int.TryParse(value, NumberStyles.None, CultureInfo.InvariantCulture, out number)
                && number > 0 && value[0] != '0';
        }

        internal static string ReadOptionReport(string response)
        {
            NativeReportPage page = ReadNativeReport(response);
            return page.Error.Length == 0 ? page.Body : page.Error;
        }

        internal static NativeReportPage ReadNativeReport(string response)
        {
            if (string.IsNullOrEmpty(response) || response.Length > MaxReplyLength)
                throw InvalidResponse();
            string[] fields = response.TrimEnd('\r', '\n').Split('|');
            if (fields.Length < 4 || fields[0] != "REPORT")
                throw InvalidResponse();
            bool paged = fields[1] == "2";
            if (paged ? fields.Length != 5 : fields.Length != 4 || fields[1] != "1")
                throw InvalidResponse();
            string after = paged ? fields[3] : "";
            string value = fields[fields.Length - 1];
            if (after.Length > 120 || after.Any(c => c < '!' || c > '~'))
                throw InvalidResponse();
            if (fields[2] == "OK" && value.Length > 0)
                return new NativeReportPage(Decode(value), after);
            if (after.Length == 0 && value.Length == 0)
            {
                string error;
                switch (fields[2])
                {
                    case "NO_ACCESS": error = "This option is unavailable for the signed-in user."; break;
                    case "INVALID": error = "Enter a valid value for this option."; break;
                    case "NOT_FOUND": error = "No matching entry was found."; break;
                    case "TOO_LARGE": error = "The report is too large to display in this window."; break;
                    case "ERROR": error = "VistA could not complete the report."; break;
                    case "UNAVAILABLE": error = "This entry is unavailable in the desktop report."; break;
                    default: throw InvalidResponse();
                }
                return new NativeReportPage("", "", error);
            }
            throw InvalidResponse();
        }

        private static bool ValidMessageId(string value, out long id)
        {
            return long.TryParse(value, NumberStyles.None, CultureInfo.InvariantCulture, out id)
                && id > 0 && id <= 999999999999999L && value[0] != '0';
        }

        private static string Decode(string value)
        {
            try
            {
                byte[] bytes = Convert.FromBase64String(value);
                if (Convert.ToBase64String(bytes) != value)
                    throw InvalidResponse();
                return Utf8.GetString(bytes).Replace('\0', '\uFFFD');
            }
            catch (Exception error) when (error is FormatException || error is DecoderFallbackException)
            {
                throw InvalidResponse();
            }
        }

        private static string ReadError(string[] lines, string[] header, bool message)
        {
            if (lines.Length != 1 || header.Skip(3).Any(field => field.Length != 0))
                throw InvalidResponse();
            switch (header[2])
            {
                case "NO_ACCESS":
                    return "MailMan is unavailable for this session.";
                case "NO_BASKET":
                    return "Your MailMan IN basket is unavailable.";
                case "NOT_FOUND" when message:
                    return "This message is no longer in your IN basket.";
                case "TOO_LARGE":
                    return message ? MessageTooLongStatus : "MailMan could not display this page.";
                case "INVALID":
                case "ERROR":
                    return message ? "MailMan could not open this message." : "MailMan could not open your IN basket.";
                default:
                    throw InvalidResponse();
            }
        }

        private static MailManMessage MessageTooLong()
        {
            return new MailManMessage("", "", "", "", MessageTooLongStatus);
        }

        private static InvalidDataException InvalidResponse()
        {
            return new InvalidDataException("VistA returned an invalid MailMan response.");
        }
    }
}
