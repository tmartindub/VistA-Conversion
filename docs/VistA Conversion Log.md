# VistA Conversion Log

Last updated December 15, 2026

This log records how the VistA desktop conversion is being built, what has been verified, and what remains. The development project is on E: and pre-change ZIP backups are on H:. The installed TOU test namespace supplies the menu structure, option definitions, help, and package data.

## Desktop and menu work completed

- Added the resizable VistA cover screen and a desktop sign-in form. The form passes the Access and Verify codes to the RPC Broker and opens the user's actual primary menu after successful authentication.
- Added Kernel-based primary, secondary, common, and nested menus. Menu choices are clickable, synonyms appear on the left, and the option field accepts partial entries and caret jumps. Blank Enter backs out of the current menu and exits the session at the root. The option field regains focus when returning to a menu.
- Added in-window report and lookup controls and separate desktop views for selected workflows. The first implemented workflows included MailMan Read a Message, Patient Inquiry, List File Attributes, and read-only adverse reaction information.
- Extended the mapped batch across Engineering, Dietetics, ADT, Scheduling, Pharmacy, FileMan, and other packages. The 100-option map records 75 native implementations and 25 scoped implementations. Each scoped row identifies the remaining input, output, or write paths.
- Restored the configured New Style RPC Broker on port 9200 after a connection failure. A standard Broker connection test succeeded, followed by a successful desktop sign-in reported by the operator.

## Coverage baseline

The initial coverage file had 10,419 entries, with 3,743 reachable across the two test roles and 2,977 reachable options marked Unmapped. A fresh TOU audit found 10,420 installed options. The additional entry was the retired terminal handoff. Core Applications had 43 direct choices, including all 41 requested branches, and 5,084 unique options below them. The tested roles could reach 3,146 Core options, including 2,608 executable choices, of which 2,520 were unmapped at the start of this batch. Laboratory requires a Kernel lock for both tested roles.

- [Local option inventory](../export/VistA-option-coverage.csv) records installed option names, types, tested-role reachability, and desktop status.
- [100-option implementation map](../export/VistA-option-map-100.csv) records scope and evidence for the initial work.

## Core packages and nested options

Work starts with the Core Applications list supplied for this conversion. The audit checks nested menus and records a representative authorized path by role, menu group, and Core branch. The coverage file separately counts repeated paths. The desktop preserves the installed synonyms on each menu. Laboratory is tracked separately as a priority. Each inventory update distinguishes options verified in the desktop, workflows verified against TOU only, partial workflows, and remaining options.

The reported Application Edit and Link Edit choices were identified in the installed HL7 interface toolkit as HL EDIT APPL PARAM and HL EDIT LOGICAL LINKS. The same Link Edit option appears on another menu under a different synonym. The installed edit workflows use FileMan files 771 and 870 and enforce a running-link restriction. Route availability and the edit workflow are tracked separately in the inventory.

## December 14 Core and HL7 batch

The unavailable message in the screenshot came from the desktop workflow selection. MenuMan had already delivered the HL7 choices. The installed **Link Edit** option has two authorized menu routes, and the desktop uses its formal option name from either route.

| Area | Desktop work | Verification and open cases |
| --- | --- | --- |
| HL7 | Application and Logical Link lookup, browse, paging, and field display. Version, Message Type, and Protocol Messaging Fields reports. | TOU returned populated application, link, version, and message type results. The Protocol report returned 537 data rows over 18 pages. Limited-role requests returned no data. Adding and saving application or link configuration still require an editor and the installed ScreenMan rules. |
| Outpatient Pharmacy | Alpha Drug List, Drug List By Synonym, Inactive Drug List, and Non-Formulary List. | Help, typed filters, invalid input, access checks, and empty results passed in TOU. The local Drug file has no rows. Physical print devices and general FileMan sort choices remain open where applicable. |
| Library Management and Serials Control | Local Medical Titles, Local Patient Titles, Titles by Union Lists, and New Local Titles. | Site, report mode, and title range inputs returned the expected help and empty output. Matching local holdings, subjects, and LOCAL authority records are absent in TOU. Existing Library reports passed their regression checks. |
| ADT | Treating Specialty Print, Scheduled Admission Statistics, and Bed Availability. | TOU returned 139 specialty lines across eight pages, accepted the scheduled-admission date range, and verified Bed Availability help, selection and empty results. Populated bed, admission, lodger and provider cases await eligible fixtures. Existing inpatient reports passed their regression checks. |
| Engineering | Print All Building Data and Null Equipment List. | TOU verified building-name filters, report help, empty results, and the equipment report's confirmation and cancel input. When equipment exists and the Y2K log is restricted, confirmation does not use that log. Populated building and equipment results await eligible fixtures. |

