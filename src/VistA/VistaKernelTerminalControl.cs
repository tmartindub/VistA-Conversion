using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Web.WebView2.Core;

namespace VistaStartup
{
    public partial class VistaKernelTerminalControl : UserControl
    {
        private const string TerminalHost = "vista-terminal.test";
        private const string TerminalRoot = "https://" + TerminalHost + "/";
        private const string TerminalPage = TerminalRoot + "terminal.html";
        private const int MaximumInputLength = 32768;
        private const int OutputChunkSize = 16384;
        private const int OutputWindow = 8;
        private const int OutputCoalescingMilliseconds = 12;
        private static readonly Encoding Utf8 = new UTF8Encoding(false, true);

        private sealed class TerminalRun
        {
            internal readonly string Id;
            internal readonly CancellationTokenSource Lifetime = new CancellationTokenSource();
            internal readonly SemaphoreSlim OutputSlots = new SemaphoreSlim(OutputWindow, OutputWindow);
            internal readonly object OutputLock = new object();
            internal readonly Queue<byte[]> QueuedOutput = new Queue<byte[]>();
            internal readonly Queue<int> PostedOutput = new Queue<int>();
            internal int PendingOutput;
            internal bool FlushScheduled;
            internal bool EndSent;
            internal bool Started;
            internal bool Ready;
            internal bool Ending;

            internal TerminalRun(string id)
            {
                Id = id;
            }
        }

        private volatile TerminalRun run;
        private int nextRunId;
        private bool rendererReady;
        private bool rendererInitializing;
        private bool rendererFailed;

        public VistaKernelTerminalControl()
        {
            InitializeComponent();
        }

        internal event Action<int, int> TerminalReady;
        internal event Action<string> TerminalInput;
        internal event Action<int, int> TerminalResized;
        internal event EventHandler CloseRequested;

        internal void BeginSession(string caption)
        {
            ResetSession();
            var current = new TerminalRun((++nextRunId).ToString(CultureInfo.InvariantCulture));
            run = current;
            captionLabel.Text = caption;
            statusLabel.Text = "Opening VistA terminal...";
            if (rendererFailed)
            {
                EndSession("The VistA terminal display is unavailable.");
            }
            else if (rendererReady)
            {
                StartRenderer(current);
            }
            else if (!rendererInitializing)
            {
                _ = InitializeRendererAsync();
            }
        }

        internal void ResetSession()
        {
            TerminalRun current = run;
            run = null;
            if (current != null)
            {
                lock (current.OutputLock)
                {
                    current.Lifetime.Cancel();
                    current.QueuedOutput.Clear();
                }
                if (rendererReady && current.Started && !IsDisposed && !Disposing)
                    SendToRenderer("reset|" + current.Id);
            }
            captionLabel.Text = string.Empty;
            statusLabel.Text = string.Empty;
        }

        internal async Task AppendOutputAsync(byte[] utf8Vt)
        {
            TerminalRun current = run;
            if (current == null || utf8Vt == null || utf8Vt.Length == 0)
                return;

            CancellationToken lifetime = current.Lifetime.Token;
            try
            {
                for (int offset = 0; offset < utf8Vt.Length; offset += OutputChunkSize)
                {
                    await current.OutputSlots.WaitAsync(lifetime).ConfigureAwait(false);
                    var chunk = new byte[Math.Min(OutputChunkSize, utf8Vt.Length - offset)];
                    Buffer.BlockCopy(utf8Vt, offset, chunk, 0, chunk.Length);
                    lock (current.OutputLock)
                    {
                        if (lifetime.IsCancellationRequested)
                        {
                            current.OutputSlots.Release();
                            return;
                        }

                        Interlocked.Increment(ref current.PendingOutput);
                        current.QueuedOutput.Enqueue(chunk);
                        if (!current.FlushScheduled)
                        {
                            current.FlushScheduled = true;
                            _ = FlushOutputSoonAsync(current);
                        }
                    }
                }
            }
            catch (OperationCanceledException) when (lifetime.IsCancellationRequested)
            {
                // Ending or resetting the terminal releases the ConPTY reader.
            }
        }

        internal void SetTerminalStatus(string status)
        {
            TerminalRun current = run;
            RunOnTerminalWindow(() =>
            {
                if (current != null && run == current && !current.Ending)
                    statusLabel.Text = status;
            });
        }

