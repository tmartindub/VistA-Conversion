using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;

namespace VistaStartup
{
    internal sealed class FileManFileMatch
    {
        internal string Number { get; }
        internal string Name { get; }

        internal FileManFileMatch(string number, string name)
        {
            Number = number;
            Name = name;
        }
    }

    internal sealed class FileManFileSearch
    {
        internal string Status { get; }
        internal IReadOnlyList<FileManFileMatch> Matches { get; }
        internal string NextAfter { get; }

        internal FileManFileSearch(string status, IReadOnlyList<FileManFileMatch> matches, string nextAfter)
        {
            Status = status;
            Matches = matches;
            NextAfter = nextAfter;
        }
    }

    internal sealed class FileManFileDescription
    {
        internal string Name { get; }
        internal string Number { get; }
        internal string DisplayText { get; }
        internal string Status { get; }
        internal string NextAfter { get; }

        internal FileManFileDescription(string name, string number, string displayText, string status, string nextAfter)
        {
            Name = name;
            Number = number;
            DisplayText = displayText;
            Status = status;
            NextAfter = nextAfter;
        }
    }

    internal sealed class KernelInformationPage
    {
        internal string Title { get; }
        internal string Body { get; }
        internal string Error { get; }
        internal IReadOnlyList<KernelHelpLink> Links { get; }

        internal KernelInformationPage(string title, string body, string error, IReadOnlyList<KernelHelpLink> links)
        {
            Title = title;
            Body = body;
            Error = error;
            Links = links;
        }
    }

    internal sealed class KernelHelpLink
    {
        internal string Frame { get; }
        internal string Keyword { get; }

        internal KernelHelpLink(string frame, string keyword)
        {
            Frame = frame;
            Keyword = keyword;
        }
    }

    internal static class NativeOptionReader
    {
        private static readonly UTF8Encoding Utf8 = new UTF8Encoding(false, true);
        private static readonly Regex FileNumber = new Regex(@"\A(?:[1-9][0-9]*(?:\.[0-9]*[1-9])?|\.[0-9]*[1-9])\z");
        private static readonly Regex FrameNumber = new Regex(@"\A[1-9][0-9]{0,9}\z");

        internal static FileManFileSearch ReadFileSearch(string response, string after)
        {
            string[] lines = ReadLines(response, 21);
            string[] header = ReadHeader(lines[0], "DICT", 4);
            if (header[2] != "OK")
            {
                CheckError(lines, header);
                return new FileManFileSearch(FileManError(header[2]), Array.Empty<FileManFileMatch>(), "");
            }

            var files = new List<FileManFileMatch>();
            string previous = after;
            for (int index = 1; index < lines.Length; index++)
            {
                FileManFileMatch file = ReadFile(lines[index]);
                if (ReadNumber(file.Number) <= ReadCursor(previous))
                    throw InvalidResponse();
                files.Add(file);
                previous = file.Number;
            }
            if (header[3].Length > 0 && (files.Count == 0 || header[3] != previous))
                throw InvalidResponse();
            return new FileManFileSearch("", files, header[3]);
        }

        internal static FileManFileDescription ReadFileDescription(string response, string number, string after)
        {
            string[] lines = ReadLines(response, 22);
            string[] header = ReadHeader(lines[0], "DICT", 4);
            if (header[2] != "OK")
            {
                CheckError(lines, header);
                return new FileManFileDescription("", number, "", FileManError(header[2]), "");
            }
            if (lines.Length < 2)
                throw InvalidResponse();

            FileManFileMatch file = ReadFile(lines[1]);
            if (file.Number != number)
                throw InvalidResponse();
            var text = new StringBuilder();
            string previous = after;
            for (int index = 2; index < lines.Length; index++)
            {
                string[] row = lines[index].Split('|');
                if (row.Length != 5 || row[0] != "FIELD" || ReadNumber(row[1]) <= ReadCursor(previous))
                    throw InvalidResponse();
                string label = Decode(row[2]);
                string type = Decode(row[3]);
                string help = Decode(row[4]);
                if (label.Length == 0)
                    throw InvalidResponse();
                if (text.Length > 0)
                    text.AppendLine();
                text.Append(row[1]).Append("  ").Append(label);
                if (type.Length > 0)
                    text.Append("  ·  ").Append(type);
                text.AppendLine();
                if (help.Length > 0)
                    text.AppendLine(help);
                previous = row[1];
            }
            if (header[3].Length > 0 && (lines.Length == 2 || header[3] != previous))
                throw InvalidResponse();
            return new FileManFileDescription(file.Name, file.Number, text.ToString().TrimEnd(), "", header[3]);
        }

