# VistA Conversion

Experimental software. This is an early C# Windows Forms pilot, not a production application.

The project replaces selected VistA user interfaces through the existing RPC Broker while retaining Caché and the existing server-side rules. The preserved pilot targets .NET Framework 4.8 and x86. Its form layout is stored in PatientLookupForm.Designer.cs for editing in the Windows Forms Designer.

## Current baseline

Earlier live date conversion and exact synthetic-patient lookup succeeded in the original pilot. The development copy now builds successfully as x86 Release with zero warnings and errors. Seven parser checks and fifteen offline supervision scenarios passed on December 7, 2026. A supervised live lookup through the updated worker returned the expected synthetic patient and ID. The form stayed responsive through sign-in and showed the result after the worker exited. No established Broker connection remained for the test processes.

The form runs each native Broker operation in a separate x86 process. A designer-managed timer polls progress while the form remains responsive. Cancel, form close, a 600-second total deadline, and an 18-second deadline after successful sign-in stop only the owned worker. The two deadlines are editable as LookupTimeoutMilliseconds and ConnectedTimeoutMilliseconds in the form Properties panel; the polling interval is editable on lookupTimer. A result is displayed only after the worker exits and its output completes. Process-wide guards prevent duplicate application windows and concurrent Broker operations. The worker also has its own total deadline if its parent exits unexpectedly. No operation or authentication is retried automatically.

## Local setup

Open src/PatientPilot/PatientPilot.csproj in a compatible Windows Forms IDE with the .NET Framework 4.8 development tools. The project uses x86 and expects a separately supplied Bapi32.dll beside the project file; it copies that dependency beside the executable when built. The original project currently writes build output under src/PatientPilot/bin, which Git ignores. The root bin directory is reserved for project outputs as development proceeds.

The locally verified DLL has SHA-256:

BE4EDCEE66629E07E28C9E8FBCFA71EE8172F567C07E620B19598421F3E892C4

The DLL is not included in Git. Redistribution terms have not been reviewed. Credentials must be entered locally through the Broker sign-in dialog, never committed or placed in chat or logs.

## Project organization

- src/PatientPilot: preserved C# project, form, and Broker adapter.
- tests: offline supervision test project, using the same form and Broker parser source with synthetic worker processes. The original parser self-test remains in Program.cs.
- bin and dcu: standard project output directories; dcu is unused by this C# project.
- docs/guides, docs/pdf, and help: reserved for requested guides and help.
- export and samples: local evidence and approved synthetic samples.
- images and icons, source distributions, and tools: reserved for project assets and utilities.

For this project, development is on E: and pre-change ZIP backups are on H:. Allow H: up to 60 seconds to wake up. Local evidence and the historical handoff are excluded from Git. The historical handoff is reference material; subsequent owner instructions govern permissions and project locations.

Git tracks source and project structure. Both public and private GitHub repositories back up the same reviewed source history. Vendor binaries, credentials, database files, generated outputs, and lookup evidence must remain outside that history.

## Validation and remaining live checks

Run the built pilot with --self-test to execute only its parser checks. Empty or whitespace-only responses are treated as unexpected responses, not evidence of an absent patient.

Build tests/LookupSupervisionTests.csproj as x86 Release and run its executable for offline form supervision checks. Its output deliberately excludes Bapi32.dll. It checks successful and absent results, incomplete sign-in, failure to open the CPRS context, unusable RPC data, malformed output, worker failure, an empty worker response, total and post-sign-in deadlines, the worker watchdog exit, a result sent immediately before worker exit, a result followed by a stalled worker, Cancel, close, UI message processing while busy, and rejection of repeated starts. Test evidence stays local and is excluded from Git.

Ordinary pilot startup opens the form without starting a lookup. The former --lookup auto-start switch has been removed; unknown arguments exit without connecting. The internal --broker-worker mode performs only the fixed synthetic lookup and is supervised by the form during ordinary use.

The operator confirmed that the pilot result matched the legacy Patient Inquiry screen. On December 7, 2026, closing the native sign-in through Cancel left the patient ID blank, restored the form, and released the worker and connection. A separate dummy-account test opened the CPRS context and returned the same approved fixture. An actual context denial remains unverified. It needs a pre-existing TOU test identity that can sign in through the Broker and lacks effective access to the CPRS chart.

The pilot reports whether the connection was confirmed, whether the context opened, and whether it received a usable result. A false context return can have several causes. The pinned Patch 73 wrapper does not return a structured failure code from the RPC call. See the [VA Broker Developer's Guide](https://www.va.gov/vdl/documents/Infrastructure/Remote_Proc_Call_Broker_%28RPC%29/xwb_1_1_dg_r.pdf#page=269) and the [Patch 73 source archive](https://foia-vista.worldvista.org/Patches_By_Application/XWB-RPC%20BROKER/XWB_1_1_P73_scrubbed.zip).

## Candidate read-only workflow

Static inspection confirmed that the installed TOU context includes ORQQAL LIST. It calls LIST^ORQQAL with one literal patient DFN and returns an array. The installed routine distinguishes an unassessed patient, a patient with no known allergies, and a fallback with no rows. Keep those outcomes separate from an empty or unusable response. Data rows contain the reaction record ID, reactant, severity, and optional signs.

Before enabling this workflow, compare an approved synthetic fixture against the legacy CPRS Allergies and Adverse Reactions view, including the assessment wording. The allergies RPC has not been exercised through the C# client.
