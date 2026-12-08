using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace VistaStartup
{
    public partial class VistaPatientInquiryForm : Form
    {
        private enum BrowseDirection { Previous, Next }

        private readonly Func<string, Task<PatientSearchResult>> search;
        private readonly Func<int, Task<PatientInquiryDetails>> read;
        private readonly Stack<string> previousBrowseCursors = new Stack<string>();
        private string currentBrowseCursor = string.Empty;
        private string nextBrowseCursor = string.Empty;
        private string searchStatus = string.Empty;
        private bool requestInProgress;
        private bool closeRequested;
        private bool readerClosing;
        private bool sessionEnded;

        public VistaPatientInquiryForm()
        {
            InitializeComponent();
        }

        internal VistaPatientInquiryForm(Func<string, Task<PatientSearchResult>> search,
            Func<int, Task<PatientInquiryDetails>> read, string workflowTitle = null) : this()
        {
            this.search = search ?? throw new ArgumentNullException(nameof(search));
            this.read = read ?? throw new ArgumentNullException(nameof(read));
            if (!string.IsNullOrWhiteSpace(workflowTitle))
                Text = workflowTitle;
        }

        private void VistaPatientInquiryForm_Shown(object sender, EventArgs e)
        {
            queryTextBox.Focus();
        }

        private async void SearchButton_Click(object sender, EventArgs e)
        {
            if (requestInProgress || readerClosing || sessionEnded)
                return;

            string query = queryTextBox.Text.Trim();
            if (query.Length == 0)
            {
                statusLabel.Text = "Enter a patient name to search.";
                queryTextBox.Focus();
                return;
            }

            await SearchPatientsAsync(query);
        }

        private async Task SearchPatientsAsync(string query, BrowseDirection? direction = null, bool focusResults = false)
        {
            if (requestInProgress || readerClosing || sessionEnded || search == null)
                return;

            bool showHelp = query == "?";
            bool browse = query == "??";
            string browseCursor = string.Empty;
            if (direction == BrowseDirection.Previous)
            {
                if (previousBrowseCursors.Count == 0)
                    return;
                browseCursor = previousBrowseCursors.Peek();
            }
            else if (direction == BrowseDirection.Next)
            {
                if (nextBrowseCursor.Length == 0)
                    return;
                browseCursor = nextBrowseCursor;
            }

            string status = "VistA could not complete that request. Try again.";
            BeginRequest(showHelp ? "Reading FileMan field help..." :
                browse ? "Loading eligible patients..." : "Searching for patients...");
            try
            {
                string request = browseCursor.Length == 0 ? query : query + "|" + browseCursor;
                PatientSearchResult result = await search(request);
                if (closeRequested || readerClosing || IsDisposed)
                    return;

                if (showHelp || (browse && !result.IsBrowse))
                {
                    if (showHelp && result.IsHelp && !string.IsNullOrWhiteSpace(result.Status))
                    {
                        helpTextBox.Text = result.Status;
                        helpTextBox.Select(0, 0);
                        helpTextBox.ScrollToCaret();
                        helpTextBox.Visible = true;
                        status = string.Empty;
                    }
                    else if (!string.IsNullOrWhiteSpace(result.Status))
                    {
                        status = result.Status;
                    }
                    return;
                }

                helpTextBox.Visible = false;
                helpTextBox.Clear();
                ClearDetails();
                resultsList.BeginUpdate();
                try
                {
                    resultsList.Items.Clear();
                    foreach (PatientMatch patient in result.Matches)
                    {
                        var item = new ListViewItem(patient.Name);
                        item.SubItems.Add(patient.BirthDate);
                        item.Tag = patient;
                        resultsList.Items.Add(item);
                    }
                }
                finally
                {
                    resultsList.EndUpdate();
                }

                if (direction == BrowseDirection.Next)
                    previousBrowseCursors.Push(currentBrowseCursor);
                else if (direction == BrowseDirection.Previous)
                    previousBrowseCursors.Pop();
                else
                    previousBrowseCursors.Clear();

                currentBrowseCursor = browseCursor;
                nextBrowseCursor = browse ? result.NextCursor ?? string.Empty : string.Empty;
                previousBrowseButton.Enabled = previousBrowseCursors.Count != 0;
                nextBrowseButton.Enabled = nextBrowseCursor.Length != 0;
                browsePagingPanel.Visible = previousBrowseCursors.Count != 0 || nextBrowseCursor.Length != 0;

                searchStatus = result.Status;
                if (string.IsNullOrWhiteSpace(searchStatus) && result.Matches.Count == 0)
                    searchStatus = browse ? "No eligible patients were returned." : "No patients matched that search.";
                status = searchStatus;
            }
            catch (VistaMenuSessionEndedException)
            {
                sessionEnded = true;
            }
            catch (Exception)
            {
                // Keep the previous results and cursor available when a request fails.
            }
            finally
            {
                EndRequest();
                if (!readerClosing && !sessionEnded && !IsDisposed)
                {
                    if (!direction.HasValue && (showHelp || browse))
                        queryTextBox.Clear();
                    if (focusResults && resultsList.Items.Count != 0)
                        resultsList.Focus();
                    else
                        queryTextBox.Focus();
                    statusLabel.Text = status;
                }
            }
        }

        private async void PreviousBrowseButton_Click(object sender, EventArgs e)
        {
            await SearchPatientsAsync("??", BrowseDirection.Previous, true);
        }

        private async void NextBrowseButton_Click(object sender, EventArgs e)
        {
            await SearchPatientsAsync("??", BrowseDirection.Next, true);
        }

        private void ResultsList_Enter(object sender, EventArgs e)
        {
            if (!requestInProgress && resultsList.SelectedItems.Count == 0 && resultsList.Items.Count != 0)
            {
                resultsList.Items[0].Selected = true;
                resultsList.Items[0].Focused = true;
            }
        }

        private void ResultsList_SelectedIndexChanged(object sender, EventArgs e)
        {
            ClearDetails();
            if (!requestInProgress)
                statusLabel.Text = searchStatus;
        }

        protected override bool ProcessCmdKey(ref Message message, Keys keyData)
        {
            if (keyData == Keys.Down && queryTextBox.Focused && !requestInProgress && resultsList.Items.Count != 0)
            {
                resultsList.Focus();
                return true;
            }
            if (keyData == Keys.Enter && resultsList.ContainsFocus)
            {
                ResultsList_ItemActivate(resultsList, EventArgs.Empty);
                return true;
            }
            if ((queryTextBox.Focused || resultsList.ContainsFocus) && browsePagingPanel.Visible)
            {
                if (keyData == Keys.PageUp)
                {
                    _ = SearchPatientsAsync("??", BrowseDirection.Previous, resultsList.ContainsFocus);
                    return true;
                }
                if (keyData == Keys.PageDown)
                {
                    _ = SearchPatientsAsync("??", BrowseDirection.Next, resultsList.ContainsFocus);
                    return true;
                }
            }
            return base.ProcessCmdKey(ref message, keyData);
        }

        private async void ResultsList_ItemActivate(object sender, EventArgs e)
        {
            if (requestInProgress || readerClosing || sessionEnded || read == null
                || resultsList.SelectedItems.Count != 1
                || !(resultsList.SelectedItems[0].Tag is PatientMatch patient))
                return;

            ClearDetails();
            BeginRequest("Opening patient inquiry...");
            try
            {
                PatientInquiryDetails details = await read(patient.Id);
                if (closeRequested || readerClosing || IsDisposed || resultsList.SelectedItems.Count != 1
                    || !(resultsList.SelectedItems[0].Tag is PatientMatch selected)
                    || selected.Id != patient.Id)
                    return;

                if (string.IsNullOrWhiteSpace(details.Name))
                {
                    patientNameLabel.Text = "Patient inquiry unavailable";
                    detailsTextBox.Text = string.IsNullOrWhiteSpace(details.DisplayText)
                        ? "VistA could not open that patient inquiry." : details.DisplayText;
                }
                else
                {
                    patientNameLabel.Text = details.Name;
                    detailsTextBox.Text = details.DisplayText;
                }

                detailsTextBox.Select(0, 0);
                detailsTextBox.ScrollToCaret();
                statusLabel.Text = searchStatus;
            }
            catch (VistaMenuSessionEndedException)
            {
                sessionEnded = true;
            }
            catch (Exception)
            {
                if (!closeRequested && !readerClosing && !IsDisposed)
                    statusLabel.Text = "VistA could not open that patient inquiry. Try again.";
            }
            finally
            {
                EndRequest();
                if (!readerClosing && !sessionEnded && !IsDisposed)
                    resultsList.Focus();
            }
        }

        private void ClearDetails()
        {
            patientNameLabel.Text = string.Empty;
            detailsTextBox.Clear();
        }

        private void BeginRequest(string message)
        {
            requestInProgress = true;
            queryTextBox.ReadOnly = true;
            searchButton.Enabled = false;
            resultsList.Enabled = false;
            browsePagingPanel.Enabled = false;
            statusLabel.Text = message;
        }

        private void EndRequest()
        {
            requestInProgress = false;
            if (readerClosing || IsDisposed || Disposing)
                return;

            if (sessionEnded || closeRequested)
            {
                DialogResult = sessionEnded ? DialogResult.Abort : DialogResult.Cancel;
                Close();
                return;
            }

            queryTextBox.ReadOnly = false;
            searchButton.Enabled = true;
            resultsList.Enabled = true;
            browsePagingPanel.Enabled = true;
        }

        private void CloseButton_Click(object sender, EventArgs e)
        {
            Close();
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            base.OnFormClosing(e);
            if (e.Cancel)
                return;
            if (requestInProgress && e.CloseReason == CloseReason.UserClosing)
            {
                closeRequested = true;
                e.Cancel = true;
                helpTextBox.Clear();
                ClearDetails();
                statusLabel.Text = "Closing patient inquiry...";
                return;
            }
            readerClosing = true;
        }
    }
}
