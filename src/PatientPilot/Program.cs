using System;
using System.IO;
using System.Windows.Forms;

namespace TouPatientPilot
{
    internal static class Program
    {
        [STAThread]
        private static int Main(string[] args)
        {
            if (args.Length == 1 && args[0] == "--self-test")
                return TestParser();

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new PatientLookupForm(args.Length == 1 && args[0] == "--lookup"));
            return 0;
        }

        private static int TestParser()
        {
            const string target = "PILOT,SAMPLE";
            var result = VistaBroker.Parse("91^PILOT,SAMPLE^^^^PILOT,SAMPLE\r\n92^PILOT,SAMPLE JR^^^^PILOT,SAMPLE JR", target);
            var missing = VistaBroker.Parse("92^PILOT,SAMPLE JR^^^^PILOT,SAMPLE JR", target);
            var duplicate = VistaBroker.Parse("91^PILOT,SAMPLE^^^^PILOT,SAMPLE\n94^PILOT,SAMPLE^^^^PILOT,SAMPLE", target);
            var empty = VistaBroker.Parse("", target);
            var invalid = VistaBroker.Parse("text that is not a patient row", target);
            var staleName = VistaBroker.Parse("91^PILOT,SAMPLE^^^^PILOT,DIFFERENT", target);
            bool passed = result.State == LookupState.Found && result.PatientId == "91"
                && missing.State == LookupState.NoMatch && empty.State == LookupState.NoMatch
                && duplicate.State == LookupState.MultipleMatches
                && invalid.State == LookupState.UnexpectedResponse
                && staleName.State == LookupState.UnexpectedResponse;
            File.WriteAllText(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "parser-test.log"),
                passed ? "PASS: exact, no match, duplicate, empty, malformed, and inconsistent name." : "FAIL");
            return passed ? 0 : 1;
        }
    }
}
