using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using VistaStartup;

internal static class KernelMenuTests
{
    private const string PrimaryMenu =
        "MENU|1|OK|Engineering Main Menu|\r\n" +
        "ITEM|1|M|WO|Work Orders|OPEN|TEST WORK ORDERS|\r\n" +
        "ITEM|2|M|WI|Work Items|OPEN|TEST WORK ITEMS|\r\n" +
        "ITEM|3|M|EQ|Equipment Management|OPEN|TEST EQUIPMENT|\r\n" +
        "ITEM|7|M|LK|Restricted Work|UNAVAILABLE|TEST RESTRICTED|Option locked.\r\n";
    private const string WorkOrders =
        "MENU|1|OK|Work Orders|\r\n" +
        "ITEM|4|M|OP|Open Orders|OPEN|TEST OPEN ORDERS|\r\n";
    private const string OpenOrders = "MENU|1|OK|Open Orders|\r\n";
    private const string WorkItems = "MENU|1|OK|Work Items|\r\n";
    private const string Equipment = "MENU|1|OK|Equipment Management|\r\n";
    private const string SecondaryMenu =
        "MENU|1|OK|Secondary Options|\r\n" +
        "ITEM|1|M|ST|Secondary Tools|OPEN|TEST SECONDARY TOOLS|\r\n";
    private const string SecondaryTools = "MENU|1|OK|Secondary Tools|\r\n";
    private const string CommonTools = "MENU|1|OK|User's Toolbox|\r\n";
    private const string CommonOpenOrders = "MENU|1|OK|Common Open Orders|\r\n";
    private const string CommonMenu =
        "MENU|1|OK|Common Options|\r\n" +
        "ITEM|1|M|TBOX|User's Toolbox|OPEN|TEST TOOLBOX|\r\n" +
        "ITEM|2|A|TM|Time|LEGACY|TEST TIME|\r\n" +
        "ITEM|3|M|OP|Open Orders|OPEN|TEST OPEN ORDERS|\r\n";
    private const string Denied = "MENU|1|NO_ACCESS||\r\n";

    private static int Main()
    {
        Action[] checks =
        {
            ShowsOnlyChoicesForCurrentGroup,
            PrefersExactSynonymAndAcceptsCaseInsensitivePrefix,
            DisambiguatesWithoutOpeningAnOption,
            DescendsBacktracksAndFollowsBreadcrumb,
            DescendsAndReturnsInSecondaryAndCommonGroups,
            ListsAvailableGroupsAndClearsMatchesOnEnter,
            JumpsToAuthorizedNestedMenu,
            UsesExplicitCommonShortcut,
            PrefersAssignedJumpAndUsesCommonFallback,
            ReturnsHomeAndBrowsesAllReachableMenus,
            RejectsRestrictedChoiceWithoutReadingIt,
            DeniedGroupDoesNotReplaceCurrentMenu,
            RejectsStaleSelectionAndReportsUnavailableOptions,
            HaltEndsTheSession,
            ReadsOnlyTheMailManInboxCounts,
            RejectsInvalidMailManCounts,
            ReadsAllPagesInEdgeOrder,
            RejectsMalformedResponse
        };

        int failedChecks = 0;
        foreach (var check in checks)
        {
            try
            {
                check();
                Console.WriteLine("PASS " + check.Method.Name);
            }
            catch (Exception error)
            {
                failedChecks++;
                Console.Error.WriteLine("FAIL " + check.Method.Name + ": " + error.Message);
            }
        }

        return failedChecks == 0 ? 0 : 1;
    }

