using System;
using System.Diagnostics;
using System.Globalization;
using System.Net;
using System.Net.Sockets;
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
        MenuUnavailable = 4,
        SessionEnded = 5,
        InvalidCodes = 6,
        VerifyCodeChangeRequired = 7,
        DivisionRequired = 8,
        TimedOut = 124
    }

    internal static class Program
    {
        internal const int MaximumSignInTimeoutMilliseconds = 600000;
        internal const int MenuStartupAllowanceMilliseconds = 40000;
        internal const string MenuReadyNamePrefix = @"Local\TouVistA.MenuReady.";

        [STAThread]
        private static int Main(string[] args)
        {
            if (args.Length != 0)
            {
                IPAddress address;
                int port;
                int timeout;
                if ((args.Length != 4 && args.Length != 6) || args[0] != "--broker-sign-in"
                    || !IPAddress.TryParse(args[1], out address) || address.AddressFamily != AddressFamily.InterNetwork
                    || !int.TryParse(args[2], NumberStyles.None, CultureInfo.InvariantCulture, out port)
                    || port < 1 || port > 65535
                    || !int.TryParse(args[3], NumberStyles.None, CultureInfo.InvariantCulture, out timeout)
                    || timeout < 100 || timeout > MaximumSignInTimeoutMilliseconds)
                    return (int)SignInOutcome.BrokerFailure;

                if (args.Length == 4)
                    return (int)RunBrokerSession(address.ToString(), port, timeout, null);

                Guid menuReadyId;
                int ownerId;
                if (!Guid.TryParseExact(args[4], "N", out menuReadyId)
                    || !int.TryParse(args[5], NumberStyles.None, CultureInfo.InvariantCulture, out ownerId))
                    return (int)SignInOutcome.BrokerFailure;
                try
                {
                    using (var owner = Process.GetProcessById(ownerId))
                    using (var menuReady = EventWaitHandle.OpenExisting(MenuReadyNamePrefix + menuReadyId.ToString("N")))
                    using (var ownerWatch = new System.Threading.Timer(_ =>
                    {
                        if (owner.HasExited)
                            Environment.Exit((int)SignInOutcome.SessionEnded);
                    }, null, 1000, 1000))
                        return (int)RunBrokerSession(address.ToString(), port, timeout, menuReady);
                }
                catch (ArgumentException)
                {
                    return (int)SignInOutcome.BrokerFailure;
                }
                catch (WaitHandleCannotBeOpenedException)
                {
                    return (int)SignInOutcome.BrokerFailure;
                }
            }

            bool firstWindow;
            using (var instance = new Mutex(true, @"Local\TouVistA.Startup", out firstWindow))
            {
                if (!firstWindow)
                    return (int)SignInOutcome.Busy;

                try
                {
                    InitializeForms();
                    Application.Run(new StartupCoverForm());
                    return 0;
                }
                finally
                {
                    instance.ReleaseMutex();
                }
            }
        }

        private static void InitializeForms()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
        }

        private static SignInOutcome RunBrokerSession(string address, int port, int timeout, EventWaitHandle menuReady)
        {
            bool firstOperation;
            using (var operation = new Mutex(true, @"Local\TouPatientPilot.BrokerOperation", out firstOperation))
            {
                if (!firstOperation)
                    return SignInOutcome.Busy;

                VistaBrokerMenuSession session = null;
                bool canceled = false;
                try
                {
                    InitializeForms();

                    using (var signIn = new VistaSignInForm(async (accessCode, verifyCode) =>
                    {
                        session = new VistaBrokerMenuSession(address, port, timeout, menuReady == null, accessCode, verifyCode);
                        accessCode = null;
                        verifyCode = null;
                        SignInOutcome outcome = await session.Startup;
                        if (outcome == SignInOutcome.SignedIn)
                            return string.Empty;
                        session.Dispose();
                        session = null;
                        return SignInMessage(outcome);
                    }))
                    {
                        if (signIn.ShowDialog() != DialogResult.OK)
                        {
                            canceled = true;
                            return SignInOutcome.Incomplete;
                        }
                    }
                    if (session == null)
                        return SignInOutcome.BrokerFailure;
                    if (menuReady == null)
                        return SignInOutcome.SignedIn;

                    using (var form = new VistaMenuForm(session.FirstPage, session.OpenGroup, session.Submit,
                        session.Select, session.Breadcrumb, session.Back, session.TurnMatchPage, option =>
                        {
                            switch (option)
                            {
                                case "DENTCPM ENTER":
                                    return new VistaDentalTreatmentForm(session.EditDentalAppointment, false);
                                case "DENTTREATM RE-RELEASE ":
                                    return new VistaDentalTreatmentForm(session.EnableDentalRerelease, true, session.EditDentalTreatment);
                                case "DENTCPM PRINT":
                                case "DENTADM RPT":
                                case "DENTFEE RPT":
                                case "DENT SIT/VIS RPT":
                                case "DENTTREATCLINIC RPT":
                                case "DENTTREATPROV RPT":
                                case "DENTTREATSIT RPT":
                                case "DENTTREATSITPROV RPT":
                                case "DENTPROV EDIT":
                                case "DENTSITE EDIT":
                                case "DENTSERVICE EDIT":
                                    return VistaDentalOptionForm.CreateDentalForm(option, session);
                                case "XMREAD": return new VistaMailReaderForm(session.ListMail, session.ReadMail);
                                case "XMSEND": return new VistaMailComposeForm(session.FindMailRecipients, session.SendMail);
                                case "XMBASKLIST":
                                    return new VistaOptionReportForm("Mailbox Contents List", "Basket name (blank for all, ? for names)",
                                        session.ReadMailboxContents);
                                case "XMSEARCH":
                                    return new VistaOptionReportForm("Query/Search for Messages", "Subject prefix or #message ID",
                                        session.SearchMail);
                                case "XUINQUIRE":
                                    return new VistaOptionReportForm("Option Function Inquiry", "Formal option name",
                                        session.InquireOption);
                                case "DG PATIENT INQUIRY":
                                case "DENTPAT INQ":
                                case "GMRA PRINT-ACTIVE LISTING":
                                    return new VistaPatientInquiryForm(query => session.SearchPatients(query, option),
                                        id => session.InquirePatient(id, option),
                                        option == "GMRA PRINT-ACTIVE LISTING" ? "Active Listing of Patient Reactions" : null);
                                default: return null;
                            }
                        }, session.SearchFileAttributes, session.ReadFileAttributes, session.ReadKernelInformation,
                        session.ReadInlineReport))
                    {
                        form.Shown += (sender, e) => menuReady.Set();
                        Application.Run(form);
                    }
                    return SignInOutcome.SignedIn;
                }
                catch (Exception)
                {
                    return SignInOutcome.BrokerFailure;
                }
                finally
                {
                    // A canceled native call may still be waiting on the Broker.
                    // Let the isolated worker exit instead of blocking the UI on that call.
                    if (!canceled && session != null && session.Startup.IsCompleted)
                        session.Dispose();
                    operation.ReleaseMutex();
                }
            }
        }

        private static string SignInMessage(SignInOutcome outcome)
        {
            switch (outcome)
            {
                case SignInOutcome.InvalidCodes:
                    return "VistA did not accept the Access and Verify codes.";
                case SignInOutcome.VerifyCodeChangeRequired:
                    return "Kernel requires a Verify Code change before you can sign in.";
                case SignInOutcome.DivisionRequired:
                    return "VistA requires a division before it can open your menu.";
                case SignInOutcome.MenuUnavailable:
                    return "VistA accepted the codes but could not open your primary menu.";
                default:
                    return "VistA could not connect to the Broker. Try again.";
            }
        }
    }
}
