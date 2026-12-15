using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace VistaStartup
{
    internal partial class VistaDentalTreatmentForm : Form
    {
        private static readonly string[] Disciplines =
        {
            "Prophylaxis", "Periodontics", "Endodontics", "Restorative",
            "Surgery", "Crown and bridge", "Removable prosthetics"
        };
        private readonly Func<string, string, Task<string>> request;
        private readonly Func<string, string, Task<string>> editRequest;
        private readonly bool release;
        private string patient = "", plan = "", snapshot = "";
        private string preview = "", approval = "";
        private bool busy, editing;

        public VistaDentalTreatmentForm()
        {
            InitializeComponent();
        }

        internal VistaDentalTreatmentForm(Func<string, string, Task<string>> request, bool release) : this(request, release, null)
        {
        }

        internal VistaDentalTreatmentForm(Func<string, string, Task<string>> request, bool release,
            Func<string, string, Task<string>> editRequest) : this()
        {
            this.request = request ?? throw new ArgumentNullException(nameof(request));
            this.release = release;
            this.editRequest = editRequest;
            editTreatment.Visible = release && editRequest != null;
            if (release)
            {
                Text = "Enable Treatment Re-release";
                lookupLabel.AutoSize = true;
                selectionLabel.AutoSize = true;
                lookupLabel.Text = "Dental station";
                selectionLabel.Text = "Treatment #record or exact release date (YYYY-MM-DD)";
                selection.AccessibleName = selectionLabel.Text;
                lookup.AccessibleName = lookupLabel.Text;
                mode.Visible = true;
                mode.SelectedIndex = 0;
                open.Text = "Preview";
                find.Text = "List released treatments";
                save.Text = "Enable re-release";
                newPlan.Visible = providers.Visible = providerSearch.Visible = planNumber.Visible = rx.Visible =
                    planNumberLabel.Visible = rxLabel.Visible = generated.Visible = procedures.Visible = false;
                status.Text = "Enter a station and list released treatments. Preview the selection before enabling re-release.";
            }
            else
            {
                Text = "CPM Appointment Entry";
                foreach (string discipline in Disciplines)
                    procedures.Rows.Add(discipline, "", "");
                status.Text = "Find a patient, select a plan, or choose New plan.";
            }
            UpdateControls();
            Shown += (sender, e) => lookup.Focus();
        }

        private void SelectionChanged(object sender, EventArgs e)
        {
            if (release)
            {
                preview = approval = "";
                UpdateControls();
            }
        }

        private async void Find_Click(object sender, EventArgs e)
        {
            string value = lookup.Text.Trim();
            if (release)
                await Execute("FIND", value);
            else if (ReadId(value, out string id))
            {
                if (id != patient)
                    ClearPlan();
                await Execute("PLANS", id);
            }
            else
                await Execute("FIND", value.Length == 0 ? "?" : value);
        }

        private async void Open_Click(object sender, EventArgs e)
        {
            if (release)
            {
                preview = approval = "";
                await Execute("PREVIEW", ReleaseInput());
            }
            else if (ReadId(lookup.Text.Trim(), out string id) && ReadId(selection.Text.Trim(), out string planId))
                await Execute("OPEN", id + "\n" + planId);
            else
                status.Text = "Enter a patient #record and a plan #record from the lookup.";
        }

        private async void Providers_Click(object sender, EventArgs e) =>
            await Execute("PROVIDER", providerSearch.Text.Trim());

        private async void Help_Click(object sender, EventArgs e) =>
            await Execute("FIND", "?");

        private async void NewPlan_Click(object sender, EventArgs e)
        {
            if (!ReadId(lookup.Text.Trim(), out string id))
            {
                status.Text = "Select a patient by #record before starting a new plan.";
                return;
            }
            ClearPlan();
            await Execute("PLANS", id, true);
        }

        private async void EditTreatment_Click(object sender, EventArgs e)
        {
            if (busy || editRequest == null || mode.SelectedIndex != 0 || approval.Length == 0 || preview != ReleaseInput())
                return;

            using (var editor = new VistaDentalLineEditForm(editRequest, lookup.Text.Trim(), selection.Text.Trim()))
            {
                DialogResult result = editor.ShowDialog(this);
                if (result == DialogResult.Abort)
                {
                    DialogResult = DialogResult.Abort;
                    return;
                }
                if (editor.Saved)
                {
                    preview = approval = "";
                    if (!string.IsNullOrEmpty(editor.SavedStation))
                        lookup.Text = editor.SavedStation;
                    selection.Text = "#" + editor.RecordId;
                    await Execute("PREVIEW", ReleaseInput());
                }
            }
            if (!IsDisposed)
                selection.Focus();
        }

        private async void Save_Click(object sender, EventArgs e)
        {
            if (release)
            {
                if (approval.Length == 0 || preview != ReleaseInput())
                    return;
                if (MessageBox.Show(this, "Enable re-release for the treatments listed in the preview?",
                    "Confirm treatment re-release", MessageBoxButtons.YesNo, MessageBoxIcon.Question,
                    MessageBoxDefaultButton.Button2) == DialogResult.Yes)
                    await Execute("COMMIT", preview + "\n" + approval + "\nENABLE");
                return;
            }

            if (!editing || !ReadId(lookup.Text.Trim(), out string id) || patient != id)
            {
                status.Text = "Open a plan or start a new plan for the selected patient.";
                return;
            }
            procedures.EndEdit();
            if (!string.IsNullOrEmpty(plan) && (!ReadId(selection.Text.Trim(), out string selectedPlan) || plan != selectedPlan))
            {
                status.Text = "Open the selected plan before saving.";
                return;
            }
            var body = new List<string> { patient, plan, snapshot, planNumber.Text.Trim(), rx.Text.Trim() };
            foreach (DataGridViewRow row in procedures.Rows)
            {
                body.Add((row.Cells[1].Value as string ?? "").Trim());
                body.Add((row.Cells[2].Value as string ?? "").Trim());
            }
            if (body.Any(value => value.IndexOfAny(new[] { '\r', '\n', '\0' }) >= 0))
            {
                status.Text = "Use one line per input field.";
                return;
            }
            await Execute("SAVE", string.Join("\n", body));
        }

        private string ReleaseInput() => string.Join("\n", lookup.Text.Trim(),
            mode.SelectedIndex == 0 ? "RECORD" : "DATE", selection.Text.Trim());

        private async Task Execute(string action, string input, bool beginPlan = false)
        {
            if (busy || request == null)
                return;
            if (Encoding.UTF8.GetByteCount(input) > 321)
            {
                status.Text = "The input is too long.";
                return;
            }

            busy = true;
            UpdateControls();
            status.Text = "Working...";
            try
            {
                string reply = await request(action, input);
                string[] fields = reply?.TrimEnd('\r', '\n').Split('|');
                int bodyIndex = release ? 4 : 3;
                if (fields == null || fields.Length != bodyIndex + 1 ||
                    fields[0] != (release ? "DENTREL" : "DENTCPM") || fields[1] != "1")
                    throw new InvalidDataException();
                string text = new UTF8Encoding(false, true).GetString(Convert.FromBase64String(fields[bodyIndex]));
                string[] lines = text.Replace("\r\n", "\n").Split('\n');

                if (release)
                {
                    if (action == "PREVIEW" && fields[2] == "OK" && fields[3].Length > 0)
                    {
                        preview = input;
                        approval = fields[3];
                    }
                    if (action == "COMMIT")
                        preview = approval = "";
                    output.Text = string.Join(Environment.NewLine, lines);
                    status.Text = fields[2] == "OK" ? (action == "PREVIEW" ? "Review the selection, then choose Enable re-release." : "")
                        : ErrorText(fields[2], text);
                    return;
                }
                if (beginPlan && (fields[2] == "OK" || fields[2] == "EMPTY") && ReadId(input, out string id))
                {
                    patient = id;
                    selection.Clear();
                    editing = true;
                    status.Text = "New plan. The generation date is set when you save.";
                    planNumber.Focus();
                    return;
                }
                if (fields[2] != "OK")
                {
                    output.Text = string.Join(Environment.NewLine, lines);
                    status.Text = ErrorText(fields[2], text);
                    return;
                }
                if (action == "SAVE" || action == "OPEN")
                {
                    if (lines.Length != 20 || !ReadId(lines[0], out patient) ||
                        !ReadId(lines[1], out plan) || lines[2].Length == 0)
                        throw new InvalidDataException();
                    snapshot = lines[2];
                    lookup.Text = "#" + patient;
                    selection.Text = "#" + plan;
                    generated.Text = "Date generated " + lines[3];
                    planNumber.Text = lines[4];
                    rx.Text = lines[5];
                    for (int i = 0; i < Disciplines.Length; i++)
                    {
                        procedures.Rows[i].Cells[1].Value = lines[6 + i * 2];
                        procedures.Rows[i].Cells[2].Value = lines[7 + i * 2];
                    }
                    editing = true;
                    status.Text = action == "SAVE" ? "Appointment plan saved." : "Appointment plan opened.";
                    if (rx.Text == "Y")
                        status.Text += " Make sure the patient has the prescription.";
                    return;
                }
                output.Text = string.Join(Environment.NewLine, lines.Select(line => line.Contains("\t")
                    ? "#" + line.Replace("\t", "   ") : line));
                status.Text = action == "PROVIDER" ? "Enter the provider #record in the relevant row."
                    : "Use the #record shown in the results.";
            }
            catch (VistaMenuSessionEndedException)
            {
                busy = false;
                DialogResult = DialogResult.Abort;
            }
            catch (Exception error) when (error is InvalidDataException || error is FormatException ||
                error is DecoderFallbackException || error is InvalidOperationException)
            {
                status.Text = "VistA could not complete the request.";
            }
            finally
            {
                busy = false;
                if (!IsDisposed)
                    UpdateControls();
            }
        }

        private void ClearPlan()
        {
            patient = plan = snapshot = "";
            editing = false;
            generated.Text = "";
            planNumber.Clear();
            rx.Clear();
            foreach (DataGridViewRow row in procedures.Rows)
                row.Cells[1].Value = row.Cells[2].Value = "";
            UpdateControls();
        }

        private void UpdateControls()
        {
            lookup.ReadOnly = selection.ReadOnly = providerSearch.ReadOnly = busy;
            mode.Enabled = find.Enabled = open.Enabled = newPlan.Enabled = providers.Enabled = help.Enabled = close.Enabled = !busy;
            save.Enabled = !busy && (release ? approval.Length > 0 : editing);
            editTreatment.Enabled = !busy && release && editRequest != null && mode.SelectedIndex == 0 && approval.Length > 0;
            procedures.ReadOnly = planNumber.ReadOnly = rx.ReadOnly = busy || !editing;
        }

        protected override bool ProcessCmdKey(ref Message message, Keys keyData)
        {
            if (!busy && keyData == Keys.Enter && selection.Focused)
            {
                open.PerformClick();
                return true;
            }
            if (!busy && !release && keyData == Keys.Enter && providerSearch.Focused)
            {
                providers.PerformClick();
                return true;
            }
            return base.ProcessCmdKey(ref message, keyData);
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (busy)
                e.Cancel = true;
            base.OnFormClosing(e);
        }

        private void Close_Click(object sender, EventArgs e) => Close();

        private static string ErrorText(string state, string message) =>
            message.Length > 0 ? message : state == "NO_ACCESS" ? "This option is unavailable for the signed-in user."
            : "VistA could not complete the request.";

        private static bool ReadId(string value, out string id)
        {
            id = value.StartsWith("#", StringComparison.Ordinal) ? value.Substring(1) : value;
            return id.Length <= 10 && long.TryParse(id, NumberStyles.None, CultureInfo.InvariantCulture, out long number)
                && number > 0 && id[0] != '0';
        }
    }
}