        internal static KernelInformationPage ReadKernelInformation(string response, string option, string frame)
        {
            string[] lines = ReadLines(response, 65);
            string[] header = ReadHeader(lines[0], "KHELP", 6);
            if (header[2] != "OK")
            {
                CheckError(lines, header);
                string error;
                switch (header[2])
                {
                    case "NO_ACCESS": error = "Kernel did not authorize this option for your session."; break;
                    case "NOT_FOUND": error = "This help page is unavailable."; break;
                    case "TOO_LARGE": error = "This help page exceeds the display limit."; break;
                    default: error = "VistA could not load this option."; break;
                }
                return new KernelInformationPage("", "", error, Array.Empty<KernelHelpLink>());
            }
            bool singlePage = option == "XUTIME" || option == "XUSERWHERE";
            if (singlePage ? header[3] != "0" || lines.Length != 1
                : !FrameNumber.IsMatch(header[3]) || (frame != "0" && header[3] != frame))
                throw InvalidResponse();
            string title = Decode(header[4]);
            if (title.Length == 0)
                throw InvalidResponse();

            var links = new List<KernelHelpLink>();
            for (int index = 1; index < lines.Length; index++)
            {
                string[] row = lines[index].Split('|');
                if (row.Length != 3 || row[0] != "LINK" || !FrameNumber.IsMatch(row[1]))
                    throw InvalidResponse();
                string keyword = Decode(row[2]);
                if (keyword.Length == 0)
                    throw InvalidResponse();
                links.Add(new KernelHelpLink(row[1], keyword));
            }
            return new KernelInformationPage(title, Decode(header[5]), "", links);
        }

        private static string FileManError(string status)
        {
            switch (status)
            {
                case "NO_ACCESS": return "FileMan did not authorize List File Attributes for your session.";
                case "INVALID": return "Enter a file name or number.";
                case "NOT_FOUND": return "This file is unavailable.";
                case "TOO_LARGE": return "Some attributes exceed the display limit.";
                default: return "VistA could not read these file attributes.";
            }
        }

        private static string[] ReadLines(string response, int maxLines)
        {
            if (string.IsNullOrEmpty(response) || response.Length > 8192)
                throw InvalidResponse();
            string[] lines = response.Split(new[] { "\r\n" }, StringSplitOptions.None);
            if (lines.Length > maxLines)
                throw InvalidResponse();
            return lines;
        }

        private static string[] ReadHeader(string line, string kind, int length)
        {
            string[] fields = line.Split('|');
            if (fields.Length != length || fields[0] != kind || fields[1] != "1")
                throw InvalidResponse();
            return fields;
        }

        private static void CheckError(string[] lines, string[] header)
        {
            if (lines.Length != 1)
                throw InvalidResponse();
            for (int index = 3; index < header.Length; index++)
            {
                if (header[index].Length != 0)
                    throw InvalidResponse();
            }
            switch (header[2])
            {
                case "NO_ACCESS":
                case "INVALID":
                case "NOT_FOUND":
                case "TOO_LARGE":
                case "ERROR":
                    return;
                default:
                    throw InvalidResponse();
            }
        }

        private static FileManFileMatch ReadFile(string line)
        {
            string[] row = line.Split('|');
            if (row.Length != 3 || row[0] != "FILE")
                throw InvalidResponse();
            ReadNumber(row[1]);
            string name = Decode(row[2]);
            if (name.Length == 0)
                throw InvalidResponse();
            return new FileManFileMatch(row[1], name);
        }

        private static decimal ReadCursor(string value) => value.Length == 0 ? 0 : ReadNumber(value);

        private static decimal ReadNumber(string value)
        {
            if (value.Length > 16 || !FileNumber.IsMatch(value))
                throw InvalidResponse();
            return decimal.Parse(value, NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture);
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

        private static InvalidDataException InvalidResponse() =>
            new InvalidDataException("VistA returned an invalid response for this option.");
    }
}
