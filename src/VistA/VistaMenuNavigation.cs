using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;

namespace VistaStartup
{
    internal enum VistaMenuGroup { Primary, Secondary, Common }

    internal sealed class VistaMenuPage
    {
        internal VistaMenuGroup Group { get; }
        internal string Title { get; }
        internal string Status { get; }
        internal bool CanGoBack => Breadcrumbs.Count > 1;
        internal bool ShowsMatches { get; }
        internal bool EndsSession { get; }
        internal IReadOnlyList<string> Breadcrumbs { get; }
        internal IReadOnlyList<VistaMenuChoice> Choices { get; }

        internal VistaMenuPage(VistaMenuGroup group, string title, string status,
            IReadOnlyList<string> breadcrumbs, IReadOnlyList<VistaMenuChoice> choices, bool showsMatches, bool endsSession)
        {
            Group = group;
            Title = title;
            Status = status;
            Breadcrumbs = breadcrumbs;
            Choices = choices;
            ShowsMatches = showsMatches;
            EndsSession = endsSession;
        }
    }

    internal sealed class VistaMenuChoice
    {
        internal int Edge { get; }
        internal string OptionName { get; }
        internal string Synonym { get; }
        internal string Text { get; }
        internal string Description { get; }
        internal string Restriction { get; }
        internal bool IsMenu { get; }
        internal VistaMenuGroup Group { get; }
        internal string ParentPath { get; }
        internal string[] Breadcrumbs { get; }

        internal VistaMenuChoice(int edge, string name, string synonym, string text, string restriction,
            bool isMenu, VistaMenuGroup group, string parentPath, string[] breadcrumbs)
        {
            Edge = edge;
            OptionName = name;
            Synonym = synonym;
            Text = text;
            Restriction = restriction;
            IsMenu = isMenu;
            Group = group;
            ParentPath = parentPath;
            Breadcrumbs = breadcrumbs;
            Description = string.Join(" \u203a ", breadcrumbs);
        }
    }

    internal sealed class VistaMenuUnavailableException : Exception { }
    internal sealed class VistaMenuSessionEndedException : Exception { }

    // All menu paths are relative to a server-validated root for this Broker session.
    internal sealed class VistaMenuNavigation
    {
        private const int MaxResponseLength = 8192;
        private const int MaxOptionsPerMenu = 4096;
        private const int MaxJumpMenus = 256;
        private const int MaxMenuDepth = 12;

        private readonly Func<VistaMenuGroup, string, int, string> read;
        private readonly Func<string> readInbox;
        private VistaMenuChoice[] shownChoices;
        private MenuBranch current;
        private bool showsMatches;

        private sealed class MenuBranch
        {
            internal VistaMenuGroup Group;
            internal string Path;
            internal string[] Breadcrumbs;
            internal VistaMenuChoice[] Choices;
            internal string Title => Breadcrumbs[Breadcrumbs.Length - 1];
        }

        internal VistaMenuNavigation(Func<VistaMenuGroup, string, int, string> read, Func<string> readInbox = null)
        {
            this.read = read;
            this.readInbox = readInbox;
        }

        internal VistaMenuPage OpenGroup(VistaMenuGroup group)
        {
            return ChangeBranch(group, "", new string[0]);
        }

        internal VistaMenuPage Back()
        {
            return Breadcrumb(Math.Max(0, current.Breadcrumbs.Length - 2));
        }

        internal VistaMenuPage Breadcrumb(int level)
        {
            if (level < 0 || level >= current.Breadcrumbs.Length)
                throw new ArgumentOutOfRangeException(nameof(level));
            string path = string.Join(",", current.Path.Split(',').Take(level));
            return ChangeBranch(current.Group, path, current.Breadcrumbs.Take(level).ToArray());
        }

        internal VistaMenuPage Select(VistaMenuChoice choice)
        {
            if (!shownChoices.Contains(choice))
                return Page("That selection has changed. Choose an option from the current menu.");
            return OpenChoice(choice);
        }

