using System;
using System.Globalization;
using System.IO;
using System.Threading;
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
            int timeout;
            if (args.Length == 2 && args[0] == "--broker-worker"
                && int.TryParse(args[1], NumberStyles.None, CultureInfo.InvariantCulture, out timeout)
                && timeout >= 100 && timeout <= PatientLookupForm.MaximumLookupTimeoutMilliseconds)
                return RunBrokerWorker(timeout);
            if (args.Length != 0)
                return 2;

            bool firstWindow;
            using (var instance = new Mutex(true, @"Local\TouPatientPilot.UserInterface", out firstWindow))
            {
                if (!firstWindow)
                    return 2;
                try
                {
                    Application.EnableVisualStyles();
                    Application.SetCompatibleTextRenderingDefault(false);
                    Application.Run(new PatientLookupForm());
                    return 0;
                }
                finally { instance.ReleaseMutex(); }
            }
        }

        private static int RunBrokerWorker(int timeout)
        {
            bool firstOperation;
            using (var operation = new Mutex(true, @"Local\TouPatientPilot.BrokerOperation", out firstOperation))
            {
                if (!firstOperation)
                {
                    Console.WriteLine("RESULT|Busy|");
                    return 0;
                }
                // This deadline also bounds an orphaned worker if its UI process exits unexpectedly.
                using (var watchdog = new System.Threading.Timer(
                    state => Environment.Exit(PatientLookupForm.WorkerDeadlineExitCode), null, timeout, Timeout.Infinite))
                {
                    try
                    {
                        var result = VistaBroker.FindPatient("SMITH,DANIEL TEST",
                            () => Console.WriteLine("CONNECTED"));
                        Console.WriteLine("RESULT|" + result.State + "|" + result.PatientId);
                        return 0;
                    }
                    catch (Exception)
                    {
                        Console.WriteLine("RESULT|WorkerFailed|");
                        return 1;
                    }
                    finally { operation.ReleaseMutex(); }
                }
            }
        }

        private static int TestParser()
        {
            const string target = "PILOT,SAMPLE";
            var result = VistaBroker.Parse("91^PILOT,SAMPLE^^^^PILOT,SAMPLE\r\n92^PILOT,SAMPLE JR^^^^PILOT,SAMPLE JR", target);
            var missing = VistaBroker.Parse("92^PILOT,SAMPLE JR^^^^PILOT,SAMPLE JR", target);
            var duplicate = VistaBroker.Parse("91^PILOT,SAMPLE^^^^PILOT,SAMPLE\n94^PILOT,SAMPLE^^^^PILOT,SAMPLE", target);
            var empty = VistaBroker.Parse("", target);
            var whitespace = VistaBroker.Parse(" \t\r\n", target);
            var invalid = VistaBroker.Parse("text that is not a patient row", target);
            var staleName = VistaBroker.Parse("91^PILOT,SAMPLE^^^^PILOT,DIFFERENT", target);
            bool passed = result.State == LookupState.Found && result.PatientId == "91"
                && missing.State == LookupState.NoMatch && empty.State == LookupState.UnexpectedResponse
                && whitespace.State == LookupState.UnexpectedResponse
                && duplicate.State == LookupState.MultipleMatches
                && invalid.State == LookupState.UnexpectedResponse
                && staleName.State == LookupState.UnexpectedResponse;
            File.WriteAllText(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "parser-test.log"),
                passed ? "PASS: exact, no match, duplicate, empty, whitespace, malformed, and inconsistent name." : "FAIL");
            return passed ? 0 : 1;
        }
    }
}
