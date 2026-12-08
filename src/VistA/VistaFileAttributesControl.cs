using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace VistaStartup
{
    public partial class VistaFileAttributesControl : UserControl
    {
        private enum PageDirection { First, Previous, Next }

        private readonly Stack<string> previousFilePages = new Stack<string>();
        private readonly Stack<string> previousFieldPages = new Stack<string>();
        private Func<string, string, Task<FileManFileSearch>> search;
        private Func<string, string, Task<FileManFileDescription>> read;
        private string searchQuery = string.Empty;
        private string currentFileAfter = string.Empty;
        private string nextFileAfter = string.Empty;
        private string currentFieldAfter = string.Empty;
        private string nextFieldAfter = string.Empty;
        private string resultsStatus = string.Empty;
        private int viewGeneration;
        private bool requestInProgress;

        public VistaFileAttributesControl()
        {
            InitializeComponent();
        }

        internal event EventHandler CloseRequested;
        internal bool SessionEnded { get; private set; }

        internal void BeginView(Func<string, string, Task<FileManFileSearch>> search,
            Func<string, string, Task<FileManFileDescription>> read)
        {
            ResetView();
            this.search = search ?? throw new ArgumentNullException(nameof(search));
            this.read = read ?? throw new ArgumentNullException(nameof(read));
            queryTextBox.Focus();
        }

        internal void ResetView()
        {
            viewGeneration++;
            search = null;
            read = null;
            SessionEnded = false;
            searchQuery = string.Empty;
            currentFileAfter = string.Empty;
            nextFileAfter = string.Empty;
            previousFilePages.Clear();
            resultsStatus = string.Empty;
            queryTextBox.Clear();
            resultsList.Items.Clear();
            ClearAttributes();
            filePagingPanel.Visible = false;
            statusLabel.Text = string.Empty;
            SetBusy(false);
        }

        private FileManFileMatch SelectedFile => resultsList.SelectedItems.Count == 1
            ? resultsList.SelectedItems[0].Tag as FileManFileMatch
            : null;

        private async void SearchButton_Click(object sender, EventArgs e)
        {
            if (search == null || requestInProgress || SessionEnded)
                return;

            string query = queryTextBox.Text.Trim();
            if (query == "?")
            {
                queryTextBox.Clear();
                statusLabel.Text = "Enter a file name or number, or enter ?? to browse. Choose a result to see its attributes.";
                queryTextBox.Focus();
                return;
            }
            if (query.Length == 0)
            {
                statusLabel.Text = "Enter a file name or number, or enter ?? to browse.";
                queryTextBox.Focus();
                return;
            }

            await SearchFilesAsync(query == "??" ? string.Empty : query, string.Empty, PageDirection.First);
        }

        private async Task SearchFilesAsync(string query, string after, PageDirection direction)
        {
            if (search == null || requestInProgress || SessionEnded)
                return;

            int generation = viewGeneration;
            SetBusy(true);
            statusLabel.Text = "Searching FileMan files...";
            try
            {
                FileManFileSearch result = await search(query, after);
                if (!CanDisplay(generation))
                    return;

                if (direction != PageDirection.First && result.Matches.Count == 0)
                {
                    statusLabel.Text = string.IsNullOrWhiteSpace(result.Status)
                        ? "No more FileMan files were returned." : result.Status;
                    return;
                }

                if (direction == PageDirection.Next)
                    previousFilePages.Push(currentFileAfter);
                else if (direction == PageDirection.Previous)
                    previousFilePages.Pop();
                else
                    previousFilePages.Clear();

                ClearAttributes();
                resultsList.BeginUpdate();
                try
                {
                    resultsList.Items.Clear();
                    foreach (FileManFileMatch match in result.Matches)
                    {
                        var item = new ListViewItem(match.Name) { Tag = match, ToolTipText = match.Name };
                        item.SubItems.Add(match.Number);
                        resultsList.Items.Add(item);
                    }
                }
                finally
                {
                    resultsList.EndUpdate();
                }

                searchQuery = query;
                currentFileAfter = after;
                nextFileAfter = result.NextAfter ?? string.Empty;
                previousFilePageButton.Enabled = previousFilePages.Count != 0;
                nextFilePageButton.Enabled = nextFileAfter.Length != 0;
                filePagingPanel.Visible = previousFilePages.Count != 0 || nextFileAfter.Length != 0;
                resultsStatus = string.IsNullOrWhiteSpace(result.Status) && result.Matches.Count == 0
                    ? "No FileMan files matched." : result.Status;
                statusLabel.Text = resultsStatus;
            }
            catch (VistaMenuSessionEndedException)
            {
                ReportSessionEnded(generation);
            }
            catch (Exception)
            {
                if (CanDisplay(generation))
                    statusLabel.Text = "VistA could not search FileMan files. Try again.";
            }
            finally
            {
                if (CanDisplay(generation))
                {
                    SetBusy(false);
                    if (direction != PageDirection.First && resultsList.Items.Count != 0)
                        resultsList.Focus();
                    else
                        queryTextBox.Focus();
                }
            }
        }

        private async void PreviousFilePageButton_Click(object sender, EventArgs e)
        {
            if (previousFilePages.Count != 0)
                await SearchFilesAsync(searchQuery, previousFilePages.Peek(), PageDirection.Previous);
        }

        private async void NextFilePageButton_Click(object sender, EventArgs e)
        {
            if (nextFileAfter.Length != 0)
                await SearchFilesAsync(searchQuery, nextFileAfter, PageDirection.Next);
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
            ClearAttributes();
            if (!requestInProgress)
                statusLabel.Text = resultsStatus;
        }

        private async void ResultsList_ItemActivate(object sender, EventArgs e)
        {
            if (SelectedFile is FileManFileMatch file)
                await ReadAttributesAsync(file, string.Empty, PageDirection.First);
        }

        private async void PreviousFieldPageButton_Click(object sender, EventArgs e)
        {
            if (SelectedFile is FileManFileMatch file && previousFieldPages.Count != 0)
                await ReadAttributesAsync(file, previousFieldPages.Peek(), PageDirection.Previous);
        }

        private async void NextFieldPageButton_Click(object sender, EventArgs e)
        {
            if (SelectedFile is FileManFileMatch file && nextFieldAfter.Length != 0)
                await ReadAttributesAsync(file, nextFieldAfter, PageDirection.Next);
        }

        private async Task ReadAttributesAsync(FileManFileMatch file, string after, PageDirection direction)
        {
            if (read == null || requestInProgress || SessionEnded)
                return;

            int generation = viewGeneration;
            if (direction == PageDirection.First)
                ClearAttributes();
            SetBusy(true);
            statusLabel.Text = "Reading file attributes...";
            try
            {
                FileManFileDescription description = await read(file.Number, after);
                if (!CanDisplay(generation) || !ReferenceEquals(SelectedFile, file))
                    return;

                if (description.Number != file.Number || string.IsNullOrWhiteSpace(description.Name))
                {
                    statusLabel.Text = string.IsNullOrWhiteSpace(description.Status)
                        ? "VistA did not return attributes for that file." : description.Status;
                    return;
                }

                if (direction == PageDirection.Next)
                    previousFieldPages.Push(currentFieldAfter);
                else if (direction == PageDirection.Previous)
                    previousFieldPages.Pop();

                fileLabel.Text = description.Name + " (#" + description.Number + ")";
                attributesTextBox.Text = description.DisplayText;
                attributesTextBox.Select(0, 0);
                attributesTextBox.ScrollToCaret();
                currentFieldAfter = after;
                nextFieldAfter = description.NextAfter ?? string.Empty;
                previousFieldPageButton.Enabled = previousFieldPages.Count != 0;
                nextFieldPageButton.Enabled = nextFieldAfter.Length != 0;
                fieldPagingPanel.Visible = previousFieldPages.Count != 0 || nextFieldAfter.Length != 0;
                statusLabel.Text = string.IsNullOrWhiteSpace(description.Status) && string.IsNullOrWhiteSpace(description.DisplayText)
                    ? "No field attributes were returned for this file." : description.Status;
            }
            catch (VistaMenuSessionEndedException)
            {
                ReportSessionEnded(generation);
            }
            catch (Exception)
            {
                if (CanDisplay(generation))
                    statusLabel.Text = "VistA could not open those file attributes. Try again.";
            }
            finally
            {
                if (CanDisplay(generation))
                {
                    SetBusy(false);
                    if (attributesTextBox.TextLength != 0)
                        attributesTextBox.Focus();
                    else
                        resultsList.Focus();
                }
            }
        }

        protected override bool ProcessCmdKey(ref Message message, Keys keyData)
        {
            if (search != null && ContainsFocus)
            {
                if (keyData == Keys.Escape)
                {
                    CloseRequested?.Invoke(this, EventArgs.Empty);
                    return true;
                }
                if (keyData == Keys.Enter && queryTextBox.Focused)
                {
                    searchButton.PerformClick();
                    return true;
                }
                if (keyData == Keys.Down && queryTextBox.Focused && resultsList.Enabled && resultsList.Items.Count != 0)
                {
                    resultsList.Focus();
                    return true;
                }
                if (keyData == Keys.Enter && resultsList.ContainsFocus)
                {
                    ResultsList_ItemActivate(resultsList, EventArgs.Empty);
                    return true;
                }
            }
            return base.ProcessCmdKey(ref message, keyData);
        }

        private void ClearAttributes()
        {
            previousFieldPages.Clear();
            currentFieldAfter = string.Empty;
            nextFieldAfter = string.Empty;
            fieldPagingPanel.Visible = false;
            fileLabel.Text = string.Empty;
            attributesTextBox.Clear();
        }

        private bool CanDisplay(int generation)
        {
            return generation == viewGeneration && !SessionEnded && !IsDisposed && !Disposing;
        }

        private void SetBusy(bool busy)
        {
            requestInProgress = busy;
            queryTextBox.ReadOnly = busy;
            searchButton.Enabled = !busy;
            resultsList.Enabled = !busy;
            filePagingPanel.Enabled = !busy;
            fieldPagingPanel.Enabled = !busy;
        }

        private void ReportSessionEnded(int generation)
        {
            if (!CanDisplay(generation))
                return;

            SessionEnded = true;
            CloseRequested?.Invoke(this, EventArgs.Empty);
        }

        private void CloseButton_Click(object sender, EventArgs e)
        {
            CloseRequested?.Invoke(this, EventArgs.Empty);
        }
    }
}
