using System;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace VistaStartup
{
    public partial class VistaOptionReportForm : Form
    {
        private readonly Func<string, Task<string>> load;
        private bool loading;
        private bool closeRequested;

        public VistaOptionReportForm()
        {
            InitializeComponent();
        }

        internal VistaOptionReportForm(string title, string prompt, Func<string, Task<string>> load) : this()
        {
            this.load = load ?? throw new ArgumentNullException(nameof(load));
            Text = title;
            queryLayout.Visible = !string.IsNullOrWhiteSpace(prompt);
            queryLabel.Text = prompt;
            queryTextBox.AccessibleName = prompt;
        }

        private async void VistaOptionReportForm_Shown(object sender, EventArgs e)
        {
            if (queryLayout.Visible)
                queryTextBox.Focus();
            else
                await LoadReportAsync();
        }

        private async void ShowReportButton_Click(object sender, EventArgs e)
        {
            await LoadReportAsync();
        }

        private async Task LoadReportAsync()
        {
            if (loading || load == null)
                return;

            string query = queryLayout.Visible ? queryTextBox.Text.Trim() : string.Empty;
            loading = true;
            queryTextBox.ReadOnly = true;
            showReportButton.Enabled = false;
            reportTextBox.Clear();
            statusLabel.Text = "Loading report...";
            bool sessionEnded = false;
            try
            {
                string output = await load(query);
                if (closeRequested || IsDisposed || Disposing)
                    return;

                reportTextBox.Text = output ?? string.Empty;
                reportTextBox.Select(0, 0);
                reportTextBox.ScrollToCaret();
                statusLabel.Text = string.IsNullOrWhiteSpace(output) ? "No report output was returned." : string.Empty;
            }
            catch (VistaMenuSessionEndedException)
            {
                sessionEnded = true;
            }
            catch (Exception)
            {
                if (!closeRequested && !IsDisposed && !Disposing)
                    statusLabel.Text = "VistA could not display this report. Try again.";
            }
            finally
            {
                loading = false;
                if (!IsDisposed && !Disposing)
                {
                    if (sessionEnded)
                        DialogResult = DialogResult.Abort;
                    if (sessionEnded || closeRequested)
                        Close();
                    else
                    {
                        queryTextBox.ReadOnly = false;
                        showReportButton.Enabled = true;
                        if (queryLayout.Visible)
                            queryTextBox.Focus();
                    }
                }
            }
        }

        private void CloseButton_Click(object sender, EventArgs e)
        {
            Close();
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            base.OnFormClosing(e);
            if (!e.Cancel && loading && e.CloseReason == CloseReason.UserClosing)
            {
                closeRequested = true;
                statusLabel.Text = "Closing report...";
                e.Cancel = true;
            }
        }
    }
}