        internal void EndSession(string status)
        {
            TerminalRun current = run;
            if (current == null)
                return;
            lock (current.OutputLock)
                current.Lifetime.Cancel();
            RunOnTerminalWindow(() =>
            {
                if (run != current || current.Ending)
                    return;
                current.Ending = true;
                statusLabel.Text = status;
                FinishRendering(current);
            });
        }

        private async Task FlushOutputSoonAsync(TerminalRun current)
        {
            await Task.Delay(OutputCoalescingMilliseconds).ConfigureAwait(false);
            RunOnTerminalWindow(() =>
            {
                if (run != current)
                    return;

                byte[][] batch;
                lock (current.OutputLock)
                {
                    batch = current.QueuedOutput.ToArray();
                    current.QueuedOutput.Clear();
                    current.FlushScheduled = false;
                }

                using (var bytes = new MemoryStream())
                {
                    foreach (byte[] chunk in batch)
                        bytes.Write(chunk, 0, chunk.Length);
                    string payload = Convert.ToBase64String(bytes.GetBuffer(), 0, (int)bytes.Length);
                    current.PostedOutput.Enqueue(batch.Length);
                    if (!current.Ready || !SendToRenderer("output|" + current.Id + "|" + payload))
                    {
                        EndSession("The VistA terminal display is unavailable.");
                        closeButton.Focus();
                    }
                }
            });
        }

        private void FinishRendering(TerminalRun current)
        {
            if (!current.Ending || current.EndSent || (rendererReady && Volatile.Read(ref current.PendingOutput) != 0))
                return;

            current.EndSent = true;
            if (current.Started)
                SendToRenderer("end|" + current.Id);
            closeButton.Focus();
        }

        private async Task InitializeRendererAsync()
        {
            rendererInitializing = true;
            try
            {
                string assets = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Terminal");
                if (!File.Exists(Path.Combine(assets, "terminal.html")))
                {
                    rendererFailed = true;
                    EndSession("The VistA terminal display files are unavailable.");
                    return;
                }

                string userData = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "VistA", "TerminalWebView");
                CoreWebView2Environment environment = await CoreWebView2Environment.CreateAsync(null, userData);
                if (IsDisposed || Disposing)
                    return;

                CoreWebView2ControllerOptions options = environment.CreateCoreWebView2ControllerOptions();
                options.IsInPrivateModeEnabled = true;
                await terminalView.EnsureCoreWebView2Async(environment, options);
                if (IsDisposed || Disposing)
                    return;

                CoreWebView2 browser = terminalView.CoreWebView2;
                browser.Settings.AreHostObjectsAllowed = false;
                browser.Settings.AreBrowserAcceleratorKeysEnabled = false;
                browser.Settings.AreDefaultContextMenusEnabled = false;
                browser.Settings.AreDefaultScriptDialogsEnabled = false;
                browser.Settings.AreDevToolsEnabled = false;
                browser.Settings.IsBuiltInErrorPageEnabled = false;
                browser.Settings.IsStatusBarEnabled = false;
                browser.Settings.IsPasswordAutosaveEnabled = false;
                browser.Settings.IsGeneralAutofillEnabled = false;
                browser.NavigationStarting += (s, args) => args.Cancel = rendererReady || args.Uri != TerminalPage;
                browser.FrameNavigationStarting += (s, args) => args.Cancel = true;
                browser.NewWindowRequested += (s, args) => args.Handled = true;
                browser.DownloadStarting += (s, args) => args.Cancel = true;
                browser.PermissionRequested += (s, args) => args.State = CoreWebView2PermissionState.Deny;
                browser.NavigationCompleted += (s, args) =>
                {
                    if (!args.IsSuccess && !rendererReady)
                    {
                        rendererFailed = true;
                        EndSession("The VistA terminal display could not load.");
                    }
                };
                browser.ProcessFailed += (s, args) =>
                {
                    rendererReady = false;
                    rendererFailed = true;
                    EndSession("The VistA terminal display closed.");
                };
                browser.WebMessageReceived += TerminalView_WebMessageReceived;
                browser.AddWebResourceRequestedFilter("*", CoreWebView2WebResourceContext.All,
                    CoreWebView2WebResourceRequestSourceKinds.All);
                browser.WebResourceRequested += (s, args) =>
                {
                    string uri = args.Request.Uri;
                    if (uri != TerminalPage && uri != TerminalRoot + "terminal.js" && uri != TerminalRoot + "terminal.css"
                        && uri != TerminalRoot + "xterm.js" && uri != TerminalRoot + "xterm.css"
                        && uri != TerminalRoot + "addon-fit.js")
                        args.Response = environment.CreateWebResourceResponse(null, 403, "Forbidden", string.Empty);
                };
                browser.SetVirtualHostNameToFolderMapping(TerminalHost, assets, CoreWebView2HostResourceAccessKind.Deny);
                browser.Navigate(TerminalPage);
            }
            catch (Exception)
            {
                rendererFailed = true;
                EndSession("The VistA terminal display could not start.");
            }
            finally
            {
                rendererInitializing = false;
            }
        }

