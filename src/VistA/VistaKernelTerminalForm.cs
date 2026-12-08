using System;
using System.Globalization;
using System.IO;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Web.WebView2.Core;

namespace VistaStartup
{
    public partial class VistaKernelTerminalForm : Form
    {
        private const string TerminalHost = "vista-terminal.test";
        private const string TerminalRoot = "https://" + TerminalHost + "/";
        private const string TerminalPage = TerminalRoot + "terminal.html";
        private const int MaximumInputLength = 32768;
        private const int OutputChunkSize = 16384;
        private static readonly Encoding Utf8 = new UTF8Encoding(false, true);
        private readonly SemaphoreSlim outputWriter = new SemaphoreSlim(1, 1);
        private readonly CancellationTokenSource outputLifetime = new CancellationTokenSource();
        private TaskCompletionSource<bool> pendingOutput;
        private bool terminalReady;
        private bool terminalEnded;

        public VistaKernelTerminalForm()
        {
            InitializeComponent();
        }

        internal VistaKernelTerminalForm(string title) : this()
        {
            Text = title;
        }

        internal event Action<int, int> TerminalReady;
        internal event Action<string> TerminalInput;
        internal event Action<int, int> TerminalResized;

        internal async Task AppendOutputAsync(byte[] utf8Vt)
        {
            if (utf8Vt == null || utf8Vt.Length == 0)
                return;

            CancellationToken lifetime = outputLifetime.Token;
            try
            {
                await outputWriter.WaitAsync(lifetime).ConfigureAwait(false);
                try
                {
                    for (int offset = 0; offset < utf8Vt.Length; offset += OutputChunkSize)
                    {
                        string payload = Convert.ToBase64String(utf8Vt, offset,
                            Math.Min(OutputChunkSize, utf8Vt.Length - offset));
                        var consumed = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
                        using (lifetime.Register(() => consumed.TrySetCanceled()))
                        {
                            if (!RunOnTerminalWindow(() =>
                            {
                                if (!terminalReady || terminalEnded || lifetime.IsCancellationRequested)
                                {
                                    consumed.TrySetResult(false);
                                    return;
                                }

                                pendingOutput = consumed;
                                try
                                {
                                    terminalView.CoreWebView2.PostWebMessageAsString("output|" + payload);
                                }
                                catch (Exception)
                                {
                                    EndSession("The VistA terminal display closed. Close this window to return to VistA.");
                                }
                            }) || !await consumed.Task.ConfigureAwait(false))
                                return;
                        }
                    }
                }
                finally
                {
                    outputWriter.Release();
                }
            }
            catch (OperationCanceledException) when (lifetime.IsCancellationRequested)
            {
                // Ending or closing the window releases the ConPTY reader.
            }
        }

        internal void SetTerminalStatus(string status)
        {
            RunOnTerminalWindow(() =>
            {
                if (!terminalEnded)
                    statusLabel.Text = status;
            });
        }

        internal void EndSession(string status)
        {
            outputLifetime.Cancel();
            RunOnTerminalWindow(() =>
            {
                if (terminalEnded)
                    return;

                terminalEnded = true;
                pendingOutput = null;
                statusLabel.Text = status;
                if (terminalReady)
                {
                    try
                    {
                        terminalView.CoreWebView2.PostWebMessageAsString("end");
                    }
                    catch (Exception)
                    {
                        // Renderer failure can precede its ProcessFailed event.
                    }
                }
                closeButton.Focus();
            });
        }

        private async void VistaKernelTerminalForm_Shown(object sender, EventArgs e)
        {
            try
            {
                string assets = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Terminal");
                if (!File.Exists(Path.Combine(assets, "terminal.html")))
                {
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
                browser.NavigationStarting += (s, args) => args.Cancel = terminalReady || args.Uri != TerminalPage;
                browser.FrameNavigationStarting += (s, args) => args.Cancel = true;
                browser.NewWindowRequested += (s, args) => args.Handled = true;
                browser.DownloadStarting += (s, args) => args.Cancel = true;
                browser.PermissionRequested += (s, args) => args.State = CoreWebView2PermissionState.Deny;
                browser.NavigationCompleted += (s, args) =>
                {
                    if (!args.IsSuccess && !terminalReady)
                        EndSession("The VistA terminal display could not load.");
                };
                browser.ProcessFailed += (s, args) =>
                {
                    terminalReady = false;
                    EndSession("The VistA terminal display closed. Close this window to return to VistA.");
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
                EndSession("The VistA terminal display could not start.");
            }
        }

        private void TerminalView_WebMessageReceived(object sender, CoreWebView2WebMessageReceivedEventArgs e)
        {
            if (terminalEnded || e.Source != TerminalPage)
                return;

            try
            {
                string message = e.TryGetWebMessageAsString();
                if (message == "output-consumed")
                {
                    TaskCompletionSource<bool> consumed = pendingOutput;
                    pendingOutput = null;
                    consumed?.TrySetResult(true);
                    return;
                }

                if (message.StartsWith("input|", StringComparison.Ordinal))
                {
                    if (terminalReady && message.Length > 6 && message.Length <= MaximumInputLength)
                        TerminalInput?.Invoke(Utf8.GetString(Convert.FromBase64String(message.Substring(6))));
                    return;
                }

                string[] fields = message.Split('|');
                if (fields.Length != 3
                    || !int.TryParse(fields[1], NumberStyles.None, CultureInfo.InvariantCulture, out int columns)
                    || !int.TryParse(fields[2], NumberStyles.None, CultureInfo.InvariantCulture, out int rows)
                    || columns < 1 || columns > 512 || rows < 1 || rows > 256)
                    return;

                if (fields[0] == "ready" && !terminalReady)
                {
                    terminalReady = true;
                    statusLabel.Text = "Opening VistA terminal...";
                    terminalView.Focus();
                    TerminalReady?.Invoke(columns, rows);
                }
                else if (fields[0] == "resize" && terminalReady)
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
                EndSession("The VistA terminal connection ended. Close this window to return to VistA.");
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

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            outputLifetime.Cancel();
            pendingOutput = null;
            base.OnFormClosed(e);
        }

        private void CloseButton_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
