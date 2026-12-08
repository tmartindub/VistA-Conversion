using System;
using System.Collections.Concurrent;
using System.ComponentModel;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Win32.SafeHandles;

namespace VistaStartup
{
    // The terminal process always runs the site's fixed Kernel login in Caché user mode.
    internal sealed class KernelTerminalSession : IDisposable
    {
        internal const string ClientPath = @"C:\CacheDev\bin\Csession.exe";
        private const string Arguments = "CACHEDEV -U TOU \"LOGIN^ZVCTERM\"";
        private const int ExtendedStartupInfoPresent = 0x00080000;
        private const int WaitInfinite = -1;
        private const int WaitTimeout = 258;
        private static readonly IntPtr PseudoConsoleAttribute = new IntPtr(0x00020016);

        private readonly object consoleLock = new object();
        private readonly BlockingCollection<byte[]> pendingInput = new BlockingCollection<byte[]>(128);
        private readonly FileStream input;
        private readonly FileStream output;
        private readonly IntPtr process;
        private IntPtr console;
        private bool processClosed;

        private KernelTerminalSession(IntPtr console, IntPtr process, SafeFileHandle inputHandle, SafeFileHandle outputHandle)
        {
            this.console = console;
            this.process = process;
            input = new FileStream(inputHandle, FileAccess.Write, 4096, false);
            output = new FileStream(outputHandle, FileAccess.Read, 8192, false);
        }

        internal static bool Available(string address, int port)
        {
            return GetProcAddress(GetModuleHandle("kernel32.dll"), "CreatePseudoConsole") != IntPtr.Zero && File.Exists(ClientPath)
                && port == 9200 && (address == "127.0.0.1" || address == "::1"
                    || string.Equals(address, "localhost", StringComparison.OrdinalIgnoreCase));
        }

        internal static KernelTerminalSession Start(int columns, int rows, Action<byte[]> receive, Action exited)
        {
            var size = TerminalSize(columns, rows);
            SafeFileHandle consoleInput = null;
            SafeFileHandle hostInput = null;
            SafeFileHandle hostOutput = null;
            SafeFileHandle consoleOutput = null;
            IntPtr console = IntPtr.Zero;
            IntPtr process = IntPtr.Zero;
            try
            {
                if (!CreatePipe(out consoleInput, out hostInput, IntPtr.Zero, 0)
                    || !CreatePipe(out hostOutput, out consoleOutput, IntPtr.Zero, 0))
                    throw LastError("Windows could not create the terminal input and output pipes.");

                int result = CreatePseudoConsole(size, consoleInput, consoleOutput, 0, out console);
                if (result != 0)
                    throw new Win32Exception(result, "Windows could not start a pseudoconsole.");

                process = StartClient(console);
                consoleInput.Dispose();
                consoleOutput.Dispose();
                var running = new KernelTerminalSession(console, process, hostInput, hostOutput);
                console = IntPtr.Zero;
                process = IntPtr.Zero;
                hostInput = null;
                hostOutput = null;

                Task reader = Task.Run(() => running.ReadOutput(receive));
                Task writer = Task.Run(running.WriteInput);
                _ = Task.Run(async () =>
                {
                    WaitForSingleObject(running.process, WaitInfinite);
                    running.pendingInput.CompleteAdding();
                    running.CloseConsole();
                    try
                    {
                        await Task.WhenAll(reader, writer);
                    }
                    finally
                    {
                        lock (running.consoleLock)
                        {
                            CloseHandle(running.process);
                            running.processClosed = true;
                        }
                        exited();
                    }
                });
                return running;
            }
            finally
            {
                if (process != IntPtr.Zero)
                {
                    TerminateProcess(process, 1);
                    CloseHandle(process);
                }
                if (console != IntPtr.Zero)
                    ClosePseudoConsole(console);
                consoleInput?.Dispose();
                consoleOutput?.Dispose();
                hostInput?.Dispose();
                hostOutput?.Dispose();
            }
        }

        internal bool Send(string keys)
        {
            if (string.IsNullOrEmpty(keys) || keys.Length > 16000 || pendingInput.IsAddingCompleted)
                return false;
            try
            {
                return pendingInput.TryAdd(Encoding.UTF8.GetBytes(keys));
            }
            catch (InvalidOperationException)
            {
                return false;
            }
        }

        internal void Resize(int columns, int rows)
        {
            if (columns < 2 || columns > 400 || rows < 2 || rows > 200)
                return;
            lock (consoleLock)
            {
                if (console != IntPtr.Zero)
                    ResizePseudoConsole(console, TerminalSize(columns, rows));
            }
        }

        public void Dispose()
        {
            pendingInput.CompleteAdding();
            _ = Task.Run(CloseConsole);
        }

        private void ReadOutput(Action<byte[]> receive)
        {
            using (output)
            {
                var buffer = new byte[8192];
                try
                {
                    int length;
                    while ((length = output.Read(buffer, 0, buffer.Length)) != 0)
                    {
                        var chunk = new byte[length];
                        Buffer.BlockCopy(buffer, 0, chunk, 0, length);
                        receive(chunk);
                    }
                }
                catch (IOException) { }
                catch (ObjectDisposedException) { }
                catch (InvalidOperationException) { }
            }
        }

        private void WriteInput()
        {
            using (input)
            {
                try
                {
                    foreach (byte[] bytes in pendingInput.GetConsumingEnumerable())
                    {
                        input.Write(bytes, 0, bytes.Length);
                        input.Flush();
                    }
                }
                catch (IOException) { }
                catch (ObjectDisposedException) { }
            }
        }

