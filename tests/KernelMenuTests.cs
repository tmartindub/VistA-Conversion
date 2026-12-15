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
    private const string OpenOrdersJump = "ITEM|P|1|4|M|OP|Open Orders|TEST OPEN ORDERS|Engineering Main Menu|Work Orders\r\n";
    private const string SecondaryToolsJump = "ITEM|S||1|M|ST|Secondary Tools|TEST SECONDARY TOOLS|Secondary Options\r\n";
    private const string ToolboxJump = "ITEM|C||1|M|TBOX|User's Toolbox|TEST TOOLBOX|Common Options\r\n";

    private static int Main()
    {
        Action[] checks =
        {
            ShowsOnlyChoicesForCurrentGroup,
            PrefersExactSynonymAndAcceptsCaseInsensitivePrefix,
            DisambiguatesWithoutOpeningAnOption,
            DescendsBacktracksAndFollowsBreadcrumb,
            DescendsAndReturnsInSecondaryAndCommonGroups,
            BlankEnterBacksUpOneSubmenuAtATime,
            SecondaryAndCommonRootsReturnToPrimary,
            BlankEnterAtPrimaryEndsSessionDirectly,
            BlankEnterClearsResultsBeforeInterpretingNavigation,
            ListsAvailableGroupsAndClearsMatchesOnEnter,
            OrdinaryLookupPrefersSecondaryBeforeCommon,
            JumpsToAuthorizedNestedMenu,
            UsesExplicitCommonShortcut,
            UsesAuthorizedScopeReturnedByServer,
            JumpsToDeepMenuWithServerBreadcrumbs,
            JumpsToNamedRootWithoutInvalidEdge,
            PagesAmbiguousSearchAndBrowseWithoutOpeningEitherMatch,
            RefinesResultsThroughTheServer,
            ReportsSearchFailureInsteadOfNoMatches,
            DeniedJumpSelectionKeepsCurrentMenu,
            JumpToAnExecutableChoiceFindsItsParent,
            RejectsMalformedJumpPaths,
            ReturnsHomeAndBrowsesAllReachableMenus,
            RejectsRestrictedChoiceWithoutReadingIt,
            DeniedGroupDoesNotReplaceCurrentMenu,
            RejectsStaleSelectionAndReportsUnavailableOptions,
            HaltEndsTheSession,
            ReadsOnlyTheMailManInboxCounts,
            RejectsInvalidMailManCounts,
            OpensOnlyTheExactPatientInquiryOption,
            OpensOnlyMappedReportAndComposeOptions,
            OpensPatientInquiryFromVerifiedJump,
            RejectsUnavailableOrChangedPatientInquiry,
            OpensOnlyExplicitlySelectedKernelWorkflows,
            OpensMappedReportsOnlyForTheirInstalledOptionType,
            RevalidatesNativeWorkflowJumpBeforeOpening,
            OpensLinkEditFromBothInstalledMenuPaths,
            OpensInstalledDentalExamReportFromItsMenu,
            OpensInstalledDentalTypeOfServiceReport,
            OpensNativeDentalBatchFromInstalledMenus,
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

    private static void BlankEnterBacksUpOneSubmenuAtATime()
    {
        var requests = new List<string>();
        var navigation = Navigation(requests);
        navigation.OpenGroup(VistaMenuGroup.Primary);
        navigation.Submit("WO");
        var grandchild = navigation.Submit("OP");
        Require(grandchild.Title == "Open Orders" && grandchild.CanGoBack, "The nested fixture did not open.");

        var parent = navigation.Submit("  ");
        Require(parent.Title == "Work Orders" && parent.CanGoBack && !parent.EndsSession,
            "Blank Enter skipped the immediate parent or triggered sign-out.");

        var root = navigation.Submit("");
        Require(root.Group == VistaMenuGroup.Primary && root.Title == "Engineering Main Menu" &&
            !root.CanGoBack && !root.EndsSession,
            "Blank Enter from the first submenu did not simply return to the primary menu.");
        Require(navigation.Submit("").EndsSession, "The next blank Enter at Primary did not close the session.");
        Require(requests.SequenceEqual(new[] { "Primary::0", "Primary:1:0", "Primary:1,4:0", "Primary:1:0", "Primary::0" }),
            "Blank Enter did not revisit the authorized parent paths in order.");
    }

    private static void SecondaryAndCommonRootsReturnToPrimary()
    {
        foreach (var group in new[] { VistaMenuGroup.Secondary, VistaMenuGroup.Common })
        {
            var requests = new List<string>();
            var navigation = Navigation(requests);
            var groupRoot = navigation.OpenGroup(group);
            Require(groupRoot.Group == group && groupRoot.Breadcrumbs.Count == 1 && groupRoot.CanGoBack,
                "Keyboard Back is unavailable at the " + group + " root.");

            var entered = navigation.Submit("");
            Require(entered.Group == VistaMenuGroup.Primary && entered.Title == "Engineering Main Menu" &&
                !entered.EndsSession,
                "Blank Enter from " + group + " did not return to Primary.");

            navigation.OpenGroup(group);
            var backed = navigation.Back();
            Require(backed.Group == VistaMenuGroup.Primary && backed.Title == "Engineering Main Menu" &&
                !backed.EndsSession,
                "Keyboard Back from " + group + " did not return to Primary.");
            Require(requests.SequenceEqual(new[] { group + "::0", "Primary::0", group + "::0", "Primary::0" }),
                "An alternate root return took an unexpected menu path.");
        }
    }

    private static void BlankEnterAtPrimaryEndsSessionDirectly()
    {
        foreach (string blank in new[] { "", "   " })
        {
            var requests = new List<string>();
            var navigation = Navigation(requests);
            var root = navigation.OpenGroup(VistaMenuGroup.Primary);

            var back = navigation.Back();
            Require(back.Title == root.Title && !back.EndsSession, "Keyboard Back changed the primary root.");

            int readsBeforeExit = requests.Count;
            var exit = navigation.Submit(blank);
            Require(exit.EndsSession && exit.Group == root.Group && exit.Status.Length == 0,
                "A single blank submission at Primary did not end the session directly.");
            Require(requests.Count == readsBeforeExit, "Signing out unexpectedly issued a menu lookup.");
        }
    }

    private static void BlankEnterClearsResultsBeforeInterpretingNavigation()
    {
        var requests = new List<string>();
        var navigation = Navigation(requests);
        var primary = navigation.OpenGroup(VistaMenuGroup.Primary);
        Require(navigation.Submit("work").ShowsMatches, "The ambiguous match fixture did not show results.");
        var cleared = navigation.Submit("");
        Require(cleared.Title == primary.Title && !cleared.ShowsMatches &&
            !cleared.EndsSession,
            "Clearing ambiguous results at Primary triggered sign-out.");

        var submenu = navigation.Submit("WO");
        Require(navigation.Submit("^?").ShowsMatches, "The caret browse fixture did not show results.");
        var restored = navigation.Submit("");
        Require(restored.Title == submenu.Title && restored.Breadcrumbs.SequenceEqual(submenu.Breadcrumbs) &&
            !restored.ShowsMatches && !restored.EndsSession,
            "Clearing caret results left the current submenu or triggered sign-out.");
        Require(requests.Last() == "Primary:1:0", "Clearing results did not restore the same submenu.");
    }

    private static void OrdinaryLookupPrefersSecondaryBeforeCommon()
    {
        var requests = new List<VistaMenuGroup>();
        var navigation = new VistaMenuNavigation((group, path, offset) =>
        {
            requests.Add(group);
            if (group == VistaMenuGroup.Primary)
                return PrimaryMenu;
            if (group == VistaMenuGroup.Secondary)
                return path.Length == 0
                    ? "MENU|1|OK|Secondary Options|\r\nITEM|1|M|PR|Printer Settings|OPEN|TEST SECONDARY PRINTER|\r\n"
                    : "MENU|1|OK|Printer Settings|\r\n";
            return "MENU|1|OK|Common Options|\r\nITEM|1|M|PR|Printer Tools|OPEN|TEST COMMON PRINTER|\r\n";
        });
        navigation.OpenGroup(VistaMenuGroup.Primary);
        var printer = navigation.Submit("PR");
        Require(printer.Group == VistaMenuGroup.Secondary && printer.Title == "Printer Settings",
            "A Common synonym interfered with the assigned Secondary match.");
        Require(requests.SequenceEqual(new[] { VistaMenuGroup.Primary, VistaMenuGroup.Secondary, VistaMenuGroup.Secondary }),
            "Lookup continued to Common after finding a Secondary match.");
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
        requests.Clear();
        var jump = navigation.Submit("  ^  TEST Open ORDERS  ");
        Require(jump.Title == "Open Orders" && jump.CanGoBack &&
            jump.Breadcrumbs.SequenceEqual(new[] { "Engineering Main Menu", "Work Orders", "Open Orders" }),
            "Caret jump did not preserve the authorized path.");
        Require(requests.SequenceEqual(new[] { "Jump:TEST Open ORDERS:0", "Primary:1:0", "Primary:1,4:0" }),
            "Caret jump changed the literal query or read menus beyond revalidating the selected path.");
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

    private static void UsesAuthorizedScopeReturnedByServer()
    {
        var requests = new List<string>();
        var navigation = Navigation(requests);
        navigation.OpenGroup(VistaMenuGroup.Primary);
        requests.Clear();
        var assigned = navigation.Submit("^st");
        Require(assigned.Group == VistaMenuGroup.Secondary && assigned.Title == "Secondary Tools",
            "An assigned result did not open in Secondary.");

        var common = navigation.Submit("^tbox");
        Require(common.Group == VistaMenuGroup.Common && common.Title == "User's Toolbox",
            "A server-returned Common fallback did not open in Common.");
        Require(requests.SequenceEqual(new[] { "Jump:st:0", "Secondary::0", "Secondary:1:0",
            "Jump:tbox:0", "Common::0", "Common:1:0" }), "The client tried to decide scope itself.");
    }

    private static void JumpsToDeepMenuWithServerBreadcrumbs()
    {
        string parentPath = string.Join(",", Enumerable.Range(1, 13));
        var ancestors = new[] { "Engineering Main Menu" }.Concat(
            Enumerable.Range(1, 13).Select(level => "Depth " + level)).ToArray();
        var requests = new List<string>();
        var navigation = new VistaMenuNavigation((group, path, offset) =>
        {
            Require(group == VistaMenuGroup.Primary && offset == 0, "Unexpected deep fixture group or offset.");
            requests.Add(path);
            if (path == parentPath + ",14")
                return "MENU|1|OK|Deep target|\r\n";
            if (path == parentPath)
                return "MENU|1|OK|Depth 13|\r\nITEM|14|M|DP|Deep target|OPEN|TEST DEEP|\r\n";
            return path.Length == 0 ? PrimaryMenu : Denied;
        }, search: (query, offset) =>
        {
            Require(query == "deep" && offset == 0, "Unexpected deep fixture query.");
            return "JUMP|1|OK|\r\nITEM|P|" + parentPath + "|14|M|DP|Deep target|TEST DEEP|" +
                string.Join("|", ancestors) + "\r\n";
        });

        navigation.OpenGroup(VistaMenuGroup.Primary);
        var page = navigation.Submit("^deep");
        Require(page.Title == "Deep target" &&
            page.Breadcrumbs.SequenceEqual(ancestors.Concat(new[] { "Deep target" })),
            "The deep result lost its full server breadcrumb.");
        Require(navigation.Back().Title == "Depth 13", "Back did not retain the deep parent path.");
        Require(requests.SequenceEqual(new[] { "", parentPath, parentPath + ",14", parentPath }),
            "The client truncated or rebuilt the deep path.");
    }

    private static void JumpsToNamedRootWithoutInvalidEdge()
    {
        var requests = new List<string>();
        var navigation = Navigation(requests);
        navigation.OpenGroup(VistaMenuGroup.Secondary);
        requests.Clear();
        var root = navigation.Submit("^ENMGR");
        Require(root.Group == VistaMenuGroup.Primary && root.Title == "Engineering Main Menu" && !root.CanGoBack,
            "A named root did not open as the primary root.");
        Require(requests.SequenceEqual(new[] { "Jump:ENMGR:0", "Primary::0" }),
            "Opening a named root appended its zero marker to the path.");
    }

    private static void PagesAmbiguousSearchAndBrowseWithoutOpeningEitherMatch()
    {
        const string first = "ITEM|P||1|M|WO|Work Orders|TEST WORK ORDERS|Engineering Main Menu\r\n";
        const string second = "ITEM|P||2|M|WI|Work Items|TEST WORK ITEMS|Engineering Main Menu\r\n";
        foreach (string query in new[] { "work", "?" })
        {
            int menuReads = 0;
            var offsets = new List<int>();
            var navigation = new VistaMenuNavigation((group, path, offset) =>
            {
                menuReads++;
                Require(path.Length == 0, "An incomplete set of matches opened a submenu.");
                return PrimaryMenu;
            }, search: (received, offset) =>
            {
                Require(received == query, "Paging changed the search query.");
                offsets.Add(offset);
                return offset == 0 ? "JUMP|1|OK|1\r\n" + first :
                    offset == 1 ? "JUMP|1|OK|\r\n" + second : throw new InvalidOperationException("Unexpected search offset.");
            });

            navigation.OpenGroup(VistaMenuGroup.Primary);
            var matches = navigation.Submit("^" + query);
            Require(matches.ShowsMatches && !matches.HasPreviousMatches && matches.HasMoreMatches &&
                matches.Choices.Single().Text == "Work Orders", "First match page was not shown with a continuation.");

            var next = navigation.TurnMatchPage(true);
            Require(next.ShowsMatches && next.HasPreviousMatches && !next.HasMoreMatches &&
                next.Choices.Single().Text == "Work Items", "Next match page did not replace the displayed choice.");

            var previous = navigation.TurnMatchPage(false);
            Require(previous.ShowsMatches && !previous.HasPreviousMatches && previous.HasMoreMatches &&
                previous.Choices.Single().Text == "Work Orders", "Previous match page did not restore its choice.");
            Require(offsets.Take(2).SequenceEqual(new[] { 0, 1 }) && menuReads == 1,
                "Search ignored the continuation or read a candidate before selection.");

            var stale = navigation.Select(next.Choices.Single());
            Require(stale.Title == "Engineering Main Menu" && !string.IsNullOrWhiteSpace(stale.Status) && menuReads == 1,
                "An option from a different results page was still selectable.");
        }
    }

    private static void RefinesResultsThroughTheServer()
    {
        var queries = new List<string>();
        var navigation = new VistaMenuNavigation((group, path, offset) =>
        {
            return path == "2" ? WorkItems : path.Length == 0 ? PrimaryMenu : Denied;
        }, search: (query, offset) =>
        {
            Require(offset == 0, "A refinement did not start at the first page.");
            queries.Add(query);
            if (query == "?")
                return "JUMP|1|OK|1\r\nITEM|P||1|M|WO|Work Orders|TEST WORK ORDERS|Engineering Main Menu\r\n";
            if (query == "Work It")
                return "JUMP|1|OK|\r\nITEM|P||2|M|WI|Work Items|TEST WORK ITEMS|Engineering Main Menu\r\n";
            throw new InvalidOperationException("The client changed the refinement query.");
        });

        navigation.OpenGroup(VistaMenuGroup.Primary);
        var first = navigation.Submit("^?");
        Require(first.Choices.Single().Text == "Work Orders" && first.HasMoreMatches,
            "The browse fixture did not leave a result on the later page.");
        var refined = navigation.Submit(" Work It ");
        Require(refined.Title == "Work Items" && queries.SequenceEqual(new[] { "?", "Work It" }),
            "The client refined only the visible results or failed to open the server match.");
    }

    private static void ReportsSearchFailureInsteadOfNoMatches()
    {
        string response = "JUMP|1|OK|";
        var navigation = new VistaMenuNavigation((group, path, offset) => PrimaryMenu,
            search: (query, offset) => response);
        navigation.OpenGroup(VistaMenuGroup.Primary);
        string noMatch = navigation.Submit("^missing").Status;
        foreach (var failure in new[] { "NO_ACCESS", "INVALID_QUERY", "TOO_LARGE", "ERROR" })
        {
            response = "JUMP|1|" + failure + "|";
            var page = navigation.Submit("^missing");
            Require(page.Title == "Engineering Main Menu" && !string.IsNullOrWhiteSpace(page.Status) &&
                page.Status != noMatch, failure + " was presented as a complete search with no matches.");
        }
    }

    private static void DeniedJumpSelectionKeepsCurrentMenu()
    {
        var requests = new List<string>();
        var navigation = new VistaMenuNavigation((group, path, offset) =>
        {
            requests.Add(path);
            return path == "1" ? WorkOrders : path.Length == 0 ? PrimaryMenu : "MENU|1|INVALID_PATH||";
        }, search: (query, offset) => "JUMP|1|OK|\r\n" + OpenOrdersJump);
        var root = navigation.OpenGroup(VistaMenuGroup.Primary);
        var rejected = navigation.Submit("^open orders");
        Require(rejected.Group == root.Group && rejected.Title == root.Title &&
            !string.IsNullOrWhiteSpace(rejected.Status), "A stale route replaced the active menu.");
        Require(requests.SequenceEqual(new[] { "", "1", "1,4" }), "The stale route was not rechecked on open.");
    }

    private static void JumpToAnExecutableChoiceFindsItsParent()
    {
        var requests = new List<string>();
        var navigation = new VistaMenuNavigation((group, path, offset) =>
        {
            requests.Add(group + ":" + path);
            return path == "2"
                ? "MENU|1|OK|Reports Menu|\r\nITEM|8|R|PR|Print Report|LEGACY|TEST PRINT REPORT|\r\n"
                : PrimaryMenu;
        }, search: (query, offset) => "JUMP|1|OK|\r\n" +
            "ITEM|S|2|8|R|PR|Print Report|TEST PRINT REPORT|Secondary Options|Reports Menu");
        navigation.OpenGroup(VistaMenuGroup.Primary);
        var destination = navigation.Submit("^Print Report");
        Require(destination.Group == VistaMenuGroup.Secondary && destination.Title == "Reports Menu" &&
            destination.Status == "Print Report is currently unavailable.",
            "A jump to a program option did not navigate to its authorized containing menu.");
        Require(requests.SequenceEqual(new[] { "Primary:", "Secondary:2" }),
            "A program option jump did not revalidate the path or made an unexpected read.");
    }

    private static void RejectsMalformedJumpPaths()
    {
        string[] malformed =
        {
            "ITEM|P|1,0|4|M|OP|Open Orders|TEST OPEN ORDERS|Engineering Main Menu|Work Orders|Missing Edge",
            "ITEM|P|1|4|M|OP|Open Orders|TEST OPEN ORDERS|Engineering Main Menu",
            "ITEM|P|1|0|M|OP|Open Orders|TEST OPEN ORDERS|Engineering Main Menu|Work Orders",
            "ITEM|X||4|M|OP|Open Orders|TEST OPEN ORDERS|Engineering Main Menu"
        };
        foreach (var row in malformed)
        {
            var navigation = new VistaMenuNavigation((group, path, offset) =>
            {
                Require(path.Length == 0, "A malformed search result sent a menu request.");
                return PrimaryMenu;
            }, search: (query, offset) => "JUMP|1|OK|\r\n" + row);
            navigation.OpenGroup(VistaMenuGroup.Primary);
            try
            {
                navigation.Submit("^open orders");
            }
            catch (InvalidDataException)
            {
                continue;
            }

            throw new InvalidOperationException("The client accepted an invalid search path.");
        }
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
        Require(!available.Choices.Any(choice => choice.Text == "Restricted Work") &&
            requests.SequenceEqual(new[] { "Jump:?:0" }),
            "Caret browse ignored the authoritative search result or started walking ordinary menus.");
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
        var reader = navigation.Submit("RML");
        Require(reader.WorkflowOption == "XMREAD" && reader.Title == page.Title && !reader.EndsSession && calls == 0,
            "RML did not open the message reader without querying the NML counts.");
        Require(navigation.Select(page.Choices.Last()).WorkflowOption == "XMREAD",
            "Clicking Read/Manage Messages did not open the same reader.");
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

    private static void OpensOnlyTheExactPatientInquiryOption()
    {
        const string registration =
            "MENU|1|OK|Registration|\r\n" +
            "ITEM|8|R|PI|Patient Inquiry|LEGACY|DG PATIENT INQUIRY|\r\n" +
            "ITEM|9|R|PH|Patient Inquiry History|LEGACY|TEST PATIENT INQUIRY HISTORY|\r\n";
        const string dental =
            "MENU|1|OK|Dental Menu|\r\n" +
            "ITEM|1|R|2|Patient Inquiry|LEGACY|DENTPAT INQ|\r\n";
        var navigation = new VistaMenuNavigation((group, path, offset) =>
        {
            if (path.Length != 0)
                return Denied;
            if (group == VistaMenuGroup.Primary)
                return registration;
            return group == VistaMenuGroup.Secondary ? dental : Denied;
        });
        var root = navigation.OpenGroup(VistaMenuGroup.Primary);
        Require(root.WorkflowOption == null, "Displaying the menu opened Patient Inquiry.");

        var typed = navigation.Submit("Patient Inquiry");
        Require(typed.WorkflowOption == "DG PATIENT INQUIRY"
            && !typed.EndsSession && typed.Title == root.Title,
            "The typed display name did not open Patient Inquiry within the current session.");
        Require(navigation.Submit("pi").WorkflowOption == "DG PATIENT INQUIRY", "The Patient Inquiry synonym did not open the inquiry.");

        var ambiguous = navigation.Submit("Patient In");
        Require(ambiguous.ShowsMatches && ambiguous.Choices.Count == 2 && ambiguous.WorkflowOption == null,
            "An ambiguous prefix opened Patient Inquiry before the user chose an option.");
        Require(navigation.Select(ambiguous.Choices.Single(choice => choice.OptionName == "DG PATIENT INQUIRY"))
            .WorkflowOption == "DG PATIENT INQUIRY", "Selecting the authorized inquiry from the matches did not open it.");

        var similar = navigation.Submit("Patient Inquiry History");
        Require(similar.WorkflowOption == null && similar.Status == "Patient Inquiry History is currently unavailable.",
            "A similarly named legacy program opened Patient Inquiry.");

        var dentalMenu = navigation.OpenGroup(VistaMenuGroup.Secondary);
        Require(dentalMenu.WorkflowOption == null, "Displaying the Dental menu opened Patient Inquiry.");
        var dentalTyped = navigation.Submit("2");
        Require(dentalTyped.WorkflowOption == "DENTPAT INQ",
            "The Dental mnemonic did not open Patient Inquiry with its exact option name.");
        var dentalClicked = navigation.Select(dentalMenu.Choices.Single());
        Require(dentalClicked.WorkflowOption == "DENTPAT INQ",
            "Selecting the Dental card did not preserve its exact option name.");
    }

    private static void OpensOnlyMappedReportAndComposeOptions()
    {
        const string menu =
            "MENU|1|OK|Workflow fixtures|\r\n" +
            "ITEM|1|R|SEND|Send a Message|LEGACY|XMSEND|\r\n" +
            "ITEM|2|R|BASK|Mailbox Contents List|LEGACY|XMBASKLIST|\r\n" +
            "ITEM|3|R|ACT|Active Listing of Patient Reactions|LEGACY|GMRA PRINT-ACTIVE LISTING|\r\n" +
            "ITEM|4|R|EDIT|Edit Patient Reaction Data|LEGACY|GMRA PATIENT A/AR EDIT|\r\n" +
            "ITEM|5|R|QSM|Query/Search for Messages|LEGACY|XMSEARCH|\r\n" +
            "ITEM|6|I|OI|Option Function Inquiry|LEGACY|XUINQUIRE|\r\n";
        var navigation = new VistaMenuNavigation((group, path, offset) => menu);
        VistaMenuPage page = navigation.OpenGroup(VistaMenuGroup.Primary);
        Require(page.WorkflowOption == null, "Displaying the menu launched a workflow.");
        Require(navigation.Submit("send").WorkflowOption == "XMSEND", "The Send synonym did not open composition.");
        Require(navigation.Select(page.Choices[1]).WorkflowOption == "XMBASKLIST", "The mailbox report did not open.");
        Require(navigation.Submit("act").WorkflowOption == "GMRA PRINT-ACTIVE LISTING", "The active allergy report did not open.");
        Require(navigation.Submit("edit").WorkflowOption == null, "An unimplemented chart edit opened a reporting form.");
        Require(navigation.Submit("QSM").WorkflowOption == "XMSEARCH", "The MailMan subject search did not open.");
        Require(navigation.Submit("OI").WorkflowOption == "XUINQUIRE", "The Kernel option inquiry did not open.");
    }

    private static void OpensPatientInquiryFromVerifiedJump()
    {
        const string registration =
            "MENU|1|OK|Registration|\r\nITEM|8|R|PI|Patient Inquiry|LEGACY|DG PATIENT INQUIRY|\r\n";
        const string inquiryJump =
            "JUMP|1|OK|\r\nITEM|P|1|8|R|PI|Patient Inquiry|DG PATIENT INQUIRY|Engineering Main Menu|Registration";
        var requests = new List<string>();
        var navigation = new VistaMenuNavigation((group, path, offset) =>
        {
            requests.Add(group + ":" + path);
            return path.Length == 0 ? PrimaryMenu : path == "1" ? registration : Denied;
        }, search: (query, offset) =>
        {
            Require(query == "Patient Inquiry" && offset == 0, "The parent lookup received a different search.");
            return inquiryJump;
        });
        navigation.OpenGroup(VistaMenuGroup.Primary);
        var opened = navigation.Submit("^Patient Inquiry");
        Require(opened.WorkflowOption == "DG PATIENT INQUIRY" && opened.Title == "Registration" && !opened.ShowsMatches,
            "The verified Patient Inquiry jump did not open the inquiry from its parent menu.");
        Require(requests.SequenceEqual(new[] { "Primary:", "Primary:1" }),
            "The jump did not revalidate the inquiry's parent and edge.");
    }

    private static void RejectsUnavailableOrChangedPatientInquiry()
    {
        const string header = "MENU|1|OK|Registration|\r\n";
        const string restricted =
            "ITEM|8|R|PI|Patient Inquiry|UNAVAILABLE|DG PATIENT INQUIRY|OUT_OF_ORDER\r\n";
        var direct = new VistaMenuNavigation((group, path, offset) => header + restricted);
        var menu = direct.OpenGroup(VistaMenuGroup.Primary);
        Require(direct.Submit("PI").WorkflowOption == null && direct.Select(menu.Choices.Single()).WorkflowOption == null,
            "A restricted Patient Inquiry opened from the menu.");

        const string inquiryJump =
            "JUMP|1|OK|\r\nITEM|P|1|8|R|PI|Patient Inquiry|DG PATIENT INQUIRY|Engineering Main Menu|Registration";
        foreach (string refreshed in new[]
        {
            Denied,
            header + restricted,
            header + "ITEM|8|R|PI|Patient Inquiry|LEGACY|TEST PATIENT INQUIRY HISTORY|\r\n",
            header + "ITEM|9|R|PI|Patient Inquiry|LEGACY|DG PATIENT INQUIRY|\r\n"
        })
        {
            var navigation = new VistaMenuNavigation((group, path, offset) =>
                path.Length == 0 ? PrimaryMenu : refreshed, search: (query, offset) => inquiryJump);
            var root = navigation.OpenGroup(VistaMenuGroup.Primary);
            var rejected = navigation.Submit("^Patient Inquiry");
            Require(rejected.WorkflowOption == null && rejected.Title == root.Title &&
                !string.IsNullOrWhiteSpace(rejected.Status),
                "A denied, restricted, renamed, or moved inquiry started from a stale jump.");
        }
    }

    private static void OpensOnlyExplicitlySelectedKernelWorkflows()
    {
        const string menu =
            "MENU|1|OK|Kernel options|\r\n" +
            "ITEM|1|A|TM|Time|LEGACY|XUTIME|\r\n" +
            "ITEM|2|A|UH|User Help|LEGACY|XUUSERHELP|\r\n" +
            "ITEM|3|A|KH|Kernel New Features Help|LEGACY|XUVERSIONEW-HELP|\r\n" +
            "ITEM|4|A|DDF|List File Attributes|LEGACY|DILIST|\r\n" +
            "ITEM|5|A|TR|Time Report|LEGACY|TEST TIME REPORT|\r\n" +
            "ITEM|6|C|SC|ScreenMan editor|LEGACY|TEST SCREENMAN|\r\n" +
            "ITEM|7|E|ED|Edit option|LEGACY|TEST EDIT|\r\n" +
            "ITEM|8|I|INQ|Inquiry|LEGACY|TEST INQUIRY|\r\n" +
            "ITEM|9|P|PRT|Print option|LEGACY|TEST PRINT|\r\n" +
            "ITEM|10|R|RUN|Run routine|LEGACY|TEST ROUTINE|\r\n" +
            "ITEM|11|X|EXT|Extended action|LEGACY|TEST EXTENDED|\r\n" +
            "ITEM|12|R|PGM|Programmer mode|LEGACY|XUPROGMODE|\r\n" +
            "ITEM|13|R|UCI|Switch UCI|LEGACY|XU SWITCH UCI|\r\n" +
            "ITEM|14|R|ID|Switch Identities|LEGACY|XUTESTUSER|\r\n" +
            "ITEM|20|M|SM|Submenu|OPEN|TEST SUBMENU|\r\n" +
            "ITEM|21|A|HALT|Halt|LEGACY|XUHALT|\r\n" +
            "ITEM|22|R|RML|Read/Manage Messages|LEGACY|XMREAD|\r\n" +
            "ITEM|23|R|NML|New Messages and Responses|LEGACY|XMNEW|\r\n" +
            "ITEM|24|A|LOCK|Unavailable User Help|UNAVAILABLE|XUUSERHELP|OUT_OF_ORDER\r\n" +
            "ITEM|25|B|RPC|Broker context|LEGACY|TEST BROKER|\r\n" +
            "ITEM|26|S|SRV|Server process|LEGACY|TEST SERVER|\r\n" +
            "ITEM|27|O|PROT|Protocol|LEGACY|TEST PROTOCOL|\r\n" +
            "ITEM|28|A|HANDOFF|VistA Desktop Handoff|LEGACY|ZVC TERMINAL HANDOFF|\r\n" +
            "ITEM|29|R|WRONGTYPE|Changed dictionary option type|LEGACY|DILIST|\r\n" +
            "ITEM|30|A|WHERE|Where am I?|LEGACY|XUSERWHERE|\r\n" +
            "ITEM|31|A|MAILNEW|New Features in MailMan|LEGACY|XM-NEW-FEATURES|\r\n" +
            "ITEM|32|A|MAILINFO|General MailMan Information|LEGACY|XMHELPALL|\r\n" +
            "ITEM|33|A|MAILQA|Questions and Answers on MailMan|LEGACY|XMHELPQUEST|\r\n" +
            "ITEM|34|A|MAILMANAGER|New Features for Managing MailMan|LEGACY|XMMGR-HELP|\r\n" +
            "ITEM|35|R|SHOWTPL|List all Menu Templates|LEGACY|XQTSHO|\r\n" +
            "ITEM|36|R|LISTTPL|Show all options in a Menu Template|LEGACY|XQTLIST|\r\n" +
            "ITEM|37|A|BADTPL|Changed template option type|LEGACY|XQTLIST|\r\n" +
            "ITEM|38|A|MANUAL|Manual for MailMan Users|LEGACY|XMHELP-ON-LINE-USER_MANUAL|\r\n" +
            "ITEM|39|A|NETHELP|Network Help|LEGACY|XMNETHELP|\r\n" +
            "ITEM|40|A|LIBHELP|General Library Package Information|LEGACY|LBRY OVERVIEW|\r\n" +
            "ITEM|41|A|SERHELP|General Serials Control Information|LEGACY|LBRY OVERVIEW #2|\r\n" +
            "ITEM|42|R|BADLIBHELP|Changed Library help option type|LEGACY|LBRY OVERVIEW|\r\n" +
            "ITEM|43|R|DEVSCHED|Display Specific Device PM Schedule|LEGACY|ENPM1|\r\n" +
            "ITEM|44|R|CATSCHED|Display Equipment Category PM Schedule|LEGACY|ENPM2|\r\n" +
            "ITEM|45|R|PATCHINQ|Patch Inquiry|LEGACY|XTPM PATCH INQUIRY|\r\n" +
            "ITEM|46|A|BADPM|Changed Engineering option type|LEGACY|ENPM1|\r\n";
        const string submenu = "MENU|1|OK|Submenu|\r\n";
        var navigation = new VistaMenuNavigation((group, path, offset) =>
            group == VistaMenuGroup.Primary && path.Length == 0 ? menu :
            group == VistaMenuGroup.Primary && path == "20" ? submenu : Denied,
            () => "MAIL|1|OK|IN|2|1");
        var root = navigation.OpenGroup(VistaMenuGroup.Primary);
        Require(root.WorkflowOption == null && navigation.Submit("?").WorkflowOption == null,
            "Displaying a menu or help opened a workflow.");
        Require(navigation.Submit("No such option").WorkflowOption == null,
            "Unknown input opened a workflow.");

        foreach (var workflow in new[]
        {
            new { Command = "TM", Name = "XUTIME", Label = "Time" },
            new { Command = "UH", Name = "XUUSERHELP", Label = "User Help" },
            new { Command = "KH", Name = "XUVERSIONEW-HELP", Label = "Kernel New Features Help" },
            new { Command = "DDF", Name = "DILIST", Label = "List File Attributes" },
            new { Command = "WHERE", Name = "XUSERWHERE", Label = "Where am I?" },
            new { Command = "MAILNEW", Name = "XM-NEW-FEATURES", Label = "New Features in MailMan" },
            new { Command = "MAILINFO", Name = "XMHELPALL", Label = "General MailMan Information" },
            new { Command = "MAILQA", Name = "XMHELPQUEST", Label = "Questions and Answers on MailMan" },
            new { Command = "MAILMANAGER", Name = "XMMGR-HELP", Label = "New Features for Managing MailMan" },
            new { Command = "SHOWTPL", Name = "XQTSHO", Label = "List all Menu Templates" },
            new { Command = "LISTTPL", Name = "XQTLIST", Label = "Show all options in a Menu Template" },
            new { Command = "NETHELP", Name = "XMNETHELP", Label = "Network Help" },
            new { Command = "LIBHELP", Name = "LBRY OVERVIEW", Label = "General Library Package Information" },
            new { Command = "SERHELP", Name = "LBRY OVERVIEW #2", Label = "General Serials Control Information" },
            new { Command = "DEVSCHED", Name = "ENPM1", Label = "Display Specific Device PM Schedule" },
            new { Command = "CATSCHED", Name = "ENPM2", Label = "Display Equipment Category PM Schedule" },
            new { Command = "PATCHINQ", Name = "XTPM PATCH INQUIRY", Label = "Patch Inquiry" }
        })
        {
            var typed = navigation.Submit(workflow.Command);
            Require(typed.WorkflowOption == workflow.Name && typed.Title == root.Title
                && typed.Group == VistaMenuGroup.Primary && !typed.EndsSession,
                "Typing " + workflow.Command + " did not open its exact workflow in the current menu.");
            var clicked = navigation.Select(typed.Choices.Single(choice => choice.Text == workflow.Label));
            Require(clicked.WorkflowOption == workflow.Name && !clicked.EndsSession,
                "Selecting " + workflow.Label + " did not open its exact workflow.");
        }

        var matches = navigation.Submit("Tim");
        Require(matches.ShowsMatches && matches.WorkflowOption == null,
            "An ambiguous prompt opened a workflow before the user chose a match.");
        var selected = navigation.Select(matches.Choices.Single(choice => choice.OptionName == "XUTIME"));
        Require(selected.WorkflowOption == "XUTIME", "Selecting Time from the matches lost its exact workflow.");

        foreach (string prompt in new[]
        {
            "TR", "SC", "ED", "INQ", "PRT", "RUN", "EXT", "PGM", "UCI", "ID", "LOCK", "RPC", "SRV", "PROT",
            "HANDOFF", "WRONGTYPE", "BADTPL", "MANUAL", "BADLIBHELP", "BADPM"
        })
        {
            var unsupported = navigation.Submit(prompt);
            Require(unsupported.WorkflowOption == null && !unsupported.EndsSession && !string.IsNullOrWhiteSpace(unsupported.Status),
                "Unsupported or restricted option " + prompt + " started a workflow.");
        }

        var reader = navigation.Submit("RML");
        Require(reader.WorkflowOption == "XMREAD" && !reader.EndsSession, "Read/Manage Messages did not open.");
        var counts = navigation.Submit("NML");
        Require(counts.Status == "IN basket has 2 messages, including 1 new." && counts.WorkflowOption == null,
            "The MailMan summary did not remain an inline status.");
        var close = navigation.Submit("HALT");
        Require(close.EndsSession && close.WorkflowOption == null, "Halt did not request sign-out.");
        var child = navigation.Submit("SM");
        Require(child.Title == "Submenu" && child.WorkflowOption == null, "The submenu did not open.");
    }

    private static void OpensMappedReportsOnlyForTheirInstalledOptionType()
    {
        var cases = new[]
        {
            new { Name = "ENPLM20", Type = 'I' },
            new { Name = "ENPMHOURS", Type = 'P' },
            new { Name = "XQHELP-UPDATE", Type = 'P' },
            new { Name = "DISEARCH", Type = 'A' },
            new { Name = "SDCLINIC", Type = 'A' },
            new { Name = "DG REGISTRATION VIEW", Type = 'R' },
            new { Name = "FHMTKTR", Type = 'R' },
            new { Name = "FHREC5", Type = 'R' },
            new { Name = "FHREC7", Type = 'R' },
            new { Name = "FHREC9", Type = 'R' },
            new { Name = "FHPRO4", Type = 'R' },
            new { Name = "FHPRO6", Type = 'R' },
            new { Name = "ENPM3", Type = 'R' },
            new { Name = "LBRY TITLES ALPHABETICAL", Type = 'R' },
            new { Name = "LBRY TITLES LOCATION", Type = 'R' },
            new { Name = "LBRY GAPS LIST", Type = 'R' },
            new { Name = "LBRY FOR-YOUR-INFORMATION", Type = 'R' },
            new { Name = "XQ LIST UNREFERENCED OPTIONS", Type = 'R' },
            new { Name = "XU-SPY-SHOW", Type = 'P' },
            new { Name = "LBRY RECIPIENTS", Type = 'R' },
            new { Name = "LBRY MEDICAL TITLES", Type = 'R' },
            new { Name = "LBRY PATIENT TITLES", Type = 'R' },
            new { Name = "LBRY UNION LISTS", Type = 'R' },
            new { Name = "LBRY NEW LOCAL TITLES", Type = 'R' },
            new { Name = "PSO ALPHA", Type = 'R' },
            new { Name = "PSO SYNONYM", Type = 'R' },
            new { Name = "PSO INACTIVE", Type = 'R' },
            new { Name = "PSO NONFORM", Type = 'R' },
            new { Name = "HL EDIT APPL PARAM", Type = 'R' },
            new { Name = "HL EDIT LOGICAL LINKS", Type = 'R' },
            new { Name = "HL PRINT VERSION", Type = 'R' },
            new { Name = "HL PRINT MSG TYPE", Type = 'R' },
            new { Name = "ENSPUTL4", Type = 'P' },
            new { Name = "DG TREATING PRINT", Type = 'R' },
            new { Name = "DG SCHED ADMIT STATS", Type = 'R' },
            new { Name = "ENY2KNULL", Type = 'R' },
            new { Name = "HL PROTOCOL MSG FIELDS REPORT", Type = 'R' },
            new { Name = "DG BED AVAILABILITY", Type = 'R' },
            new { Name = "DENTEXM RPT", Type = 'R' },
            new { Name = "DENTTYPE", Type = 'R' }
        };
        foreach (var workflow in cases)
        {
            const string header = "MENU|1|OK|Options|\r\n";
            string current = header + "ITEM|1|" + workflow.Type + "|RUN|Report|LEGACY|" + workflow.Name + "|\r\n";
            var navigation = new VistaMenuNavigation((group, path, offset) => current);
            var menu = navigation.OpenGroup(VistaMenuGroup.Primary);
            Require(navigation.Submit("RUN").WorkflowOption == workflow.Name,
                "Typed entry did not open " + workflow.Name + ".");
            Require(navigation.Select(menu.Choices.Single()).WorkflowOption == workflow.Name,
                "Click did not open " + workflow.Name + ".");

            char wrongType = workflow.Type == 'R' ? 'A' : 'R';
            current = header + "ITEM|1|" + wrongType + "|RUN|Report|LEGACY|" + workflow.Name + "|\r\n";
            menu = navigation.OpenGroup(VistaMenuGroup.Primary);
            Require(navigation.Select(menu.Choices.Single()).WorkflowOption == null,
                "A changed option type still opened " + workflow.Name + ".");
        }
    }

    private static void OpensInstalledDentalExamReportFromItsMenu()
    {
        const string overview = "MENU|1|OK|Dental Activity|\r\n"
            + "ITEM|8|M|8|Dental Reports|OPEN|DENT REPORTS|\r\n";
        const string reports = "MENU|1|OK|Dental Reports|\r\n"
            + "ITEM|3|R|3|Inpatients Needing Dental Exam Report|LEGACY|DENTEXM RPT|\r\n";
        var navigation = new VistaMenuNavigation((group, path, offset) =>
            group != VistaMenuGroup.Primary || offset != 0 ? Denied :
            path == "" ? overview : path == "8" ? reports : Denied);

        navigation.OpenGroup(VistaMenuGroup.Primary);
        var reportMenu = navigation.Submit("8");
        Require(navigation.Submit("3").WorkflowOption == "DENTEXM RPT",
            "The installed Dental report synonym did not open its program view.");
        Require(navigation.Select(reportMenu.Choices.Single()).WorkflowOption == "DENTEXM RPT",
            "The report tile did not open the same program view.");
        Require(navigation.Submit("").Title == "Dental Activity",
            "Blank Enter did not return to the report's parent menu.");
    }

    private static void OpensInstalledDentalTypeOfServiceReport()
    {
        const string formalName = "DENTTYPE";
        const string parentPath = "5,1,1,15";
        const string reportMenu = "MENU|1|OK|Dental Reports|\r\n";
        const string reportRow = "ITEM|4|R|4|Type of Service Report|LEGACY|DENTTYPE|\r\n";
        const string jump = "JUMP|1|OK|\r\n"
            + "ITEM|P|5,1,1,15|4|R|4|Type of Service Report|DENTTYPE|Systems Manager Menu|Core Applications|Dental|Dental Activity|Dental Reports\r\n";
        string currentReportRow = reportRow;

        var navigation = new VistaMenuNavigation((group, path, offset) =>
        {
            if (group != VistaMenuGroup.Primary || offset != 0)
                return Denied;
            switch (path)
            {
                case "": return "MENU|1|OK|Systems Manager Menu|\r\n"
                    + "ITEM|5|M||Core Applications|OPEN|XUCORE|\r\n";
                case "5": return "MENU|1|OK|Core Applications|\r\n"
                    + "ITEM|1|M|DENT|Dental|OPEN|DENTMANAGER|\r\n";
                case "5,1": return "MENU|1|OK|Dental|\r\n"
                    + "ITEM|1|M|1|Dental Activity|OPEN|DENTACTMANAGER|\r\n";
                case "5,1,1": return "MENU|1|OK|Dental Activity|\r\n"
                    + "ITEM|15|M|8|Dental Reports|OPEN|DENT REPORTS|\r\n";
                case parentPath: return reportMenu + currentReportRow;
                default: return Denied;
            }
        }, search: (query, offset) => jump);

        navigation.OpenGroup(VistaMenuGroup.Primary);
        navigation.Submit("Core");
        navigation.Submit("DENT");
        navigation.Submit("1");
        var dentalReports = navigation.Submit("8");
        Require(navigation.Submit("4").WorkflowOption == formalName,
            "The installed synonym did not open the native Type of Service Report.");
        Require(navigation.Select(dentalReports.Choices.Single()).WorkflowOption == formalName,
            "The report tile did not open the same native workflow.");

        navigation.OpenGroup(VistaMenuGroup.Primary);
        var selected = navigation.Submit("^Type of Service Report");
        Require(selected.WorkflowOption == formalName && selected.Title == "Dental Reports",
            "Caret lookup did not open the report from its verified Dental Reports menu.");

        currentReportRow = "ITEM|4|R|4|Type of Service Report|UNAVAILABLE|DENTTYPE|OUT_OF_ORDER\r\n";
        Require(navigation.Submit("^Type of Service Report").WorkflowOption == null,
            "A stale caret result opened the unavailable report.");
    }

    private static void OpensNativeDentalBatchFromInstalledMenus()
    {
        const string dental = "5,1";
        const string reports = "5,1,1,15";
        const string service = "5,1,1,15,6";
        const string treatment = "5,1,1,15,6,6";
        const string management = "5,1,6";
        var workflows = new[]
        {
            new { Parent = reports, Edge = 2, Synonym = "2", Label = "Sittings/Visits Report", Name = "DENT SIT/VIS RPT" },
            new { Parent = service, Edge = 1, Synonym = "2", Label = "Class I-VI (type 3) Admin Info", Name = "DENTADM RPT" },
            new { Parent = service, Edge = 7, Synonym = "5", Label = "Applications and Dental Fee (type 5)", Name = "DENTFEE RPT" },
            new { Parent = treatment, Edge = 1, Synonym = "1", Label = "Provider Summary", Name = "DENTTREATPROV RPT" },
            new { Parent = treatment, Edge = 2, Synonym = "2", Label = "Sittings by Provider", Name = "DENTTREATSITPROV RPT" },
            new { Parent = treatment, Edge = 3, Synonym = "3", Label = "Clinic Summary", Name = "DENTTREATCLINIC RPT" },
            new { Parent = treatment, Edge = 4, Synonym = "4", Label = "Individual Sittings", Name = "DENTTREATSIT RPT" },
            new { Parent = dental, Edge = 5, Synonym = "3", Label = "Enter/Edit Appt Scheduling Aid (CPM)", Name = "DENTCPM ENTER" },
            new { Parent = management, Edge = 11, Synonym = "8", Label = "Enable Edit/Re-Release of Treatment Data (Line)", Name = "DENTTREATM RE-RELEASE " },

            new { Parent = dental, Edge = 7, Synonym = "4", Label = "Print Appt Scheduling Aid (CPM)", Name = "DENTCPM PRINT" },
            new { Parent = management, Edge = 5, Synonym = "1", Label = "Provider Edit", Name = "DENTPROV EDIT" },
            new { Parent = management, Edge = 1, Synonym = "2", Label = "Site Parameters Edit", Name = "DENTSITE EDIT" },
            new { Parent = management, Edge = 6, Synonym = "3", Label = "Type of Service Edit", Name = "DENTSERVICE EDIT" }
        };
        var menus = new Dictionary<string, string>
        {
            [""] = "MENU|1|OK|Systems Manager Menu|\r\nITEM|5|M||Core Applications|OPEN|XUCORE|\r\n",
            ["5"] = "MENU|1|OK|Core Applications|\r\nITEM|1|M|DENT|Dental|OPEN|DENTMANAGER|\r\n",
            [dental] = "MENU|1|OK|Dental|\r\nITEM|1|M|1|Dental Activity|OPEN|DENTACTMANAGER|\r\n"
                + "ITEM|6|M|5|Program Management|OPEN|DENT PROGMAN|\r\n",
            ["5,1,1"] = "MENU|1|OK|Dental Activity|\r\nITEM|15|M|8|Dental Reports|OPEN|DENT REPORTS|\r\n",
            [reports] = "MENU|1|OK|Dental Reports|\r\nITEM|6|M|1|Service Reports|OPEN|DENT SERVICE REPORTS|\r\n",
            [service] = "MENU|1|OK|Service Reports|\r\nITEM|6|M|1|Treatment Data Service Report Menu|OPEN|DENTTREAT RPT|\r\n",
            [treatment] = "MENU|1|OK|Treatment Data Service Report Menu|\r\n",
            [management] = "MENU|1|OK|Program Management|\r\n"
        };

        string Row(int edge, string synonym, string label, string name, string type, string state, string reason)
        {
            return "ITEM|" + edge.ToString(CultureInfo.InvariantCulture) + "|" + type + "|" + synonym
                + "|" + label + "|" + state + "|" + name + "|" + reason + "\r\n";
        }

        foreach (var item in workflows)
            menus[item.Parent] += Row(item.Edge, item.Synonym, item.Label, item.Name, "R", "LEGACY", "");

        foreach (var item in workflows)
        {
            string originalMenu = menus[item.Parent];
            string originalRow = Row(item.Edge, item.Synonym, item.Label, item.Name, "R", "LEGACY", "");
            string pathSoFar = "";
            var breadcrumbs = new List<string> { "Systems Manager Menu" };
            foreach (string edge in item.Parent.Split(','))
            {
                pathSoFar = pathSoFar == "" ? edge : pathSoFar + "," + edge;
                breadcrumbs.Add(menus[pathSoFar].Split('|')[3]);
            }
            string jump = "JUMP|1|OK|\r\nITEM|P|" + item.Parent + "|"
                + item.Edge.ToString(CultureInfo.InvariantCulture) + "|R|" + item.Synonym + "|" + item.Label
                + "|" + item.Name + "|" + string.Join("|", breadcrumbs) + "\r\n";
            var navigation = new VistaMenuNavigation((group, path, offset) =>
                group == VistaMenuGroup.Primary && offset == 0 && menus.TryGetValue(path, out string response)
                    ? response : Denied, search: (query, offset) => jump);

            var menu = navigation.OpenGroup(VistaMenuGroup.Primary);
            foreach (string edge in item.Parent.Split(','))
                menu = navigation.Select(menu.Choices.Single(choice => choice.Edge.ToString(CultureInfo.InvariantCulture) == edge));

            Require(navigation.Submit(item.Synonym).WorkflowOption == item.Name,
                "Installed synonym did not open " + item.Name + ".");
            Require(navigation.Select(menu.Choices.Single(choice => choice.OptionName == item.Name)).WorkflowOption == item.Name,
                "Installed choice did not open " + item.Name + ".");
            navigation.OpenGroup(VistaMenuGroup.Primary);
            Require(navigation.Submit("^" + item.Label).WorkflowOption == item.Name,
                "Verified caret lookup did not open " + item.Name + ".");

            menus[item.Parent] = originalMenu.Replace(originalRow,
                Row(item.Edge, item.Synonym, item.Label, item.Name, "R", "UNAVAILABLE", "OUT_OF_ORDER"));
            Require(navigation.Submit("^" + item.Label).WorkflowOption == null,
                "Stale caret lookup opened out-of-order option " + item.Name + ".");
            menus[item.Parent] = originalMenu.Replace(originalRow,
                Row(item.Edge, item.Synonym, item.Label, item.Name, "A", "LEGACY", ""));
            menu = navigation.OpenGroup(VistaMenuGroup.Primary);
            foreach (string edge in item.Parent.Split(','))
                menu = navigation.Select(menu.Choices.Single(choice => choice.Edge.ToString(CultureInfo.InvariantCulture) == edge));

            Require(navigation.Submit(item.Synonym).WorkflowOption == null,
                "Changed option type opened a Dental workflow for " + item.Name + ".");

            if (item.Name.EndsWith(" ", StringComparison.Ordinal))
            {
                menus[item.Parent] = originalMenu.Replace(originalRow,
                    Row(item.Edge, item.Synonym, item.Label, item.Name.TrimEnd(), "R", "LEGACY", ""));
                Require(navigation.Submit("^" + item.Label).WorkflowOption == null,
                    "A stale caret lookup opened the re-release option after its formal name changed.");
                menu = navigation.OpenGroup(VistaMenuGroup.Primary);
                foreach (string edge in item.Parent.Split(','))
                    menu = navigation.Select(menu.Choices.Single(choice => choice.Edge.ToString(CultureInfo.InvariantCulture) == edge));

                Require(navigation.Submit(item.Synonym).WorkflowOption == null,
                    "The re-release alias resolved a changed formal option name.");
                Require(navigation.Select(menu.Choices.Single(choice => choice.OptionName == item.Name.TrimEnd())).WorkflowOption == null,
                    "The re-release tile opened after the installed trailing space was removed.");
            }

            menus[item.Parent] = originalMenu;
        }
    }


    private static void OpensLinkEditFromBothInstalledMenuPaths()
    {
        const string root = "MENU|1|OK|Systems Manager Menu|\r\n"
            + "ITEM|2|M|HL7|HL7 Main Menu|OPEN|HL MAIN MENU|\r\n";
        const string package = "MENU|1|OK|HL7 Main Menu|\r\n"
            + "ITEM|3|M|ID|Interface Developer Options|OPEN|HL MENU INTERFACE TK|\r\n"
            + "ITEM|8|M|FL|Filer and Link Management Options|OPEN|HL MENU FILER LINK MGT|\r\n";
        const string developer = "MENU|1|OK|Interface Developer Options|\r\n"
            + "ITEM|3|R|EL|Link Edit|LEGACY|HL EDIT LOGICAL LINKS|\r\n";
        const string management = "MENU|1|OK|Filer and Link Management Options|\r\n"
            + "ITEM|5|R|ED|Link Edit|LEGACY|HL EDIT LOGICAL LINKS|\r\n";
        const string jumps = "JUMP|1|OK|\r\n"
            + "ITEM|P|2,3|3|R|EL|Link Edit|HL EDIT LOGICAL LINKS|Systems Manager Menu|HL7 Main Menu|Interface Developer Options\r\n"
            + "ITEM|P|2,8|5|R|ED|Link Edit|HL EDIT LOGICAL LINKS|Systems Manager Menu|HL7 Main Menu|Filer and Link Management Options\r\n";

        var navigation = new VistaMenuNavigation((group, path, offset) =>
        {
            if (group != VistaMenuGroup.Primary || offset != 0)
                return Denied;
            switch (path)
            {
                case "": return root;
                case "2": return package;
                case "2,3": return developer;
                case "2,8": return management;
                default: return Denied;
            }
        }, search: (query, offset) => jumps);

        navigation.OpenGroup(VistaMenuGroup.Primary);
        navigation.Submit("HL7");
        navigation.Submit("ID");
        Require(navigation.Submit("EL").WorkflowOption == "HL EDIT LOGICAL LINKS",
            "The typed developer-menu synonym did not open Link Edit.");
        var candidates = navigation.Submit("^Link Edit");
        Require(candidates.Choices.Count == 2 && candidates.Choices.Any(choice => choice.Synonym == "ED"),
            "The caret lookup did not keep both installed synonyms.");
        var selected = navigation.Select(candidates.Choices.Single(choice => choice.Synonym == "ED"));
        Require(selected.WorkflowOption == "HL EDIT LOGICAL LINKS"
            && selected.Breadcrumbs.Last() == "Filer and Link Management Options",
            "The clicked management-menu route did not open the same Link Edit workflow.");
        Require(navigation.Submit("").Title == "HL7 Main Menu",
            "Blank Enter after the workflow did not navigate to the parent menu.");
    }

    private static void RevalidatesNativeWorkflowJumpBeforeOpening()
    {
        const string primary =
            "MENU|1|OK|Primary Help|\r\nITEM|8|A|HP|Help|LEGACY|XUVERSIONEW-HELP|\r\n";
        const string secondary =
            "MENU|1|OK|Secondary Help|\r\nITEM|9|A|HS|Help|LEGACY|XUUSERHELP|\r\n";
        const string results =
            "JUMP|1|OK|\r\n" +
            "ITEM|P|1|8|A|HP|Help|XUVERSIONEW-HELP|Engineering Main Menu|Primary Help\r\n" +
            "ITEM|S|2|9|A|HS|Help|XUUSERHELP|Secondary Options|Secondary Help";
        string refreshedSecondary = secondary;
        var requests = new List<string>();
        var navigation = new VistaMenuNavigation((group, path, offset) =>
        {
            requests.Add(group + ":" + path);
            if (path.Length == 0)
                return PrimaryMenu;
            if (group == VistaMenuGroup.Primary && path == "1")
                return primary;
            if (group == VistaMenuGroup.Secondary && path == "2")
                return refreshedSecondary;
            return Denied;
        }, search: (query, offset) => results);
        navigation.OpenGroup(VistaMenuGroup.Primary);
        var matches = navigation.Submit("^Help");
        Require(matches.ShowsMatches && matches.Choices.Count == 2 && matches.WorkflowOption == null,
            "Duplicate labels opened a workflow before the user chose its path.");
        var selected = navigation.Select(matches.Choices.Single(choice => choice.Group == VistaMenuGroup.Secondary));
        Require(selected.WorkflowOption == "XUUSERHELP" && selected.Title == "Secondary Help"
            && selected.Group == VistaMenuGroup.Secondary && !selected.ShowsMatches,
            "The workflow did not open from its exact revalidated parent menu.");
        Require(requests.SequenceEqual(new[] { "Primary:", "Secondary:2" }),
            "Workflow selection did not revalidate the exact selected branch.");

        foreach (string changed in new[]
        {
            Denied,
            secondary.Replace("|LEGACY|XUUSERHELP|", "|UNAVAILABLE|XUUSERHELP|OUT_OF_ORDER"),
            secondary.Replace("|XUUSERHELP|", "|OTHER HELP|"),
            secondary.Replace("ITEM|9|", "ITEM|10|"),
            secondary.Replace("ITEM|9|A|", "ITEM|9|R|")
        })
        {
            var stale = navigation.Submit("^Help").Choices.Single(choice => choice.Group == VistaMenuGroup.Secondary);
            refreshedSecondary = changed;
            var rejected = navigation.Select(stale);
            Require(rejected.WorkflowOption == null && !string.IsNullOrWhiteSpace(rejected.Status),
                "A denied, restricted, changed, or moved option opened from stale search results.");
        }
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
        }, search: (query, offset) =>
        {
            requests.Add("Jump:" + query + ":" + offset.ToString(CultureInfo.InvariantCulture));
            Require(offset == 0, "A non-paged search requested another page.");
            switch (query)
            {
                case "TEST Open ORDERS": return "JUMP|1|OK|\r\n" + OpenOrdersJump;
                case "st": return "JUMP|1|OK|\r\n" + SecondaryToolsJump;
                case "tbox": return "JUMP|1|OK|\r\n" + ToolboxJump;
                case "ENMGR": return "JUMP|1|OK|\r\nITEM|P||0|M||Engineering Main Menu|ENMGR|Engineering Main Menu\r\n";
                case "?": return "JUMP|1|OK|\r\n" + OpenOrdersJump + SecondaryToolsJump + ToolboxJump;
                default: throw new InvalidOperationException("Unexpected search query.");
            }
        });
    }

    private static void Require(bool condition, string message)
    {
        if (!condition)
            throw new InvalidOperationException(message);
    }
}
