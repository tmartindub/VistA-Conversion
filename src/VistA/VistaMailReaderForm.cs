using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace VistaStartup
{
    public partial class VistaMailReaderForm : Form
    {
        private readonly Func<int, Task<MailManInboxPage>> loadInbox;
        private readonly Func<MailManInboxEntry, Task<MailManMessage>> readMessage;
        private readonly Stack<int> newerPages = new Stack<int>();
        private int currentBefore;
        private int nextBefore;
        private bool requestInProgress;
        private bool closeRequested;
        private bool readerClosing;
        private bool sessionEnded;

        public VistaMailReaderForm()
        {
            InitializeComponent();
        }

        internal VistaMailReaderForm(Func<int, Task<MailManInboxPage>> loadInbox,
            Func<MailManInboxEntry, Task<MailManMessage>> readMessage) : this()
        {
            this.loadInbox = loadInbox ?? throw new ArgumentNullException(nameof(loadInbox));
            this.readMessage = readMessage ?? throw new ArgumentNullException(nameof(readMessage));
        }

        private async void VistaMailReaderForm_Shown(object sender, EventArgs e)
        {
            if (loadInbox != null)
                await LoadPageAsync(0);
        }

        private async void NewerButton_Click(object sender, EventArgs e)
        {
            if (newerPages.Count != 0)
                await LoadPageAsync(newerPages.Peek());
        }

        private async void OlderButton_Click(object sender, EventArgs e)
        {
            if (nextBefore != 0)
                await LoadPageAsync(nextBefore);
        }

        private async Task LoadPageAsync(int before)
        {
            if (requestInProgress || readerClosing || sessionEnded)
                return;

            BeginRequest("Loading the IN basket...");
            try
            {
                MailManInboxPage page = await loadInbox(before);
                if (closeRequested || readerClosing || IsDisposed)
                    return;
                if (!string.IsNullOrEmpty(page.Status))
                {
                    statusLabel.Text = page.Status;
                    return;
                }

                if (newerPages.Count != 0 && before == newerPages.Peek())
                    newerPages.Pop();
                else if (before != 0)
                    newerPages.Push(currentBefore);
                else
                    newerPages.Clear();
                currentBefore = before;
                nextBefore = page.NextBefore;

                inboxList.BeginUpdate();
                try
                {
                    inboxList.Items.Clear();
                    foreach (MailManInboxEntry entry in page.Entries)
                    {
                        var item = new ListViewItem((entry.IsNew ? "* " : string.Empty) + entry.Subject);
                        item.SubItems.Add(entry.Sender);
                        item.Tag = entry;
                        inboxList.Items.Add(item);
                    }
                }
                finally
                {
                    inboxList.EndUpdate();
                }
                statusLabel.Text = page.Entries.Count == 0
                    ? (currentBefore == 0 ? "The IN basket is empty." : "There are no messages on this page.")
                    : string.Empty;
            }
            catch (VistaMenuSessionEndedException)
            {
                sessionEnded = true;
            }
            catch (Exception)
            {
                if (!closeRequested && !readerClosing && !IsDisposed)
                    statusLabel.Text = "VistA could not load the IN basket. Try again.";
            }
            finally
            {
                EndRequest();
                if (!readerClosing && !sessionEnded && !IsDisposed && inboxList.CanFocus)
                    inboxList.Focus();
            }
        }

        private void InboxList_SelectedIndexChanged(object sender, EventArgs e)
        {
            ClearMessage();
        }

        private async void InboxList_ItemActivate(object sender, EventArgs e)
        {
            if (requestInProgress || readerClosing || sessionEnded || inboxList.SelectedItems.Count != 1
                || !(inboxList.SelectedItems[0].Tag is MailManInboxEntry entry))
                return;

            BeginRequest("Opening the selected message...");
            try
            {
                MailManMessage message = await readMessage(entry);
                if (closeRequested || readerClosing || IsDisposed || inboxList.SelectedItems.Count != 1
                    || !(inboxList.SelectedItems[0].Tag is MailManInboxEntry selected)
                    || selected.Id != entry.Id || selected.Sequence != entry.Sequence)
                    return;
                if (!string.IsNullOrEmpty(message.Status))
                {
                    statusLabel.Text = message.Status;
                    return;
                }

                subjectLabel.Text = message.Subject;
                senderValueLabel.Text = message.Sender;
                sentValueLabel.Text = message.Sent;
                messageBody.Text = message.Text;
                messageBody.Select(0, 0);
                messageBody.ScrollToCaret();
                statusLabel.Text = string.Empty;
            }
            catch (VistaMenuSessionEndedException)
            {
                sessionEnded = true;
            }
            catch (Exception)
            {
                if (!closeRequested && !readerClosing && !IsDisposed)
                    statusLabel.Text = "VistA could not open the selected message. Try again.";
            }
            finally
            {
                EndRequest();
            }
        }

        private void ClearMessage()
        {
            subjectLabel.Text = string.Empty;
            senderValueLabel.Text = string.Empty;
            sentValueLabel.Text = string.Empty;
            messageBody.Clear();
        }

        private void BeginRequest(string message)
        {
            requestInProgress = true;
            inboxList.Enabled = false;
            newerButton.Enabled = false;
            olderButton.Enabled = false;
            ClearMessage();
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

            inboxList.Enabled = true;
            newerButton.Enabled = newerPages.Count != 0;
            olderButton.Enabled = nextBefore > 0 && (currentBefore == 0 || nextBefore < currentBefore);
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
                ClearMessage();
                statusLabel.Text = "Closing the reader...";
                return;
            }
            readerClosing = true;
        }
    }
}
