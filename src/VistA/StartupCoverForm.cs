using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.Net;
using System.Net.Sockets;
using System.Threading;
using System.Windows.Forms;

namespace VistaStartup
{
    public partial class StartupCoverForm : Form
    {
        private Process signInWorker;
        private EventWaitHandle menuReady;
        private readonly Stopwatch signInClock = new Stopwatch();
        private bool stopForTimeout;
        private bool menuOpened;

        [Category("VistA Broker"), DefaultValue("127.0.0.1")]
        [Description("IPv4 address of the approved VistA Broker.")]
        public string BrokerAddress { get; set; } = "127.0.0.1";

        [Category("VistA Broker"), DefaultValue(9200)]
        [Description("Listener port for the VistA Broker.")]
        public int BrokerPort { get; set; } = 9200;

        [Category("VistA Broker"), DefaultValue(600000)]
        [Description("Time available for native sign-in and Verify Code changes, in milliseconds.")]
        public int SignInTimeoutMilliseconds { get; set; } = 600000;

        public StartupCoverForm()
        {
            InitializeComponent();
        }

        private void SignInButton_Click(object sender, EventArgs e)
        {
            if (signInWorker != null)
                return;

            IPAddress address;
            if (!IPAddress.TryParse(BrokerAddress, out address) || address.AddressFamily != AddressFamily.InterNetwork
                || BrokerPort < 1 || BrokerPort > 65535 || SignInTimeoutMilliseconds < 100
                || SignInTimeoutMilliseconds > Program.MaximumSignInTimeoutMilliseconds)
            {
                statusLabel.Text = "Check the VistA Broker settings.";
                return;
            }

            signInButton.Enabled = false;
            statusLabel.Text = "Waiting for VistA sign-in...";
            stopForTimeout = false;
            menuOpened = false;

            string readyId = Guid.NewGuid().ToString("N");
            int coverProcessId;
            using (Process coverProcess = Process.GetCurrentProcess())
                coverProcessId = coverProcess.Id;
            var workerStart = new ProcessStartInfo
            {
                FileName = Application.ExecutablePath,
                Arguments = "--broker-sign-in " + address + " " + BrokerPort.ToString(CultureInfo.InvariantCulture)
                    + " " + SignInTimeoutMilliseconds.ToString(CultureInfo.InvariantCulture)
                    + " " + readyId + " " + coverProcessId.ToString(CultureInfo.InvariantCulture),
                WorkingDirectory = AppDomain.CurrentDomain.BaseDirectory,
                UseShellExecute = false,
                CreateNoWindow = true
            };

            try
            {
                menuReady = new EventWaitHandle(false, EventResetMode.ManualReset, Program.MenuReadyNamePrefix + readyId);
                signInWorker = Process.Start(workerStart);
                if (signInWorker == null)
                    throw new InvalidOperationException("The Broker worker did not start.");
                signInClock.Restart();
                signInTimer.Start();
            }
            catch (Win32Exception)
            {
                FinishAttempt("Could not open VistA sign-in.");
            }
            catch (InvalidOperationException)
            {
                FinishAttempt("Could not open VistA sign-in.");
            }
        }

        private void SignInTimer_Tick(object sender, EventArgs e)
        {
            if (signInWorker == null)
                return;

            if (!signInWorker.HasExited)
            {
                if (!menuOpened && menuReady.WaitOne(0))
                {
                    menuOpened = true;
                    signInClock.Stop();
                    Hide();
                }

                if (!menuOpened && signInClock.ElapsedMilliseconds >=
                    SignInTimeoutMilliseconds + Program.MenuStartupAllowanceMilliseconds)
                {
                    stopForTimeout = true;
                    try { signInWorker.Kill(); }
                    catch (InvalidOperationException) { }
                    catch (Win32Exception) { statusLabel.Text = "Waiting for the Broker sign-in process to close."; }
                }
                return;
            }

            var outcome = stopForTimeout ? SignInOutcome.TimedOut : (SignInOutcome)signInWorker.ExitCode;
            switch (outcome)
            {
                case SignInOutcome.SignedIn:
                    FinishAttempt("Signed out of VistA.");
                    break;
                case SignInOutcome.Incomplete:
                    FinishAttempt("VistA sign-in was not completed.");
                    break;
                case SignInOutcome.Busy:
                    FinishAttempt("Another VistA sign-in is already running.");
                    break;
                case SignInOutcome.TimedOut:
                    FinishAttempt("VistA sign-in timed out.");
                    break;
                case SignInOutcome.MenuUnavailable:
                    FinishAttempt("Signed in, but VistA could not open your menu.");
                    break;
                case SignInOutcome.SessionEnded:
                    FinishAttempt("The VistA session ended. Sign in to continue.");
                    break;
                default:
                    FinishAttempt(menuOpened ? "The VistA session ended. Sign in to continue."
                        : "Could not complete VistA sign-in.");
                    break;
            }
        }

        private void FinishAttempt(string status)
        {
            signInTimer.Stop();
            signInClock.Stop();
            signInWorker?.Dispose();
            signInWorker = null;
            menuReady?.Dispose();
            menuReady = null;
            signInButton.Enabled = true;
            statusLabel.Text = status;
            if (menuOpened)
            {
                menuOpened = false;
                Show();
                Activate();
            }
            signInButton.Focus();
        }

        private void StartupCoverForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (signInWorker == null)
                return;

            try
            {
                if (!signInWorker.HasExited)
                    signInWorker.Kill();
            }
            catch (InvalidOperationException) { }
            catch (Win32Exception)
            {
                e.Cancel = true;
                statusLabel.Text = "Close the native VistA sign-in window first.";
                return;
            }

            signInTimer.Stop();
            signInWorker.Dispose();
            signInWorker = null;
            menuReady?.Dispose();
            menuReady = null;
        }
    }
}
