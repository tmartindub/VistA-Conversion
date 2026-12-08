using System;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace VistaStartup
{
    public partial class VistaMailComposeForm : Form
    {
        private const int MaximumLineLength = 245;
        private readonly Func<string, Task<MailRecipientSearch>> findRecipients;
        private readonly Func<int, string, string, Task<MailSendResult>> send;
        private bool requestInProgress;
        private bool sending;
        private bool closeRequested;
        private bool finished;
        private bool sessionEnded;

        public VistaMailComposeForm()
        {
            InitializeComponent();
        }

        internal VistaMailComposeForm(Func<string, Task<MailRecipientSearch>> findRecipients,
            Func<int, string, string, Task<MailSendResult>> send) : this()
        {
            this.findRecipients = findRecipients ?? throw new ArgumentNullException(nameof(findRecipients));
            this.send = send ?? throw new ArgumentNullException(nameof(send));
        }

        private MailRecipientMatch SelectedRecipient => recipientList.SelectedItems.Count == 1
            ? recipientList.SelectedItems[0].Tag as MailRecipientMatch
            : null;

        private void VistaMailComposeForm_Shown(object sender, EventArgs e)
        {
            recipientSearchTextBox.Focus();
        }

        private void RecipientSearchTextBox_TextChanged(object sender, EventArgs e)
        {
            recipientList.Items.Clear();
            statusLabel.Text = string.Empty;
            ComposeInputChanged(sender, e);
        }

        protected override bool ProcessCmdKey(ref Message message, Keys keyData)
        {
            if (keyData == Keys.Enter && recipientSearchTextBox.Focused)
            {
                findButton.PerformClick();
                return true;
            }
            return base.ProcessCmdKey(ref message, keyData);
        }

        private void ComposeInputChanged(object sender, EventArgs e)
        {
            MailRecipientMatch recipient = SelectedRecipient;
            recipientNameLabel.Text = recipient?.Name ?? string.Empty;
            findButton.Enabled = !finished && !requestInProgress
                && !string.IsNullOrWhiteSpace(recipientSearchTextBox.Text);
            sendButton.Enabled = !finished && !requestInProgress
                && recipient != null && recipient.Id > 0
                && subjectTextBox.Text.Trim().Length >= 3
                && !string.IsNullOrWhiteSpace(bodyTextBox.Text);
        }

        private async void FindButton_Click(object sender, EventArgs e)
        {
            string query = recipientSearchTextBox.Text.Trim();
            if (requestInProgress || finished || findRecipients == null || query.Length == 0)
                return;

            requestInProgress = true;
            recipientList.Items.Clear();
            recipientSearchTextBox.ReadOnly = true;
            recipientList.Enabled = false;
            ComposeInputChanged(sender, e);
            statusLabel.Text = "Looking up MailMan recipients...";
            try
            {
                MailRecipientSearch result = await findRecipients(query);
                if (closeRequested || IsDisposed || Disposing)
                    return;

                recipientList.BeginUpdate();
                try
                {
                    foreach (MailRecipientMatch match in result.Matches)
                        recipientList.Items.Add(new ListViewItem(match.Name) { Tag = match, ToolTipText = match.Name });
                }
                finally
                {
                    recipientList.EndUpdate();
                }

                statusLabel.Text = string.IsNullOrWhiteSpace(result.Status)
                    ? (recipientList.Items.Count == 0 ? "No eligible recipients matched." : "Select a recipient.")
                    : result.Status;
            }
            catch (VistaMenuSessionEndedException)
            {
                sessionEnded = true;
                finished = true;
                if (!IsDisposed && !Disposing)
                    statusLabel.Text = "Your VistA connection ended. Copy your draft before closing.";
            }
            catch (Exception)
            {
                if (!closeRequested && !IsDisposed && !Disposing)
                    statusLabel.Text = "VistA could not look up recipients. Try again.";
            }
            finally
            {
                requestInProgress = false;
                if (!IsDisposed && !Disposing)
                {
                    if (closeRequested)
                        Close();
                    else
                    {
                        recipientSearchTextBox.ReadOnly = finished;
                        recipientList.Enabled = !finished;
                        subjectTextBox.ReadOnly = finished;
                        bodyTextBox.ReadOnly = finished;
                        ComposeInputChanged(sender, e);
                        (finished ? (Control)closeButton : recipientSearchTextBox).Focus();
                    }
                }
            }
        }

        private async void SendButton_Click(object sender, EventArgs e)
        {
            MailRecipientMatch recipient = SelectedRecipient;
            string subject = subjectTextBox.Text.Trim();
            string body = bodyTextBox.Text;
            if (requestInProgress || finished || send == null || recipient == null || recipient.Id <= 0
                || subject.Length < 3 || string.IsNullOrWhiteSpace(body))
                return;

            if (Encoding.UTF8.GetByteCount(body) > MailManCompose.MaximumBodyBytes)
            {
                statusLabel.Text = "The message is too long. Shorten the body to send it.";
                bodyTextBox.Focus();
                return;
            }

            string[] bodyLines = body.Replace("\r\n", "\n").Replace('\r', '\n').Split('\n');
            for (int index = 0; index < bodyLines.Length; index++)
            {
                if (bodyLines[index].Length <= MaximumLineLength)
                    continue;

                statusLabel.Text = $"Line {index + 1} exceeds {MaximumLineLength} characters. Break it into shorter lines.";
                bodyTextBox.Focus();
                return;
            }

            requestInProgress = true;
            sending = true;
            recipientSearchTextBox.ReadOnly = true;
            recipientList.Enabled = false;
            subjectTextBox.ReadOnly = true;
            bodyTextBox.ReadOnly = true;
            closeButton.Enabled = false;
            ComposeInputChanged(sender, e);
            statusLabel.Text = "Sending message...";
            try
            {
                MailSendResult result = await send(recipient.Id, subject, body);
                if (!IsDisposed && !Disposing)
                {
                    finished = result.Sent;
                    statusLabel.Text = string.IsNullOrWhiteSpace(result.Status)
                        ? (result.Sent ? "Message sent." : "MailMan did not send the message.")
                        : result.Status;
                }
            }
            catch (VistaMenuSessionEndedException)
            {
                sessionEnded = true;
                finished = true;
                if (!IsDisposed && !Disposing)
                    statusLabel.Text = "The connection ended before MailMan confirmed delivery. Check MailMan before trying again.";
            }
            catch (Exception)
            {
                finished = true;
                if (!IsDisposed && !Disposing)
                    statusLabel.Text = "MailMan did not confirm delivery. Check MailMan before trying again.";
            }
            finally
            {
                sending = false;
                requestInProgress = false;
                if (!IsDisposed && !Disposing)
                {
                    recipientSearchTextBox.ReadOnly = finished;
                    recipientList.Enabled = !finished;
                    subjectTextBox.ReadOnly = finished;
                    bodyTextBox.ReadOnly = finished;
                    closeButton.Enabled = true;
                    ComposeInputChanged(sender, e);
                    (finished ? (Control)closeButton : sendButton).Focus();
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
            if (e.Cancel)
                return;
            if (requestInProgress && e.CloseReason == CloseReason.UserClosing)
            {
                closeRequested = !sending;
                e.Cancel = true;
                return;
            }
            if (sessionEnded)
                DialogResult = DialogResult.Abort;
        }
    }
}
