using System;
using System.IO;
using System.Windows.Forms;

namespace TouPatientPilot
{
    public partial class PatientLookupForm : Form
    {
        private readonly bool runOnShown;

        public PatientLookupForm() : this(false) { }

        internal PatientLookupForm(bool runOnShown)
        {
            this.runOnShown = runOnShown;
            InitializeComponent();
        }

        private void PatientLookupForm_Shown(object sender, EventArgs e)
        {
            if (runOnShown)
                BeginInvoke(new Action(RunLookup));
        }

        private void LookupButton_Click(object sender, EventArgs e)
        {
            RunLookup();
        }

        private void RunLookup()
        {
            lookupButton.Enabled = false;
            patientIdTextBox.Clear();
            statusLabel.Text = "Waiting for VistA sign-in...";
            statusLabel.Update();
            try
            {
                var outcome = VistaBroker.FindPatient(searchNameTextBox.Text);
                switch (outcome.State)
                {
                    case LookupState.Found:
                        patientIdTextBox.Text = outcome.PatientId;
                        statusLabel.Text = "One exact match.";
                        break;
                    case LookupState.NoMatch:
                        statusLabel.Text = "No exact match.";
                        break;
                    case LookupState.MultipleMatches:
                        statusLabel.Text = "More than one exact match. No patient selected.";
                        break;
                    case LookupState.ContextDenied:
                        statusLabel.Text = "VistA denied access to the CPRS context.";
                        break;
                    case LookupState.NotConnected:
                        statusLabel.Text = "Sign-in was not completed.";
                        break;
                    default:
                        statusLabel.Text = "The Broker returned an unexpected response.";
                        break;
                }
                Record(outcome.State.ToString(), outcome.PatientId);
            }
            catch (Exception error)
            {
                statusLabel.Text = "The lookup did not complete.";
                Record(error.GetType().Name, "");
            }
            finally
            {
                lookupButton.Enabled = true;
            }
        }

        private void Record(string state, string id)
        {
            File.WriteAllLines(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "lookup-result.log"),
                new[] { "ENDPOINT|127.0.0.1:9200", "RPC|ORWPT LIST ALL",
                    "TARGET|" + searchNameTextBox.Text, "OUTCOME|" + state, "ID|" + id });
        }
    }
}
