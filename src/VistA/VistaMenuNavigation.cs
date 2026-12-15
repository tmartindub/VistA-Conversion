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
        internal bool CanGoBack => Breadcrumbs.Count > 1 || Group != VistaMenuGroup.Primary;
        internal bool ShowsMatches { get; }
        internal bool EndsSession { get; }
        internal string WorkflowOption { get; }
        internal bool HasPreviousMatches { get; }
        internal bool HasMoreMatches { get; }
        internal IReadOnlyList<string> Breadcrumbs { get; }
        internal IReadOnlyList<VistaMenuChoice> Choices { get; }

        internal VistaMenuPage(VistaMenuGroup group, string title, string status,
            IReadOnlyList<string> breadcrumbs, IReadOnlyList<VistaMenuChoice> choices, bool showsMatches, bool endsSession,
            bool hasPreviousMatches = false, bool hasMoreMatches = false, string workflowOption = null)
        {
            Group = group;
            Title = title;
            Status = status;
            Breadcrumbs = breadcrumbs;
            Choices = choices;
            ShowsMatches = showsMatches;
            EndsSession = endsSession;
            WorkflowOption = workflowOption;
            HasPreviousMatches = hasPreviousMatches;
            HasMoreMatches = hasMoreMatches;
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
        internal char OptionType { get; }
        internal bool IsMenu => OptionType == 'M';
        internal VistaMenuGroup Group { get; }
        internal string ParentPath { get; }
        internal string[] Breadcrumbs { get; }

        internal VistaMenuChoice(int edge, string name, string synonym, string text, string restriction,
            char optionType, VistaMenuGroup group, string parentPath, string[] breadcrumbs)
        {
            Edge = edge;
            OptionName = name;
            Synonym = synonym;
            Text = text;
            Restriction = restriction;
            OptionType = optionType;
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
        private const int MaxJumpQueryLength = 80;
        private const int MaxMenuPathLength = 900;

        private readonly Func<VistaMenuGroup, string, int, string> read;
        private readonly Func<string> readInbox;
        private readonly Func<string, int, string> search;
        private readonly Stack<int> previousJumpOffsets = new Stack<int>();
        private VistaMenuChoice[] shownChoices;
        private MenuBranch current;
        private bool showsMatches;
        private string jumpPrompt;
        private int jumpOffset;
        private int nextJumpOffset;

        private sealed class MenuBranch
        {
            internal VistaMenuGroup Group;
            internal string Path;
            internal string[] Breadcrumbs;
            internal VistaMenuChoice[] Choices;
            internal string Title => Breadcrumbs[Breadcrumbs.Length - 1];
        }

        internal VistaMenuNavigation(Func<VistaMenuGroup, string, int, string> read, Func<string> readInbox = null,
            Func<string, int, string> search = null)
        {
            this.read = read;
            this.readInbox = readInbox;
            this.search = search;
        }

        internal VistaMenuPage OpenGroup(VistaMenuGroup group)
        {
            return ChangeBranch(group, "", new string[0]);
        }

        internal VistaMenuPage Back()
        {
            if (current.Path.Length == 0 && current.Group != VistaMenuGroup.Primary)
                return OpenGroup(VistaMenuGroup.Primary);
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
            return OpenChoice(choice, jumpPrompt != null);
        }

        internal VistaMenuPage Submit(string command)
        {
            string prompt = (command ?? "").Trim();
            if (prompt.Length == 0)
            {
                if (showsMatches)
                    return Refresh();
                if (current.Path.Length != 0 || current.Group != VistaMenuGroup.Primary)
                    return Back();
                return Page("", endsSession: true);
            }
            if (prompt == "^")
                return Back();
            if (prompt == "^^")
                return OpenGroup(VistaMenuGroup.Primary);
            if (prompt == "?")
                return Refresh("Select an option by name or synonym. Use ?? to include secondary and common options.");
            if (prompt == "??")
            {
                var options = AvailableOptionGroups().SelectMany(group => group).ToArray();
                ClearJumpSearch();
                return Page("Options from this menu, secondary menus, and the common menu.", options, true);
            }
            if (prompt[0] == '"')
            {
                var common = TryReadBranch(VistaMenuGroup.Common, "", new string[0]);
                string commonPrompt = prompt.Substring(1).Trim();
                if (common == null)
                    return Page("VistA could not open the common menu.", shownChoices, showsMatches);
                if (commonPrompt.Length == 0)
                    return OpenGroup(VistaMenuGroup.Common);
                ClearJumpSearch();
                return Resolve(Matches(common.Choices, commonPrompt));
            }
            if (prompt[0] == '^')
                return Jump(prompt.Substring(1).Trim());
            if (jumpPrompt != null)
                return Jump(prompt);

            var matches = AvailableOptionGroups()
                .Select(choices => Matches(choices, prompt))
                .FirstOrDefault(groupMatches => groupMatches.Length > 0);
            return Resolve(matches ?? Array.Empty<VistaMenuChoice>());
        }

        private VistaMenuPage Refresh(string status = "")
        {
            return ChangeBranch(current.Group, current.Path,
                current.Breadcrumbs.Take(current.Breadcrumbs.Length - 1).ToArray(), status);
        }

        private VistaMenuPage OpenChoice(VistaMenuChoice choice, bool revalidate = false)
        {
            if (choice.Restriction.Length != 0)
                return Page(choice.Restriction, shownChoices, showsMatches);
            if (choice.Edge == 0)
                return OpenGroup(choice.Group);
            if (revalidate)
            {
                // The destination may have moved or been restricted since the search results arrived.
                var branch = TryReadBranch(choice.Group, choice.ParentPath,
                    choice.Breadcrumbs.Take(choice.Breadcrumbs.Length - 1).ToArray());
                var verified = branch?.Choices.FirstOrDefault(option => option.Edge == choice.Edge
                    && option.OptionName == choice.OptionName && option.IsMenu == choice.IsMenu);
                if (verified == null || verified.Restriction.Length != 0)
                    return Page("That option is no longer available from this path.", shownChoices, showsMatches);
                choice = verified;
                if (!choice.IsMenu)
                {
                    current = branch;
                    shownChoices = branch.Choices;
                    showsMatches = false;
                    ClearJumpSearch();
                }
            }
            if (!choice.IsMenu)
            {
                if (choice.OptionName == "XUHALT")
                    return Page("", endsSession: true);
                switch (choice.OptionName)
                {
                    case "DENTCPM ENTER":
                    case "DENTTREATM RE-RELEASE ":
                    case "DENTCPM PRINT":
                    case "DENTADM RPT":
                    case "DENTFEE RPT":
                    case "DENT SIT/VIS RPT":
                    case "DENTTREATCLINIC RPT":
                    case "DENTTREATPROV RPT":
                    case "DENTTREATSIT RPT":
                    case "DENTTREATSITPROV RPT":
                    case "DENTPROV EDIT":
                    case "DENTSITE EDIT":
                    case "DENTSERVICE EDIT":
                        if (choice.OptionType == 'R')
                            return Page("", shownChoices, showsMatches, workflowOption: choice.OptionName);
                        break;
                    case "XMREAD":
                    case "XMSEND":
                    case "XMBASKLIST":
                    case "XMSEARCH":
                    case "XUINQUIRE":
                    case "DG PATIENT INQUIRY":
                    case "DENTPAT INQ":
                    case "GMRA PRINT-ACTIVE LISTING":
                        return Page("", shownChoices, showsMatches, workflowOption: choice.OptionName);
                }
                if (choice.OptionName == "XMNEW" && readInbox != null)
                    return Page(InboxStatus(readInbox()), shownChoices, showsMatches);
                if (InlineReportTitle(choice.OptionName) != null)
                {
                    char expectedType;
                    switch (choice.OptionName)
                    {
                        case "ENPLM20": expectedType = 'I'; break;
                        case "ENSPUTL4":
                        case "ENPMHOURS":
                        case "XUDISPLAY":
                        case "XQHELP-UPDATE":
                        case "XUPRINT":
                        case "XU-SPY-SHOW":
                        case "XULIST": expectedType = 'P'; break;
                        case "SDCLINIC":
                        case "SDAM CANCELLED CLINIC RPT":
                        case "DIINQUIRE":
                        case "DIPRINT":
                        case "DISEARCH":
                        case "DDXP FORMAT DOCUMENTATION":
                        case "DIFG DISPLAY":
                        case "DIFG VIEW":
                        case "PSJI DRUG FORM": expectedType = 'A'; break;
                        default: expectedType = 'R'; break;
                    }
                    if (choice.OptionType == expectedType)
                        return Page("", shownChoices, showsMatches, workflowOption: choice.OptionName);
                }
                if (choice.OptionType == 'A' && (choice.OptionName == "DILIST"
                    || KernelInformationTitle(choice.OptionName) != null))
                    return Page("", shownChoices, showsMatches, workflowOption: choice.OptionName);
                return Page(choice.Text + " is currently unavailable.", shownChoices, showsMatches);
            }
            string edge = choice.Edge.ToString(CultureInfo.InvariantCulture);
            string path = choice.ParentPath.Length == 0 ? edge : choice.ParentPath + "," + edge;
            return ChangeBranch(choice.Group, path, choice.Breadcrumbs);
        }

        internal static string KernelInformationTitle(string option)
        {
            switch (option)
            {
                case "XUTIME": return "Time";
                case "XUUSERHELP": return "User Help";
                case "XUVERSIONEW-HELP": return "Kernel New Features";
                case "XUSERWHERE": return "Where am I?";
                case "XM-NEW-FEATURES": return "New Features in MailMan";
                case "XMHELPALL": return "General MailMan Information";
                case "XMHELPQUEST": return "Questions and Answers on MailMan";
                case "XMMGR-HELP": return "New Features for Managing MailMan";
                case "XMNETHELP": return "Network Help";
                case "LBRY OVERVIEW": return "General Library Package Information";
                case "LBRY OVERVIEW #2": return "General Serials Control Information";
                default: return null;
            }
        }

        internal static string InlineReportTitle(string option)
        {
            switch (option)
            {
                case "XQTSHO": return "List all Menu Templates";
                case "XQTLIST": return "Show all options in a Menu Template";
                case "ENPM1": return "Display Specific Device PM Schedule";
                case "ENPM2": return "Display Equipment Category PM Schedule";
                case "ENPM3": return "Print PM Procedure";
                case "XTPM PATCH INQUIRY": return "Patch Inquiry";
                case "FHING6": return "List Units";
                case "FHREC5": return "List Recipe Categories";
                case "FHREC7": return "List Serving Utensils";
                case "FHREC9": return "List Equipment";
                case "FHPRO4": return "List Production Diets";
                case "FHPRO6": return "List Nutrition Locations";
                case "FHING7": return "List Vendors";
                case "FHING8": return "List Storage Locations";
                case "FHING10": return "List Preparation Areas";
                case "FHING5": return "List Ingredients - Recipe Data";
                case "FHING51": return "List Ingredients - Purchasing Data";
                case "FHING52": return "List Ingredients - Nutrient Data";
                case "FHPRC3": return "Menu Cycle Query";
                case "PSNEXC": return "Report of Attempted Match Drugs";
                case "PSNLDG": return "Local Drug File Report";
                case "PSNMCLS": return "Manually Classed Drugs Report";
                case "PSNOCLS": return "Local Drugs With No VA Drug Class Report";
                case "PSNONDF": return "Local Drugs With NO Match to NDF Report";
                case "PSNSUPLY": return "Supply (XA000) VA Class Report";
                case "PSNVAGN": return "Report of VA Generic Names From National Drug";
                case "ENPLM20": return "Communication Log Display for a Project";
                case "ENSPUTL4": return "Report of All Building Data";
                case "ENY2KNULL": return "Null Equipment List";
                case "DENTTYPE": return "Type of Service Report";
                case "DENTEXM RPT": return "Inpatients Needing Dental Exam Report";
                case "ENIT NON-SPACE FILE LOC RPT": return "Non-Space File Location Report";
                case "XMQACTIVE": return "Actively Transmiting/Receiving Queues Report";
                case "XMQDISP": return "Display Active & Inactive Message Queues";
                case "XMQUEUED": return "Queues with Messages to Transmit Report";
                case "XMQDOMAINS": return "Compare Domains in System Against Released List";
                case "XMLATER-REPORT": return "Report on Later'd Messages";
                case "ENEQ-WARRANTY": return "Warranty List";
                case "ENEQ-REPLACE": return "Replacement Listing";
                case "ENPMHOURS": return "Print PM Manhours";
                case "ENFS-2162-ACC. NATURE SUMMARY": return "Accident Nature Summary Report";
                case "ENFS-2162-INJURY SUMMARY": return "Injury Cause Summary Report";
                case "ENFS-2162-LOCATION SUMMARY": return "Specific Location Summary Report";
                case "ENFS-2162-SERVICE SUMMARY": return "Service/Division Summary Report";
                case "PSNCLPR": return "VA Product Names By Class Report";
                case "PSNNFL": return "National Formulary Report";
                case "PSNPFN": return "VA Product Names Matched Report";
                case "PSN MED GUIDE": return "Display FDA Medication Guide";
                case "PSO MGMT REPORT RX COUNTS": return "Count of Prescriptions";
                case "PSO MGMT MONTHLY RX COUNTS": return "Count of Prescriptions";
                case "PSO ALPHA": return "Alpha Drug List and Synonyms";
                case "PSO SYNONYM": return "Drug List By Synonym";
                case "PSO INACTIVE": return "Inactive Drug List";
                case "PSO NONFORM": return "Non-Formulary List";
                case "HL EDIT APPL PARAM": return "HL7 Application Details";
                case "HL EDIT LOGICAL LINKS": return "HL7 Logical Link Details";
                case "HL PRINT VERSION": return "Version Report";
                case "HL PRINT MSG TYPE": return "Message Type Report";
                case "HL PROTOCOL MSG FIELDS REPORT": return "Protocol Messaging Fields Report";
                case "PSNVIEW": return "Inquire To Local Drug File";
                case "PSNLOOK": return "Inquire to VA Product Info For Local Drug";
                case "PSNACT": return "Inquire to National Files";
                case "PSJI DRUG FORM": return "IV Drug Formulary Report (IV)";
                case "XMMGR-BKFILER-ACT": return "Active Users/Deliveries Report";
                case "XMMGR-BKFILER-STAT": return "Mail Delivery Statistics Report";
                case "XMQHIST": return "Historical Queue Data/Stats Report";
                case "XMMGR-LARGE-MESSAGE-REPORT": return "Large Message Report";
                case "XMLIST": return "List a transcript";
                case "LBRY RECIPIENTS": return "List of Recipients";
                case "LBRY TITLES ALPHABETICAL": return "All Serials Titles";
                case "LBRY TITLES LOCATION": return "Local Titles by Location";
                case "LBRY GAPS LIST": return "Local Gaps List";
                case "LBRY FOR-YOUR-INFORMATION": return "For-your-information titles";
                case "LBRY MEDICAL TITLES": return "Local Medical Titles";
                case "LBRY PATIENT TITLES": return "Local Patient Titles";
                case "LBRY UNION LISTS": return "Titles by Union Lists";
                case "LBRY NEW LOCAL TITLES": return "New Local Titles";
                case "XUDISPLAY": return "Display Device Data";
                case "XULIST": return "List Terminal Types";
                case "XU-SPY-SHOW": return "Display the Kernel Audit Parameters";
                case "XQOOSHOW": return "List Defined Option Sets";
                case "ENINVINV": return "Display Equipment Record";
                case "ENFS-2162-DISPLAY": return "Display 2162 Report";
                case "ENEQ-FAILURE": return "Failure Rate Report";
                case "ENEQ-SYSTEM": return "Parent System/Component Hierarchy Report";
                case "ENEQHID": return "Print Equip. History by Entry Number";
                case "ENDSY": return "Display Work Order";
                case "ENPROJSTAT": return "Print Project Status Report";
                case "FHADMR2": return "Served Meals Report";
                case "FHADMR3": return "Additional Meals Report";
                case "FHADMR5": return "Staffing Data Report";
                case "FHCMRR2": return "Cost of Meals Served Report";
                case "FHING11": return "List Recipes Containing an Ingredient";
                case "FHING13": return "Display Ingredient Inventory List";
                case "FHMTKT": return "List Diet Patterns";
                case "FHPRC11": return "Print Daily Diet Menus";
                case "FHMTKTR": return "Print Tabulated Recipe List";
                case "SDCLINIC": return "Clinic Profile";
                case "SDCLINLIST": return "Clinic List (Day of Week)";
                case "SD CLN STOP CODE REP": return "Non-Conforming Clinics Stop Code Report";
                case "SD DISPLAY AVAIL REPORT": return "Display Clinic Availability Report";
                case "SD NOSHOW REPORT": return "No-Show Report";
                case "SDLIST": return "Appointment List";
                case "SDAM CANCELLED CLINIC RPT": return "Cancelled Clinic Report";
                case "SDAM RPT WAITING TIME": return "Appointment Waiting Time Report";
                case "SDCLINIC ASSIGNMENT": return "Clinic Assignment Listing";
                case "DIINQUIRE": return "Inquire to File Entries";
                case "DIPRINT": return "Print File Entries";
                case "DISEARCH": return "Search File Entries";
                case "DDXP FORMAT DOCUMENTATION": return "Print Format Documentation";
                case "DIFG DISPLAY": return "Display Filegram Template";
                case "DIFG VIEW": return "View Filegram";
                case "XQHELP-LIST": return "List Help Frames";
                case "XQHELP-XREF": return "Cross Reference Help Frames";
                case "XQHELP-UPDATE": return "New/Revised Help Frames";
                case "XUPRINT": return "Print Option File";
                case "XUXREF": return "List Options by Parents and Use";
                case "XQ LIST UNREFERENCED OPTIONS": return "List Unreferenced Options";
                case "XTPM PATCH STATISTICS": return "Patch Statistics by Reporting Group";
                case "XU CHECKSUM REPORT": return "Compare local/national checksums report";
                case "DG ABSENCE OUTPUT": return "Absence List";
                case "DG ASIH LIST": return "ASIH Listing";
                case "DG DISPOSITION SUMMARY": return "Summary of Dispositions";
                case "DG INPATIENT HISTORICAL": return "Historical Inpatient Listing";
                case "DG INPATIENT LIST": return "Inpatient Listing";
                case "DG INPATIENT INQUIRY EXTENDED": return "Detailed Inpatient Inquiry";
                case "DG PTF COMPREHENSIVE INQUIRY": return "Inquire PTF Record";
                case "DG REGISTRATION VIEW": return "View Registration Data";
                case "DG TREATING PRINT": return "Treating Specialty Print";
                case "DG SCHED ADMIT STATS": return "Scheduled Admissions Statistics";
                case "DG BED AVAILABILITY": return "Bed Availability";
                default: return null;
            }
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

        private IEnumerable<VistaMenuChoice[]> AvailableOptionGroups()
        {
            yield return current.Choices;
            foreach (var group in new[] { VistaMenuGroup.Secondary, VistaMenuGroup.Common })
            {
                if (current.Group == group && current.Path.Length == 0)
                    continue;
                var branch = TryReadBranch(group, "", Array.Empty<string>());
                if (branch != null)
                    yield return branch.Choices;
            }
        }

        private VistaMenuPage Jump(string prompt)
        {
            if (prompt.Length == 0 || prompt[0] == '^')
                return Page("Enter ^ followed by the name or synonym of an option.", shownChoices, showsMatches);
            if (prompt.Length > MaxJumpQueryLength)
                return Page("Enter up to 80 characters to find an option.", shownChoices, showsMatches);
            if (search == null)
                return Page("VistA option lookup is unavailable.", shownChoices, showsMatches);

            var result = ReadJumpPage(prompt, 0);
            if (result.Error.Length != 0)
                return Page(result.Error, shownChoices, showsMatches);

            if (result.Choices.Length == 0)
                return Page("No option matches. Enter a menu name or a synonym.");
            if (prompt != "?" && result.Choices.Length == 1 && result.NextOffset == 0)
            {
                ClearJumpSearch();
                return OpenChoice(result.Choices[0], revalidate: true);
            }

            ClearJumpSearch();
            jumpPrompt = prompt;
            return ShowJumpPage(result);
        }

        internal VistaMenuPage TurnMatchPage(bool next)
        {
            if (jumpPrompt == null || (next ? nextJumpOffset == 0 : previousJumpOffsets.Count == 0))
                return Page("", shownChoices, showsMatches);

            int offset = next ? nextJumpOffset : previousJumpOffsets.Peek();
            var result = ReadJumpPage(jumpPrompt, offset);
            if (result.Error.Length != 0)
                return Page(result.Error, shownChoices, showsMatches);
            if (result.Choices.Length == 0)
                return Page("The search results changed. Enter the option name again.");

            if (next)
                previousJumpOffsets.Push(jumpOffset);
            else
                previousJumpOffsets.Pop();
            jumpOffset = offset;
            return ShowJumpPage(result);
        }

        private VistaMenuPage ShowJumpPage(JumpResult result)
        {
            nextJumpOffset = result.NextOffset;
            string status = jumpPrompt == "?" ? "Choose a reachable option or type a name or synonym."
                : "Choose a match or type more of the option name.";
            return Page(status, result.Choices, matching: true);
        }

        private void ClearJumpSearch()
        {
            jumpPrompt = null;
            jumpOffset = 0;
            nextJumpOffset = 0;
            previousJumpOffsets.Clear();
        }

        private sealed class JumpResult
        {
            internal string Error = "";
            internal int NextOffset;
            internal VistaMenuChoice[] Choices;
        }

        private JumpResult ReadJumpPage(string prompt, int offset)
        {
            var lines = ReadLines(search(prompt, offset));
            var header = lines[0].Split('|');
            if (header.Length != 4 || header[0] != "JUMP" || header[1] != "1")
                throw InvalidResponse();
            if (header[2] != "OK")
            {
                if (lines.Length != 1 || header[3].Length != 0)
                    throw InvalidResponse();
                switch (header[2])
                {
                    case "INVALID_QUERY":
                        return new JumpResult { Error = "Enter a menu name or synonym to look up." };
                    case "TOO_LARGE":
                        return new JumpResult { Error = "VistA could not finish this search. Enter a more specific option name." };
                    case "NO_ACCESS":
                    case "ERROR":
                        return new JumpResult { Error = "VistA option lookup is unavailable." };
                    default:
                        throw InvalidResponse();
                }
            }

            int count = lines.Length - 1;
            int next = 0;
            if (count > 64 || (header[3].Length != 0
                && (!ParseIndex(header[3], out next) || count == 0 || next <= offset || next - offset != count)))
                throw InvalidResponse();

            var choices = new VistaMenuChoice[count];
            var seen = new HashSet<string>(StringComparer.Ordinal);
            for (int index = 0; index < count; index++)
            {
                var row = lines[index + 1].Split('|');
                if (row.Length < 9 || row[0] != "ITEM")
                    throw InvalidResponse();
                VistaMenuGroup group;
                switch (row[1])
                {
                    case "P": group = VistaMenuGroup.Primary; break;
                    case "S": group = VistaMenuGroup.Secondary; break;
                    case "C": group = VistaMenuGroup.Common; break;
                    default: throw InvalidResponse();
                }
                string path = row[2];
                string[] edges = path.Length == 0 ? new string[0] : path.Split(',');
                string[] trail = row.Skip(8).ToArray();
                if (path.Length > MaxMenuPathLength || !edges.All(IsPositiveEdge) || trail.Length != edges.Length + 1
                    || trail.Any(string.IsNullOrWhiteSpace) || !ParseIndex(row[3], out int edge)
                    || (edge == 0 && (path.Length != 0 || row[4] != "M"))
                    || row[4].Length != 1 || row[4] == "B" || row[4] == "S"
                    || string.IsNullOrWhiteSpace(row[6]) || string.IsNullOrWhiteSpace(row[7])
                    || !seen.Add(row[1] + "|" + path + "|" + row[3]))
                    throw InvalidResponse();
                choices[index] = new VistaMenuChoice(edge, row[7], row[5], row[6], "", row[4][0],
                    group, path, trail);
            }
            return new JumpResult { Choices = choices, NextOffset = next };
        }

        private static bool IsPositiveEdge(string value)
        {
            return ParseIndex(value, out int edge) && edge > 0 && value[0] != '0';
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

        private VistaMenuPage Page(string status, VistaMenuChoice[] choices = null, bool matching = false,
            bool endsSession = false, string workflowOption = null)
        {
            shownChoices = choices ?? current.Choices;
            showsMatches = matching;
            if (!matching)
                ClearJumpSearch();
            return new VistaMenuPage(current.Group, current.Title, status, current.Breadcrumbs, shownChoices, matching,
                endsSession, previousJumpOffsets.Count != 0, nextJumpOffset != 0, workflowOption);
        }

        private MenuBranch TryReadBranch(VistaMenuGroup group, string path, string[] ancestors)
        {
            var options = new List<VistaMenuChoice>();
            var edges = new HashSet<int>();
            string[] breadcrumbs = null;
            int offset = 0;
            do
            {
                var lines = ReadLines(read(group, path, offset));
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
                    options.Add(new VistaMenuChoice(edge, row[6], row[3], row[4], restriction, row[2][0],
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

        private static string[] ReadLines(string response)
        {
            if (string.IsNullOrEmpty(response) || response.Length > MaxResponseLength
                || response.Any(character => character != '\r' && character != '\n'
                    && (character < ' ' || character > '~')))
                throw InvalidResponse();
            var lines = response.TrimEnd('\r', '\n').Split(new[] { "\r\n" }, StringSplitOptions.None);
            if (lines.Any(line => line.IndexOf('\r') >= 0 || line.IndexOf('\n') >= 0))
                throw InvalidResponse();
            return lines;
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
