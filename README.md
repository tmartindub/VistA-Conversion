# VistA Conversion

Experimental software. This is an early C# Windows Forms pilot, not a production application.

The project replaces selected VistA user interfaces through the existing RPC Broker while retaining Caché and the existing server-side rules. The preserved pilot targets .NET Framework 4.8 and x86. Its form layout is stored in PatientLookupForm.Designer.cs for editing in the Windows Forms Designer.

## Current baseline

The initial repository preserves the previously tested pilot source without program changes. Earlier live date conversion and exact synthetic-patient lookup succeeded. The new development copy has been checked against the original files but has not been rebuilt or tested live during setup.

The current pilot makes synchronous native Broker calls. Responsiveness, process supervision, deadlines, and cancellation still require work before further interactive testing. Do not launch an unguarded live lookup as a routine verification step.

## Local setup

Open src/PatientPilot/PatientPilot.csproj in a compatible Windows Forms IDE with the .NET Framework 4.8 development tools. The project uses x86 and expects a separately supplied Bapi32.dll beside the project file; it copies that dependency beside the executable when built. The original project currently writes build output under src/PatientPilot/bin, which Git ignores. The root bin directory is reserved for project outputs as development proceeds.

The locally verified DLL has SHA-256:

BE4EDCEE66629E07E28C9E8FBCFA71EE8172F567C07E620B19598421F3E892C4

The DLL is not included in Git. Redistribution terms have not been reviewed. Credentials must be entered locally through the Broker sign-in dialog, never committed or placed in chat or logs.

## Project organization

- src/PatientPilot: preserved C# project, form, and Broker adapter.
- tests: reserved for future approved tests; the existing parser self-test remains in Program.cs.
- bin and dcu: standard project output directories; dcu is unused by this C# project.
- docs/guides, docs/pdf, and help: reserved for requested guides and help.
- export and samples: local evidence and approved synthetic samples.
- images and icons, source distributions, and tools: reserved for project assets and utilities.

For this project, development is on E: and pre-change ZIP backups are on H:. Allow H: up to 60 seconds to wake up. Local evidence and the historical handoff are excluded from Git. The historical handoff is reference material; subsequent owner instructions govern permissions and project locations.

Git tracks source and project structure. Both public and private GitHub repositories back up the same reviewed source history. Vendor binaries, credentials, database files, generated outputs, and lookup evidence must remain outside that history.