The audit tool [Measure-VistaCoreCoverage.ps1](../tools/Measure-VistaCoreCoverage.ps1) joins the installed option tree to the local coverage list. It checks the installed Kernel rules for two approved test roles and returns representative authorized menu paths by branch. Use the coverage list for option status and the live audit to verify navigation and role restrictions.

The x86 Release build includes 18 newly wired choices, 13 of them in Core Applications. The local coverage list now reconciles all 10,420 installed option definitions. The two test roles still have 2,507 unmapped reachable Core actions and 2,959 unmapped reachable options across their menu trees.

All 39 automated Kernel menu checks and 12 report and MailMan checks passed. The Link Edit regression exercises both installed menu paths, the different local synonyms, caret lookup, and blank Enter. TOU separately verified report and lookup inputs, authorization, results, and paging. An authenticated desktop test of the new release still needs a sign-in.
## Work to complete

1. Reconcile the entire installed Core Applications tree with the local coverage inventory, including repeated routes and deeper menus.
2. Match each reachable option to its installed Kernel and FileMan behavior. Record the expected inputs, help, output, and any add, edit, or confirmation step.
3. Implement the remaining Core workflows in the signed-in desktop. Keep option and file authorization in VistA and reuse the desktop controls where they fit.
4. Verify each implemented path with menu and caret navigation, relevant keyboard input, output or saved data as applicable, and return focus. Record missing test fixtures and outstanding steps with the affected option.
5. Continue through the remaining primary, secondary, and common menu trees. Keep the inventory and this log current as coverage changes.


The next inspected read-only Core options are Dietetics Recipe Analysis Status (FHREC13), Dental Type of Service (DENTTYPE), and Pharmacy VA Print Name Report (PSNVAPRINT). The installed Dietetics file has 501 recipes for a populated comparison. The Dental and Pharmacy cases need appropriate fixture records to verify populated output.

HL7 Application and Logical Link editing remains open. The next approval applies to saving the Description field of existing logical links in the TOU test system. Later edit work also needs to reproduce installed validation and active-link behavior for communication settings.

## December 15 native program launch

The conversion target is execution of the installed program after an authorized menu selection. Verification now records the installed entry point, program input, and displayed output.

Inpatients Needing Dental Exam Report (DENTEXM RPT, synonym 3) now calls installed DENTPEX report entries through the signed-in Broker session and shows their output in the desktop. TOU has no configured Dental Site Parameter records. A direct TOU check ran the original program's missing-station branch and captured both native lines. Synthetic column layout, original-device restoration, scratch cleanup, rejected input and cursor, and Limited role denial passed. The populated result needs appropriate test data and an authenticated app test. Patient visibility rules apply, and the screen uses the last four digits of an identifier.

Before the Dental Type of Service Report work, the inventory listed 2,958 reachable unmapped choices, including 2,506 Core actions.

## Native C# workflow standard

The desktop uses a single RPC Broker sign-in. C# forms handle input, help, navigation, and results. Kernel controls option access. FileMan and the installed package routines supply validation, data, and report behavior through scoped Broker procedures. Embedded terminal use is prohibited for the desktop conversion.

The experimental console was rolled back. The two TOU entries returned to their prior state. The terminal request RPC is inactive, its original literal width is 80, and the handoff option is out of order. The archived ZVCTERM routine was restored and compiled from the verified pre-experiment backup.

The Dental Type of Service Report is the first workflow under the clarified standard. The installed option runs TOS^DENTP1 and prompts for an output device. The C# workflow selects screen output and uses the existing signed-in Broker session. The report reads the Dental Type of Service reference file, FileMan #220.3. This option is distinct from the earlier Inpatients Needing Dental Exam Report. The original report uses FileMan entry limits 1 through 99 and displays Number, Name, CTV, and $VALUE.