        internal VistaMenuPage Submit(string command)
        {
            string prompt = (command ?? "").Trim();
            if (prompt.Length == 0)
                return showsMatches || current.Path.Length == 0 ? Refresh() : Back();
            if (prompt == "^")
                return Back();
            if (prompt == "^^")
                return OpenGroup(VistaMenuGroup.Primary);
            if (prompt == "?")
                return Refresh("Select an option by name or synonym. Use ?? to include secondary and common options.");
            if (prompt == "??")
                return Page("Options from this menu, secondary menus, and the common menu.", AvailableOptions(), true);
            if (prompt[0] == '"')
            {
                var common = TryReadBranch(VistaMenuGroup.Common, "", new string[0]);
                string commonPrompt = prompt.Substring(1).Trim();
                if (common == null)
                    return Page("VistA could not open the common menu.", shownChoices, showsMatches);
                return commonPrompt.Length == 0 ? OpenGroup(VistaMenuGroup.Common)
                    : Resolve(Matches(common.Choices, commonPrompt));
            }
            if (prompt[0] == '^')
                return Jump(prompt.Substring(1).Trim());

            var matches = Matches(current.Choices, prompt);
            if (matches.Length == 0)
                matches = Matches(AvailableOptions(), prompt);
            return Resolve(matches);
        }

        private VistaMenuPage Refresh(string status = "")
        {
            return ChangeBranch(current.Group, current.Path,
                current.Breadcrumbs.Take(current.Breadcrumbs.Length - 1).ToArray(), status);
        }

        private VistaMenuPage OpenChoice(VistaMenuChoice choice)
        {
            if (choice.Restriction.Length != 0)
                return Page(choice.Restriction, shownChoices, showsMatches);
            if (!choice.IsMenu)
            {
                if (choice.OptionName == "XUHALT")
                    return Page("", endsSession: true);
                if (choice.OptionName == "XMNEW" && readInbox != null)
                    return Page(InboxStatus(readInbox()), shownChoices, showsMatches);
                return Page(choice.Text + " is currently unavailable.", shownChoices, showsMatches);
            }
            if (choice.Breadcrumbs.Length > MaxMenuDepth)
                return Page("This menu is nested too deeply to open.", shownChoices, showsMatches);
            string edge = choice.Edge.ToString(CultureInfo.InvariantCulture);
            string path = choice.ParentPath.Length == 0 ? edge : choice.ParentPath + "," + edge;
            return ChangeBranch(choice.Group, path, choice.Breadcrumbs);
        }

        private VistaMenuPage Resolve(VistaMenuChoice[] matches)
        {
            if (matches.Length == 1)
                return OpenChoice(matches[0]);
            if (matches.Length > 1)
                return Page("More than one option matches. Choose an option or type a more specific name.", matches, true);
            return Page("No option matches. Enter a menu name or a synonym.");
        }

        private static VistaMenuChoice[] Matches(IEnumerable<VistaMenuChoice> choices, string prompt)
        {
            var exact = choices.Where(choice => EqualsPrompt(choice.Synonym, prompt)
                || EqualsPrompt(choice.Text, prompt) || EqualsPrompt(choice.OptionName, prompt)).ToArray();
            return exact.Length > 0 ? exact : choices.Where(choice =>
                choice.Text.StartsWith(prompt, StringComparison.OrdinalIgnoreCase)
                || choice.OptionName.StartsWith(prompt, StringComparison.OrdinalIgnoreCase)
                || choice.Synonym.StartsWith(prompt, StringComparison.OrdinalIgnoreCase)).ToArray();
        }

        private static bool EqualsPrompt(string value, string prompt)
        {
            return string.Equals(value, prompt, StringComparison.OrdinalIgnoreCase);
        }

        private VistaMenuChoice[] AvailableOptions()
        {
            var choices = new List<VistaMenuChoice>(current.Choices);
            foreach (var group in new[] { VistaMenuGroup.Secondary, VistaMenuGroup.Common })
            {
                if (current.Group == group && current.Path.Length == 0)
                    continue;
                var branch = TryReadBranch(group, "", new string[0]);
                if (branch != null)
                    choices.AddRange(branch.Choices);
            }
            return choices.ToArray();
        }

        private VistaMenuPage Jump(string prompt)
        {
            if (prompt.Length == 0 || prompt[0] == '^')
                return Page("Enter ^ followed by the name or synonym of an option.", shownChoices, showsMatches);

            bool browse = prompt == "?";
            var choices = new List<VistaMenuChoice>();
            int remaining = MaxJumpMenus;
            var assigned = new[] { VistaMenuGroup.Primary, VistaMenuGroup.Secondary };
            if (!FindJumpChoices(assigned, prompt, browse, choices, ref remaining))
                return JumpLimitReached();

            var matches = MatchJumpChoices(choices, prompt);
            if (browse || matches.Length == 0)
            {
                if (!FindJumpChoices(new[] { VistaMenuGroup.Common }, prompt, browse, choices, ref remaining))
                    return JumpLimitReached();
                matches = MatchJumpChoices(choices, prompt);
            }

            return browse ? Page("Reachable VistA options. Choose an option or type a name or synonym.", choices.ToArray(), true)
                : Resolve(matches);
        }

