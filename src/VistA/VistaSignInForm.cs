using System;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace VistaStartup
{
    public partial class VistaSignInForm : Form
    {
        private readonly Func<string, string, Task<string>> signIn;
        private bool submitting;
        private bool closing;

        public VistaSignInForm()
        {
            InitializeComponent();
        }

        internal VistaSignInForm(Func<string, string, Task<string>> signIn) : this()
        {
            this.signIn = signIn ?? throw new ArgumentNullException(nameof(signIn));
        }

        private void VistaSignInForm_Shown(object sender, EventArgs e)
        {
            accessTextBox.Focus();
        }

        private async void SignInButton_Click(object sender, EventArgs e)
        {
            if (signIn == null || submitting || closing)
                return;

            string access = accessTextBox.Text;
            string verify = verifyTextBox.Text;
            if (string.IsNullOrWhiteSpace(access))
            {
                statusLabel.Text = "Enter your Access Code.";
                accessTextBox.Focus();
                return;
            }
            if (string.IsNullOrWhiteSpace(verify))
            {
                statusLabel.Text = "Enter your Verify Code.";
                verifyTextBox.Focus();
                return;
            }

            submitting = true;
            accessTextBox.ReadOnly = true;
            verifyTextBox.ReadOnly = true;
            signInButton.Enabled = false;
            verifyTextBox.Clear();
            statusLabel.Text = "Signing in to VistA...";

            try
            {
                Task<string> pending = signIn(access.ToUpperInvariant(), verify.ToUpperInvariant());
                access = null;
                verify = null;
                string status = await pending;
                if (closing || IsDisposed || Disposing)
                    return;

                if (status == string.Empty)
                {
                    DialogResult = DialogResult.OK;
                    Close();
                }
                else
                {
                    statusLabel.Text = string.IsNullOrWhiteSpace(status)
                        ? "VistA could not complete sign-in. Try again." : status;
                }
            }
            catch (Exception)
            {
                if (!closing && !IsDisposed && !Disposing)
                    statusLabel.Text = "VistA could not complete sign-in. Try again.";
            }
            finally
            {
                if (!closing && !IsDisposed && !Disposing)
                {
                    submitting = false;
                    accessTextBox.ReadOnly = false;
                    verifyTextBox.ReadOnly = false;
                    signInButton.Enabled = true;
                    verifyTextBox.Focus();
                }
            }
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            base.OnFormClosing(e);
            if (e.Cancel)
                return;

            closing = true;
            accessTextBox.Clear();
            verifyTextBox.Clear();
            if (DialogResult == DialogResult.None)
                DialogResult = DialogResult.Cancel;
        }
    }
}
