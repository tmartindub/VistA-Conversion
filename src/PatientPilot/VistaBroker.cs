using System;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Text;

namespace TouPatientPilot
{
    internal enum LookupState { Found, NoMatch, MultipleMatches, NotConnected, ContextNotOpened, UnexpectedResponse, WorkerFailed, DeadlineExceeded, Cancelled, Busy }

    internal sealed class LookupResult
    {
        internal readonly LookupState State;
        internal readonly string PatientId;
        internal LookupResult(LookupState state, string patientId = "")
        {
            State = state;
            PatientId = patientId;
        }
    }

    internal static class VistaBroker
    {
        private const string Dll = "Bapi32.dll";

        [DllImport(Dll, ExactSpelling = true, CallingConvention = CallingConvention.StdCall)]
        private static extern IntPtr RpcbCreate();
        [DllImport(Dll, ExactSpelling = true, CallingConvention = CallingConvention.StdCall)]
        private static extern void RpcbFree(IntPtr broker);
        [DllImport(Dll, CharSet = CharSet.Ansi, ExactSpelling = true, CallingConvention = CallingConvention.StdCall)]
        private static extern void RpcbPropSet(IntPtr broker, string name, string value);
        [DllImport(Dll, CharSet = CharSet.Ansi, ExactSpelling = true, CallingConvention = CallingConvention.StdCall)]
        private static extern void RpcbPropGet(IntPtr broker, string name, [Out] byte[] value);
        [DllImport(Dll, CharSet = CharSet.Ansi, ExactSpelling = true, CallingConvention = CallingConvention.StdCall)]
        [return: MarshalAs(UnmanagedType.I1)]
        private static extern bool RpcbCreateContext(IntPtr broker, string context);
        [DllImport(Dll, CharSet = CharSet.Ansi, ExactSpelling = true, CallingConvention = CallingConvention.StdCall)]
        private static extern void RpcbParamSet(IntPtr broker, int index, int kind, string value);
        [DllImport(Dll, ExactSpelling = true, CallingConvention = CallingConvention.StdCall)]
        private static extern void RpcbCall(IntPtr broker, [Out] byte[] result);

        internal static LookupResult FindPatient(string approvedName, Action connected)
        {
            IntPtr broker = RpcbCreate();
            if (broker == IntPtr.Zero)
                throw new InvalidOperationException("The Broker did not create a client.");
            try
            {
                RpcbPropSet(broker, "Server", "127.0.0.1");
                RpcbPropSet(broker, "ListenerPort", "9200");
                RpcbPropSet(broker, "RPCTimeLimit", "30");
                RpcbPropSet(broker, "Connected", "1");
                byte[] result = new byte[65536];
                RpcbPropGet(broker, "Connected", result);
                if (ReadBuffer(result) != "1")
                    return new LookupResult(LookupState.NotConnected);
                connected();
                if (!RpcbCreateContext(broker, "OR CPRS GUI CHART"))
                    return new LookupResult(LookupState.ContextNotOpened);

                RpcbPropSet(broker, "RemoteProcedure", "ORWPT LIST ALL");
                // The compound cursor includes the requested name in the forward page.
                RpcbParamSet(broker, 0, 0, "0^" + approvedName);
                RpcbParamSet(broker, 1, 0, "1");
                Array.Clear(result, 0, result.Length);
                RpcbCall(broker, result);
                var lookup = Parse(ReadBuffer(result), approvedName);
                Array.Clear(result, 0, result.Length);
                return lookup;
            }
            finally
            {
                RpcbFree(broker);
            }
        }

        internal static LookupResult Parse(string response, string exactName)
        {
            if (string.IsNullOrWhiteSpace(response))
                return new LookupResult(LookupState.UnexpectedResponse);
            string matchedPatient = "";
            foreach (var line in response.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries))
            {
                var fields = line.Split('^');
                long recordId;
                if (fields.Length < 6 || !long.TryParse(fields[0], NumberStyles.None,
                    CultureInfo.InvariantCulture, out recordId) || recordId <= 0)
                    return new LookupResult(LookupState.UnexpectedResponse);

                if (!string.Equals(fields[1], exactName, StringComparison.OrdinalIgnoreCase))
                    continue;
                if (!string.Equals(fields[5], exactName, StringComparison.OrdinalIgnoreCase))
                    return new LookupResult(LookupState.UnexpectedResponse);
                if (matchedPatient.Length != 0 && matchedPatient != fields[0])
                    return new LookupResult(LookupState.MultipleMatches);
                matchedPatient = fields[0];
            }

            return matchedPatient.Length == 0
                ? new LookupResult(LookupState.NoMatch)
                : new LookupResult(LookupState.Found, matchedPatient);
        }

        private static string ReadBuffer(byte[] bytes)
        {
            var end = Array.IndexOf(bytes, (byte)0);
            return Encoding.ASCII.GetString(bytes, 0, end < 0 ? bytes.Length : end);
        }
    }
}