        private void CloseConsole()
        {
            IntPtr handle;
            lock (consoleLock)
            {
                handle = console;
                console = IntPtr.Zero;
            }
            if (handle == IntPtr.Zero)
                return;

            // Keep the read pump active while conhost drains the final screen.
            ClosePseudoConsole(handle);
            lock (consoleLock)
            {
                if (!processClosed && WaitForSingleObject(process, 2000) == WaitTimeout)
                    TerminateProcess(process, 1);
            }
        }

        private static IntPtr StartClient(IntPtr console)
        {
            IntPtr size = IntPtr.Zero;
            InitializeProcThreadAttributeList(IntPtr.Zero, 1, 0, ref size);
            if (size == IntPtr.Zero)
                throw LastError("Windows did not supply terminal process attributes.");

            IntPtr list = Marshal.AllocHGlobal(size);
            bool initialized = false;
            try
            {
                if (!InitializeProcThreadAttributeList(list, 1, 0, ref size))
                    throw LastError("Windows could not initialize terminal process attributes.");
                initialized = true;
                if (!UpdateProcThreadAttribute(list, 0, PseudoConsoleAttribute, console,
                    new IntPtr(IntPtr.Size), IntPtr.Zero, IntPtr.Zero))
                    throw LastError("Windows could not attach Caché to the terminal.");

                var startup = new StartupInfoEx();
                startup.Startup.Size = Marshal.SizeOf(typeof(StartupInfoEx));
                startup.Attributes = list;
                var command = new StringBuilder("\"" + ClientPath + "\" " + Arguments);
                if (!CreateProcess(ClientPath, command, IntPtr.Zero, IntPtr.Zero, false,
                    ExtendedStartupInfoPresent, IntPtr.Zero, Path.GetDirectoryName(ClientPath), ref startup,
                    out ProcessInfo information))
                    throw LastError("Windows could not launch the fixed Caché Kernel login.");

                CloseHandle(information.Thread);
                return information.Process;
            }
            finally
            {
                if (initialized)
                    DeleteProcThreadAttributeList(list);
                Marshal.FreeHGlobal(list);
            }
        }

        private static Coord TerminalSize(int columns, int rows)
        {
            return new Coord
            {
                X = (short)Math.Max(2, Math.Min(400, columns)),
                Y = (short)Math.Max(2, Math.Min(200, rows))
            };
        }

        private static Win32Exception LastError(string message) => new Win32Exception(Marshal.GetLastWin32Error(), message);

        [StructLayout(LayoutKind.Sequential)]
        private struct Coord
        {
            internal short X;
            internal short Y;
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct StartupInfo
        {
            internal int Size;
            internal IntPtr Reserved;
            internal IntPtr Desktop;
            internal IntPtr Title;
            internal int X;
            internal int Y;
            internal int Width;
            internal int Height;
            internal int ConsoleColumns;
            internal int ConsoleRows;
            internal int FillAttribute;
            internal int Flags;
            internal short ShowWindow;
            internal short ReservedSize;
            internal IntPtr ReservedBytes;
            internal IntPtr StandardInput;
            internal IntPtr StandardOutput;
            internal IntPtr StandardError;
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct StartupInfoEx
        {
            internal StartupInfo Startup;
            internal IntPtr Attributes;
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct ProcessInfo
        {
            internal IntPtr Process;
            internal IntPtr Thread;
            internal int ProcessId;
            internal int ThreadId;
        }

        [DllImport("kernel32.dll", CharSet = CharSet.Unicode, EntryPoint = "GetModuleHandleW")]
        private static extern IntPtr GetModuleHandle(string module);

        [DllImport("kernel32.dll", CharSet = CharSet.Ansi, ExactSpelling = true)]
        private static extern IntPtr GetProcAddress(IntPtr module, string name);

        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern bool CreatePipe(out SafeFileHandle read, out SafeFileHandle write, IntPtr attributes, int size);

        [DllImport("kernel32.dll")]
        private static extern int CreatePseudoConsole(Coord size, SafeFileHandle read, SafeFileHandle write, uint flags, out IntPtr console);

        [DllImport("kernel32.dll")]
        private static extern int ResizePseudoConsole(IntPtr console, Coord size);

        [DllImport("kernel32.dll")]
        private static extern void ClosePseudoConsole(IntPtr console);

        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern bool InitializeProcThreadAttributeList(IntPtr list, int attributes, int flags, ref IntPtr size);

        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern bool UpdateProcThreadAttribute(IntPtr list, uint flags, IntPtr attribute, IntPtr value,
            IntPtr size, IntPtr previousValue, IntPtr returnSize);

        [DllImport("kernel32.dll")]
        private static extern void DeleteProcThreadAttributeList(IntPtr list);

        [DllImport("kernel32.dll", EntryPoint = "CreateProcessW", CharSet = CharSet.Unicode, SetLastError = true)]
        private static extern bool CreateProcess(string application, StringBuilder command, IntPtr processAttributes,
            IntPtr threadAttributes, bool inheritHandles, int flags, IntPtr environment, string directory,
            ref StartupInfoEx startup, out ProcessInfo process);

        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern int WaitForSingleObject(IntPtr handle, int timeout);

        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern bool TerminateProcess(IntPtr process, uint exitCode);

        [DllImport("kernel32.dll")]
        private static extern bool CloseHandle(IntPtr handle);
    }
}
