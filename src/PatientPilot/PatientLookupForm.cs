using System;
using System.Collections.Concurrent;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TouPatientPilot
{
    public partial class PatientLookupForm : Form
    {
        internal const int WorkerDeadlineExitCode = 124;
        internal const int MaximumLookupTimeoutMilliseconds = 600000;

        private Process lookupWorker;
        private ConcurrentQueue<string> workerOutput;
        private TaskCompletionSource<bool> outputEnded;
        private readonly Stopwatch operationClock = new Stopwatch();
        private readonly Stopwatch connectedClock = new Stopwatch();
        private LookupResult pendingResult;
        private LookupResult stoppedResult;
        private bool closeAfterWorker;
        private int lookupTimeoutMilliseconds = 600000;
        private int connectedTimeoutMilliseconds = 18000;

        [Category("Lookup"), DefaultValue(600000)]
        [Description("Maximum total lookup time, including sign-in, in milliseconds (100 to 600000).")]
        public int LookupTimeoutMilliseconds
        {
            get { return lookupTimeoutMilliseconds; }
            set
            {
                if (value < 100 || value > MaximumLookupTimeoutMilliseconds)
                    throw new ArgumentOutOfRangeException("value");
                lookupTimeoutMilliseconds = value;
            }
        }

        [Category("Lookup"), DefaultValue(18000)]
        [Description("Maximum time after successful sign-in, in milliseconds (100 to 300000).")]
        public int ConnectedTimeoutMilliseconds
        {
            get { return connectedTimeoutMilliseconds; }
            set
            {
                if (value < 100 || value > 300000)
                    throw new ArgumentOutOfRangeException("value");
                connectedTimeoutMilliseconds = value;
            }
        }

        // Used only by the separate offline test executable, which supplies fixture workers.
        internal string WorkerArguments = "--broker-worker";

        public PatientLookupForm()
        {
            InitializeComponent();
        }

        private void LookupButton_Click(object sender, EventArgs e)
        {
            if (lookupWorker != null)
                return;
            lookupButton.Enabled = false;
            cancelButton.Enabled = true;
            patientIdTextBox.Clear();
            statusLabel.Text = "Waiting for VistA sign-in...";
            pendingResult = null;
            stoppedResult = null;
            connectedClock.Reset();
            operationClock.Restart();
            var output = new ConcurrentQueue<string>();
            var ended = new TaskCompletionSource<bool>();
            workerOutput = output;
            outputEnded = ended;
            lookupWorker = new Process
            {
                StartInfo = new ProcessStartInfo
                {
                    FileName = Application.ExecutablePath,
                    Arguments = WorkerArguments + " " + LookupTimeoutMilliseconds.ToString(CultureInfo.InvariantCulture),
                    WorkingDirectory = AppDomain.CurrentDomain.BaseDirectory,
                    UseShellExecute = false,
                    RedirectStandardOutput = true,
                    CreateNoWindow = true
                }
            };
            lookupWorker.OutputDataReceived += (worker, message) =>
            {
                if (message.Data == null)
                    ended.TrySetResult(true);
                else if (output.Count < 8)
                    output.Enqueue(message.Data.Length <= 128 ? message.Data : "INVALID");
            };
            try
            {
                lookupWorker.Start();
                lookupWorker.BeginOutputReadLine();
                lookupTimer.Start();
            }
            catch (Exception)
            {
                // If process creation succeeded but pipe setup failed, still supervise cleanup.
                try
                {
                    if (lookupWorker.Id > 0)
                    {
                        ended.TrySetResult(true);
                        StopLookup(LookupState.WorkerFailed);
                        lookupTimer.Start();
                        return;
                    }
                }
                catch (InvalidOperationException) { }
                FinishLookup(new LookupResult(LookupState.WorkerFailed));
            }
        }

        private void LookupTimer_Tick(object sender, EventArgs e)
        {
            if (lookupWorker == null)
                return;
            // Snapshot completion first. EOF guarantees the last line has been queued.
            bool workerCompleted = outputEnded.Task.IsCompleted && lookupWorker.HasExited;
            string message;
            while (workerOutput.TryDequeue(out message))
            {
                if (stoppedResult != null)
                    continue;
                if (message == "CONNECTED" && !connectedClock.IsRunning && pendingResult == null)
                {
                    connectedClock.Start();
                    statusLabel.Text = "Looking up the test patient...";
                    continue;
                }
                var fields = message.Split('|');
                LookupState state;
                long patientId;
                if (pendingResult != null || fields.Length != 3 || fields[0] != "RESULT"
                    || !Enum.TryParse(fields[1], out state) || !Enum.IsDefined(typeof(LookupState), state)
                    || state == LookupState.DeadlineExceeded || state == LookupState.Cancelled
                    || (state == LookupState.Found
                        ? !long.TryParse(fields[2], NumberStyles.None, CultureInfo.InvariantCulture, out patientId) || patientId <= 0
                        : fields[2].Length != 0))
                {
                    StopLookup(LookupState.UnexpectedResponse);
                    break;
                }
                pendingResult = new LookupResult(state, fields[2]);
            }

            if (workerCompleted)
            {
                int exitCode = lookupWorker.ExitCode;
                var result = stoppedResult ?? (exitCode == 0 ? pendingResult : null);
                if (result == null)
                    result = new LookupResult(exitCode == WorkerDeadlineExitCode
                        ? LookupState.DeadlineExceeded : LookupState.WorkerFailed);
                FinishLookup(result);
                return;
            }
            if (stoppedResult == null && (operationClock.ElapsedMilliseconds >= LookupTimeoutMilliseconds
                || (connectedClock.IsRunning && connectedClock.ElapsedMilliseconds >= ConnectedTimeoutMilliseconds)))
                StopLookup(LookupState.DeadlineExceeded);
        }

        private void CancelButton_Click(object sender, EventArgs e)
        {
            StopLookup(LookupState.Cancelled);
        }

        private void StopLookup(LookupState state)
        {
            if (lookupWorker == null)
                return;
            stoppedResult = new LookupResult(state);
            cancelButton.Enabled = false;
            statusLabel.Text = "Stopping the lookup...";
            try
            {
                if (!lookupWorker.HasExited)
                    lookupWorker.Kill();
            }
            catch (Win32Exception)
            {
                statusLabel.Text = "Could not stop the lookup. Try Cancel again.";
                cancelButton.Enabled = true;
            }
            catch (InvalidOperationException)
            {
                // The owned process can exit between HasExited and Kill.
            }
        }

        private void FinishLookup(LookupResult result)
        {
            lookupTimer.Stop();
            operationClock.Stop();
            connectedClock.Stop();
            lookupWorker.Dispose();
            lookupWorker = null;
            cancelButton.Enabled = false;
            lookupButton.Enabled = true;
            switch (result.State)
            {
                case LookupState.Found:
                    patientIdTextBox.Text = result.PatientId;
                    statusLabel.Text = "One exact match.";
                    break;
                case LookupState.NoMatch:
                    statusLabel.Text = "No exact match.";
                    break;
                case LookupState.MultipleMatches:
                    statusLabel.Text = "More than one exact match. No patient selected.";
                    break;
                case LookupState.ContextNotOpened:
                    statusLabel.Text = "VistA could not open the CPRS lookup context.";
                    break;
                case LookupState.NotConnected:
                    statusLabel.Text = "Sign-in was not completed.";
                    break;
                case LookupState.DeadlineExceeded:
                    statusLabel.Text = "The lookup timed out. The test worker was stopped.";
                    break;
                case LookupState.Cancelled:
                    statusLabel.Text = "Lookup cancelled.";
                    break;
                case LookupState.Busy:
                    statusLabel.Text = "Another lookup is already running.";
                    break;
                case LookupState.WorkerFailed:
                    statusLabel.Text = "The lookup worker did not complete.";
                    break;
                default:
                    statusLabel.Text = "The Broker returned an unexpected response.";
                    break;
            }
            try
            {
                File.WriteAllLines(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "lookup-result.log"),
                    new[] { "ENDPOINT|127.0.0.1:9200", "RPC|ORWPT LIST ALL",
                        "TARGET|" + searchNameTextBox.Text, "OUTCOME|" + result.State, "ID|" + result.PatientId });
            }
            catch (IOException) { statusLabel.Text += " The result log could not be saved."; }
            catch (UnauthorizedAccessException) { statusLabel.Text += " The result log could not be saved."; }
            if (closeAfterWorker)
                Close();
        }

        private void PatientLookupForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (lookupWorker == null)
                return;
            closeAfterWorker = true;
            e.Cancel = true;
            StopLookup(LookupState.Cancelled);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                if (lookupWorker != null)
                {
                    // Also bound direct disposal outside the ordinary FormClosing path.
                    try { if (!lookupWorker.HasExited) lookupWorker.Kill(); }
                    catch (InvalidOperationException) { }
                    finally { lookupWorker.Dispose(); }
                }
                lookupTimer.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
