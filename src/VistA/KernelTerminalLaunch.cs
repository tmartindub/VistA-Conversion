using System;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;

namespace VistaStartup
{
    internal sealed class VistaTerminalUnavailableException : Exception
    {
        internal VistaTerminalUnavailableException(string message) : base(message) { }
    }

    internal sealed class KernelTerminalLaunch : IDisposable
    {
        private const string HelperCommand = "VistA Desktop Handoff\r";
        private const string CodePrompt = "VistA desktop request code:";
        private const string Accepted = "VistA desktop request status: ACCEPTED";
        private const string ResultPrefix = "VistA desktop request status:";

        private static readonly Regex MenuPrompt = new Regex(
            @"\bSelect [^\r\n:]{1,160} Option:\s*$",
            RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
        private static readonly Regex SignInPrompt = new Regex(
            @"(?:ACCESS CODE|VERIFY CODE|Select (?:Division|Terminal Type)(?: Name)?):\s*$",
            RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
        private static readonly Regex OptionInputPrompt = new Regex(
            @"(?:(?:start with what file|go to what file|device):\s*$|[\r\n][^\r\n:]{1,150}:\s*$|(?:press|hit|type) (?:enter|return)\b|continue\?\s*$)",
            RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);

        private static readonly Regex FileManDefaultPrompt = new Regex(
            @"\b(?:start with what file|go to what file|select sub-file|select listing format|start with field|go to field|device|right margin|which field):[ \t]*[^\r\n]{1,100}//[ \t]*$",
            RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);

        private enum Phase { SignIn, Handoff, Redeem, Option, Logout, Closed }

        private readonly object gate = new object();
        private readonly VistaKernelTerminalControl window;
        private readonly StringBuilder recentOutput = new StringBuilder();
        private readonly bool allowsFileManDefaults;
        private string ticket;
        private KernelTerminalSession terminal;
        private Phase phase;
        private int escapeState;
        private bool acceptInput;
        private System.Threading.Timer startupTimeout;
        private System.Threading.Timer requestTimeout;

        internal KernelTerminalLaunch(VistaKernelTerminalControl window, string ticket, string optionName)
        {
            this.window = window;
            this.ticket = ticket;
            allowsFileManDefaults = optionName == "DILIST";
            window.TerminalReady += Start;
            window.TerminalInput += SendInput;
            window.TerminalResized += Resize;
        }

        public void Dispose()
        {
            Close();
        }

        internal static string ReadTicket(string reply)
        {
            string[] pieces = (reply ?? "").TrimEnd('\r', '\n').Split('|');
            if (pieces.Length == 4 && pieces[0] == "TERMINAL" && pieces[1] == "1")
            {
                string value = pieces[3];
                if (pieces[2] == "OK" && value.Length == 32 && value.Trim("0123456789abcdef".ToCharArray()).Length == 0)
                    return value;
                if (pieces[2] == "NO_ACCESS" && value.Length == 0)
                    throw new VistaTerminalUnavailableException("Kernel did not authorize this terminal option for the signed-in user.");
            }
            throw new VistaTerminalUnavailableException("VistA could not prepare the authenticated Kernel request.");
        }

        private void Start(int columns, int rows)
        {
            _ = Task.Run(() =>
            {
                lock (gate)
                {
                    if (phase == Phase.Closed || terminal != null)
                        return;
                    try
                    {
                        window.SetTerminalStatus("Starting VistA Kernel sign-on…");
                        terminal = KernelTerminalSession.Start(columns, rows, Receive, TerminalExited);
                        startupTimeout = new System.Threading.Timer(_ =>
                        {
                            lock (gate)
                            {
                                if (phase == Phase.SignIn && !acceptInput)
                                    Finish("The Kernel sign-on prompt did not arrive.");
                            }
                        }, null, 45000, Timeout.Infinite);
                    }
                    catch (Exception)
                    {
                        Finish("Windows could not start the VistA Kernel terminal.");
                    }
                }
            });
        }

        private void Resize(int columns, int rows)
        {
            _ = Task.Run(() =>
            {
                KernelTerminalSession current;
                lock (gate)
                    current = phase == Phase.Closed ? null : terminal;
                current?.Resize(columns, rows);
            });
        }

        private void SendInput(string value)
        {
            lock (gate)
            {
                if (!acceptInput || (phase != Phase.SignIn && phase != Phase.Option))
                    return;

                // Wait for the next genuine prompt after Enter so a paste cannot send menu commands.
                if (value.IndexOfAny(new[] { '\r', '\n' }) >= 0)
                {
                    if (value != "\r" && value != "\n")
                        return;
                    acceptInput = false;
                    recentOutput.Clear();
                    value = "\r";
                }
                terminal?.Send(value);
            }
        }

        private void Receive(byte[] data)
        {
            Task queued;
            lock (gate)
            {
                if (phase == Phase.Closed)
                    return;
                queued = window.AppendOutputAsync(data);
            }
            try
            {
                queued.GetAwaiter().GetResult();
            }
            catch (OperationCanceledException)
            {
                return;
            }
            lock (gate)
            {
                if (phase == Phase.Closed || phase == Phase.Logout)
                    return;
                ReadVisibleText(data);
                string screen = recentOutput.ToString();
                if (phase == Phase.SignIn)
                {
                    if (MenuPrompt.IsMatch(screen))
                        SendHandoffCommand();
                    else if (SignInPrompt.IsMatch(screen))
                    {
                        startupTimeout?.Dispose();
                        startupTimeout = null;
                        acceptInput = true;
                        window.SetTerminalStatus("Sign in to Kernel with the same VistA account.");
                    }
                    return;
                }

                if (phase == Phase.Handoff)
                {
                    if (screen.LastIndexOf(CodePrompt, StringComparison.Ordinal) >= 0)
                    {
                        phase = Phase.Redeem;
                        string pending = ticket;
                        ticket = null;
                        recentOutput.Clear();
                        if (pending == null || !terminal.Send(pending + "\r"))
                            Finish("The Kernel request could not be sent.");
                    }
                    else if (MenuPrompt.IsMatch(screen))
                        Finish("The assigned VistA Desktop Handoff action was not available.");
                    return;
                }

                if (phase == Phase.Redeem)
                {
                    int accepted = screen.IndexOf(Accepted, StringComparison.Ordinal);
                    if (accepted < 0)
                    {
                        if (screen.IndexOf(ResultPrefix, StringComparison.Ordinal) >= 0 && MenuPrompt.IsMatch(screen))
                            Finish("Kernel could not redeem this request. Sign in with the same account and try again.");
                        return;
                    }
                    phase = Phase.Option;
                    requestTimeout?.Dispose();
                    requestTimeout = null;
                    recentOutput.Remove(0, accepted + Accepted.Length);
                    screen = recentOutput.ToString();
                    window.SetTerminalStatus("Kernel accepted the request. Use the program's prompts.");
                }

                if (phase == Phase.Option)
                {
                    if (MenuPrompt.IsMatch(screen))
                    {
                        acceptInput = false;
                        phase = Phase.Logout;
                        window.SetTerminalStatus("Kernel returned to its menu. The program output is available above.");
                        if (!terminal.Send("^\r"))
                            Finish("The Kernel option has returned.");
                        else
                            requestTimeout = new System.Threading.Timer(_ =>
                            {
                                lock (gate)
                                {
                                    if (phase == Phase.Logout)
                                        Finish("The native option returned and the terminal was closed.");
                                }
                            }, null, 5000, Timeout.Infinite);
                    }
                    else if (OptionInputPrompt.IsMatch(screen) || (allowsFileManDefaults && FileManDefaultPrompt.IsMatch(screen)))
                        acceptInput = true;
                }
            }
        }

        private void SendHandoffCommand()
        {
            acceptInput = false;
            phase = Phase.Handoff;
            recentOutput.Clear();
            requestTimeout = new System.Threading.Timer(_ =>
            {
                lock (gate)
                {
                    if (phase == Phase.Handoff || phase == Phase.Redeem)
                        Finish("The selected Kernel option did not open in time.");
                }
            }, null, 30000, Timeout.Infinite);
            window.SetTerminalStatus("Opening the selected Kernel option…");
            if (!terminal.Send(HelperCommand))
                Finish("The Kernel request could not be started.");
        }

        private void ReadVisibleText(byte[] data)
        {
            foreach (byte value in data)
            {
                switch (escapeState)
                {
                    case 1: escapeState = value == '[' ? 2 : value == ']' ? 3 : 0; break;
                    case 2: if (value >= 0x40 && value <= 0x7e) escapeState = 0; break;
                    case 3: if (value == 7) escapeState = 0; else if (value == 27) escapeState = 4; break;
                    case 4: escapeState = value == '\\' ? 0 : 3; break;
                    default:
                        if (value == 27)
                            escapeState = 1;
                        else if (value == '\r' || value == '\n' || (value >= ' ' && value <= '~'))
                            recentOutput.Append((char)value);
                        break;
                }
            }
            if (recentOutput.Length > 2048)
                recentOutput.Remove(0, recentOutput.Length - 2048);
        }

        private void TerminalExited()
        {
            lock (gate)
                Finish(phase == Phase.Logout ? "Kernel returned. Close this window to return to the VistA menu."
                    : "The Kernel terminal session has ended.");
        }

        private void Finish(string status)
        {
            if (phase == Phase.Closed)
                return;
            Close();
            window.EndSession(status);
        }

        private void Close()
        {
            lock (gate)
            {
                if (phase == Phase.Closed)
                    return;
                phase = Phase.Closed;
                window.TerminalReady -= Start;
                window.TerminalInput -= SendInput;
                window.TerminalResized -= Resize;
                acceptInput = false;
                ticket = null;
                startupTimeout?.Dispose();
                requestTimeout?.Dispose();
                terminal?.Dispose();
            }
        }
    }
}