    private static void ShowsOnlyChoicesForCurrentGroup()
    {
        var requests = new List<string>();
        var navigation = Navigation(requests);
        var primary = navigation.OpenGroup(VistaMenuGroup.Primary);
        Require(primary.Group == VistaMenuGroup.Primary, "Wrong primary group.");
        Require(primary.Title == "Engineering Main Menu", "Primary title was not read from the response.");
        Require(primary.Choices.Select(choice => choice.Text).SequenceEqual(new[]
        {
            "Work Orders", "Work Items", "Equipment Management", "Restricted Work"
        }), "Primary option order or labels differ.");
        Require(primary.Choices.First().Synonym == "WO", "Primary synonym was lost.");
        Require(!primary.CanGoBack, "The primary root has no parent.");

        var secondary = navigation.OpenGroup(VistaMenuGroup.Secondary);
        Require(secondary.Group == VistaMenuGroup.Secondary &&
            secondary.Choices.Single().Text == "Secondary Tools", "Secondary showed the wrong choices.");

        var common = navigation.OpenGroup(VistaMenuGroup.Common);
        Require(common.Group == VistaMenuGroup.Common &&
            common.Choices.Select(choice => choice.Text).SequenceEqual(new[] { "User's Toolbox", "Time", "Open Orders" }), "Common showed the wrong choices.");

        Require(requests.SequenceEqual(new[] { "Primary::0", "Secondary::0", "Common::0" }),
            "Opening group roots sent a non-root path or offset.");
    }

    private static void PrefersExactSynonymAndAcceptsCaseInsensitivePrefix()
    {
        var requests = new List<string>();
        var navigation = Navigation(requests);
        navigation.OpenGroup(VistaMenuGroup.Primary);
        var exact = navigation.Submit("  wo  ");
        Require(exact.Title == "Work Orders", "Exact synonym should win over both Work prefixes.");
        Require(requests.Last() == "Primary:1:0", "Exact synonym followed the wrong edge.");

        navigation.OpenGroup(VistaMenuGroup.Primary);
        var prefix = navigation.Submit("eQuip");
        Require(prefix.Title == "Equipment Management", "Case-insensitive unique prefix failed.");
        Require(requests.Last() == "Primary:3:0", "Unique prefix followed the wrong edge.");
    }

    private static void DisambiguatesWithoutOpeningAnOption()
    {
        var requests = new List<string>();
        var navigation = Navigation(requests);
        navigation.OpenGroup(VistaMenuGroup.Primary);
        int priorRequests = requests.Count;
        var matches = navigation.Submit("work");
        Require(matches.ShowsMatches, "Ambiguous command did not show choices.");
        Require(matches.Choices.Select(choice => choice.Text).SequenceEqual(new[] { "Work Orders", "Work Items" }),
            "Unexpected candidates for the ambiguous command.");
        Require(requests.Count == priorRequests, "An ambiguous command opened an option.");

        var selected = navigation.Select(matches.Choices.Last());
        Require(selected.Title == "Work Items" && requests.Last() == "Primary:2:0",
            "Selecting an ambiguous choice followed the wrong edge.");
    }

    private static void DescendsBacktracksAndFollowsBreadcrumb()
    {
        var requests = new List<string>();
        var navigation = Navigation(requests);
        var root = navigation.OpenGroup(VistaMenuGroup.Primary);
        var child = navigation.Select(root.Choices.First());
        Require(child.CanGoBack && child.Title == "Work Orders", "Selected submenu did not become current.");
        var grandchild = navigation.Select(child.Choices.Single());
        Require(grandchild.Title == "Open Orders" && grandchild.Breadcrumbs.Count() == 3,
            "Nested submenu did not preserve its breadcrumb path.");
        Require(requests.Last() == "Primary:1,4:0", "Nested selection lost its parent edge.");

        Require(navigation.Back().Title == "Work Orders", "Back did not return to the immediate parent.");
        Require(navigation.Breadcrumb(0).Title == "Engineering Main Menu", "Root breadcrumb did not return to the root.");
    }

