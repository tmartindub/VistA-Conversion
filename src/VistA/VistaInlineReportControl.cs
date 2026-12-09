using System;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace VistaStartup
{
    public partial class VistaInlineReportControl : UserControl
    {
        private Func<string, Task<string>> request;
        private int viewGeneration;
        private bool hasPrompt;
        private bool loading;

        public VistaInlineReportControl()
        {
            InitializeComponent();
        }

        internal event EventHandler CloseRequested;
        internal bool SessionEnded { get; private set; }

        internal void BeginView(string title, string prompt, Func<string, Task<string>> request)
        {
            ResetView();
            this.request = request ?? throw new ArgumentNullException(nameof(request));
            titleLabel.Text = title;
            outputTextBox.AccessibleName = title;
            hasPrompt = !string.IsNullOrWhiteSpace(prompt);
            queryLabel.Text = prompt;
            queryTextBox.AccessibleName = prompt;
            queryLayout.Visible = hasPrompt;
            if (hasPrompt)
                queryTextBox.Focus();
            else
            {
                closeButton.Focus();
                _ = LoadReportAsync();
            }
        }

        internal void ResetView()
        {
            viewGeneration++;
            request = null;
            SessionEnded = false;
            hasPrompt = false;
            loading = false;
            titleLabel.Text = string.Empty;
            queryLabel.Text = string.Empty;
            queryLayout.Visible = false;
            queryTextBox.Clear();
            queryTextBox.ReadOnly = false;
            showReportButton.Enabled = true;
            outputTextBox.Clear();
            statusLabel.Text = string.Empty;
        }

        protected override bool ProcessCmdKey(ref Message message, Keys keyData)
        {
            if (keyData == Keys.Enter && request != null && queryTextBox.Focused)
            {
                showReportButton.PerformClick();
                return true;
            }
            return base.ProcessCmdKey(ref message, keyData);
        }

        private async void ShowReportButton_Click(object sender, EventArgs e) =>
            await LoadReportAsync();

        private async Task LoadReportAsync()
        {
            if (request == null || loading || SessionEnded)
                return;

            int generation = viewGeneration;
            loading = true;
            queryTextBox.ReadOnly = true;
            showReportButton.Enabled = false;
            outputTextBox.Clear();
            statusLabel.Text = "Loading report...";
            try
            {
                string output = await request(hasPrompt ? queryTextBox.Text.Trim() : string.Empty);
                if (generation != viewGeneration || IsDisposed || Disposing)
                    return;

                outputTextBox.Text = output ?? string.Empty;
                outputTextBox.Select(0, 0);
                outputTextBox.ScrollToCaret();
                statusLabel.Text = string.IsNullOrWhiteSpace(output) ? "No report output was returned." : string.Empty;
            }
            catch (VistaMenuSessionEndedException)
            {
                if (generation == viewGeneration && !IsDisposed && !Disposing)
                {
                    SessionEnded = true;
                    CloseRequested?.Invoke(this, EventArgs.Empty);
                }
            }
            catch (Exception)
            {
                if (generation == viewGeneration && !IsDisposed && !Disposing)
                    statusLabel.Text = "VistA could not display this report. Try again.";
            }
            finally
            {
                if (generation == viewGeneration && !SessionEnded && !IsDisposed && !Disposing)
                {
                    loading = false;
                    queryTextBox.ReadOnly = false;
                    showReportButton.Enabled = true;
                    if (hasPrompt)
                        queryTextBox.Focus();
                    else if (outputTextBox.TextLength != 0)
                        outputTextBox.Focus();
                }
            }
        }

        private void CloseButton_Click(object sender, EventArgs e) =>
            CloseRequested?.Invoke(this, EventArgs.Empty);
    }
}
