using System;
using System.Globalization;
using System.Net;
using System.Net.Sockets;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows.Forms;

namespace VistaStartup
{
    internal enum SignInOutcome
    {
        SignedIn = 0,
        Incomplete = 1,
        Busy = 2,
        BrokerFailure = 3,
        TimedOut = 124
    }

    internal static class Program
    {
        private const string BrokerDll = "Bapi32.dll";
        internal const int MaximumSignInTimeoutMilliseconds = 600000;

        [DllImport(BrokerDll, ExactSpelling = true, CallingConvention = CallingConvention.StdCall)]
        private static extern IntPtr RpcbCreate();

        [DllImport(BrokerDll, ExactSpelling = true, CallingConvention = CallingConvention.StdCall)]
        private static extern void RpcbFree(IntPtr broker);

        [DllImport(BrokerDll, ExactSpelling = true, CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
        private static extern void RpcbPropSet(IntPtr broker, string name, string value);

        [DllImport(BrokerDll, ExactSpelling = true, CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
        private static extern void RpcbPropGet(IntPtr broker, string name, [Out] byte[] value);

        [STAThread]
        private static int Main(string[] args)
        {
            if (args.Length != 0)
            {
                IPAddress address;
                int port;
                int timeout;
                if (args.Length == 4 && args[0] == "--broker-sign-in"
                    && IPAddress.TryParse(args[1], out address) && address.AddressFamily == AddressFamily.InterNetwork
                    && int.TryParse(args[2], NumberStyles.None, CultureInfo.InvariantCulture, out port)
                    && port >= 1 && port <= 65535
                    && int.TryParse(args[3], NumberStyles.None, CultureInfo.InvariantCulture, out timeout)
                    && timeout >= 100 && timeout <= MaximumSignInTimeoutMilliseconds)
                    return (int)RunBrokerSignIn(address.ToString(), port, timeout);

                return (int)SignInOutcome.BrokerFailure;
            }

            bool firstWindow;
            using (var instance = new Mutex(true, @"Local\TouVistA.Startup", out firstWindow))
            {
                if (!firstWindow)
                    return (int)SignInOutcome.Busy;

                try
                {
                    Application.EnableVisualStyles();
                    Application.SetCompatibleTextRenderingDefault(false);
                    Application.Run(new StartupCoverForm());
                    return 0;
                }
                finally
                {
                    instance.ReleaseMutex();
                }
            }
        }

        private static SignInOutcome RunBrokerSignIn(string address, int port, int timeout)
        {
            bool firstOperation;
            using (var operation = new Mutex(true, @"Local\TouPatientPilot.BrokerOperation", out firstOperation))
            {
                if (!firstOperation)
                    return SignInOutcome.Busy;

                using (var watchdog = new System.Threading.Timer(
                    state => Environment.Exit((int)SignInOutcome.TimedOut), null, timeout, Timeout.Infinite))
                {
                    try
                    {
                        IntPtr broker = RpcbCreate();
                        if (broker == IntPtr.Zero)
                            return SignInOutcome.BrokerFailure;

                        try
                        {
                            RpcbPropSet(broker, "Server", address);
                            RpcbPropSet(broker, "ListenerPort", port.ToString(CultureInfo.InvariantCulture));
                            RpcbPropSet(broker, "Connected", "1");

                            // The native Broker handles Access and Verify codes inside its own dialog.
                            byte[] connected = new byte[256];
                            RpcbPropGet(broker, "Connected", connected);
                            return connected[0] == (byte)'1' && connected[1] == 0
                                ? SignInOutcome.SignedIn
                                : SignInOutcome.Incomplete;
                        }
                        finally
                        {
                            RpcbFree(broker);
                        }
                    }
                    catch (Exception)
                    {
                        return SignInOutcome.BrokerFailure;
                    }
                    finally
                    {
                        operation.ReleaseMutex();
                    }
                }
            }
        }
    }
}
