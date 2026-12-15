using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace VistaStartup
{
    internal partial class VistaDentalOptionForm : Form
    {
        private readonly Label[] labels;
        private readonly TextBox[] fields;
        private readonly Func<string, string, Task<NativeReportPage>> report;
        private readonly Func<string, string, Task<string>> edit;
        private readonly int fieldCount;
        private readonly bool canAdd;
        private readonly bool immutableName;
        private bool patientLookup;
        private readonly Stack<string> history = new Stack<string>();
        private string query, cursor = "", following = "";
        private string record = "", version = "";
        private bool busy, adding;

        public VistaDentalOptionForm()
        {
            InitializeComponent();
            labels = new[] { label1, label2, label3, label4, label5, label6, label7, label8 };
            fields = new[] { value1, value2, value3, value4, value5, value6, value7, value8 };
        }

        internal VistaDentalOptionForm(string title, string[] prompts,
            Func<string, string, Task<NativeReportPage>> report) : this()
        {
            Text = title;
            this.report = report;
            fieldCount = prompts.Length;
            Configure(prompts);
        }

        internal VistaDentalOptionForm(string title, string[] prompts,
            Func<string, string, Task<string>> edit, bool canAdd, bool immutableName) : this()
        {
            Text = title;
            this.edit = edit;
            this.canAdd = canAdd;
            this.immutableName = immutableName;
            fieldCount = prompts.Length;
            Configure(prompts);
            status.Text = "Enter a name or #record number. Enter ? for help.";
        }


        internal static VistaDentalOptionForm CreateDentalForm(string option, VistaBrokerMenuSession session)
        {
            const string station = "Dental station";
            const string start = "Start date (YYYY-MM-DD)";
            const string end = "End date (YYYY-MM-DD)";
            const string released = "Released data only (Y/N)";
            const string third = "Include third page (Y/N)";
            const string dollars = "Include dollar values (Y/N)";
            const string period = "Report month (YYYY-MM) or #record";
            const string provider = "Provider name or number";
            const string select = "Find by name or #record";
            Func<string, string, Task<NativeReportPage>> report = (value, after) => session.ReadDentalReport(option, value, after);
            Func<string, string, Task<string>> edit = (mode, value) => session.EditDentalRecord(option, mode, value);
            switch (option)
            {
                case "DENTCPM PRINT":
                    return new VistaDentalOptionForm("Print Appointment Schedule",
                        new[] { "Dental patient name or #record", "Appointment or #record" }, report) { patientLookup = true };
                case "DENTADM RPT": return new VistaDentalOptionForm("Administrative Report", new[] { station, period }, report);
                case "DENTFEE RPT": return new VistaDentalOptionForm("Fee Basis Report", new[] { station, period }, report);
                case "DENT SIT/VIS RPT": return new VistaDentalOptionForm("Sittings/Visits Report", new[] { station, start, end, released }, report);
                case "DENTTREATCLINIC RPT": return new VistaDentalOptionForm("Summary by Clinic", new[] { station, start, end, third, dollars }, report);
                case "DENTTREATPROV RPT": return new VistaDentalOptionForm("Summary by Provider", new[] { station, start, end, released, "First provider number", "Last provider number", third, dollars }, report);
                case "DENTTREATSIT RPT": return new VistaDentalOptionForm("Individual Sittings", new[] { station, start, end }, report);
                case "DENTTREATSITPROV RPT": return new VistaDentalOptionForm("Sittings by Provider", new[] { station, start, end, released, provider }, report);
                case "DENTPROV EDIT": return new VistaDentalOptionForm("Provider Edit", new[] { select, provider, "Dental provider number", "Status (inactive or blank)" }, edit, true, true);
                case "DENTSITE EDIT": return new VistaDentalOptionForm("Site Parameters Edit", new[] { select, "Station.Division", "Card reader device", "Transmit via VADATS (YES/NO)" }, edit, true, false);
                case "DENTSERVICE EDIT": return new VistaDentalOptionForm("Type of Service Edit", new[] { select, "Service name", "CTV", "Dollar value" }, edit, false, false);
                default: return null;
            }
        }

        private void Configure(string[] prompts)
        {
            for (int i = 0; i < fields.Length; i++)
            {
                if (i < prompts.Length)
                    fields[i].AccessibleName = labels[i].Text = prompts[i];
                else
                    fields[i].Visible = labels[i].Visible = false;
            }
            add.Visible = edit != null && canAdd;
            save.Visible = edit != null;
            previous.Visible = next.Visible = false;
            SetBusy(false);
            Shown += (s, e) => fields[0].Focus();
        }

        private async void Submit_Click(object sender, EventArgs e)
        {
            if (busy)
                return;
            if (edit == null)
            {
                string first = fields[0].Text.Trim();
                await ReadReport(first == "?" || first == "??" ? first
                    : string.Join("|", fields.Take(fieldCount).Select(field => field.Text.Trim())).TrimEnd('|'), "", 0);
            }
            else if (adding || fields.Skip(1).Any(field => field.Focused))
            {
                status.Text = "Use Save to apply the displayed fields.";
            }
            else
            {
                string selection = fields[0].Text.Trim();
                if (TryId(selection.TrimStart('#')))
                    await EditRecord("OPEN", selection.TrimStart('#'));
                else
                    await EditRecord("FIND", selection);
            }
        }

        private async void Help_Click(object sender, EventArgs e)
        {
            if (edit == null)
                await ReadReport("?", "", 0);
            else
                await EditRecord("FIND", "?");
        }

        private async void Lookup_Click(object sender, EventArgs e)
        {
            if (edit == null)
                await ReadReport(patientLookup ? "??|" + fields[0].Text.Trim() : "??", "", 0);
            else
                await EditRecord("FIND", "??");
        }

        private async void Previous_Click(object sender, EventArgs e)
        {
            if (history.Count > 0)
                await ReadReport(query, history.Peek(), -1);
        }

        private async void Next_Click(object sender, EventArgs e)
        {
            if (following.Length > 0)
                await ReadReport(query, following, 1);
        }

        private void Add_Click(object sender, EventArgs e)
        {
            if (busy)
                return;
            adding = true;
            record = version = "";
            for (int i = 1; i < fieldCount; i++)
                fields[i].Clear();
            status.Text = "Enter the new record values, then choose Save.";
            SetBusy(false);
            fields[1].Focus();
        }

        private async void Save_Click(object sender, EventArgs e)
        {
            if (busy || (!adding && record.Length == 0))
                return;
            var values = fields.Skip(1).Take(3).Select(box => box.Text.Trim());
            var parts = adding ? values : new[] { record, version }.Concat(values);
            await EditRecord(adding ? "ADD" : "SAVE", string.Join("\n", parts));
        }

        private void Close_Click(object sender, EventArgs e) => Close();

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (busy)
                e.Cancel = true;
            base.OnFormClosing(e);
        }

        private void SetBusy(bool value)
        {
            busy = value;
            submit.Enabled = help.Enabled = lookup.Enabled = close.Enabled = !value;
            previous.Visible = history.Count > 0;
            next.Visible = following.Length > 0;
            previous.Enabled = next.Enabled = !value;
            add.Enabled = !value && !adding;
            save.Enabled = !value && (adding || record.Length != 0);
            for (int i = 0; i < fields.Length; i++)
                fields[i].ReadOnly = value || (edit != null && i > 0
                    && ((!adding && record.Length == 0) || (i == 1 && immutableName && !adding)));
        }

        private async Task ReadReport(string text, string after, int direction)
        {
            if (busy)
                return;
            if (text.IndexOfAny(new[] { '\r', '\n' }) >= 0
                || (direction == 0 && fields.Take(fieldCount).Any(box => box.Text.Contains("|"))))
            {
                status.Text = "Remove the vertical bar from the report fields.";
                return;
            }
            SetBusy(true);
            try
            {
                status.Text = "Loading report...";
                NativeReportPage page = await report(text, after);
                if (page.After.Length != 0 && page.After == after)
                    throw new InvalidDataException();
                status.Text = page.Error;
                if (page.Error.Length != 0)
                    return;
                output.Text = page.Body;
                if (direction == 0) history.Clear();
                if (direction > 0) history.Push(cursor);
                if (direction < 0) history.Pop();
                query = text;
                cursor = after;
                following = page.After;
            }
            catch (VistaMenuSessionEndedException)
            {
                SetBusy(false);
                DialogResult = DialogResult.Abort;
            }
            catch (Exception)
            {
                status.Text = "VistA could not complete the report.";
            }
            finally
            {
                if (!IsDisposed)
                    SetBusy(false);
            }
        }

        private async Task EditRecord(string mode, string value)
        {
            if (busy)
                return;
            SetBusy(true);
            try
            {
                string response = await edit(mode, value);
                string[] wire = response?.TrimEnd('\r', '\n').Split('|');
                if (wire == null || wire.Length != 4 || wire[0] != "DENTEDIT" || wire[1] != "1")
                    throw new InvalidDataException();
                string body = new UTF8Encoding(false, true).GetString(Convert.FromBase64String(wire[3]));
                string[] lines = body.Replace("\r\n", "\n").Split('\n');
                if (wire[2] != "OK")
                {
                    status.Text = body.Length > 0 ? body : wire[2] == "NO_ACCESS"
                        ? "This option is unavailable for the signed-in user." : "VistA could not complete the request.";
                    return;
                }
                if (mode == "FIND")
                {
                    output.Text = string.Join(Environment.NewLine, lines.Select(line => "#" + line.Replace("\t", "   ")));
                    status.Text = "Enter # followed by a record number to open it.";
                    return;
                }

                if (lines.Length != 5 || !TryId(lines[0]) || string.IsNullOrEmpty(lines[1]))
                    throw new InvalidDataException();
                record = lines[0];
                version = lines[1];
                adding = false;
                fields[0].Text = "#" + record;
                for (int i = 1; i <= 3; i++)
                    fields[i].Text = lines[i + 1];
                status.Text = mode == "OPEN" ? "Record loaded." : "Record saved.";
            }
            catch (VistaMenuSessionEndedException)
            {
                SetBusy(false);
                DialogResult = DialogResult.Abort;
            }
            catch (Exception)
            {
                status.Text = "VistA could not complete the request.";
            }
            finally
            {
                if (!IsDisposed)
                    SetBusy(false);
            }
        }

        private static bool TryId(string text) =>
            long.TryParse(text, System.Globalization.NumberStyles.None,
                System.Globalization.CultureInfo.InvariantCulture, out long id) && id > 0;
    }
}
