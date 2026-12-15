# Install the VistA menu browsing interface

Use the installed Caché and FileMan tooling as a server administrator on the authorized TOU test instance. The x86 Release build of src/VistA/VistA.csproj opens this interface after the desktop signs in through the VistA RPC Broker. Preserve a verified pre-change backup under the project's approved backup procedure. For a new installation, confirm that the project-owned routines, RPC names, and context are free in this instance.

1. In the TOU namespace, import and compile `src/server/ZVCMENU.mac` as the project-owned routine ZVCMENU. In a TOU programmer session, use the Caché import dialog or check the status from $SYSTEM.OBJ.Load with the source file path and the "ck" flags. Leave the installed Kernel and Broker routines intact. Register only the READ entry point for application use.
2. Using FileMan, register REMOTE PROCEDURE (#8994) entry `ZVC MENU READ`, tag `READ`, routine `ZVCMENU`, return value type `SINGLE VALUE`. Leave word wrap, global return and debug settings off. Describe its three literal inputs in order as SECTION, PATH and OFFSET. OFFSET starts at 0. This interface is for authenticated application users only.
3. Using Menu Management, create OPTION (#19) entry `ZVC VISTA WORKSPACE` of type Broker (Client/Server). Add `ZVC MENU READ` to its RPC multiple. The MailMan summary below uses the same context. Leave entry and exit actions empty. Follow normal MenuMan authorization and place this application context in Secondary Menu Options for only the explicitly approved test accounts. This type B option is hidden from normal terminal menu listing. It grants the app's registered RPCs. Terminal menu and key assignments are managed independently. Do not attach the option to a shared menu tree or the existing CPRS context.
4. Confirm the context and list call under the approved ordinary operator identities through the desktop sign-in. Compare the primary title, actual direct children, ordering, synonyms, and enabled or unavailable states against the same identities' authorized terminal menus. Check an unassigned identity cannot open the context. Do not grant keys or broader context just to make a test pass.

The RPC uses the authenticated Broker DUZ and accepts no user number. Section P starts at NEW PERSON primary menu, section S at the user's secondary entries, and section C at XUCOMMAND. Nonempty paths contain only menu edge IDs relative to their own root. Invalid or unavailable path steps are denied. The B and S option types remain hidden in the normal list. Executable options keep their Kernel entries. Halt closes the desktop session. New Messages and Responses shows the MailMan IN basket summary. List File Attributes and Kernel Time and Help use the existing Broker sign-in. Native C# report and workflow bindings determine which programs can run in the desktop. Device-specific and unmapped options still require conversion.

The response is a CRLF-delimited ASCII string. Header is `MENU|1|status|title|nextOffset`. A row is `ITEM|edge|type|synonym|label|state|formalOptionName|reason`. States are OPEN, LEGACY or UNAVAILABLE. Reasons include OUT_OF_ORDER, TIME_RESTRICTED, DEVICE_RESTRICTED, CYCLIC_MENU and DEPTH_LIMIT. Hidden lock failures have no rows. Failure headers use NO_PRIMARY, NO_ACCESS, INVALID_PATH, TOO_LARGE or ERROR with empty title and continuation. OK can have zero rows. An empty nextOffset means complete. Path components are positive signed 32-bit edge IDs. The complete comma-delimited path has a 900-byte limit. Pages have at most 64 rows and 8192 bytes. Repeat the request with the returned offset to continue. A menu with an edge outside the wire range or more than 4096 edges is explicitly rejected. Unsupported characters in display text are replaced with spaces for the ANSI Broker DLL.

The routine uses the installed option definitions and read-only portions of XQCHK, XQCHK2, and XQCHK3. It does not invoke the terminal renderer or rebuild the computed menu tree. Retest against Kernel if its patch level changes. Display and selection are separate from workflow authorization. Additional workflows require their own desktop implementation and authorization.

To roll back, remove only the new context from the authorized test accounts, remove its RPC association and newly added FileMan records, and remove only ZVCMENU after confirming no dependents. Verify pre-existing menu and key assignments remain intact. Retain the backup and use the installation audit record to resolve any unrelated local changes.

## Use the desktop sign-in

Deploy the x86 Release executable together with VistaBroker32.dll and the unchanged stock Bapi32.dll from the same verified release. It is based on VA RPC Broker Patch 73 with legacy sign-in dialogs disabled for this desktop client. The Broker authenticates the user's existing Access and Verify codes. On success, the desktop opens the ZVC VISTA WORKSPACE context and loads that user's authorized primary menu on the same authenticated session.

1. From the cover, select **Sign in to VistA** or press Enter. The Access Code field has focus.
2. Type the Access Code, press Tab, type the Verify Code, and press Enter or select **Sign in**. Both fields mask what you type. The desktop handles the codes in memory for the attempt and excludes them from command-line arguments, configuration files, and logs. The Verify Code field clears on submission. Both fields clear when the sign-in form closes.
3. Sign-in errors appear in the form. If VistA rejects the codes, the form returns focus to Verify Code for another attempt. If Kernel requires a Verify Code change or division selection, the form reports the requirement and leaves the menu closed. Those steps require the site's approved sign-in workflow outside this form.
4. Press Esc or select **Cancel** to abandon the attempt and return to the cover.

Verify on the approved TOU instance. Confirm that Enter submits, Tab moves between the masked fields, and Esc returns to the cover with no menu open. For an approved account with workspace access, compare the primary menu with the same account's authorized Kernel menu and confirm that the workspace opens after a single sign-in. Where pre-existing approved test accounts exercise rejected codes, required Verify Code changes, or division selection, check the corresponding inline message and confirm that no Broker dialog or workspace opens.

### Rebuild the Windows Broker DLL

The x86 desktop uses its own `VistaBroker32.dll`. The build uses the VA-linked [RPC Broker Patch 73 source archive](https://foia-vista.worldvista.org/Patches_By_Application/XWB-RPC%20BROKER/XWB_1_1_P73_scrubbed.zip) (SHA-256 `44B261A8E46470380E7CD75C0A8A3B245F2CACA8A6CD8382F21BBE129C5DC38A`) and `PKI/wcrypt2.pas` from the [Kernel PKI source archive](https://foia-vista.worldvista.org/Patches_By_Application/XU-KERNEL/XU_8_0_P639_scrubbed.zip) (SHA-256 `0ACB133607195175F7E1B4400131C6D0EC08A592366B483A5790C5DE50D46834`).

1. Extract the two verified source archives in a short disposable path. Copy the PKI unit to `BDK32/Source/wcrypt2.pas`. Apply [VistaBroker-Patch73.patch](../source%20distributions/VistaBroker-Patch73.patch) from the directory containing `BDK32`.
2. From a RAD Studio 37 Win32 command prompt, enter `BDK32\Bapi32_73` and build the DLL.

```bat
dcc32 -B -Q "-U..\Source;%BDS%\lib\win32\release" "-I..\Source" "-R..\Source" "-NSWinapi;System;System.Win;Vcl;Vcl.Imaging;Vcl.Samples;Data;Data.Win;Xml;Xml.Win;Web;Soap;Soap.Win;Datasnap" Bapi32_73.dpr
```

3. Copy the resulting `Bapi32_73.dll` to `src\VistA\VistaBroker32.dll` before building VistA. Verify that the x86 release includes the rebuilt DLL and the unchanged stock `Bapi32.dll` from `src\PatientPilot`. The stock DLL SHA-256 is `BE4EDCEE66629E07E28C9E8FBCFA71EE8172F567C07E620B19598421F3E892C4`.

The patch reports failed Access/Verify authentication through the existing Broker error path, respects the application's division-prompt setting, and adjusts eight older WinCrypt declarations to compile with the current Delphi Win32 compiler. The patched client delegates the wire encoding to the original Broker DLL for compatibility with the installed TOU listener. The normal RPC authentication and context checks remain in the installed Kernel.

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

## Add native List File Attributes and Kernel Time and Help

These workflows use the existing `ZVC VISTA WORKSPACE` Broker session in TOU. The original sign-in covers both views. The server derives the user from the authenticated Broker session and checks the current Kernel option and menu path on every request.

1. Preserve the verified project ZIP and the scoped TOU export. Record the two RPC registrations and their workspace associations, plus the status of the retired RPC and helper if they exist.
2. Import and compile `src/server/ZVCFDICT.mac` and `src/server/ZVCKHELP.mac` in TOU alongside `ZVCMENU` and `ZVCPAT`. Register the following REMOTE PROCEDURE (#8994) records as restricted, active, single value, and version 1. Leave word wrap and application proxy off. Add both RPCs to `ZVC VISTA WORKSPACE`. Use literal inputs in the order shown.

| RPC | Entry point | Literal inputs in order |
| --- | --- | --- |
| `ZVC FILE DICTIONARY` | `QUERY^ZVCFDICT` | `MODE` (6, required), `VALUE` (428, optional), `AFTER` (16, optional) |
| `ZVC KERNEL READ` | `READ^ZVCKHELP` | `OPTION` (30, required), `FRAME` (10, optional) |

3. For an upgrade from the terminal pilot, set `ZVC TERMINAL REQUEST` to inactive in REMOTE PROCEDURE (#8994), field #.06. Set the OUT OF ORDER MESSAGE (#2) on `ZVC TERMINAL HANDOFF` in OPTION (#19) to retire the helper. These steps apply only if the old records exist.
4. Build the x86 Release client from `src/VistA/VistA.csproj` with both RPCs registered. Use the deployed desktop workspace to verify the views.

### List File Attributes

`DILIST` browses accessible top-level FileMan definitions. Search for a file by number or name prefix, select it, and view its top-level field labels, types, and help prompts. The server applies FileMan read access to each file. The released scope covers dictionary metadata. Record values, subfile exploration, report formats, printing, and TaskMan queuing are outside this view.

- In `FILES` mode, send a blank `VALUE` to browse or send a UTF-8 Base64 search term. In `FIELDS` mode, send the selected canonical decimal file number as `VALUE`. `AFTER` starts blank. Pass the continuation from the previous page to request more results.
- Replies use `DICT|1|status|nextAfter`. An `OK` page contains CRLF-separated `FILE|fileNumber|name64` or `FIELD|fieldNumber|label64|type64|help64` rows. A field page begins with its `FILE` row. Text fields use UTF-8 Base64. A blank continuation ends the listing.

### Kernel Time and Help

`OPTION` is the exact name `XUTIME`, `XUUSERHELP`, or `XUVERSIONEW-HELP`. Leave `FRAME` blank or send `0` to open an option. Time displays the server date and time in the installed Kernel format. User Help and Kernel New Features Help display the installed static frame text and offer its related links. Echo the frame ID from a link to open it with the same `OPTION`. The server limits links to the selected Help tree and excludes frames that contain executable actions.

Replies use `KHELP|1|OK|frameId|title64|body64` followed by zero or more CRLF-separated `LINK|frameId|keyword64` rows. A time reply uses frame ID `0` and has no links. Error replies use `KHELP|1|status|||`. Text fields use UTF-8 Base64. Replies are limited to 8,192 ASCII characters and 64 links per help page.

### Verify the native workflows

- Sign in once with an approved TOU account that has the relevant Kernel options. Open **List File Attributes**, look up OPTION by file number `19` or by name, open it, and check representative field labels, types, help text, and continuation against the installed dictionary.
- Open **Time** and compare the displayed server date and time with TOU. Open **User Help** and **Kernel New Features Help** where the tested role has access. Check the installed headings and text, follow a related link, and confirm that Back and Return to menu restore the expected view and focus.
- Verify a denied role or inaccessible file using an approved fixture. Confirm that invalid continuations and help frame IDs outside the selected Help tree return the bounded error cases.

### Roll back the native additions

Remove the `ZVC FILE DICTIONARY` and `ZVC KERNEL READ` associations from `ZVC VISTA WORKSPACE`. Restore the prior RPC records and routines from the scoped TOU export, or remove records introduced by this installation after checking for dependents. Restore the corresponding desktop build from the verified project ZIP. Keep the retired terminal RPC inactive and its helper out of order.

## Extend native help and add Menu Templates

1. Keep the verified pre-change project ZIP, `H:\VistA Conversion\backups\VistA-Conversion-pre-workflow-batch-20261208-191633.zip`, with the scoped TOU export for this change. Import and compile the updated `ZVCKHELP.mac` and new `ZVCMTPL.mac` from `src/server`.
2. Keep the existing `ZVC KERNEL READ` registration and workspace association. The updated routine serves the new information options through the same OPTION and FRAME inputs. Open each option with FRAME blank or 0 and use the related frame IDs returned with the same OPTION.
3. Register `ZVC MENU TEMPLATE READ` in REMOTE PROCEDURE (#8994) with tag QUERY and routine ZVCMTPL. Set it to active, restricted, single value, and version 1. Leave word wrap and application proxy off. Add it to the existing `ZVC VISTA WORKSPACE` context. Keep the existing workspace and menu assignments.

| RPC | Entry point | Literal inputs in order |
| --- | --- | --- |
| `ZVC MENU TEMPLATE READ` | `QUERY^ZVCMTPL` | OPTION (7, required), WIRE (428, optional) |

The Broad and Limited TOU test roles can reach New Features in MailMan (`XM-NEW-FEATURES`), General MailMan Information (`XMHELPALL`), and Questions and Answers on MailMan (`XMHELPQUEST`). New Features for Managing MailMan (`XMMGR-HELP`) is reachable in the Broad role. The help views render the installed static frame text and related links. Where am I? (`XUSERWHERE`) accepts only FRAME 0 and shows the Broker session's environment on one page.

**List all Menu Templates (`XQTSHO`)** opens directly and shows the signed-in user's template names with up to two saved-option labels per preview. **Show all options in a Menu Template (`XQTLIST`)** accepts `?` for guidance, `??` for the previews, `ALL` for the full listing, and an exact template name or a unique name prefix. An ambiguous prefix returns the matching names. Send WIRE as UTF-8 Base64 when supplying a value. Replies use `REPORT|1|status|text64` with bounded UTF-8 Base64 text on success. The server rechecks access to the selected Kernel option and reads only the authenticated user's own templates. The view treats saved paths and actions as inert metadata and renders only the permitted option labels or availability messages.

Verify the help roots, a related link, and the Manager Help denial in the Limited role. With an existing approved template, compare the preview and full listing with Kernel, exercise `?` and ??, and confirm that Close or Escape returns focus to the menu prompt. An account with no templates should see an explicit empty result. For rollback, remove the Menu Templates RPC association and its new record and routine after checking for dependents. Restore the earlier ZVCKHELP routine and desktop build from the verified backups.

## Add Network and Library Help, Engineering schedules, and Patch Inquiry

1. Preserve the verified project ZIP and scoped TOU export. Import and compile the updated ZVCKHELP.mac and new ZVCENGPM.mac and ZVCPATCH.mac from src/server. Keep the existing ZVC KERNEL READ registration and its association.
2. Register both RPCs below in REMOTE PROCEDURE (#8994). Use restricted, active, single-value responses, version 1, with word wrap and application proxy off. Add them to the existing ZVC VISTA WORKSPACE context and retain its account assignments.

| RPC | Entry point | Literal inputs in order |
| --- | --- | --- |
| `ZVC ENG PM READ` | `QUERY^ZVCENGPM` | `OPTION` (5, required), `WIRE` (428, optional) |
| `ZVC PATCH INQUIRY` | `INQUIRE^ZVCPATCH` | `WIRE` (428, optional) |

### Network and Library Help

The existing Help RPC adds **Network Help** (`XMNETHELP`), **General Library Package Information** (`LBRY OVERVIEW`), and **General Serials Control Information** (`LBRY OVERVIEW #2`). Open each with FRAME blank or 0. Follow a displayed link by sending the same OPTION and the supplied FRAME. Both the menu route and static Help tree are checked for each request. The Broad TOU role returned the three roots and a valid related link for each. The Limited role was denied, and an unrelated Help frame was rejected.

### Engineering schedules and Patch Inquiry

Supply typed search text as UTF-8 Base64 in WIRE. These reports return `REPORT|1|status|text64`. The text field is bounded and is populated only on success. The views show the report on screen and apply the installed Kernel option and FileMan read-access rules.

- **Display Specific Device PM Schedule** (`ENPM1`) looks up an Equipment record (#6914) by ID or a known lookup value. **Display Equipment Category PM Schedule** (`ENPM2`) looks up an Equipment Category (#6911) by name or unique prefix. A blank value, `?`, or `??` displays lookup guidance. An ambiguous search lists matching labels for refinement. The installed TOU files are present and contain zero records, so a comparison of a populated schedule with the Kernel display remains pending.
- **Patch Inquiry** (`XTPM PATCH INQUIRY`) reads Patch Monitor and KIDS installation data. Verify an exact lookup using the installed TOU entry `XU*8*399`, a prefix lookup with `XU*8`, and browsing with `??`. The inquiry shows the patch's metadata and installed date when available. A unique prefix opens the patch directly. If browsing or several patches match, the report lists up to 20 names. Enter a full name to view its details.

Use approved accounts to check access and confirm that the close action returns focus to the menu prompt. The reports perform read-only inquiries with screen output. Printing, TaskMan queuing, and record edits are outside the desktop workflow.

For rollback, remove the two new workspace associations and their RPC records and routines after checking for dependents. Restore the previous ZVCKHELP routine and matching desktop build from the verified backups.

## Core package and HL7 report additions

Import and compile ZVCPHRD, ZVCHL7, ZVCENGBL, and ZVCENY2K. Update the existing ZVCLIBR and ZVCADTR routines. Check the approved TOU baseline first. The Library and ADT selectors use their existing RPC registrations.

| New restricted RPC in ZVC VISTA WORKSPACE | Entry point | Literal parameters and widths |
| --- | --- | --- |
| ZVC PHARMACY DRUG LIST | REPORT^ZVCPHRD | OPTION 12, WIRE 428, AFTER 8 |
| ZVC HL7 CONFIG VIEW | VIEW^ZVCHL7 | OPTION 29, WIRE 428, AFTER 8 |
| ZVC ENG BUILDINGS | REPORT^ZVCENGBL | OPTION 8, WIRE 428, AFTER 8 |
| ZVC ENG Y2K NULL | REPORT^ZVCENY2K | OPTION 9, WIRE 428, AFTER 8 |

OPTION is required. WIRE carries the UTF-8 Base64 prompt input. AFTER carries the cursor from the previous response. Each returns the existing version 2 report format. Use single-value, active, restricted RPCs with application proxy support disabled. Keep links in the existing workspace context.

Verify these exact nested options from a normal workspace session. Test Pharmacy and Library help and supported filters. Enter ?? in either HL7 detail view, advance one page, and enter a displayed #record to show the installed fields. Test the separate HL7 Version, Message Type, and Protocol Messaging Fields reports. The Protocol option uses the full 29-character selector. Test the Engineering building and equipment report prompts and the three ADT report prompts. A role without the respective Kernel option should receive no report data.

## Native Dental exam report

Import and compile ZVCDENT in TOU. Register ZVC DENTAL EXAMS as a restricted, active, single-value RPC linked to the existing workspace context. Its entry is REPORT^ZVCDENT. The optional literal parameters are WIRE with width 428 and AFTER with width 120. The existing menu option stays in its original Dental branch.

Select **Inpatients Needing Dental Exam Report** under **Dental Reports**, or enter its synonym **3**. TOU without Dental Site Parameter records returns the installed DENTPEX setup message. With configured sites, use the displayed station or record number. The screen renderer calls the installed program's report entries and applies the current patient's visibility checks before displaying results. Verify populated results against authorized test fixtures. The limited role should receive no Dental report data.

## Build the native desktop on another machine

Use Visual Studio 2022 MSBuild with the .NET Framework 4.8 developer pack. Restore the verified stock x86 Broker DLL to `src\PatientPilot\Bapi32.dll` before building. The verified copy came from the Patch 73 source archive described above, under `BDK32/bapi32dll/C# brokerDemo/brokerDemo/bin/Debug/Bapi32.dll`. Its SHA-256 is `BE4EDCEE66629E07E28C9E8FBCFA71EE8172F567C07E620B19598421F3E892C4`. Supply the project's patched `src\VistA\VistaBroker32.dll` from the same project revision or rebuild it using the instructions above. The x86 Release output includes both DLLs. Keep them beside `VistA.exe`.

Run the build from the project root with MSBuild available on the command line.

```powershell
MSBuild.exe src\VistA\VistA.csproj /t:Build /p:Configuration=Release /p:Platform=x86
```

The executable is written to `bin\VistA\Release\VistA.exe`. On the TOU test installation, start the CACHEDEV instance and TaskMan using the host's configured startup procedure. Check that the expected Broker listener is accepting connections on port 9200 before attempting desktop sign-in. Verify that the approved test user can enter `ZVC VISTA WORKSPACE` and see the user's expected Kernel primary menu.

## Native Dental Type of Service Report

Install and compile `src/server/ZVCDTYPE.mac` in TOU. Register `ZVC DENTAL TYPE SERVICE` in REMOTE PROCEDURE (#8994) with tag `REPORT` and routine `ZVCDTYPE`. Set fields #.04, #.05, #.06, #.08, #.09, #.1, and #.11 to 1, R, 0, 0, 1, 0, and 0 respectively. Add the RPC to the existing `ZVC VISTA WORKSPACE` context through OPTION field #320.

| Sequence | Literal parameter | Maximum length | Required |
| --- | --- | --- | --- |
| 1 | WIRE | 428 | No |
| 2 | AFTER | 120 | No |

Confirm that the site has the installed `DENTTYPE` option of type Run Routine and that its routine is `TOS^DENTP1`. Use the installed routine as the reference for verification. The desktop RPC uses FileMan to reproduce the report heading, column order, and record order for entries 1 through 99 of DENTAL TYPE OF SERVICE (#220.3). The desktop display is the output destination. WIRE carries a Base64-encoded UTF-8 input when supplied. AFTER carries the cursor returned for the preceding page.

1. Sign in through the desktop, then open **Core Applications**, **Dental**, **Dental Activity**, and **Dental Reports**. Choose **Type of Service Report** with synonym **4**. Test the tile and the desktop caret lookup separately.
2. Press Enter for screen output. Enter `?` for help. Check that the report uses the established heading and that keyboard focus and report navigation work in the existing desktop form.
3. Compare rows and paging against the installed FileMan report when the test instance has authorized service catalog records. Record an empty source catalog in the verification results when it applies.
4. Test a workspace user whose Kernel menu denies this option and verify that the report does not return results. Confirm that closing the report restores focus to the desktop menu option box.

The first TOU installation check verified that the installed report found no catalog rows and that the RPC adapter returned the report heading and empty result. The adapter denied an unsigned request. Complete the signed-in desktop and populated catalog checks on a test instance that supports those cases.

For report rollback, remove the new RPC association from `ZVC VISTA WORKSPACE`, then remove the new RPC entry and project routine after checking for dependents. Restore the preceding desktop release from the project backup.

Embedded terminals are prohibited in the desktop conversion. On a machine that received the retired pilot, restore its pre-change project routine from the scoped TOU backup, mark `ZVC TERMINAL REQUEST` inactive in field #.06 of REMOTE PROCEDURE (#8994), and restore the retirement message in field #2 of OPTION (#19) for `ZVC TERMINAL HANDOFF`. Restore the existing RPC's NAME literal to width 80. Use FileMan for record changes so the menu cross-references update.

## Native Dental package workflows

Install and compile the project routines in TOU. Create these restricted, active, single-value RPCs at version 1 with word wrap and application proxy disabled. Add the RPCs only to the existing ZVC VISTA WORKSPACE context through OPTION field #320. The size values below are maximum literal lengths.

| Remote procedure | Entry point | Literal parameters in order |
| --- | --- | --- |
| ZVC DENTAL READ REPORT | REPORT^ZVCDRPT | OPTION 30 required, WIRE 428 optional, AFTER 120 optional |
| ZVC DENTAL EDIT | EDIT^ZVCDWORK | OPTION 30 required, MODE 8 required, WIRE 428 optional |
| ZVC DENTAL CPM | CPM^ZVCDCPM | MODE 8 required, WIRE 428 optional |
| ZVC DENTAL RERELEASE | EXEC^ZVCDRLS | MODE 12 required, WIRE 428 optional |

Build and deploy the native x86 Release executable. Use the same Broker, Kernel option names, and FileMan definitions as the installed TOU package. The formal re-release option ends with an ASCII space. Preserve this value in the Kernel menu response and authorization check.

For CPM Appointment Entry, find an authorized patient, open an existing plan or choose New plan, and complete the counts and provider selections required by the installed template. Use Save to apply the changes. FileMan sets the date generated to today. An affirmative Rx Needed value displays the native reminder. Check supported catalog lookups, mismatched or inactive providers, existing and new plan saves, and concurrent updates on authorized fixtures.

For Treatment Re-release, select a station and preview either one released treatment or all eligible treatments on an exact release date. Confirm Enable re-release to return the selection to pending. Verify the release fields and indexes and the restoration of pending indexes. The native action enables later re-release and does not send data.

Use the [Dental coverage guide](../docs/Dental%20Option%20Coverage.md) for the exact menu routes and testing status. For rollback, remove the applicable workspace associations, scoped RPC definitions, and project routines after checking for dependents. Restore the matching prior desktop release from the verified backup. Preserve intended operator updates made through FileMan.

## Native treatment line editor

Compile `src/server/ZVCDEDT.mac` in TOU. Add restricted, active, single-value version 1 RPC `ZVC DENTAL LINE EDIT`, tag `EDIT`, routine `ZVCDEDT`. Set MODE to a required literal of length 8 and WIRE to an optional literal of length 1024, in that order. Disable word wrap and application proxy support. Add the RPC only to `ZVC VISTA WORKSPACE` through OPTION field #320. The adapter verifies the installed #221 field definitions and the exact 41-field order of all four provider-specific templates. Review definition differences before deploying to an instance with a different Dental patch level.

In Treatment Re-release, preview an individual released treatment, then choose **Edit treatment**. Verify the correct provider-specific field order, rights-based read-only values, lookup choices, and Save confirmation for warning conditions. Esc uses the form’s Cancel action. Saving returns to a fresh preview using the saved station and record. Enabling re-release remains a separate confirmation. The patient lookup accepts existing authorized Dental patients and the installed GROUP entry. The editor can save the Change/Delete indicator. Missing category and other invalid combinations keep the record open for correction.

Use authorized test fixtures to verify Save, denied fields, a stale record, a canceled warning, and the affected treatment indexes. Verify that an edit preserves the release status and that a subsequent Enable re-release changes the state only after confirmation. For rollback, remove the scoped workspace link, RPC and project routine after checking for dependents, and restore the preceding native executable from the verified backup.
