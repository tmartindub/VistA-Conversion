using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace VistaStartup
{
    public partial class VistaKernelInformationControl : UserControl
    {
        private readonly Stack<string> previous = new Stack<string>();
        private Func<string, string, Task<KernelInformationPage>> read;
        private string option;
        private string currentFrame;
        private int generation;
        private bool loading;

        public VistaKernelInformationControl()
        {
            InitializeComponent();
        }

        internal event EventHandler CloseRequested;
        internal bool SessionEnded { get; private set; }

        internal void BeginView(string option, Func<string, string, Task<KernelInformationPage>> read)
        {
            ResetView();
            this.option = option;
            this.read = read;
            switch (option)
            {
                case "XUTIME": titleLabel.Text = "Time"; break;
                case "XUUSERHELP": titleLabel.Text = "User Help"; break;
                case "XUVERSIONEW-HELP": titleLabel.Text = "Kernel New Features"; break;
                case "XUSERWHERE": titleLabel.Text = "Where am I?"; break;
                case "XM-NEW-FEATURES": titleLabel.Text = "New Features in MailMan"; break;
                case "XMHELPALL": titleLabel.Text = "General MailMan Information"; break;
                case "XMHELPQUEST": titleLabel.Text = "Questions and Answers on MailMan"; break;
                case "XMMGR-HELP": titleLabel.Text = "New Features for Managing MailMan"; break;
            }
            closeButton.Focus();
            _ = LoadPageAsync("0", false);
        }

        internal void ResetView()
        {
            generation++;
            read = null;
            option = null;
            currentFrame = null;
            previous.Clear();
            loading = false;
            SessionEnded = false;
            titleLabel.Text = "";
            statusLabel.Text = "";
            bodyTextBox.Clear();
            relatedList.Items.Clear();
            contentSplit.Panel2Collapsed = true;
            previousButton.Enabled = false;
        }

        private async Task LoadPageAsync(string frame, bool goingBack)
        {
            if (loading || read == null)
                return;

            int request = generation;
            loading = true;
            previousButton.Enabled = false;
            relatedList.Enabled = false;
            statusLabel.Text = "Loading…";
            try
            {
                KernelInformationPage page = await read(option, frame);
                if (request != generation || IsDisposed || Disposing)
                    return;
                if (page.Error.Length != 0)
                {
                    statusLabel.Text = page.Error;
                    return;
                }

                if (goingBack)
                    previous.Pop();
                else if (currentFrame != null)
                    previous.Push(currentFrame);
                currentFrame = frame;

                titleLabel.Text = page.Title;
                bodyTextBox.Text = page.Body;
                bodyTextBox.Select(0, 0);
                bodyTextBox.ScrollToCaret();
                relatedList.Items.Clear();
                foreach (KernelHelpLink link in page.Links)
                    relatedList.Items.Add(new ListViewItem(link.Keyword) { Tag = link.Frame });
                contentSplit.Panel2Collapsed = relatedList.Items.Count == 0;
                statusLabel.Text = "";
                bodyTextBox.Focus();
            }
            catch (VistaMenuSessionEndedException)
            {
                if (request == generation && !IsDisposed && !Disposing)
                {
                    SessionEnded = true;
                    CloseRequested?.Invoke(this, EventArgs.Empty);
                }
            }
            catch (Exception)
            {
                if (request == generation && !IsDisposed && !Disposing)
                    statusLabel.Text = "VistA could not load this option.";
            }
            finally
            {
                if (request == generation && !IsDisposed && !Disposing)
                {
                    loading = false;
                    relatedList.Enabled = true;
                    previousButton.Enabled = previous.Count > 0;
                }
            }
        }

        private async void RelatedList_ItemActivate(object sender, EventArgs e)
        {
            if (relatedList.SelectedItems.Count == 1 && relatedList.SelectedItems[0].Tag is string target)
                await LoadPageAsync(target, false);
        }

        private async void PreviousButton_Click(object sender, EventArgs e)
        {
            if (previous.Count > 0)
                await LoadPageAsync(previous.Peek(), true);
        }

        private void CloseButton_Click(object sender, EventArgs e) =>
            CloseRequested?.Invoke(this, EventArgs.Empty);
    }
}