        private void StartRenderer(TerminalRun current)
        {
            if (!current.Started && !current.Ending)
            {
                current.Started = SendToRenderer("start|" + current.Id);
                if (!current.Started)
                    EndSession("The VistA terminal display could not start.");
            }
        }

        private bool SendToRenderer(string message)
        {
            if (!rendererReady || IsDisposed || Disposing)
                return false;

            try
            {
                terminalView.CoreWebView2.PostWebMessageAsString(message);
                return true;
            }
            catch (Exception)
            {
                rendererReady = false;
                rendererFailed = true;
                return false;
            }
        }

        private void TerminalView_WebMessageReceived(object sender, CoreWebView2WebMessageReceivedEventArgs e)
        {
            if (e.Source != TerminalPage)
                return;

            try
            {
                string message = e.TryGetWebMessageAsString();
                TerminalRun current = run;
                if (message == "loaded" && !rendererReady)
                {
                    rendererReady = true;
                    if (current != null)
                        StartRenderer(current);
                    return;
                }

                if (current == null || message.Length > MaximumInputLength)
                    return;
                string[] fields = message.Split('|');
                if (fields.Length < 2 || fields[1] != current.Id)
                    return;

                if (fields[0] == "consumed" && fields.Length == 2)
                {
                    if (current.PostedOutput.Count != 0)
                    {
                        int consumed = current.PostedOutput.Dequeue();
                        Interlocked.Add(ref current.PendingOutput, -consumed);
                        current.OutputSlots.Release(consumed);
                        FinishRendering(current);
                    }
                    return;
                }

                if (current.Ending)
                    return;
                if (fields[0] == "input" && fields.Length == 3)
                {
                    if (current.Ready && fields[2].Length != 0)
                        TerminalInput?.Invoke(Utf8.GetString(Convert.FromBase64String(fields[2])));
                    return;
                }

                if (fields.Length != 4
                    || !int.TryParse(fields[2], NumberStyles.None, CultureInfo.InvariantCulture, out int columns)
                    || !int.TryParse(fields[3], NumberStyles.None, CultureInfo.InvariantCulture, out int rows)
                    || columns < 1 || columns > 512 || rows < 1 || rows > 256)
                    return;

                if (fields[0] == "ready" && !current.Ready)
                {
                    current.Ready = true;
                    terminalView.Focus();
                    TerminalReady?.Invoke(columns, rows);
                }
                else if (fields[0] == "resize" && current.Ready)
                {
                    TerminalResized?.Invoke(columns, rows);
                }
            }
            catch (FormatException)
            {
                // Malformed bridge input is discarded.
            }
            catch (DecoderFallbackException)
            {
                // Terminal input must be valid UTF-8.
            }
            catch (Exception)
            {
                EndSession("The VistA terminal connection ended. Close the terminal to return to the menu.");
            }
        }

        private bool RunOnTerminalWindow(Action action)
        {
            if (IsDisposed || Disposing || !IsHandleCreated)
                return false;

            try
            {
                if (InvokeRequired)
                    BeginInvoke(new MethodInvoker(() => RunOnTerminalWindow(action)));
                else
                    action();
                return true;
            }
            catch (InvalidOperationException) when (IsDisposed || Disposing || !IsHandleCreated)
            {
                return false;
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
                ResetSession();
            base.Dispose(disposing);
        }

        private void CloseButton_Click(object sender, EventArgs e)
        {
            CloseRequested?.Invoke(this, EventArgs.Empty);
        }
    }
}