        private VistaMenuPage JumpLimitReached()
        {
            return Page("This search reaches too many menus. Start from a submenu or enter the full option name.");
        }

        private static VistaMenuChoice[] MatchJumpChoices(IEnumerable<VistaMenuChoice> choices, string prompt)
        {
            return Matches(choices, prompt).GroupBy(choice => choice.OptionName, StringComparer.OrdinalIgnoreCase)
                .Select(options => options.First()).ToArray();
        }

        private bool FindJumpChoices(IEnumerable<VistaMenuGroup> groups, string prompt, bool browse,
            List<VistaMenuChoice> matches, ref int remaining)
        {
            var pending = new Queue<MenuBranch>();
            foreach (VistaMenuGroup group in groups)
            {
                var root = TryReadBranch(group, "", new string[0]);
                if (root != null)
                    pending.Enqueue(root);
            }

            var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            while (pending.Count > 0)
            {
                var branch = pending.Dequeue();
                foreach (var choice in branch.Choices)
                {
                    if (choice.Restriction.Length != 0)
                        continue;
                    if (!browse && EqualsPrompt(choice.OptionName, prompt))
                    {
                        matches.Clear();
                        matches.Add(choice);
                        return true;
                    }
                    if (browse || Matches(new[] { choice }, prompt).Length != 0)
                    {
                        matches.Add(choice);
                        if (matches.Count > MaxOptionsPerMenu)
                            return false;
                    }
                }
                foreach (var choice in branch.Choices)
                {
                    if (!choice.IsMenu || choice.Restriction.Length != 0 || choice.Breadcrumbs.Length > MaxMenuDepth
                        || seen.Contains(choice.OptionName))
                        continue;
                    if (--remaining < 0)
                        return false;
                    string edge = choice.Edge.ToString(CultureInfo.InvariantCulture);
                    string path = choice.ParentPath.Length == 0 ? edge : choice.ParentPath + "," + edge;
                    var child = TryReadBranch(choice.Group, path, choice.Breadcrumbs);
                    if (child != null)
                    {
                        seen.Add(choice.OptionName);
                        pending.Enqueue(child);
                    }
                }
            }
            return true;
        }

        private VistaMenuPage ChangeBranch(VistaMenuGroup group, string path, string[] ancestors, string status = "")
        {
            var branch = TryReadBranch(group, path, ancestors);
            if (branch == null)
            {
                if (current == null)
                    throw new VistaMenuUnavailableException();
                return Page("VistA could not open that menu.", shownChoices, showsMatches);
            }

            current = branch;
            if (status.Length == 0 && branch.Choices.Length == 0)
                status = "There are no choices on this menu.";
            return Page(status);
        }

        private VistaMenuPage Page(string status, VistaMenuChoice[] choices = null, bool matching = false, bool endsSession = false)
        {
            shownChoices = choices ?? current.Choices;
            showsMatches = matching;
            return new VistaMenuPage(current.Group, current.Title, status, current.Breadcrumbs, shownChoices, matching, endsSession);
        }

