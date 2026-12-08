namespace TouPatientPilot
{
    partial class PatientLookupForm
    {
        private System.Windows.Forms.TableLayoutPanel layout;
        private System.Windows.Forms.Label titleLabel;
        private System.Windows.Forms.Label nameLabel;
        private System.Windows.Forms.TextBox searchNameTextBox;
        private System.Windows.Forms.Label patientIdLabel;
        private System.Windows.Forms.TextBox patientIdTextBox;
        private System.Windows.Forms.Label statusLabel;
        private System.Windows.Forms.Button lookupButton;
        private System.Windows.Forms.Button cancelButton;
        private System.Windows.Forms.Timer lookupTimer;

        private void InitializeComponent()
        {
            this.layout = new System.Windows.Forms.TableLayoutPanel();
            this.titleLabel = new System.Windows.Forms.Label();
            this.nameLabel = new System.Windows.Forms.Label();
            this.searchNameTextBox = new System.Windows.Forms.TextBox();
            this.patientIdLabel = new System.Windows.Forms.Label();
            this.patientIdTextBox = new System.Windows.Forms.TextBox();
            this.statusLabel = new System.Windows.Forms.Label();
            this.lookupButton = new System.Windows.Forms.Button();
            this.cancelButton = new System.Windows.Forms.Button();
            this.lookupTimer = new System.Windows.Forms.Timer();
            this.layout.SuspendLayout();
            this.SuspendLayout();
            this.layout.ColumnCount = 2;
            this.layout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 134F));
            this.layout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.layout.RowCount = 5;
            this.layout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 53F));
            this.layout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 44F));
            this.layout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 44F));
            this.layout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.layout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 52F));
            this.layout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.layout.Padding = new System.Windows.Forms.Padding(22, 16, 22, 12);
            this.layout.Controls.Add(this.titleLabel, 0, 0);
            this.layout.SetColumnSpan(this.titleLabel, 2);
            this.layout.Controls.Add(this.nameLabel, 0, 1);
            this.layout.Controls.Add(this.searchNameTextBox, 1, 1);
            this.layout.Controls.Add(this.patientIdLabel, 0, 2);
            this.layout.Controls.Add(this.patientIdTextBox, 1, 2);
            this.layout.Controls.Add(this.statusLabel, 0, 3);
            this.layout.SetColumnSpan(this.statusLabel, 2);
            this.layout.Controls.Add(this.lookupButton, 1, 4);
            this.layout.Controls.Add(this.cancelButton, 0, 4);
            this.titleLabel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.titleLabel.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.titleLabel.ForeColor = System.Drawing.Color.FromArgb(20, 74, 117);
            this.titleLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.titleLabel.Text = "VistA Patient Lookup";
            this.nameLabel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.nameLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.nameLabel.Text = "Test patient";
            this.searchNameTextBox.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.searchNameTextBox.AccessibleName = "Test patient";
            this.searchNameTextBox.ReadOnly = true;
            this.searchNameTextBox.Text = "SMITH,DANIEL TEST";
            this.searchNameTextBox.TabIndex = 0;
            this.patientIdLabel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.patientIdLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.patientIdLabel.Text = "Internal patient ID";
            this.patientIdTextBox.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.patientIdTextBox.AccessibleName = "Internal patient ID";
            this.patientIdTextBox.ReadOnly = true;
            this.patientIdTextBox.TabIndex = 1;
            this.statusLabel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.statusLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.statusLabel.Text = "Ready";
            this.lookupButton.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.lookupButton.BackColor = System.Drawing.Color.FromArgb(184, 76, 18);
            this.lookupButton.ForeColor = System.Drawing.Color.White;
            this.lookupButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lookupButton.Size = new System.Drawing.Size(120, 36);
            this.lookupButton.Text = "&Look up";
            this.lookupButton.TabIndex = 2;
            this.lookupButton.UseVisualStyleBackColor = false;
            this.lookupButton.Click += new System.EventHandler(this.LookupButton_Click);
            this.cancelButton.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.cancelButton.Name = "cancelButton";
            this.cancelButton.Size = new System.Drawing.Size(110, 36);
            this.cancelButton.Text = "&Cancel";
            this.cancelButton.AccessibleName = "Cancel lookup";
            this.cancelButton.Enabled = false;
            this.cancelButton.TabIndex = 3;
            this.cancelButton.Click += new System.EventHandler(this.CancelButton_Click);
            this.lookupTimer.Interval = 100;
            this.lookupTimer.Tick += new System.EventHandler(this.LookupTimer_Tick);
            this.LookupTimeoutMilliseconds = 600000;
            this.ConnectedTimeoutMilliseconds = 18000;
            this.AcceptButton = this.lookupButton;
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(510, 282);
            this.Controls.Add(this.layout);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.MinimumSize = new System.Drawing.Size(470, 310);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "TOU | VistA Patient Lookup";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.PatientLookupForm_FormClosing);
            this.layout.ResumeLayout(false);
            this.layout.PerformLayout();
            this.ResumeLayout(false);
        }
    }
}
