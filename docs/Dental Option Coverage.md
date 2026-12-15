# Dental option coverage

Last updated December 15, 2026

This inventory covers the installed Dental package in TOU. The native desktop uses one RPC Broker sign-in and C# forms for program prompts, input, help, and output. Kernel authorizes menu access. Embedded terminals are prohibited.

The [Dental option coverage export](../export/VistA-dental-option-coverage.csv) lists every installed formal option beginning with `DENT`. It records the option IEN, installed entry point, menu paths, both test-role access results, and desktop verification status. Edge paths in the manager branch start at Core Applications. Edge paths in the user branch start at its separately assigned Dental menu. Synonyms are shown beside each menu label. The original [option inventory](../export/VistA-option-coverage.csv) continues to track the entire installation.

The Core Applications menu exposes Dental through synonym `DENT`. Its Dental Manager branch and the separate Dental User branch share several leaves. The package audit found 57 unique options and included every branch child. The installed option catalog had no option with a different prefix that dispatched an entry in a `DENT` routine.

## Baseline before the Dental package conversion

| Installed kind | Reachable in the broader test role | Out of order | Kernel access denied | Total |
| --- | ---: | ---: | ---: | ---: |
| Menu | 6 | 2 | 2 | 10 |
| Run routine | 16 | 29 | 2 | 47 |
| Total | 22 | 31 | 4 | 57 |

The limited test role cannot enter the installed Dental branches. The 31 out-of-order records carry the installed message `DAS turned off`. Two other routines sit below retired release menus. The service tape and temporary global delete options have no installed parent edge and are both out of order. The Review/Release Service Reports menu also has an entry action requiring the `XMQ-DAS` key. These settings come from the installed Kernel catalog.

Patient Inquiry, Inpatients Needing Dental Exam Report, and Type of Service Report had native desktop bindings at this baseline. The other 13 reachable routines consisted of eight reports and five workflows that create, edit, or release records.

## Authenticated Type of Service Report check

In the signed-in native desktop, blank Enter displayed the installed Dental Type of Service heading, Number, Name, CTV, and $VALUE columns, and the expected empty result. The question mark displayed help. Esc returned to Dental Reports and put focus in the menu option field. The check used the same Broker session throughout. Populated results await Dental Type of Service records in TOU.

## Current native Dental batch

The eight report workflows and three Program Management editors are published in the native x86 Release. They use the existing signed-in Broker session and scoped TOU adapters. The report mappings match the installed menu and routine definitions. The editor mappings match the installed FileMan fields. TOU verified both scoped Broker procedure links and denial of all eleven unsigned requests. Authenticated tests of the new report screens and populated report comparisons remain pending. Populated editor tests also need authorized fixture records and verification of FileMan saves.

The Individual Sittings and Sittings by Provider adapters check patient visibility and limit displayed patient identifiers to the last four digits. Populated comparisons will check those rows alongside the original report totals.

## Appointment entry and treatment re-release

The native x86 Release includes Appointment Entry, treatment re-release, and the optional individual treatment line editor. TOU verified all three Broker workspace links and denied unsigned requests. The navigation regression verifies the installed synonyms, menu choices, and caret lookup for both workflows. It also verifies denial when the option is out of order or its installed type changes. Treatment re-release keeps the exact installed formal name with its trailing space.

Appointment entry uses authorized patient lookup and the DENTCPMEDT data structure, including Dental Patient field 51 and the appointment subfile #220.03. FileMan files changes to a selected or new appointment plan. The form includes the seven procedure count and provider pairs and the prescription reminder. Checking an actual save and comparing populated plans with the installed workflow requires suitable test records.

Treatment re-release provides a review of the released records that match a Dental station and a selected record or release day. A release day uses YYYY-MM-DD. Preview is followed by a separate confirmation. The adapter clears the FileMan release fields and checks the released and pending indexes within the same transaction. Stock Dental also requires the release node itself to be absent. The native line editor is available from an individual preview and uses the four installed 41-field template orders for Endodontics, Oral Surgery, Periodontics, and General Dentistry. Field access and validation follow FileMan. The editor can link an authorized existing Dental Patient or GROUP and shows the installed treatment warnings for confirmation. A missing patient category remains a validation error and leaves deletion to its separately controlled Kernel option. Successful edits retain the released state and refresh the re-release preview. The initial authenticated checks ran before TOU had a Dental site or released treatment fixture.

