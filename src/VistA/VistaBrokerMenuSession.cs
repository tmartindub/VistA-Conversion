using System;
using System.Collections.Concurrent;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace VistaStartup
{
    // The native Broker handle, including sign-in, stays on one STA for the entire session.
    internal sealed class VistaBrokerMenuSession : IDisposable
    {
        private const string BrokerDll = "VistaBroker32.dll";
        private const string FileDictionaryProcedure = "ZVC FILE DICTIONARY";
        private const string KernelInformationProcedure = "ZVC KERNEL READ";
        private const string MenuTemplateProcedure = "ZVC MENU TEMPLATE READ";
        private const string EngineeringScheduleProcedure = "ZVC ENG PM READ";
        private const string EngineeringProcedureReport = "ZVC EN PM PROCEDURES";
        private const string PatchInquiryProcedure = "ZVC PATCH INQUIRY";
        private const string DieteticsReportProcedure = "ZVC DIETETICS READ";
        private const string PharmacyCatalogProcedure = "ZVC PHARMACY CATALOG";
        private const string EngineeringViewProcedure = "ZVC ENGINEERING READ";
        private const string EngineeringBuildingsProcedure = "ZVC ENG BUILDINGS";
        private const string EngineeringY2KProcedure = "ZVC ENG Y2K NULL";
        private const string MailReportProcedure = "ZVC MAIL REPORT";
        private const string EngineeringHoursProcedure = "ZVC ENGINEERING HOURS";
        private const string EngineeringAccidentsProcedure = "ZVC ENGINEERING ACCIDENT";
        private const string PharmacyNationalProcedure = "ZVC PHARMACY NATIONAL";
        private const string PharmacyCountsProcedure = "ZVC PHARMACY COUNTS";
        private const string PharmacyInquiryProcedure = "ZVC PHARMACY INQUIRY";
        private const string PharmacyDrugListProcedure = "ZVC PHARMACY DRUG LIST";
        private const string DentalTypeServiceProcedure = "ZVC DENTAL TYPE SERVICE";
        private const string DentalExamsProcedure = "ZVC DENTAL EXAMS";
        private const string Hl7ConfigurationProcedure = "ZVC HL7 CONFIG VIEW";
        private const string MailStatsProcedure = "ZVC MAIL STATS";
        private const string MailTranscriptsProcedure = "ZVC MAIL TRANSCRIPTS";
        private const string LibraryRecipientsProcedure = "ZVC LIBRARY RECIPIENTS";
        private const string LibraryTitlesProcedure = "ZVC LIBRARY TITLES";
        private const string KernelCatalogProcedure = "ZVC KERNEL CATALOG";
        private const string EngineeringDisplayProcedure = "ZVC ENGINEERING DISPLAY";
        private const string EngineeringEquipmentProcedure = "ZVC ENGINEERING EQUIPMENT";
        private const string EngineeringProjectProcedure = "ZVC ENGINEERING PROJECT";
        private const string DieteticsActivityProcedure = "ZVC DIETETICS ACTIVITY";
        private const string DieteticsIngredientsProcedure = "ZVC DIETETICS INGREDIENTS";
        private const string DieteticsMenusProcedure = "ZVC DIETETICS MENUS";
        private const string TabulatedRecipeProcedure = "ZVC DIETETICS RECIPES";
        private const string ClinicCatalogProcedure = "ZVC CLINIC CATALOG";
        private const string SchedulingAppointmentsProcedure = "ZVC SCHED APPT READ";
        private const string SchedulingEnrollmentProcedure = "ZVC SCHED ENROLL READ";
        private const string FileManRecordsProcedure = "ZVC FILEMAN RECORDS";
        private const string FileManFormatsProcedure = "ZVC FILEMAN FORMATS";
        private const string KernelReferencesProcedure = "ZVC KERNEL REFERENCES";
        private const string KernelStatisticsProcedure = "ZVC KERNEL STATISTICS";
        private const string InpatientReportsProcedure = "ZVC INPATIENT REPORTS";
        private const string InpatientInquiriesProcedure = "ZVC INPATIENT INQUIRIES";
        private const string ContextName = "ZVC VISTA WORKSPACE";
        private const string ReadMenuProcedure = "ZVC MENU READ";
        private const string SearchMenuProcedure = "ZVC MENU JUMP";
        private const string ReadInboxProcedure = "ZVC MAIL IN SUMMARY";
        private const string ListInboxProcedure = "ZVC MAIL IN LIST";
        private const string ReadMessageProcedure = "ZVC MAIL READ";
        private const string ListMailRecipientsProcedure = "ZVC MAIL RECIPIENTS";
        private const string SendMailProcedure = "ZVC MAIL SEND";
        private const string MailboxContentsProcedure = "ZVC MAIL BASKET CONTENTS";
        private const string SearchMailProcedure = "ZVC MAIL QUERY";
        private const string InquireOptionProcedure = "ZVC OPTION INQUIRY";
        private const string SearchPatientsProcedure = "ZVC PATIENT SEARCH";
        private const string InquirePatientProcedure = "ZVC PATIENT INQUIRE";
        private const int NativeCallDeadlineMilliseconds = 35000;

        private readonly BlockingCollection<Action> commands = new BlockingCollection<Action>();
        private readonly TaskCompletionSource<SignInOutcome> startup =
            new TaskCompletionSource<SignInOutcome>(TaskCreationOptions.RunContinuationsAsynchronously);
        private readonly Thread brokerThread;
        private readonly VistaMenuNavigation navigation;

        private IntPtr broker;
        private bool ended;
        internal VistaMenuPage FirstPage { get; private set; }
        internal Task<SignInOutcome> Startup => startup.Task;

        [DllImport(BrokerDll, ExactSpelling = true, CallingConvention = CallingConvention.StdCall)]
        private static extern IntPtr RpcbCreate();

        [DllImport(BrokerDll, ExactSpelling = true, CallingConvention = CallingConvention.StdCall)]
        private static extern void RpcbFree(IntPtr broker);

        [DllImport(BrokerDll, ExactSpelling = true, CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
        private static extern void RpcbPropSet(IntPtr broker, string name, string value);

        [DllImport(BrokerDll, ExactSpelling = true, CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
        private static extern void RpcbPropGet(IntPtr broker, string name, [Out] byte[] value);

        [DllImport(BrokerDll, ExactSpelling = true, CharSet = CharSet.Unicode, CallingConvention = CallingConvention.StdCall)]
        private static extern void RpcbLoginPropSetW(IntPtr broker, string name, string value);

        [DllImport(BrokerDll, ExactSpelling = true, CharSet = CharSet.Unicode, CallingConvention = CallingConvention.StdCall)]
        private static extern void RpcbLoginPropGetW(IntPtr broker, string name, [Out] byte[] value);

        [DllImport(BrokerDll, ExactSpelling = true, CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
        [return: MarshalAs(UnmanagedType.I1)]
        private static extern bool RpcbCreateContext(IntPtr broker, string context);

        [DllImport(BrokerDll, ExactSpelling = true, CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
        private static extern void RpcbParamSet(IntPtr broker, int index, int kind, string value);

        [DllImport(BrokerDll, ExactSpelling = true, CallingConvention = CallingConvention.StdCall)]
        private static extern void RpcbCall(IntPtr broker, [Out] byte[] result);

        internal VistaBrokerMenuSession(string address, int port, int signInTimeout, bool signInOnly,
            string accessCode, string verifyCode)
        {
            navigation = new VistaMenuNavigation(ReadMenu, () => CallProcedure(ReadInboxProcedure),
                (query, offset) => CallProcedure(SearchMenuProcedure, query, offset.ToString(CultureInfo.InvariantCulture)));
            var codes = new[] { accessCode, verifyCode };
            brokerThread = new Thread(() => Run(address, port, signInTimeout, signInOnly, codes)) { IsBackground = true };
            brokerThread.SetApartmentState(ApartmentState.STA);
            brokerThread.Start();
        }

        internal Task<VistaMenuPage> OpenGroup(VistaMenuGroup group) => Request(() => navigation.OpenGroup(group));

        internal Task<VistaMenuPage> Submit(string text) => Request(() => navigation.Submit(text));

        internal Task<VistaMenuPage> Select(VistaMenuChoice choice) => Request(() => navigation.Select(choice));

        internal Task<VistaMenuPage> Breadcrumb(int index) => Request(() => navigation.Breadcrumb(index));

        internal Task<VistaMenuPage> Back() => Request(navigation.Back);

        internal Task<VistaMenuPage> TurnMatchPage(bool next) => Request(() => navigation.TurnMatchPage(next));

        internal Task<MailManInboxPage> ListMail(int before) =>
            Request(() => MailManReader.ReadInbox(
                CallProcedure(ListInboxProcedure, before.ToString(CultureInfo.InvariantCulture)), before));

        internal Task<MailManMessage> ReadMail(MailManInboxEntry entry) =>
            Request(() => MailManReader.ReadMessage(entry, after => CallProcedure(ReadMessageProcedure,
                entry.Sequence.ToString(CultureInfo.InvariantCulture), entry.Id.ToString(CultureInfo.InvariantCulture),
                after.ToString(CultureInfo.InvariantCulture))));

        internal Task<MailRecipientSearch> FindMailRecipients(string query) =>
            Request(() => MailManCompose.ReadRecipients(
                CallProcedure(ListMailRecipientsProcedure, MailManCompose.EncodeRecipientQuery(query))));

        internal Task<MailSendResult> SendMail(int recipient, string subject, string body) =>
            Request(() => MailManCompose.ReadSend(
                CallProcedure(SendMailProcedure, MailManCompose.SendParameters(recipient, subject, body))));

        internal Task<string> ReadMailboxContents(string basket) => OpenReport(MailboxContentsProcedure, basket);
        internal Task<string> SearchMail(string query) => OpenReport(SearchMailProcedure, query);
        internal Task<string> InquireOption(string option) => OpenReport(InquireOptionProcedure, option);

        private Task<string> OpenReport(string procedure, string input) =>
            Request(() => MailManReader.ReadOptionReport(
                CallProcedure(procedure, Convert.ToBase64String(Encoding.UTF8.GetBytes(input)))));

        internal Task<FileManFileSearch> SearchFileAttributes(string query, string after) =>
            Request(() => NativeOptionReader.ReadFileSearch(CallProcedure(FileDictionaryProcedure,
                "FILES", Convert.ToBase64String(Encoding.UTF8.GetBytes(query)), after), after));

        internal Task<FileManFileDescription> ReadFileAttributes(string number, string after) =>
            Request(() => NativeOptionReader.ReadFileDescription(CallProcedure(FileDictionaryProcedure,
                "FIELDS", number, after), number, after));

        internal Task<KernelInformationPage> ReadKernelInformation(string option, string frame) =>
            Request(() => NativeOptionReader.ReadKernelInformation(CallProcedure(KernelInformationProcedure,
                option, frame), option, frame));

        internal Task<string> EditDentalAppointment(string mode, string value) =>
            Request(() => CallProcedure("ZVC DENTAL CPM", mode,
                Convert.ToBase64String(Encoding.UTF8.GetBytes(value))));

        internal Task<string> EditDentalTreatment(string mode, string value) =>
            Request(() => CallProcedure("ZVC DENTAL LINE EDIT", mode,
                Convert.ToBase64String(Encoding.UTF8.GetBytes(value))));

        internal Task<string> EnableDentalRerelease(string mode, string value) =>
            Request(() => CallProcedure("ZVC DENTAL RERELEASE", mode,
                Convert.ToBase64String(Encoding.UTF8.GetBytes(value))));

        internal Task<NativeReportPage> ReadDentalReport(string option, string value, string after) =>
            Request(() => MailManReader.ReadNativeReport(CallProcedure("ZVC DENTAL READ REPORT", option,
                Convert.ToBase64String(Encoding.UTF8.GetBytes(value)), after)));

        internal Task<string> EditDentalRecord(string option, string mode, string value) =>
            Request(() => CallProcedure("ZVC DENTAL EDIT", option, mode,
                Convert.ToBase64String(Encoding.UTF8.GetBytes(value))));

        internal Task<NativeReportPage> ReadInlineReport(string option, string input, string after)
        {
            string value = Convert.ToBase64String(Encoding.UTF8.GetBytes(input));
            switch (option)
            {
                case "DENTTYPE":
                    return Request(() => MailManReader.ReadNativeReport(
                        CallProcedure(DentalTypeServiceProcedure, value, after)));
                case "DENTEXM RPT":
                    return Request(() => MailManReader.ReadNativeReport(
                        CallProcedure(DentalExamsProcedure, value, after)));
                case "XQTSHO":
                case "XQTLIST":
                    return Request(() => MailManReader.ReadNativeReport(
                        CallProcedure(MenuTemplateProcedure, option, value)));
                case "ENPM1":
                case "ENPM2":
                    return Request(() => MailManReader.ReadNativeReport(
                        CallProcedure(EngineeringScheduleProcedure, option, value)));
                case "ENPM3":
                    return Request(() => MailManReader.ReadNativeReport(
                        CallProcedure(EngineeringProcedureReport, option, value, after)));
                case "XTPM PATCH INQUIRY":
                    return Request(() => MailManReader.ReadNativeReport(
                        CallProcedure(PatchInquiryProcedure, value)));
                case "FHREC5":
                case "FHREC7":
                case "FHREC9":
                case "FHPRO4":
                case "FHPRO6":
                case "FHING6":
                case "FHING7":
                case "FHING8":
                case "FHING10":
                case "FHING5":
                case "FHING51":
                case "FHING52":
                case "FHPRC3":
                    return Request(() => MailManReader.ReadNativeReport(
                        CallProcedure(DieteticsReportProcedure, option, value, after)));
                case "PSNEXC":
                case "PSNLDG":
                case "PSNMCLS":
                case "PSNOCLS":
                case "PSNONDF":
                case "PSNSUPLY":
                case "PSNVAGN":
                    return Request(() => MailManReader.ReadNativeReport(
                        CallProcedure(PharmacyCatalogProcedure, option, value, after)));
                case "ENPLM20":
                case "ENIT NON-SPACE FILE LOC RPT":
                    return Request(() => MailManReader.ReadNativeReport(
                        CallProcedure(EngineeringViewProcedure, option, value, after)));
                case "ENSPUTL4":
                    return Request(() => MailManReader.ReadNativeReport(
                        CallProcedure(EngineeringBuildingsProcedure, option, value, after)));
                case "ENY2KNULL":
                    return Request(() => MailManReader.ReadNativeReport(
                        CallProcedure(EngineeringY2KProcedure, option, value, after)));
                case "XMQACTIVE":
                case "XMQDISP":
                case "XMQUEUED":
                case "XMQDOMAINS":
                case "XMLATER-REPORT":
                    return Request(() => MailManReader.ReadNativeReport(
                        CallProcedure(MailReportProcedure, option, value, after)));
                case "ENEQ-WARRANTY":
                case "ENEQ-REPLACE":
                case "ENPMHOURS":
                    return Request(() => MailManReader.ReadNativeReport(
                        CallProcedure(EngineeringHoursProcedure, option, value, after)));
                case "ENFS-2162-ACC. NATURE SUMMARY":
                case "ENFS-2162-INJURY SUMMARY":
                case "ENFS-2162-LOCATION SUMMARY":
                case "ENFS-2162-SERVICE SUMMARY":
                    return Request(() => MailManReader.ReadNativeReport(
                        CallProcedure(EngineeringAccidentsProcedure, option, value, after)));
                case "PSNCLPR":
                case "PSNNFL":
                case "PSNPFN":
                case "PSN MED GUIDE":
                    return Request(() => MailManReader.ReadNativeReport(
                        CallProcedure(PharmacyNationalProcedure, option, value, after)));
                case "PSO MGMT REPORT RX COUNTS":
                case "PSO MGMT MONTHLY RX COUNTS":
                    return Request(() => MailManReader.ReadNativeReport(
                        CallProcedure(PharmacyCountsProcedure, option, value, after)));
                case "PSNVIEW":
                case "PSNLOOK":
                case "PSNACT":
                case "PSJI DRUG FORM":
                    return Request(() => MailManReader.ReadNativeReport(
                        CallProcedure(PharmacyInquiryProcedure, option, value, after)));
                case "PSO ALPHA":
                case "PSO SYNONYM":
                case "PSO INACTIVE":
                case "PSO NONFORM":
                    return Request(() => MailManReader.ReadNativeReport(
                        CallProcedure(PharmacyDrugListProcedure, option, value, after)));
                case "HL EDIT APPL PARAM":
                case "HL EDIT LOGICAL LINKS":
                case "HL PRINT VERSION":
                case "HL PRINT MSG TYPE":
                case "HL PROTOCOL MSG FIELDS REPORT":
                    return Request(() => MailManReader.ReadNativeReport(
                        CallProcedure(Hl7ConfigurationProcedure, option, value, after)));
                case "XMMGR-BKFILER-ACT":
                case "XMMGR-BKFILER-STAT":
                case "XMQHIST":
                case "XMMGR-LARGE-MESSAGE-REPORT":
                    return Request(() => MailManReader.ReadNativeReport(
                        CallProcedure(MailStatsProcedure, option, value, after)));
                case "XMLIST":
                    return Request(() => MailManReader.ReadNativeReport(
                        CallProcedure(MailTranscriptsProcedure, value, after)));
                case "LBRY RECIPIENTS":
                    return Request(() => MailManReader.ReadNativeReport(
                        CallProcedure(LibraryRecipientsProcedure, value, after)));
                case "LBRY TITLES ALPHABETICAL":
                case "LBRY TITLES LOCATION":
                case "LBRY GAPS LIST":
                case "LBRY FOR-YOUR-INFORMATION":
                case "LBRY MEDICAL TITLES":
                case "LBRY PATIENT TITLES":
                case "LBRY UNION LISTS":
                case "LBRY NEW LOCAL TITLES":
                    return Request(() => MailManReader.ReadNativeReport(
                        CallProcedure(LibraryTitlesProcedure, option, value, after)));
                case "XUDISPLAY":
                case "XULIST":
                case "XQOOSHOW":
                case "XU-SPY-SHOW":
                    return Request(() => MailManReader.ReadNativeReport(
                        CallProcedure(KernelCatalogProcedure, option, value, after)));
                case "ENINVINV":
                case "ENFS-2162-DISPLAY":
                    return Request(() => MailManReader.ReadNativeReport(
                        CallProcedure(EngineeringDisplayProcedure, option, value, after)));
                case "ENEQ-FAILURE":
                case "ENEQ-SYSTEM":
                case "ENEQHID":
                    return Request(() => MailManReader.ReadNativeReport(
                        CallProcedure(EngineeringEquipmentProcedure, option, value, after)));
                case "ENDSY":
                case "ENPROJSTAT":
                    return Request(() => MailManReader.ReadNativeReport(
                        CallProcedure(EngineeringProjectProcedure, option, value, after)));
                case "FHADMR2":
                case "FHADMR3":
                case "FHADMR5":
                case "FHCMRR2":
                    return Request(() => MailManReader.ReadNativeReport(
                        CallProcedure(DieteticsActivityProcedure, option, value, after)));
                case "FHING11":
                case "FHING13":
                    return Request(() => MailManReader.ReadNativeReport(
                        CallProcedure(DieteticsIngredientsProcedure, option, value, after)));
                case "FHMTKT":
                case "FHPRC11":
                    return Request(() => MailManReader.ReadNativeReport(
                        CallProcedure(DieteticsMenusProcedure, option, value, after)));
                case "FHMTKTR":
                    return Request(() => MailManReader.ReadNativeReport(
                        CallProcedure(TabulatedRecipeProcedure, option, value, after)));
                case "SDCLINIC":
                case "SDCLINLIST":
                case "SD CLN STOP CODE REP":
                    return Request(() => MailManReader.ReadNativeReport(
                        CallProcedure(ClinicCatalogProcedure, option, value, after)));
                case "SD DISPLAY AVAIL REPORT":
                case "SD NOSHOW REPORT":
                case "SDLIST":
                case "SDAM CANCELLED CLINIC RPT":
                    return Request(() => MailManReader.ReadNativeReport(
                        CallProcedure(SchedulingAppointmentsProcedure, option, value, after)));
                case "SDAM RPT WAITING TIME":
                case "SDCLINIC ASSIGNMENT":
                    return Request(() => MailManReader.ReadNativeReport(
                        CallProcedure(SchedulingEnrollmentProcedure, option, value, after)));
                case "DIINQUIRE":
                case "DIPRINT":
                case "DISEARCH":
                    return Request(() => MailManReader.ReadNativeReport(
                        CallProcedure(FileManRecordsProcedure, option, value, after)));
                case "DDXP FORMAT DOCUMENTATION":
                case "DIFG DISPLAY":
                case "DIFG VIEW":
                    return Request(() => MailManReader.ReadNativeReport(
                        CallProcedure(FileManFormatsProcedure, option, value, after)));
                case "XQHELP-LIST":
                case "XQHELP-XREF":
                case "XQHELP-UPDATE":
                case "XUPRINT":
                case "XUXREF":
                case "XQ LIST UNREFERENCED OPTIONS":
                    return Request(() => MailManReader.ReadNativeReport(
                        CallProcedure(KernelReferencesProcedure, option, value, after)));
                case "XTPM PATCH STATISTICS":
                case "XU CHECKSUM REPORT":
                    return Request(() => MailManReader.ReadNativeReport(
                        CallProcedure(KernelStatisticsProcedure, option, value, after)));
                case "DG ABSENCE OUTPUT":
                case "DG ASIH LIST":
                case "DG DISPOSITION SUMMARY":
                case "DG INPATIENT HISTORICAL":
                case "DG INPATIENT LIST":
                case "DG TREATING PRINT":
                case "DG SCHED ADMIT STATS":
                case "DG BED AVAILABILITY":
                    return Request(() => MailManReader.ReadNativeReport(
                        CallProcedure(InpatientReportsProcedure, option, value, after)));
                case "DG INPATIENT INQUIRY EXTENDED":
                case "DG PTF COMPREHENSIVE INQUIRY":
                case "DG REGISTRATION VIEW":
                    return Request(() => MailManReader.ReadNativeReport(
                        CallProcedure(InpatientInquiriesProcedure, option, value, after)));
                default:
                    throw new ArgumentOutOfRangeException(nameof(option));
            }
        }

        internal Task<PatientSearchResult> SearchPatients(string query, string option) =>
            Request(() => PatientInquiry.ReadSearch(
                CallProcedure(SearchPatientsProcedure, PatientInquiry.EncodeQuery(query), option)));

        internal Task<PatientInquiryDetails> InquirePatient(int patientId, string option) =>
            Request(() => PatientInquiry.ReadDetails(CallProcedure(InquirePatientProcedure,
                patientId.ToString(CultureInfo.InvariantCulture), option), patientId));

        private Task<T> Request<T>(Func<T> command)
        {
            var result = new TaskCompletionSource<T>(TaskCreationOptions.RunContinuationsAsynchronously);
            commands.Add(() =>
            {
                try
                {
                    if (ended)
                        throw new VistaMenuSessionEndedException();
                    using (Deadline(NativeCallDeadlineMilliseconds, SignInOutcome.SessionEnded))
                        result.SetResult(command());
                }
                catch (VistaMenuSessionEndedException error)
                {
                    ended = true;
                    result.SetException(error);
                }
                catch (Exception error)
                {
                    result.SetException(error);
                }
            });
            return result.Task;
        }

        private void Run(string address, int port, int signInTimeout, bool signInOnly, string[] codes)
        {
            SignInOutcome outcome = SignInOutcome.BrokerFailure;
            try
            {
                using (Deadline(signInTimeout, SignInOutcome.TimedOut))
                {
                    broker = RpcbCreate();
                    if (broker == IntPtr.Zero)
                        return;
                    RpcbPropSet(broker, "Server", address);
                    RpcbPropSet(broker, "ListenerPort", port.ToString(CultureInfo.InvariantCulture));
                    // Patch 73 authenticates on Connected=1 in TVistaLogin Access/Verify mode.
                    RpcbPropSet(broker, "DebugMode", "0");
                    RpcbPropSet(broker, "ShowErrorMsgs", "1"); // semQuiet
                    RpcbPropSet(broker, "KernelLogIn", "0");
                    RpcbLoginPropSetW(broker, "Mode", "0"); // lmAVCodes
                    RpcbLoginPropSetW(broker, "PromptDivision", "0");
                    try
                    {
                        RpcbLoginPropSetW(broker, "AccessCode", codes[0]);
                        RpcbLoginPropSetW(broker, "VerifyCode", codes[1]);
                        RpcbPropSet(broker, "Connected", "1");
                        if (!IsConnected())
                        {
                            outcome = ReadSignInOutcome();
                            return;
                        }
                    }
                    finally
                    {
                        Array.Clear(codes, 0, codes.Length);
                        RpcbLoginPropSetW(broker, "AccessCode", "");
                        RpcbLoginPropSetW(broker, "VerifyCode", "");
                    }
                }

                if (signInOnly)
                {
                    outcome = SignInOutcome.SignedIn;
                    return;
                }

                outcome = SignInOutcome.MenuUnavailable;
                using (Deadline(NativeCallDeadlineMilliseconds, SignInOutcome.MenuUnavailable))
                {
                    RpcbPropSet(broker, "RPCTimeLimit", "18");
                    if (!RpcbCreateContext(broker, ContextName))
                        return;
                    FirstPage = navigation.OpenGroup(VistaMenuGroup.Primary);
                }

                outcome = SignInOutcome.SignedIn;
                startup.SetResult(outcome);
                foreach (var command in commands.GetConsumingEnumerable())
                    command();
            }
            catch (Exception)
            {
                // The cover reports only the phase of failure. Broker payloads are not logged.
            }
            finally
            {
                Array.Clear(codes, 0, codes.Length);
                try
                {
                    if (broker != IntPtr.Zero)
                    {
                        using (Deadline(NativeCallDeadlineMilliseconds, outcome))
                            RpcbFree(broker);
                    }
                }
                finally
                {
                    startup.TrySetResult(outcome);
                }
            }
        }

        private SignInOutcome ReadSignInOutcome()
        {
            // The stock ABI copies a NUL-terminated UTF-16 string without a length.
            // Expose only known sign-on outcomes, never a raw Broker response.
            var message = new byte[65536];
            try
            {
                RpcbLoginPropGetW(broker, "ErrorText", message);
                int end = 0;
                while (end < message.Length && (message[end] != 0 || message[end + 1] != 0))
                    end += 2;
                switch (Encoding.Unicode.GetString(message, 0, end))
                {
                    case "Invalid Access/Verify Codes": return SignInOutcome.InvalidCodes;
                    case "Expired Verify Code": return SignInOutcome.VerifyCodeChangeRequired;
                    case "No Division Selected": return SignInOutcome.DivisionRequired;
                    default: return SignInOutcome.BrokerFailure;
                }
            }
            finally
            {
                Array.Clear(message, 0, message.Length);
            }
        }

        private string ReadMenu(VistaMenuGroup group, string path, int offset)
        {
            string section = group == VistaMenuGroup.Primary ? "P" :
                group == VistaMenuGroup.Secondary ? "S" : "C";
            return CallProcedure(ReadMenuProcedure, section, path, offset.ToString(CultureInfo.InvariantCulture));
        }

        private string CallProcedure(string procedure, params string[] parameters)
        {
            try
            {
                if (!IsConnected())
                    throw new VistaMenuSessionEndedException();

                RpcbPropSet(broker, "ClearParameters", "1");
                RpcbPropSet(broker, "RemoteProcedure", procedure);
                for (int index = 0; index < parameters.Length; index++)
                    RpcbParamSet(broker, index, 0, parameters[index]);
                // The workspace RPCs are bounded to at most 8 KiB. The DLL API does not take a capacity.
                var result = new byte[65536];
                RpcbCall(broker, result);
                if (!IsConnected())
                    throw new VistaMenuSessionEndedException();
                int end = Array.IndexOf(result, (byte)0);
                if (end < 0 || end > 8192)
                    return null;
                for (int index = 0; index < end; index++)
                    if (result[index] > 127)
                        return null;
                return Encoding.ASCII.GetString(result, 0, end);
            }
            catch (SEHException)
            {
                throw new VistaMenuSessionEndedException();
            }
        }

        private bool IsConnected()
        {
            var result = new byte[256];
            RpcbPropGet(broker, "Connected", result);
            return result[0] == (byte)'1' && result[1] == 0;
        }

        private static System.Threading.Timer Deadline(int milliseconds, SignInOutcome outcome)
        {
            return new System.Threading.Timer(_ => Environment.Exit((int)outcome),
                null, milliseconds, Timeout.Infinite);
        }

        public void Dispose()
        {
            commands.CompleteAdding();
            brokerThread.Join();
            commands.Dispose();
        }
    }
}