The x86 WinForms test used the actual menu and report controls with a simulated response. It verified partial option lookup, Enter, help, paging, result text, and Esc restoring focus to the menu. The current TOU Dental Type of Service file has no entries in the report range. The original FileMan report was checked against that empty file. Populated TOU output requires authorized catalog fixtures.

The adapter uses the installed FileMan sort and field retrieval APIs to reproduce the report for the C# view. TOU verified the report heading and empty result, and the RPC rejected an unauthenticated request. An authenticated desktop test and comparison against populated records are pending.

See [Install the VistA menu browsing interface](../tools/Install-VistaMenu.md) to reproduce the changes on another TOU test installation.

## December 15 Dental package deployment

The Dental inventory covers 57 installed options, including 10 menus and 47 program entries. Sixteen program entries are reachable in the broader test role. Each now opens a native desktop workflow. The 31 other program entries remain subject to Kernel restrictions or retired menu paths.

Eight reports and three reference editors were deployed as one release. Type of Service Report was verified in a live Broker session. Enter displayed the expected empty report, the question-mark prompt displayed help, and Esc returned focus to the Dental Reports option box. The compiled package report bindings and editor definitions matched the installed TOU options and FileMan definitions. The report and edit RPCs denied unsigned access. The populated report and editor save checks are pending.

The follow-up release adds CPM Appointment Entry and Treatment Re-release. CPM uses the authorized patient and active Dental provider lookups and the installed FileMan rules for the appointment multiple. It uses explicit Save, preserves the stored plan number and the procedure counts and providers, sets the generated date on save, and displays the Rx reminder when applicable.

Treatment Re-release previews an individual record or an exact release-date group. The confirmed operation returns the selection to pending through FileMan after permission, record, and snapshot checks. The routine verifies the release and pending indexes before committing. The original optional in-place treatment editor remains outstanding. It uses provider-specific templates and native validations that can change links and indexes.

Both final routines compiled in TOU, denied unsigned writes, and were deployed through the existing Broker workspace. The 42 Kernel menu tests, 12 MailMan tests, and 21 isolated form assertions passed. TOU has no Dental patients, providers, treatment rows, or site records for populated appointment save and re-release verification. No application data was changed during these deployment checks.

Use the [Dental option coverage guide](Dental%20Option%20Coverage.md) for the option-level status and the [installation guide](../tools/Install-VistaMenu.md) to reproduce the deployment on another machine.

## Live CPM and Treatment Re-release checks

Both menu choices opened native C# forms in the same authenticated desktop session. CPM Appointment Entry opened with focus in the patient lookup. Blank Enter displayed appointment help. An unavailable test record received the expected response and Save stayed disabled. Esc restored focus to the Dental option box.

Treatment Re-release opened with focus in the Dental station field. Blank Enter displayed the installed missing-station message and the re-release action stayed disabled. Help explained selecting a treatment record or exact release date and reviewing the preview. Esc restored focus to the Program Management option box.

The live checks exercised the available paths in TOU. The test database has no Dental sites, providers, or treatments to verify a populated save or re-release. Use authorized fixtures to verify those transitions before recording populated parity.

The second live check confirmed that CPM returned no matching active Dental provider and that preview Enter returned the installed missing-station message. Neither form enabled its write action. Esc restored focus to the corresponding menu field.

## Optional native treatment editor

The updated x86 desktop and scoped Broker RPC were deployed. The optional editor opens after previewing an individual released treatment. It uses the 41 fields in the installed Endodontics, Oral Surgery, Periodontics, and General Dentistry templates, in the order selected by provider type. FileMan permissions govern the displayed and editable values. Save checks the record and release snapshot, applies the installed field rules in a transaction, and verifies the indexes. After Save, the desktop refreshes the preview so the user can confirm re-release separately.

The editor uses the same authenticated Broker session. It accepts authorized existing Dental patients and the installed GROUP selection. It records the Change/Delete indicator as a field. Validation errors keep the treatment open for correction.

Verification included 42 Kernel and 12 MailMan/report checks, 30 isolated WinForms editor checks, and 20 read-only TOU rule and template checks. In the deployed release, the signed-in re-release form displayed Edit treatment and Enable re-release. Both stayed disabled after TOU returned the missing-station message. Esc restored focus to the Program Management option box. TOU has no treatment records for a populated editor save or re-release test.

## Synthetic Dental fixtures and Broker verification