The out-of-order and ancestor restrictions shown above still apply to the retired workflows. All 42 Kernel navigation and 12 MailMan and report tests passed. An isolated test using the actual WinForms controls and simulated responses passed 21 checks, including preview invalidation, unauthorized new-plan rejection, and the prescription reminder. Authenticated CPM caret lookup opened the patient field with focus. Blank Enter displayed help. An unavailable patient left Save disabled. Provider lookup displayed the expected empty result, and Esc returned focus to the Dental option field. Authenticated re-release opened with station focus. Blank Enter and a single-record preview displayed the installed missing-station result and kept confirmation disabled. Help displayed, and Esc returned focus to the Program Management option field. The optional editor passed 30 isolated WinForms checks and 20 synthetic TOU rule and access checks. Authenticated testing covered the empty configuration paths. The populated appointment creation check appears below.

## Synthetic fixture verification

The checked desktop build uses x86 Windows Forms on .NET Framework 4.8. It opens the VistA workspace with one RPC Broker session. The Dental checks use the TOU namespace. All seven Dental RPCs are active and linked to the existing workspace. [Installation guide](../tools/Install-VistaMenu.md)

The approved synthetic Dental fixtures were checked through FileMan before exercising the signed-in workflows. They include a test Dental station with VADATS disabled, one active Dental provider, and a Dental Patient linked to a synthetic Patient entry. The patient had an empty appointment plan list before testing.

The released treatment fixture has one extraoral x-ray entry. FileMan and direct index checks confirmed the release fields were populated, the released and reporting indexes were present, and the pending indexes were absent. In one signed-in Broker session, the operator opened the released synthetic treatment, changed the extraoral x-ray count from 1 to 2, and saved. The saved edit preserved its release fields. The operator then chose Enable re-release and confirmed the selection. Independent FileMan readback verified the count remained 2 and both release fields were empty. The released index AG was removed. Pending indexes A and AC were restored, and reporting indexes A1, AC1, B, C, D, and E were preserved. A direct check also found that FileMan left a caret-only .1 node. Stock Dental tests whether this node exists. The corrected routine compiled in TOU and removes only an empty release node before committing. For a second test, the original release fields on the synthetic record were restored through FileMan. The operator previewed and confirmed Enable through the same signed-in Broker session. Independent readback confirmed the physical .1 node and released index AG were absent, both FileMan release fields were blank, and pending A and AC and reporting A1 and AC1 were present. The saved extraoral x-ray count remained 2. The individual synthetic record now satisfies the stock pending treatment check.

The first native CPM Save tried to read the plan before FileMan assigned a record number. A guard corrected that read. The next attempt rolled back when the add operation flowed into the existing-plan filing branch. Separate add and edit conditions corrected that behavior. The native retry saved one synthetic plan in the existing Broker session and displayed the prescription reminder. Independent FileMan readback verified the generated date, Rx needed, prophylaxis count, active provider, and a unique appointment index. Native reopen and editing an existing plan remain pending.

## Report workflows

| Installed option | Native workflow to verify |
| --- | --- |
| `DENT SIT/VIS RPT` | Station, date range, released-only choice, and totals by patient category |
| `DENTADM RPT` | Station and Class I-VI monthly record |
| `DENTFEE RPT` | Station and Fee Basis monthly record |
| `DENTTREATCLINIC RPT` | Station, dates, release status, and clinic summary |
| `DENTTREATPROV RPT` | Station, dates, provider range, release status, and provider summary |
| `DENTTREATSIT RPT` | Station, dates, and authorized individual sitting details |
| `DENTTREATSITPROV RPT` | Station, dates, provider, and authorized individual sitting details |
| `DENTCPM PRINT` | Dental Patient selection, an existing appointment, and scheduling aid screen output |

The two individual sitting reports contain full patient identifiers in the original TOU output code. Verify patient visibility and identifier handling in the native display before recording populated parity. The audit found no Dental Sites, Dental Patients, treatment records, monthly Class I-VI records, monthly Fee Basis records, Type of Service records, or providers in the installed test database. Empty and missing-setup paths can be verified with the current installation. Populated report verification requires suitable authorized test fixtures.

## Editing and release workflows

| Installed option | Native workflow to verify |
| --- | --- |
| `DENTCPM ENTER` | Create or select a Dental Patient entry, then edit appointments through the installed `DENTCPMEDT` rules |
| `DENTPROV EDIT` | Add or select a Dental Provider, then edit the provider number and status |
| `DENTSERVICE EDIT` | Select an existing Type of Service, then edit its name, CTV, and dollar value |
| `DENTSITE EDIT` | Add or select a station and division, then edit its card reader device and VADATS setting |
| `DENTTREATM RE-RELEASE ` | Select a station and released treatment, then change the release state with its associated index maintenance |

FileMan owns field validation and filing. Each save also needs to preserve the installed lookup rules, record locking, and any associated indexes. Record keyboard, validation, confirmation, and persisted values independently of menu reachability. The re-release option has a trailing space in its formal name in the installed catalog.