    private static void DescendsAndReturnsInSecondaryAndCommonGroups()
    {
        var requests = new List<string>();
        var navigation = Navigation(requests);
        var secondary = navigation.OpenGroup(VistaMenuGroup.Secondary);
        var secondaryChild = navigation.Select(secondary.Choices.Single());
        Require(secondaryChild.Group == VistaMenuGroup.Secondary &&
            secondaryChild.Title == "Secondary Tools" && secondaryChild.CanGoBack,
            "The assigned secondary submenu did not open.");
        Require(navigation.Back().Title == "Secondary Options",
            "Back did not return to the secondary root.");

        var common = navigation.OpenGroup(VistaMenuGroup.Common);
        var commonChild = navigation.Submit("User's T");
        Require(commonChild.Group == VistaMenuGroup.Common &&
            commonChild.Title == "User's Toolbox" && commonChild.CanGoBack,
            "A unique partial Common option did not open its submenu.");
        Require(navigation.Submit("").Title == common.Title,
            "Blank Enter did not return to the Common root.");
        Require(requests.SequenceEqual(new[] { "Secondary::0", "Secondary:1:0", "Secondary::0",
            "Common::0", "Common:1:0", "Common::0" }),
            "Navigation did not keep submenu and return paths in their original groups.");
    }

    private static void ListsAvailableGroupsAndClearsMatchesOnEnter()
    {
        var requests = new List<string>();
        var navigation = Navigation(requests);
        navigation.OpenGroup(VistaMenuGroup.Primary);
        var matches = navigation.Submit("??");
        Require(matches.ShowsMatches, "Double-question-mark help did not show grouped choices.");
        Require(matches.Choices.Any(choice => choice.Text == "Equipment Management") &&
            matches.Choices.Any(choice => choice.Text == "Secondary Tools") &&
            matches.Choices.Any(choice => choice.Text == "User's Toolbox"), "Available choices did not include all three groups.");
        Require(requests.Contains("Secondary::0") && requests.Contains("Common::0"), "Available choices did not read the other groups.");
        var reset = navigation.Submit("");
        Require(!reset.ShowsMatches && reset.Title == "Engineering Main Menu" &&
            reset.Choices.All(choice => choice.Group == VistaMenuGroup.Primary),
            "Blank Enter did not restore the current branch after showing matches.");
    }

    private static void JumpsToAuthorizedNestedMenu()
    {
        var requests = new List<string>();
        var navigation = Navigation(requests);
        navigation.OpenGroup(VistaMenuGroup.Primary);
        var jump = navigation.Submit("^TEST OPEN ORDERS");
        Require(jump.Title == "Open Orders" && jump.CanGoBack &&
            jump.Breadcrumbs.SequenceEqual(new[] { "Engineering Main Menu", "Work Orders", "Open Orders" }),
            "Caret jump did not preserve the authorized path.");
        Require(requests.Contains("Primary:1:0") && requests.Last() == "Primary:1,4:0",
            "Caret jump did not follow the authorized nested edge.");
        Require(!requests.Contains("Primary:7:0"), "Caret jump traversed a restricted option.");
        Require(navigation.Submit("^").Title == "Work Orders", "A lone caret did not go back one level.");
    }

    private static void UsesExplicitCommonShortcut()
    {
        var requests = new List<string>();
        var navigation = Navigation(requests);
        navigation.OpenGroup(VistaMenuGroup.Primary);
        requests.Clear();
        var selected = navigation.Submit("\"op");
        Require(selected.Group == VistaMenuGroup.Common && selected.Title == "Common Open Orders",
            "A leading double quote did not select the Common version of a duplicate option.");
        Require(requests.SequenceEqual(new[] { "Common::0", "Common:3:0" }),
            "A Common-only shortcut read another group's menu.");
    }