Verified pre-change project and scoped TOU ZIPs on H before creating fixture records. The synthetic patient has the FileMan Test Patient indicator. The linked New Person record has no sign-in credentials, keys, or menus. FileMan linked the patient to the Dental Patient file and the provider to the Dental Provider file. The fixture station has VADATS transmission disabled.

Independent file and index checks confirmed that the synthetic Dental Patient began with zero appointment plans. The Dental Treatment began with an extraoral X-ray count of 1. The released index was present and both pending indexes were absent. The normal test-patient registration created a local demographics change-log entry. The installed extract excludes test patients, and the fixture audit found no outbound message.

The verified desktop is a native x86 C# WinForms application targeting .NET Framework 4.8. The deployed assembly contains the Dental form classes and Broker session class. Its Broker configuration connects to 127.0.0.1 port 9200 and opens the existing VistA workspace. The three active Dental RPCs connect that session to FileMan in the TOU namespace on InterSystems Caché 2017.2.2.

## December 15 populated Dental checks

The native CPM Appointment Entry and Treatment Re-release forms were exercised with one authenticated RPC Broker session against the synthetic TOU Dental fixtures. The session ended before a second CPM save. The Kernel log recorded sign-out and did not identify the cause. No additional Broker sign-in was used.

| Workflow | Observed result | Remaining live check |
| --- | --- | --- |
| CPM Appointment Entry | Selected the synthetic patient, opened New plan, and entered a plan number, Rx flag, appointment count, and active provider. Save reached TOU and failed on an empty subscript in the new-plan branch. Independent FileMan checks confirmed no plan or orphan record. | The new-plan guard compiled in TOU. Save once in a signed-in desktop session and verify the filed plan, Rx flag, count, and provider. |
| Optional treatment editor | Saved the extraoral X-ray count from 1 to 2. Independent FileMan readback confirmed the change and verified that release information and indexes were preserved immediately after Save. | The populated editor save is verified. |
| Treatment Re-release | Confirmed Enable for the same synthetic record. FileMan cleared both release fields, removed the released index, and restored the pending indexes. The saved X-ray count and reporting indexes persisted. FileMan left a caret-only release node, which installed Dental routines still detect as released. | The compiled correction removes the empty release node within the locked FileMan transaction and rejects unexpected node content. Local-only cases checked absent, empty, caret-only, populated, and nested values. A fresh released fixture and confirmed Enable are needed to verify physical node removal in a live session. |

The original CPM error caused delayed Broker replies in the affected session. Independent TOU reads were used to establish which writes persisted. The reply handling itself remains unresolved.

The native CPM Designer now aligns the patient and plan number fields, aligns the plan record and Rx fields, and gives the seven procedure rows and column headers more room. The x86 build verified field coordinates, row heights, grid fit, and automatic sizing of the re-release prompt. The verified executable was installed on E: after backing up the previous executable to a ZIP on H:.

To reproduce this revision on another TOU test installation, load and compile the scoped ZVCDCPM and ZVCDRLS routines, then build and deploy the x86 client using the [installation guide](../tools/Install-VistaMenu.md). Use the [Dental option coverage guide](Dental%20Option%20Coverage.md) and the E: option inventory for live verification status.

## December 15 completed Dental retest

Both tests passed in one authenticated RPC Broker session. A verified pre-change ZIP on H: contains the two synthetic records and coverage documentation.

- **CPM Appointment Entry.** The first retry returned a FileMan save error and left no appointment plan. A rolled-back diagnostic showed that the FileMan add succeeded, but changed ObjectScript's $TEST value and allowed the following ELSE to attempt an existing-plan update. The corrected ZVCDCPM routine tests the add and update conditions explicitly. After compiling it in TOU, the native form saved the plan and displayed the prescription reminder. Independent FileMan readback confirmed one plan with today's generated date, Rx Needed set to Yes, one prophylaxis appointment, the selected active provider, and one plan-number index entry.
- **Treatment Re-release.** FileMan restored the prior release fields for the same synthetic fixture under a record lock. The native form previewed and enabled that one record. Independent TOU readback confirmed that both release fields were clear, the physical release node and released index were absent, the pending and reporting indexes were intact, and the earlier treatment edit persisted.

Load and compile the current ZVCDCPM and ZVCDRLS sources when reproducing the tests on another TOU installation. The existing x86 desktop build uses the corrected routines through the same Broker RPCs.
