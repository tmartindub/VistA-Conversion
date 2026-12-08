# Install the VistA menu browsing interface

Use the installed Caché and FileMan tooling as a server administrator on the authorized TOU test instance. The x86 Release build of src/VistA/VistA.csproj opens this interface after native Broker sign-in. Preserve a verified pre-change backup under the project's approved backup procedure. For a new installation, confirm that the project-owned routines, RPC names, and context are free in this instance.

1. In the TOU namespace, import and compile `src/server/ZVCMENU.mac` as the project-owned routine ZVCMENU. In a TOU programmer session, use the Caché import dialog or check the status from $SYSTEM.OBJ.Load with the source file path and the "ck" flags. Leave the installed Kernel and Broker routines intact. Register only the READ entry point for application use.
2. Using FileMan, register REMOTE PROCEDURE (#8994) entry `ZVC MENU READ`, tag `READ`, routine `ZVCMENU`, return value type `SINGLE VALUE`. Leave word wrap, global return and debug settings off. Describe its three literal inputs in order as SECTION, PATH and OFFSET. OFFSET starts at 0. This interface is for authenticated application users only.
3. Using Menu Management, create OPTION (#19) entry `ZVC VISTA WORKSPACE` of type Broker (Client/Server). Add `ZVC MENU READ` to its RPC multiple. The MailMan summary below uses the same context. Leave entry and exit actions empty. Follow normal MenuMan authorization and place this application context in Secondary Menu Options for only the explicitly approved test accounts. This type B option is hidden from normal terminal menu listing. It grants the app's registered RPCs. Terminal menu and key assignments are managed independently. Do not attach the option to a shared menu tree or the existing CPRS context.
4. Confirm the context and list call under the approved ordinary operator identities through the standard Broker sign-in. Compare the primary title, actual direct children, ordering, synonyms, and enabled or unavailable states against the same identities' authorized terminal menus. Check an unassigned identity cannot open the context. Do not grant keys or broader context just to make a test pass.

The RPC uses the authenticated Broker DUZ and accepts no user number. Section P starts at NEW PERSON primary menu, section S at the user's secondary entries, and section C at XUCOMMAND. Nonempty paths contain only menu edge IDs relative to their own root. Invalid or unavailable path steps are denied. The B and S option types remain hidden in the normal list. Executable options keep their Kernel entries. Halt closes the desktop session. New Messages and Responses shows the MailMan IN basket summary. The Kernel terminal pilot below covers four audited actions. Other unmapped and device-specific options remain unavailable in the desktop.

The response is a CRLF-delimited ASCII string. Header is `MENU|1|status|title|nextOffset`. A row is `ITEM|edge|type|synonym|label|state|formalOptionName|reason`. States are OPEN, LEGACY or UNAVAILABLE. Reasons include OUT_OF_ORDER, TIME_RESTRICTED, DEVICE_RESTRICTED, CYCLIC_MENU and DEPTH_LIMIT. Hidden lock failures have no rows. Failure headers use NO_PRIMARY, NO_ACCESS, INVALID_PATH, TOO_LARGE or ERROR with empty title and continuation. OK can have zero rows. An empty nextOffset means complete. Path components are positive signed 32-bit edge IDs. The complete comma-delimited path has a 900-byte limit. Pages have at most 64 rows and 8192 bytes. Repeat the request with the returned offset to continue. A menu with an edge outside the wire range or more than 4096 edges is explicitly rejected. Unsupported characters in display text are replaced with spaces for the ANSI Broker DLL.

The routine uses the installed option definitions and read-only portions of XQCHK, XQCHK2, and XQCHK3. It does not invoke the terminal renderer or rebuild the computed menu tree. Retest against Kernel if its patch level changes. Display and selection are separate from workflow authorization. Additional workflows require their own desktop implementation and authorization.

To roll back, remove only the new context from the authorized test accounts, remove its RPC association and newly added FileMan records, and remove only ZVCMENU after confirming no dependents. Verify pre-existing menu and key assignments remain intact. Retain the backup and use the installation audit record to resolve any unrelated local changes.

## Exact installed FileMan fields

Values in this table are internal codes for set-of-codes fields.

| File and field | Value |
| --- | --- |
| REMOTE PROCEDURE (#8994) NAME (#.01), TAG (#.02), ROUTINE (#.03) | ZVC MENU READ, READ, ZVCMENU |
| RETURN VALUE TYPE (#.04) | 1, SINGLE VALUE |
| AVAILABILITY (#.05), INACTIVE (#.06) | R, RESTRICTED and 0, ACTIVE |
| CLIENT MANAGER (#.07), WORD WRAP ON (#.08), VERSION (#.09) | Blank, 0 FALSE, 1 |
| SUPPRESS RDV USER SETUP (#.1), APP PROXY ALLOWED (#.11) | 0, No for both |
| DESCRIPTION (#1), RETURN PARAMETER DESCRIPTION (#3) | Current authenticated user's menu metadata. Version 1 protocol above. |
| OPTION (#19) NAME (#.01), MENU TEXT (#1), TYPE (#4) | ZVC VISTA WORKSPACE, VistA Workspace, B |
| OPTION LOCK (#3), REVERSE/NEGATIVE LOCK (#3.01), EXIT ACTION (#15), ENTRY ACTION (#20) | Blank. Access comes from the explicit assignments. |
| OPTION RPC multiple (#320), subfile #19.05 RPC pointer (#.01) | ZVC MENU READ, ZVC MENU JUMP, then ZVC MAIL IN SUMMARY when installed |
| Subfile #19.05 RPCKEY (#1), RULES (#2) | Blank |
| NEW PERSON (#200) SECONDARY MENU OPTIONS (#203), subfile #200.03 pointer (#.01) | ZVC VISTA WORKSPACE on each explicitly approved account only |

REMOTE PROCEDURE INPUT PARAMETER multiple (#2, subfile #8994.02) uses fields #.01 name, #.02 type, #.03 maximum length, #.04 required, and #.05 sequence. Type is 1 (LITERAL) for all three.

| Name | Maximum length | Required | Sequence |
| --- | --- | --- | --- |
| SECTION | 1 | 1 | 1 |
| PATH | 900 | 0 | 2 |
| OFFSET | 8 | 0 | 3 |

Create the context with no user assignments. Verify the exact new names and initial menu RPC association first, then add the context using normal MenuMan controls only to owner-approved test identities. Record the FileMan identifiers created by this run. If any step fails, leave the context unassigned and clean up only the new records. A Caché routine compile and manual FileMan filing do not form one atomic transaction.

## Verification from a local TOU programmer session

These read-only checks isolate server-side behavior. They do not authenticate a Broker operator or prove context authorization. Start a private TOU session for the probes. Do not print access codes, verify codes, or user records.

```text
NEW DUZ,DT,U,REPLY SET DUZ=0,DT=$$DT^XLFDT,U="^" DO READ^ZVCMENU(.REPLY,"P","",0) WRITE $PIECE(REPLY,"|",3),!
```

Expect NO_ACCESS. Repeat individually for the ordinary and restricted dummy accounts by replacing the symbolic approvedTestIen with the owner's explicitly identified number in file #200.

```text
NEW DUZ,DT,U,REPLY SET DUZ=approvedTestIen,DT=$$DT^XLFDT,U="^" DO READ^ZVCMENU(.REPLY,"P","",0) WRITE $PIECE(REPLY,"|",3),!
```

Expect OK for an active fixture with an available primary menu. Compare only approved menu data to the same person's terminal, including an actual submenu, an unauthorized or nonexistent path, and separate S and C scopes. Confirm the real Broker accepts the context for an assigned ordinary user and denies it for a deliberately unassigned ordinary user.

## Add the MailMan IN basket summary

1. Import and compile `src/server/ZVCMAIL.mac` in TOU after installing ZVCMENU.
2. Register REMOTE PROCEDURE (#8994) `ZVC MAIL IN SUMMARY` with tag `COUNTS` and routine `ZVCMAIL`. Use the same single-value, restricted, active, no-wrap, version 1, and no application-proxy settings as the menu RPC. Leave the input-parameter multiple empty.
3. Add it to the RPC multiple of `ZVC VISTA WORKSPACE` alongside `ZVC MENU READ`. Keep both association security fields blank. The existing context assignments authorize use of the app. Kernel access to the MailMan menu and its **New Messages and Responses** option is checked again on the server.
4. Sign in to the workspace, open the MailMan Menu, and enter `NML` or click **New Messages and Responses**. Compare the IN basket total and new counts with MailMan. Confirm that the counts and MailMan last-use field stay the same across repeated summary requests.

The RPC takes no arguments. It derives the mailbox owner from the Broker session and reads IN basket 1 through `QBSKT^XMXAPIB`. It returns `MAIL|1|OK|<basket name>|<total>|<new>` or one of `NO_ACCESS`, `NO_BASKET`, or `ERROR` with the three data fields empty. Counts are nonnegative signed 32-bit integers. A missing basket is distinct from a basket with zero messages.

To remove the summary, remove only the `ZVC MAIL IN SUMMARY` association, its REMOTE PROCEDURE entry, and the project-owned ZVCMAIL routine. Verify that `ZVC MENU READ` and the account assignments still work.

## Add caret lookup

1. Import and compile `src/server/ZVCJUMP.mac` after installing the current ZVCMENU routine. In an upgrade, change the `PATH` input of `ZVC MENU READ` from 131 to 900.
2. Create FileMan REMOTE PROCEDURE (#8994) `ZVC MENU JUMP` with tag `SEARCH` and routine `ZVCJUMP`. Use the same single-value, restricted, active, no-wrap, version 1, and no application-proxy settings as the menu RPC.
3. Add the literal `QUERY` input (max 80, required, sequence 1) and the literal `OFFSET` input (max 8, optional, sequence 2). Associate this RPC with `ZVC VISTA WORKSPACE` alongside the menu reader and MailMan summary.
4. In the desktop, enter a caret followed by a menu name, a unique prefix, or its synonym. Primary and Secondary take precedence over Common, and exact matches take precedence over prefixes within the same scope. Ambiguous names show clickable matches. Use `^?` to browse reachable choices, Previous matches or Next matches to page through the results, and `^^` to return to the primary menu.

The menu opens maximized. Blank Enter clears a match list or goes up one menu level. At the top of Secondary or Common it returns to Primary. At the Primary menu, blank Enter signs out and returns to the cover.

The reply starts with `JUMP|1|OK|<next offset>`. Each row is `ITEM|<P/S/C>|<parent path>|<edge>|<type>|<synonym>|<label>|<option name>|<root title>|<ancestor title>...`. An empty continuation marks the last page. A zero edge represents an authorized group root. An error or size-bound reply contains a status without an offset or rows. The routine validates access along each branch and performs matching before sending any result. Selecting a match verifies the route again before opening it.

To roll back this upgrade, remove the `ZVC MENU JUMP` association and RPC and the ZVCJUMP routine. Restore the previously exported ZVCMENU routine and that version's PATH parameter length from the pre-change ZIP.

## Add the RML message reader

1. Load and compile `src/server/ZVCREAD.mac` in TOU alongside ZVCMENU. Create restricted, active, single-value Broker RPCs `ZVC MAIL IN LIST` (`LIST`) and `ZVC MAIL READ` (`READ`). Use version 1 with no word wrap and no application proxy. Associate both with `ZVC VISTA WORKSPACE`. Leave the existing context grants and RPC associations in place.
2. Give the list RPC one literal input, `BEFORE`, length 10. For the body RPC, use literal inputs `SEQUENCE`, `ID` and `AFTER` in that order with lengths 10, 15 and 10. The client sends zero for the first page. Subsequent requests use the cursor from the previous page.
3. Open **MailMan Menu** and choose **Read/Manage Messages (RML)**. Select a message in the IN basket to show its original text in regular Tahoma 15 pt. Verify that the listed message and its rendered body match MailMan and that the mailbox read state is preserved.

The server derives the mailbox from the signed-in Broker user. It checks access to XMREAD and verifies the current IN-basket entry on each body page. MailMan supplies the header and original text. The RPC returns bounded, versioned pages with UTF-8 Base64 text fields. The form renders those fields as literal text.

To roll back, remove the two RML RPC associations, the corresponding FileMan REMOTE PROCEDURE entries, and the project-owned ZVCREAD routine. The preceding menu and IN-summary associations remain available.

## Add Patient Inquiry

1. Load and compile `src/server/ZVCPAT.mac` after installing ZVCMENU and ZVCJUMP. In REMOTE PROCEDURE (#8994), create `ZVC PATIENT SEARCH` with tag `SEARCH` and `ZVC PATIENT INQUIRE` with tag `DETAIL`, both under routine ZVCPAT. Use restricted, active, single-value, version 1 RPCs with no word wrap or application proxy.
2. Set a required literal input at sequence 1 for each RPC. Use `WIRE` (maximum length 428) for search and `ID` (maximum length 10) for inquiry. Add a literal `OPTION` at sequence 2 (maximum length 25, optional for older builds) to both RPCs and associate them with the existing `ZVC VISTA WORKSPACE` context. Keep the existing user and menu assignments.
3. As an approved test user with Kernel access, enter `^DG PATIENT INQUIRY` from the menu. Enter `?` to read the installed FileMan Patient Name help. Enter `??` to browse eligible patients by name, and use Next and Previous to turn pages. To narrow the list, type part of an approved dummy patient's name and press Enter. Press Down or Tab to reach the matching patients and Enter to open the selected record. Close Patient Inquiry and confirm that the menu option box regains focus. Repeat from the **Patient Inquiry** choice in the Dental menu, whose formal option name is `DENTPAT INQ`. Verify that a workspace user without the corresponding Kernel option receives no patient data from either RPC.

Search accepts a UTF-8 Base64 name prefix of 2 to 80 characters and returns up to 20 matches with name and date of birth. Inquiry checks the exact selected identifier and adds sex. The RPCs check the active Broker user, a currently available Kernel route for the selected Registration or Dental option, the FileMan screen, and the installed Registration restrictions. This workflow supports ordinary records and omits merged and restricted records. All fields in the desktop inquiry are read-only.

To roll back, remove these two associations and REMOTE PROCEDURE entries, then remove the project-owned ZVCPAT routine. Verify that the menu and MailMan RPC associations still work.

## Add native MailMan, Allergy, and Kernel workflows

Load and compile `ZVCADR.mac`, the updated `ZVCPAT.mac`, `ZVCMSEND.mac`, `ZVCMBASK.mac`, `ZVCMQUERY.mac`, and `ZVCOPT.mac` from `src/server` in TOU. Increase the existing optional `OPTION` literal length from 18 to 25 in both Patient Inquiry RPCs to admit the formal Active Listing option. No new patient RPC is needed. The report uses the installed local allergy assessment and the signed, active reactions for the eligible selected patient.

Register the following #8994 RPCs and add them to the existing `ZVC VISTA WORKSPACE` context. Use active, restricted, single-value responses, version 1, and leave word wrap and application proxy off. Inputs are literals in the listed order.

| RPC | Entry point | Inputs |
| --- | --- | --- |
| ZVC MAIL RECIPIENTS | `RECIPIENTS^ZVCMSEND` | WIRE (428, required) |
| ZVC MAIL SEND | `SEND^ZVCMSEND` | RECIPIENT (10), TOKEN (32), SUBJECT (348), BODY (900), optional BODY2 through BODY4 (900 each) |
| ZVC MAIL BASKET CONTENTS | `REPORT^ZVCMBASK` | WIRE (428, optional) |
| ZVC MAIL QUERY | `SEARCH^ZVCMQUERY` | WIRE (428, required) |
| ZVC OPTION INQUIRY | `INQUIRE^ZVCOPT` | WIRE (428, required) |

Each RPC rechecks its own current Kernel option against the Broker user.

- **Send a Message** (`XMSEND`) starts with a local recipient search. Choose one active local recipient, type a subject and a body, and select Send. Recipient groups, forwarding destinations, address types other than a local person, attachments, and additional MailMan composition modes are outside this workflow. The client limits subjects to 3–65 characters and bodies to 2,700 UTF-8 bytes with up to 245 characters per line. The server uses `SENDMSG^XMXAPI` and deduplicates by sender and request token. It stores the request fingerprint and status, with no subject or body in the receipt. A send with an unconfirmed result must be checked in MailMan before composing it again.
- **Mailbox Contents List** (`XMBASKLIST`) shows the signed-in user's baskets on screen. Blank requests all baskets, a basket name requests one, and `?` lists their names. The report uses the user's MailMan order.
- **Query/Search for Messages** (`XMSEARCH`) supports the case-sensitive subject-prefix mode. Enter the start of a subject, then enter `#` followed by a listed message ID to open eligible original plain text. Multi-criteria search and special message formats are outside this workflow.
- **Active Listing of Patient Reactions** (`GMRA PRINT-ACTIVE LISTING`) uses the Patient Inquiry search window. Select a patient to display that assessment and any signed, active local reactions on screen. The option performs no chart edits.
- **Option Function Inquiry** (`XUINQUIRE`) takes part or all of a formal option name and displays the selected FileMan Option record. Reports that exceed the bounded desktop response return a size status.

Test the reports against pre-existing authorized dummy records. For MailMan sending, verify the recipient search, input guards, and repeat-submit protection before any explicitly authorized delivery test. The installation check for this batch exercised the invalid-recipient path and verified that it did not create a message or a send receipt.

For rollback, remove these five associations and their RPC records, restore the previous Patient Inquiry routine and the two previous literal lengths from the pre-change TOU ZIP, and remove the newly introduced routines after confirming there are no dependents. Keep any MailMan messages and send receipts created through normal use.

## Add the TOU Kernel terminal pilot

This pilot runs four audited type A actions through the installed Kernel menu. It is scoped to the local `CACHEDEV` instance and the `TOU` namespace. Preserve the pre-change project ZIP and the scoped TOU export. Record the routine, FileMan records, RPC association, and both secondary-menu assignments so they can be restored independently.

1. Import and compile `src/server/ZVCTERM.mac` in `TOU` alongside the installed ZVCMENU and ZVCPAT routines. Confirm the project routine and new FileMan names are free before adding them. The fixed desktop client runs `LOGIN^ZVCTERM` in Caché user mode. That entry calls the normal `^ZU` Kernel sign-in and halts when it returns.
2. Register REMOTE PROCEDURE (#8994) `ZVC TERMINAL REQUEST`, tag `REQUEST`, routine `ZVCTERM`. Set it to restricted, active, single value, version 1. Leave word wrap and application proxy off. Its only input is required literal `NAME`, maximum length 80, sequence 1. Pass the exact formal option name. Associate this RPC only with `ZVC VISTA WORKSPACE`.
3. Create OPTION (#19) `ZVC TERMINAL HANDOFF`, menu text `VistA Desktop Handoff`, type `A` (Action), with entry action `D DISPATCH^ZVCTERM`. Leave the exit action blank. Add this helper only to the secondary menus of the two approved test accounts that already have the workspace context. Keep both users’ primary menus, existing secondary assignments, and keys in place.
4. Build the x86 Release client. Its release folder includes the WebView2 SDK 1.0.4370.26 assemblies, x86 `WebView2Loader.dll`, and all eight files from `src/VistA/Terminal`, including the xterm.js 6.0.0 and fit addon 0.11.0 MIT notices. The desktop uses the installed WebView2 runtime and Windows ConPTY. It loads the renderer from its local `Terminal` folder and has no runtime installer or download step.

| Formal option | Audited ENTRY ACTION |
| --- | --- |
| `XUTIME` | `W !!,$$HTE^XLFDT($H,"P")` |
| `XUUSERHELP` | `S XQH="XQ-USERHELP" D EN^XQH` |
| `XUVERSIONEW-HELP` | `S XQH="XUDOC NEW FEATURES*" D EN^XQH` |
| `DILIST` | `D ^DID` |

The RPC checks the signed-in Broker user, the exact option definition, and the user’s current Kernel route. The terminal uses a separate normal Kernel sign-in with the same VistA account. The helper reads the one-use request code with echo disabled and rechecks the current terminal identity and option access. It queues the selected action followed by the installed `XUHALT` in `XQMM("J")`, so MenuMan executes the option and ends the terminal session through its normal controls. The desktop does not log terminal sign-in keystrokes or access and verify prompts.

### Verify the pilot

As each approved operator, compare the desktop primary menu with that account’s Kernel primary menu. Open a reachable option from the table, enter credentials only in the native Kernel sign-in prompts, and compare the output and any prompts with the ordinary terminal. Verify that MenuMan logs out after the option returns, then use Return to menu in the same VistA window and confirm that the desktop option box regains focus. For List File Attributes, verify keyboard entry at a prompt such as START WITH What File: DEVICE//. Enter 19, verify the next file prompt, and cancel before device selection or report output. Check a denied or unassigned account and confirm that the pilot does not run an action for that session. Enter a different account at the terminal sign-in during a supervised test only and verify that it cannot redeem the original account’s request. Keep credentials and request codes out of verification output.

### Roll back the pilot

1. Remove the `ZVC TERMINAL REQUEST` association from `ZVC VISTA WORKSPACE` to stop new requests. Leave the pilot terminal panes before rolling back. Remove only the `ZVC TERMINAL HANDOFF` secondary assignment from each of the two approved accounts.
2. Remove the FileMan records added by this install and the project-owned `ZVCTERM` routine after checking for dependents. On an upgrade, restore the previous versions of only those records and the routine from the scoped TOU export. Expired request records are left to the installed `^XTMP` purge.
3. Restore the pre-pilot desktop release from its project backup if needed. Verify Broker sign-in, both users’ original primary menus, the existing native workflows, and normal Kernel sign-in and logout. Preserve the workspace context, existing RPCs, Kernel routines, option definitions, and unrelated TOU configuration.