    private static void PrefersAssignedJumpAndUsesCommonFallback()
    {
        var requests = new List<string>();
        var navigation = Navigation(requests);
        navigation.OpenGroup(VistaMenuGroup.Primary);
        requests.Clear();
        var assignedMatch = navigation.Submit("^TEST OPEN ORDERS");
        Require(assignedMatch.Group == VistaMenuGroup.Primary && assignedMatch.Title == "Open Orders",
            "A Common copy took precedence over an assigned menu.");
        Require(!requests.Any(request => request.StartsWith("Common:", StringComparison.Ordinal)),
            "A successful assigned jump also searched Common.");

        requests.Clear();
        var commonMatch = navigation.Submit("^tbox");
        Require(commonMatch.Group == VistaMenuGroup.Common && commonMatch.Title == "User's Toolbox",
            "A jump without an assigned match did not use Common.");
        int commonRead = requests.IndexOf("Common::0");
        Require(commonRead > requests.IndexOf("Primary::0") && commonRead > requests.IndexOf("Secondary::0") &&
            requests.Last() == "Common:1:0", "Common was searched before the assigned groups.");
    }

    private static void ReturnsHomeAndBrowsesAllReachableMenus()
    {
        var requests = new List<string>();
        var navigation = Navigation(requests);
        navigation.OpenGroup(VistaMenuGroup.Primary);
        var child = navigation.Submit("WO");
        Require(child.CanGoBack && child.Title == "Work Orders", "Fixture did not enter the nested menu.");
        requests.Clear();
        var available = navigation.Submit("^?");
        Require(available.ShowsMatches &&
            available.Choices.Any(choice => choice.Group == VistaMenuGroup.Primary && choice.Text == "Open Orders") &&
            available.Choices.Any(choice => choice.Group == VistaMenuGroup.Secondary && choice.Text == "Secondary Tools") &&
            available.Choices.Any(choice => choice.Group == VistaMenuGroup.Common && choice.Text == "User's Toolbox"),
            "Caret browse omitted reachable nested or other-group choices.");
        Require(!available.Choices.Any(choice => choice.Text == "Restricted Work") && !requests.Contains("Primary:7:0"),
            "Caret browse included or traversed a restricted choice.");
        var home = navigation.Submit("^^");
        Require(home.Group == VistaMenuGroup.Primary && home.Title == "Engineering Main Menu" &&
            !home.CanGoBack && !home.ShowsMatches && requests.Last() == "Primary::0",
            "Go-home did not restore the primary root and clear the matches.");
    }

    private static void RejectsRestrictedChoiceWithoutReadingIt()
    {
        var requests = new List<string>();
        var navigation = Navigation(requests);
        var root = navigation.OpenGroup(VistaMenuGroup.Primary);
        var locked = root.Choices.Single(choice => choice.Text == "Restricted Work");
        Require(locked.IsMenu && !string.IsNullOrWhiteSpace(locked.Restriction), "Restricted submenu lost its reason.");
        int priorRequests = requests.Count;
        var result = navigation.Select(locked);
        Require(!string.IsNullOrWhiteSpace(result.Status), "Restricted choice did not display its reason.");
        Require(requests.Count == priorRequests, "Restricted choice sent a request.");
        Require(result.Title == root.Title, "Restriction changed the active menu.");
    }

    private static void DeniedGroupDoesNotReplaceCurrentMenu()
    {
        var navigation = new VistaMenuNavigation((group, path, offset) =>
            group == VistaMenuGroup.Primary ? PrimaryMenu : Denied);
        var allowed = navigation.OpenGroup(VistaMenuGroup.Primary);
        var denied = navigation.OpenGroup(VistaMenuGroup.Secondary);
        Require(denied.Group == allowed.Group && denied.Title == allowed.Title &&
            denied.Choices.SequenceEqual(allowed.Choices) && !string.IsNullOrWhiteSpace(denied.Status),
            "An access failure falsely changed the active menu.");

        var unopened = new VistaMenuNavigation((group, path, offset) => Denied);
        try
        {
            unopened.OpenGroup(VistaMenuGroup.Primary);
        }
        catch (VistaMenuUnavailableException)
        {
            return;
        }

        throw new InvalidOperationException("Denied primary menu was presented as loaded.");
    }

