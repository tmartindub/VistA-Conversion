using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace VistaStartup
{
    public partial class VistaInlineReportControl : UserControl
    {
        private enum PageDirection { First, Next, Previous }

        private readonly Stack<string> previousPages = new Stack<string>();
        private Func<string, string, Task<NativeReportPage>> request;
        private string reportQuery = "";
        private string reportAfter = "";
        private string nextAfter = "";
        private int viewGeneration;
        private bool hasPrompt;
        private bool loading;

        public VistaInlineReportControl()
        {
            InitializeComponent();
        }

        internal event EventHandler CloseRequested;
        internal bool SessionEnded { get; private set; }

        internal void BeginView(string title, string prompt, Func<string, string, Task<NativeReportPage>> request)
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
                _ = LoadReportAsync(PageDirection.First);
            }
        }

        internal void ResetView()
        {
            viewGeneration++;
            request = null;
            SessionEnded = false;
            hasPrompt = false;
            loading = false;
            previousPages.Clear();
            reportQuery = "";
            reportAfter = "";
            nextAfter = "";
            previousPageButton.Visible = false;
            nextPageButton.Visible = false;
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
            await LoadReportAsync(PageDirection.First);

        private async void PreviousPageButton_Click(object sender, EventArgs e) =>
            await LoadReportAsync(PageDirection.Previous);

        private async void NextPageButton_Click(object sender, EventArgs e) =>
            await LoadReportAsync(PageDirection.Next);

        private async Task LoadReportAsync(PageDirection direction)
        {
            if (request == null || loading || SessionEnded)
                return;

            if ((direction == PageDirection.Next && nextAfter.Length == 0)
                || (direction == PageDirection.Previous && previousPages.Count == 0))
                return;
            bool first = direction == PageDirection.First;
            string query = first ? (hasPrompt ? queryTextBox.Text.Trim() : "") : reportQuery;
            string after = first ? "" : direction == PageDirection.Next ? nextAfter : previousPages.Peek();
            int generation = viewGeneration;
            loading = true;
            queryTextBox.ReadOnly = true;
            showReportButton.Enabled = false;
            previousPageButton.Enabled = false;
            nextPageButton.Enabled = false;
            statusLabel.Text = "Loading report...";
            try
            {
                NativeReportPage page = await request(query, after);
                if (generation != viewGeneration || IsDisposed || Disposing)
                    return;
                if (page.After.Length != 0 && page.After == after)
                    throw new InvalidDataException("The report returned the same cursor.");
                if (page.Error.Length != 0)
                {
                    if (first)
                    {
                        outputTextBox.Clear();
                        previousPages.Clear();
                        nextAfter = "";
                        previousPageButton.Visible = false;
                        nextPageButton.Visible = false;
                    }
                    statusLabel.Text = page.Error;
                    return;
                }

                if (first)
                    previousPages.Clear();
                else if (direction == PageDirection.Next)
                    previousPages.Push(reportAfter);
                else
                    previousPages.Pop();
                reportQuery = query;
                reportAfter = after;
                nextAfter = page.After;
                previousPageButton.Visible = previousPages.Count > 0;
                nextPageButton.Visible = nextAfter.Length > 0;
                outputTextBox.Text = page.Body;
                outputTextBox.Select(0, 0);
                outputTextBox.ScrollToCaret();
                statusLabel.Text = string.IsNullOrWhiteSpace(page.Body) ? "No report output was returned." : "";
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
                    previousPageButton.Enabled = previousPages.Count > 0;
                    nextPageButton.Enabled = nextAfter.Length > 0;
                    if (first && hasPrompt)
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
