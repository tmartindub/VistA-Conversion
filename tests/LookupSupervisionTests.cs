using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Reflection;
using System.Threading;
using System.Windows.Forms;

namespace TouPatientPilot
{
    internal static class LookupSupervisionTests
    {
        private static readonly List<string> Results = new List<string>();

        [STAThread]
        private static int Main(string[] args)
        {
            // These fixtures never call VistaBroker or load Bapi32.dll.
            if (args.Length == 3 && args[0] == "--offline-worker")
                return RunFixture(args[1]);
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            try
            {
                CheckCase("found", "One exact match.", "91");
                CheckCase("immediate-result", "One exact match.", "91");
                CheckCase("absent", "No exact match.", "");
                CheckCase("sign-in-incomplete", "Sign-in was not completed.", "");
                CheckCase("context-not-opened", "VistA could not open the CPRS lookup context.", "");
                CheckCase("unexpected-rpc-response", "The Broker returned an unexpected response.", "");
                CheckCase("malformed", "The Broker returned an unexpected response.", "");
                CheckCase("crash", "The lookup worker did not complete.", "");
                CheckCase("empty", "The lookup worker did not complete.", "");
                CheckCase("stall", "The lookup timed out. The test worker was stopped.", "");
                CheckCase("watchdog-exit", "The lookup timed out. The test worker was stopped.", "");
                CheckCase("connected-stall", "The lookup timed out. The test worker was stopped.", "");
                CheckCase("result-stall", "The lookup timed out. The test worker was stopped.", "");
                CheckCase("cancel", "Lookup cancelled.", "");
                CheckCase("close", "Lookup cancelled.", "");
                Results.Add("PASS: all offline supervision checks; no Broker DLL is included in the test output.");
                return 0;
            }
            catch (Exception error)
            {
                Results.Add("FAIL: " + error.Message);
                return 1;
            }
            finally
            {
                File.WriteAllLines(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "supervision-test.log"), Results);
            }
        }

        private static int RunFixture(string scenario)
        {
            if (scenario == "crash")
                return 7;
            if (scenario == "empty")
                return 0;
            if (scenario == "immediate-result")
            {
                Console.WriteLine("CONNECTED");
                Console.WriteLine("RESULT|Found|91");
                return 0;
            }
            if (scenario == "watchdog-exit")
                return 124;
            if (scenario == "connected-stall")
                Console.WriteLine("CONNECTED");
            if (scenario == "result-stall")
                Console.WriteLine("RESULT|Found|91");
            if (scenario == "stall" || scenario == "connected-stall" || scenario == "result-stall"
                || scenario == "cancel" || scenario == "close")
                Thread.Sleep(Timeout.Infinite);
            Thread.Sleep(150);
            if (scenario == "found")
                Console.WriteLine("RESULT|Found|91");
            if (scenario == "absent")
                Console.WriteLine("RESULT|NoMatch|");
            if (scenario == "sign-in-incomplete")
                Console.WriteLine("RESULT|NotConnected|");
            if (scenario == "context-not-opened" || scenario == "unexpected-rpc-response")
            {
                Console.WriteLine("CONNECTED");
                Console.WriteLine(scenario == "context-not-opened"
                    ? "RESULT|ContextNotOpened|" : "RESULT|UnexpectedResponse|");
            }
            if (scenario == "malformed")
                Console.WriteLine("RESULT|Found|not-an-id");
            return 0;
        }

        private static T Field<T>(PatientLookupForm form, string name)
        {
            return (T)typeof(PatientLookupForm).GetField(name, BindingFlags.Instance | BindingFlags.NonPublic).GetValue(form);
        }

        private static void CheckCase(string scenario, string expectedStatus, string expectedId)
        {
            using (var form = new PatientLookupForm())
            using (var pulse = new System.Windows.Forms.Timer())
            {
                form.WorkerArguments = "--offline-worker " + scenario;
                form.LookupTimeoutMilliseconds = 2000;
                form.ConnectedTimeoutMilliseconds = 400;
                var clock = Stopwatch.StartNew();
                int heartbeat = 0;
                int workerPid = 0;
                bool completed = false;
                bool closeSent = false;
                string failure = null;
                var lookup = Field<Button>(form, "lookupButton");
                var cancel = Field<Button>(form, "cancelButton");
                var status = Field<Label>(form, "statusLabel");
                var patientId = Field<TextBox>(form, "patientIdTextBox");
                pulse.Interval = 25;
                form.Shown += (sender, eventArgs) =>
                {
                    lookup.PerformClick();
                    var worker = Field<Process>(form, "lookupWorker");
                    if (worker == null)
                    {
                        failure = "Worker did not start";
                        form.Close();
                        return;
                    }
                    workerPid = worker.Id;
                    // Exercise the handler guard as well as the disabled button.
                    typeof(PatientLookupForm).GetMethod("LookupButton_Click",
                        BindingFlags.Instance | BindingFlags.NonPublic).Invoke(form, new object[] { lookup, EventArgs.Empty });
                    if (Field<Process>(form, "lookupWorker").Id != workerPid || lookup.Enabled)
                        failure = "Repeated click started another worker";
                    pulse.Start();
                };
                form.FormClosed += (sender, eventArgs) =>
                {
                    pulse.Stop();
                    if (scenario == "close" && closeSent && Field<Process>(form, "lookupWorker") == null)
                    {
                        completed = status.Text == expectedStatus && patientId.Text == expectedId;
                        if (!completed)
                            failure = "Close did not finish cancellation";
                    }
                };
                pulse.Tick += (sender, eventArgs) =>
                {
                    heartbeat++;
                    if (clock.ElapsedMilliseconds > 7000)
                    {
                        failure = "UI supervision did not finish within seven seconds";
                        pulse.Stop();
                        form.Dispose();
                        return;
                    }
                    if (heartbeat == 4 && scenario == "cancel")
                        cancel.PerformClick();
                    if (heartbeat == 4 && scenario == "close")
                    {
                        closeSent = true;
                        form.Close();
                        return;
                    }
                    if (Field<Process>(form, "lookupWorker") != null)
                    {
                        if (scenario == "result-stall" && patientId.Text.Length != 0)
                            failure = "Patient selected before worker cleanup";
                        return;
                    }
                    completed = status.Text == expectedStatus && patientId.Text == expectedId
                        && lookup.Enabled && !cancel.Enabled;
                    if (!completed)
                        failure = "Unexpected result: " + status.Text + " / " + patientId.Text;
                    if (scenario == "connected-stall" && clock.ElapsedMilliseconds >= 1600)
                        failure = "Connected deadline did not run before the total deadline";
                    form.Close();
                };
                Application.Run(form);
                if (workerPid != 0)
                {
                    try
                    {
                        using (var worker = Process.GetProcessById(workerPid))
                            if (!worker.HasExited)
                                throw new InvalidOperationException("Worker remains running: " + scenario);
                    }
                    catch (ArgumentException) { }
                }
                if (!completed || failure != null || heartbeat < 2)
                    throw new InvalidOperationException(scenario + ": " + (failure ?? "No responsive UI completion"));
                Results.Add("PASS: " + scenario + "; UI pulses=" + heartbeat + "; worker exited; duplicate start blocked");
            }
        }
    }
}