    private static void RejectsStaleSelectionAndReportsUnavailableOptions()
    {
        var requests = new List<string>();
        var navigation = Navigation(requests);
        var primary = navigation.OpenGroup(VistaMenuGroup.Primary);
        var priorChoice = primary.Choices.First();
        var common = navigation.OpenGroup(VistaMenuGroup.Common);
        int priorRequests = requests.Count;
        var stale = navigation.Select(priorChoice);
        Require(stale.Group == VistaMenuGroup.Common && !string.IsNullOrWhiteSpace(stale.Status),
            "A stale option slipped into the current menu.");
        Require(requests.Count == priorRequests, "A stale option triggered a request.");

        var unavailableChoice = common.Choices.Single(choice => choice.Text == "Time");
        Require(!unavailableChoice.IsMenu, "Unavailable leaf was misclassified as a menu.");
        var unavailable = navigation.Select(unavailableChoice);
        Require(unavailable.Group == VistaMenuGroup.Common &&
            unavailable.Status == "Time is currently unavailable.",
            "The unavailable option did not report its status.");
        Require(requests.Count == priorRequests, "Selecting an unavailable option triggered a request.");
    }

    private static void HaltEndsTheSession()
    {
        const string halt = "ITEM|1|A||Halt|LEGACY|XUHALT|\r\n";
        const string restricted = "ITEM|1|A||Halt|UNAVAILABLE|XUHALT|OUT_OF_ORDER\r\n";
        var navigation = new VistaMenuNavigation((group, path, offset) => "MENU|1|OK|Common|\r\n" + halt);
        var common = navigation.OpenGroup(VistaMenuGroup.Common);
        Require(navigation.Submit("Hal").EndsSession, "A partial Halt command did not end the session.");
        Require(navigation.Select(common.Choices.Single()).EndsSession, "Clicking Halt did not end the session.");

        var denied = new VistaMenuNavigation((group, path, offset) => "MENU|1|OK|Common|\r\n" + restricted);
        denied.OpenGroup(VistaMenuGroup.Common);
        Require(!denied.Submit("Halt").EndsSession, "An unavailable Halt ignored the menu restriction.");
    }

    private static void ReadsOnlyTheMailManInboxCounts()
    {
        int calls = 0;
        var navigation = new VistaMenuNavigation((group, path, offset) =>
            "MENU|1|OK|MailMan Menu|\r\n" +
            "ITEM|1|R|NML|New Messages and Responses|LEGACY|XMNEW|\r\n" +
            "ITEM|2|R|RML|Read/Manage Messages|LEGACY|XMREAD|\r\n",
            () => { calls++; return "MAIL|1|OK|IN|7|2"; });
        var page = navigation.OpenGroup(VistaMenuGroup.Primary);
        Require(calls == 0, "Opening the menu fetched the inbox before selection.");
        Require(navigation.Submit("RML").Status == "Read/Manage Messages is currently unavailable." && calls == 0,
            "An unrelated MailMan choice fetched the inbox.");
        Require(navigation.Submit("NML").Status == "IN basket has 7 messages, including 2 new." && calls == 1,
            "The MailMan synonym did not display the exact counts.");
        Require(navigation.Select(page.Choices.First()).Status == "IN basket has 7 messages, including 2 new." && calls == 2,
            "Clicking the MailMan option did not refresh the summary.");
    }

    private static void RejectsInvalidMailManCounts()
    {
        string result = "MAIL|1|NO_BASKET|||";
        var navigation = new VistaMenuNavigation((group, path, offset) =>
            "MENU|1|OK|MailMan Menu|\r\nITEM|1|R|NML|New Messages and Responses|LEGACY|XMNEW|\r\n", () => result);
        navigation.OpenGroup(VistaMenuGroup.Primary);
        Require(navigation.Submit("NML").Status == "Your MailMan IN basket is unavailable.",
            "A missing inbox looked like a zero-message inbox.");
        result = "MAIL|1|OK|IN|1|2";
        try
        {
            navigation.Submit("NML");
        }
        catch (InvalidDataException)
        {
            return;
        }
        throw new InvalidOperationException("MailMan accepted more new messages than total messages.");
    }

