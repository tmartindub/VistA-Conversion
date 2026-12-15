using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace VistaStartup
{
    internal partial class VistaDentalLineEditForm : Form
    {
        private static readonly HashSet<string> EditableKinds = new HashSet<string>(StringComparer.Ordinal)
        {
            "DATE", "STATION", "PROVIDER", "PATIENT", "CATEGORY", "BED", "SET", "NUMBER"
        };
        private const int RequestByteLimit = 768;
        private static readonly UTF8Encoding Utf8 = new UTF8Encoding(false, true);

        private readonly Func<string, string, Task<string>> request;
        private readonly string station;
        private readonly string selection;
        private string recordId = "", snapshot = "", lookupField = "";
        private bool busy, saved, sessionEnded;

        public VistaDentalLineEditForm()
        {
            InitializeComponent();
        }

        internal VistaDentalLineEditForm(Func<string, string, Task<string>> request, string station, string selector)
            : this()
        {
            this.request = request ?? throw new ArgumentNullException(nameof(request));
            this.station = station ?? throw new ArgumentNullException(nameof(station));
            selection = selector ?? throw new ArgumentNullException(nameof(selector));
        }

        internal string RecordId => recordId;
        internal bool Saved => saved;
        internal string SavedStation { get; private set; }

        protected override async void OnShown(EventArgs e)
        {
            base.OnShown(e);
            if (request == null)
                return;

            await ExecuteAsync("OPEN", station + "\n" + selection, reply =>
            {
                if (reply.Status != "OK")
                {
                    status.Text = ErrorText(reply);
                    return;
                }

                RecordData record = ReadRecord(reply.Body);
                recordId = record.Id;
                snapshot = record.Snapshot;
                heading.Text = "Treatment #" + recordId + "   •   " + record.Template;
                fields.Rows.Clear();
                foreach (FieldData field in record.Fields)
                {
                    int index = fields.Rows.Add(field.Label, field.DisplayValue, field.EditValue);
                    var row = fields.Rows[index];
                    row.Tag = field;
                    if (!field.CanEdit)
                        row.Cells[newValue.Index].ReadOnly = true;
                    row.Cells[newValue.Index].ToolTipText = field.CanEdit
                        ? "Enter a new value or clear the field."
                        : "This field is read-only.";
                }
                status.Text = "Review the current values and enter any changes you want to save.";
            });
            if (IsDisposed || Disposing)
                return;

            foreach (DataGridViewRow row in fields.Rows)
            {
                if (row.Tag is FieldData field && field.CanEdit)
                {
                    fields.CurrentCell = row.Cells[newValue.Index];
                    fields.Focus();
                    return;
                }
            }
            cancel.Focus();
        }

        private async void Lookup_Click(object sender, EventArgs e)
        {
            FieldData field = SelectedField();
            if (field == null || !field.CanLookUp || busy)
                return;

            lookupResults.Items.Clear();
            await ExecuteAsync("LOOKUP", field.Number + "\n" + lookupTerm.Text.Trim(), reply =>
            {
                if (reply.Status != "OK")
                {
                    status.Text = ErrorText(reply);
                    return;
                }
                foreach (string line in ReadLines(reply.Body))
                {
                    string[] values = line.Split('\t');
                    if (values.Length != 2 || !CellText(values[0], 90) || !CellText(values[1], 180))
                        throw new InvalidDataException();
                    lookupResults.Items.Add(new LookupChoice(values[0], values[1]));
                }
                if (lookupResults.Items.Count > 0)
                {
                    lookupResults.SelectedIndex = 0;
                    status.Text = "Select a result and choose Use value.";
                    lookupResults.Focus();
                }
                else
                    status.Text = "No matching values.";
            });
        }

        private void ApplyValue_Click(object sender, EventArgs e)
        {
            if (busy || !(lookupResults.SelectedItem is LookupChoice choice))
                return;

            FieldData field = SelectedField();
            if (field == null || !field.CanLookUp)
                return;

            if (!fields.EndEdit())
                return;
            fields.CurrentRow.Cells[newValue.Index].Value = choice.Value;
            fields.CurrentCell = fields.CurrentRow.Cells[newValue.Index];
            fields.Focus();
            UpdateControls();
        }

        private async void Save_Click(object sender, EventArgs e)
        {
            if (busy || snapshot.Length == 0 || !fields.EndEdit())
                return;

            var changes = new List<string>();
            foreach (DataGridViewRow row in fields.Rows)
            {
                if (!(row.Tag is FieldData field) || !field.CanEdit)
                    continue;
                string value = CellValue(row);
                if (string.Equals(value, field.EditValue, StringComparison.Ordinal))
                    continue;
                if (!CellText(value, 80))
                {
                    status.Text = "Enter a single value for " + field.Label + ".";
                    fields.CurrentCell = row.Cells[newValue.Index];
                    fields.Focus();
                    return;
                }
                changes.Add(field.Number + "\t" + value);
            }
            if (changes.Count == 0)
            {
                status.Text = "There are no changes to save.";
                return;
            }

            string input = station + "\n" + recordId + "\n" + snapshot + "\n";
            string delta = "\n" + string.Join("\n", changes);
            Response result = null;
            await ExecuteAsync("SAVE", input + "CHECK" + delta, reply => result = reply);
            if (result == null || IsDisposed || Disposing)
                return;
            if (result.Status == "WARN")
            {
                DialogResult answer = MessageBox.Show(this, ErrorText(result) + "\r\n\r\nSave these changes?",
                    "Confirm Dental treatment changes", MessageBoxButtons.YesNo, MessageBoxIcon.Warning,
                    MessageBoxDefaultButton.Button2);
                if (answer != DialogResult.Yes)
                {
                    status.Text = "Changes are still in the editor.";
                    return;
                }
                result = null;
                await ExecuteAsync("SAVE", input + "CONFIRM" + delta, reply => result = reply);
                if (result == null || IsDisposed || Disposing)
                    return;
            }
            if (result.Status != "OK")
            {
                status.Text = ErrorText(result);
                return;
            }

            try
            {
                RecordData record = ReadRecord(result.Body);
                recordId = record.Id;
                foreach (FieldData field in record.Fields)
                    if (field.Number == ".3")
                        SavedStation = field.EditValue;
                saved = true;
                DialogResult = DialogResult.OK;
            }
            catch (InvalidDataException)
            {
                // An OK reply means the write completed. Do not invite a duplicate Save.
                saved = true;
                snapshot = "";
                status.Text = "VistA saved the treatment but could not refresh the saved values. Close and preview it again.";
                UpdateControls();
            }
        }

        private async Task ExecuteAsync(string mode, string input, Action<Response> handle)
        {
            if (busy || request == null)
                return;
            try
            {
                if (Utf8.GetByteCount(input) > RequestByteLimit)
                {
                    status.Text = "This request is too long. Shorten the values before trying again.";
                    return;
                }
            }
            catch (EncoderFallbackException)
            {
                status.Text = "One of the values contains an unsupported character.";
                return;
            }

            busy = true;
            status.Text = "Working…";
            UpdateControls();
            try
            {
                Response response = ReadResponse(await request(mode, input));
                if (!IsDisposed && !Disposing)
                    handle(response);
            }
            catch (VistaMenuSessionEndedException)
            {
                busy = false;
                sessionEnded = true;
                DialogResult = DialogResult.Abort;
            }
            catch (Exception error) when (error is InvalidDataException || error is FormatException ||
                error is DecoderFallbackException || error is InvalidOperationException)
            {
                if (!IsDisposed && !Disposing)
                    status.Text = "VistA could not complete the treatment request.";
            }
            finally
            {
                busy = false;
                if (!IsDisposed && !Disposing)
                    UpdateControls();
            }
        }

        private void FieldSelectionChanged(object sender, EventArgs e)
        {
            string number = SelectedField()?.Number ?? "";
            if (number != lookupField)
            {
                lookupField = number;
                lookupTerm.Clear();
                lookupResults.Items.Clear();
            }
            UpdateControls();
        }

        private void LookupSelectionChanged(object sender, EventArgs e) => UpdateControls();

        private void LookupTerm_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter && lookup.Enabled)
            {
                lookup.PerformClick();
                e.SuppressKeyPress = true;
            }
        }

        private void Cancel_Click(object sender, EventArgs e) => Close();

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (busy && e.CloseReason == CloseReason.UserClosing)
                e.Cancel = true;
            else if (!saved && !sessionEnded && e.CloseReason == CloseReason.UserClosing)
            {
                fields.EndEdit();
                if (HasChanges() && MessageBox.Show(this, "Discard the unsaved treatment changes?",
                    "Close treatment editor", MessageBoxButtons.YesNo, MessageBoxIcon.Question,
                    MessageBoxDefaultButton.Button2) != DialogResult.Yes)
                    e.Cancel = true;
            }
            base.OnFormClosing(e);
        }

        private bool HasChanges()
        {
            foreach (DataGridViewRow row in fields.Rows)
                if (row.Tag is FieldData field && field.CanEdit && CellValue(row) != field.EditValue)
                    return true;
            return false;
        }

        private void UpdateControls()
        {
            FieldData field = SelectedField();
            bool find = !busy && snapshot.Length > 0 && field != null && field.CanLookUp;
            fields.ReadOnly = busy || snapshot.Length == 0;
            if (!fields.ReadOnly)
            {
                fieldName.ReadOnly = currentValue.ReadOnly = true;
                foreach (DataGridViewRow row in fields.Rows)
                    if (row.Tag is FieldData item)
                        row.Cells[newValue.Index].ReadOnly = !item.CanEdit;
            }
            lookupTerm.ReadOnly = !find;
            lookup.Enabled = find;
            applyValue.Enabled = find && lookupResults.SelectedIndex >= 0;
            lookupResults.Enabled = find;
            save.Enabled = !busy && snapshot.Length > 0;
            cancel.Enabled = !busy;
        }

        private FieldData SelectedField() => fields.CurrentRow?.Tag as FieldData;

        private string CellValue(DataGridViewRow row) => (row.Cells[newValue.Index].Value as string ?? "").Trim();

        private static Response ReadResponse(string value)
        {
            string[] pieces = value?.TrimEnd('\r', '\n').Split('|');
            if (pieces == null || pieces.Length != 4 || pieces[0] != "DENTLINE" || pieces[1] != "1" ||
                !CellText(pieces[2], 30) || pieces[2].Length == 0 || pieces[3].Length > 8192)
                throw new InvalidDataException();
            string body = Utf8.GetString(Convert.FromBase64String(pieces[3]));
            if (body.IndexOf('\0') >= 0)
                throw new InvalidDataException();
            return new Response(pieces[2], body);
        }

        private static RecordData ReadRecord(string body)
        {
            string[] lines = ReadLines(body);
            if (lines.Length < 4 || lines.Length > 64 || !PositiveNumber(lines[0]) ||
                !CellText(lines[1], 120) || lines[1].Length == 0 || !CellText(lines[2], 40) || lines[2].Length == 0)
                throw new InvalidDataException();

            var entered = new HashSet<string>(StringComparer.Ordinal);
            var data = new List<FieldData>();
            for (int row = 3; row < lines.Length; row++)
            {
                string[] values = lines[row].Split('\t');
                if (values.Length != 5 || !PositiveNumber(values[0]) || !entered.Add(values[0]) ||
                    !CellText(values[1], 120) || values[1].Length == 0 ||
                    (!EditableKinds.Contains(values[2]) && values[2] != "READONLY") ||
                    !CellText(values[3], 80) || !CellText(values[4], 180))
                    throw new InvalidDataException();
                data.Add(new FieldData(values[0], values[1], values[2], values[3], values[4]));
            }
            return new RecordData(lines[0], lines[1], lines[2], data);
        }

        private static bool PositiveNumber(string value) =>
            value.Length <= 20 && decimal.TryParse(value, NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture,
                out decimal numeric) && numeric > 0;

        private static string[] ReadLines(string message) =>
            message.Replace("\r\n", "\n").TrimEnd('\n').Split('\n');

        private static bool CellText(string value, int limit)
        {
            if (value.Length > limit)
                return false;
            foreach (char character in value)
                if (char.IsControl(character))
                    return false;
            return true;
        }

        private static string ErrorText(Response reply) =>
            reply.Body.Length > 0 ? reply.Body
            : reply.Status == "NO_ACCESS" ? "This treatment is unavailable for the signed-in user."
            : "VistA could not complete the treatment request.";

        private sealed class Response
        {
            internal Response(string status, string body)
            {
                Status = status;
                Body = body;
            }
            internal string Status { get; }
            internal string Body { get; }
        }

        private sealed class RecordData
        {
            internal RecordData(string id, string snapshot, string template, List<FieldData> fields)
            {
                Id = id;
                Snapshot = snapshot;
                Template = template;
                Fields = fields;
            }
            internal string Id { get; }
            internal string Snapshot { get; }
            internal string Template { get; }
            internal List<FieldData> Fields { get; }
        }

        private sealed class FieldData
        {
            internal FieldData(string number, string label, string kind, string editValue, string displayValue)
            {
                Number = number;
                Label = label;
                Kind = kind;
                EditValue = editValue;
                DisplayValue = displayValue;
            }
            internal string Number { get; }
            internal string Label { get; }
            internal string Kind { get; }
            internal string EditValue { get; }
            internal string DisplayValue { get; }
            internal bool CanEdit => Kind != "READONLY";
            internal bool CanLookUp => CanEdit && Kind != "NUMBER" && Kind != "DATE";
        }

        private sealed class LookupChoice
        {
            internal LookupChoice(string value, string label)
            {
                Value = value;
                Label = label;
            }
            internal string Value { get; }
            internal string Label { get; }
            public override string ToString() => Label.Length > 0 ? Label : "(Blank)";
        }
    }
}