        private MenuBranch TryReadBranch(VistaMenuGroup group, string path, string[] ancestors)
        {
            var options = new List<VistaMenuChoice>();
            var edges = new HashSet<int>();
            string[] breadcrumbs = null;
            int offset = 0;
            do
            {
                string response = read(group, path, offset);
                if (string.IsNullOrEmpty(response) || response.Length > MaxResponseLength
                    || response.Any(character => character != '\r' && character != '\n'
                        && (character < ' ' || character > '~')))
                    throw InvalidResponse();

                var lines = response.TrimEnd('\r', '\n').Split(new[] { "\r\n" }, StringSplitOptions.None);
                var header = lines[0].Split('|');
                if (header.Length != 5 || header[0] != "MENU" || header[1] != "1")
                    throw InvalidResponse();

                if (header[2] != "OK")
                {
                    if (offset == 0 && lines.Length == 1 && header[3].Length == 0 && header[4].Length == 0
                        && (header[2] == "NO_PRIMARY" || header[2] == "NO_ACCESS" || header[2] == "INVALID_PATH"))
                        return null;
                    throw InvalidResponse();
                }

                if (string.IsNullOrWhiteSpace(header[3]) || lines[0].Contains("\n") || lines[0].Contains("\r"))
                    throw InvalidResponse();
                if (breadcrumbs == null)
                    breadcrumbs = ancestors.Concat(new[] { header[3] }).ToArray();
                else if (!string.Equals(breadcrumbs[breadcrumbs.Length - 1], header[3], StringComparison.Ordinal))
                    throw InvalidResponse();

                for (int index = 1; index < lines.Length; index++)
                {
                    var row = lines[index].Split('|');
                    int edge;
                    if (row.Length != 8 || row[0] != "ITEM" || !ParseIndex(row[1], out edge) || edge == 0
                        || !edges.Add(edge) || row[2].Length != 1 || string.IsNullOrWhiteSpace(row[4])
                        || string.IsNullOrWhiteSpace(row[6]) || lines[index].Contains("\n") || lines[index].Contains("\r")
                        || (row[5] != "OPEN" && row[5] != "LEGACY" && row[5] != "UNAVAILABLE")
                        || (row[5] == "OPEN" && row[2] != "M") || (row[5] == "LEGACY" && row[2] == "M")
                        || (row[5] != "UNAVAILABLE" && row[7].Length != 0))
                        throw InvalidResponse();

                    string restriction = row[5] == "UNAVAILABLE" ? DisplayRestriction(row[7]) : "";
                    options.Add(new VistaMenuChoice(edge, row[6], row[3], row[4], restriction, row[2] == "M",
                        group, path, breadcrumbs));
                }

                int next = 0;
                if (options.Count > MaxOptionsPerMenu
                    || (header[4].Length != 0 && (!ParseIndex(header[4], out next) || next <= offset
                        || lines.Length == 1)))
                    throw InvalidResponse();
                offset = next;
            } while (offset != 0);

            return new MenuBranch { Group = group, Path = path, Breadcrumbs = breadcrumbs, Choices = options.ToArray() };
        }

        private static string InboxStatus(string response)
        {
            string[] fields = (response ?? "").TrimEnd('\r', '\n').Split('|');
            if (fields.Length != 6 || fields[0] != "MAIL" || fields[1] != "1")
                throw new InvalidDataException("VistA returned an invalid MailMan response.");

            if (fields[2] == "OK" && fields[3].Length > 0 && fields[3].Length <= 40
                && fields[3].All(character => character >= ' ' && character <= '~')
                && ParseIndex(fields[4], out int total) && ParseIndex(fields[5], out int newMessages)
                && newMessages <= total)
            {
                string unit = total == 1 ? "message" : "messages";
                return string.Format(CultureInfo.CurrentCulture, "{0} basket has {1:N0} {2}, including {3:N0} new.",
                    fields[3], total, unit, newMessages);
            }

            if (fields[3] == "" && fields[4] == "" && fields[5] == "")
            {
                if (fields[2] == "NO_BASKET")
                    return "Your MailMan IN basket is unavailable.";
                if (fields[2] == "NO_ACCESS" || fields[2] == "ERROR")
                    return "VistA could not load your MailMan IN basket.";
            }
            throw new InvalidDataException("VistA returned an invalid MailMan response.");
        }

        private static string DisplayRestriction(string reason)
        {
            switch (reason)
            {
                case "OUT_OF_ORDER":
                    return "Out of order in VistA.";
                case "TIME_RESTRICTED":
                    return "This option is unavailable at this time.";
                case "DEVICE_RESTRICTED":
                    return "This option requires a permitted VistA device.";
                case "CYCLIC_MENU":
                    return "This menu points back to a menu already open in this path.";
                case "DEPTH_LIMIT":
                    return "This menu is nested too deeply to open.";
                default:
                    return string.IsNullOrWhiteSpace(reason) ? "This option is unavailable in VistA." : reason;
            }
        }

        private static bool ParseIndex(string value, out int number)
        {
            return int.TryParse(value, NumberStyles.None, CultureInfo.InvariantCulture, out number) && number >= 0;
        }

        private static InvalidDataException InvalidResponse()
        {
            return new InvalidDataException("VistA returned an invalid menu response.");
        }
    }
}