    private static void ReadsAllPagesInEdgeOrder()
    {
        var offsets = new List<int>();
        var navigation = new VistaMenuNavigation((group, path, offset) =>
        {
            Require(group == VistaMenuGroup.Primary && path.Length == 0,
                "Reading another page changed the menu root.");
            offsets.Add(offset);
            if (offset == 0)
            {
                return "MENU|1|OK|Paged Primary Menu|50\r\n" +
                    string.Concat(Enumerable.Range(1, 50).Select(PagedItem));
            }
            if (offset == 50)
                return "MENU|1|OK|Paged Primary Menu|\r\n" + PagedItem(51);
            throw new InvalidOperationException("Unexpected continuation offset.");
        });

        var page = navigation.OpenGroup(VistaMenuGroup.Primary);
        Require(offsets.SequenceEqual(new[] { 0, 50 }), "The client did not follow the continuation exactly once.");
        Require(page.Choices.Select(choice => choice.Text).SequenceEqual(
            Enumerable.Range(1, 51).Select(number => "Option " + number.ToString(CultureInfo.InvariantCulture))),
            "Pagination reordered, duplicated, or omitted a choice.");
    }

    private static string PagedItem(int number)
    {
        string value = number.ToString(CultureInfo.InvariantCulture);
        return "ITEM|" + value + "|M||Option " + value + "|OPEN|TEST OPTION " + value + "|\r\n";
    }

    private static void RejectsMalformedResponse()
    {
        string[] malformed =
        {
            "MENU|2|OK|Future protocol|\r\n",
            "MENU|1|OK|Invalid continuation|not-an-offset\r\n",
            "MENU|1|OK|Missing row fields|\r\nITEM|broken\r\n",
            "MENU|1|OK|Invalid path edge|\r\nITEM|0|M|NO|Invalid option|OPEN|TEST INVALID|\r\n"
        };

        foreach (var response in malformed)
        {
            var navigation = new VistaMenuNavigation((group, path, offset) => response);
            try
            {
                navigation.OpenGroup(VistaMenuGroup.Primary);
            }
            catch (InvalidDataException)
            {
                continue;
            }

            throw new InvalidOperationException("Malformed response was accepted: " +
                response.Split(new[] { "\r\n" }, StringSplitOptions.None)[0]);
        }
    }

    private static VistaMenuNavigation Navigation(List<string> requests)
    {
        return new VistaMenuNavigation((group, path, offset) =>
        {
            requests.Add(group + ":" + path + ":" + offset.ToString(CultureInfo.InvariantCulture));
            Require(offset == 0, "A non-paged fixture requested another page.");
            switch (group)
            {
                case VistaMenuGroup.Primary:
                    switch (path)
                    {
                        case "": return PrimaryMenu;
                        case "1": return WorkOrders;
                        case "1,4": return OpenOrders;
                        case "2": return WorkItems;
                        case "3": return Equipment;
                        default: return Denied;
                    }
                case VistaMenuGroup.Secondary:
                    return path.Length == 0 ? SecondaryMenu : path == "1" ? SecondaryTools : Denied;
                case VistaMenuGroup.Common:
                    switch (path)
                    {
                        case "": return CommonMenu;
                        case "1": return CommonTools;
                        case "3": return CommonOpenOrders;
                        default: return Denied;
                    }
                default: throw new InvalidOperationException("Unexpected menu group.");
            }
        });
    }

    private static void Require(bool condition, string message)
    {
        if (!condition)
            throw new InvalidOperationException(message);
    }
}
