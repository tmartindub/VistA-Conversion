namespace VistaStartup
{
    partial class VistaSignInForm
    {
        private System.Windows.Forms.TableLayoutPanel coverLayout;
        private System.Windows.Forms.TableLayoutPanel signInPanel;
        private System.Windows.Forms.Label titleLabel;
        private System.Windows.Forms.Label accessLabel;
        private System.Windows.Forms.TextBox accessTextBox;
        private System.Windows.Forms.Label verifyLabel;
        private System.Windows.Forms.TextBox verifyTextBox;
        private System.Windows.Forms.Label statusLabel;
        private System.Windows.Forms.FlowLayoutPanel buttonLayout;
        private System.Windows.Forms.Button signInButton;
        private System.Windows.Forms.Button cancelButton;

        private void InitializeComponent()
        {
            this.coverLayout = new System.Windows.Forms.TableLayoutPanel();
            this.signInPanel = new System.Windows.Forms.TableLayoutPanel();
            this.titleLabel = new System.Windows.Forms.Label();
            this.accessLabel = new System.Windows.Forms.Label();
            this.accessTextBox = new System.Windows.Forms.TextBox();
            this.verifyLabel = new System.Windows.Forms.Label();
            this.verifyTextBox = new System.Windows.Forms.TextBox();
            this.statusLabel = new System.Windows.Forms.Label();
            this.buttonLayout = new System.Windows.Forms.FlowLayoutPanel();
            this.signInButton = new System.Windows.Forms.Button();
            this.cancelButton = new System.Windows.Forms.Button();
            this.coverLayout.SuspendLayout();
            this.signInPanel.SuspendLayout();
            this.buttonLayout.SuspendLayout();
            this.SuspendLayout();

            this.coverLayout.ColumnCount = 3;
            this.coverLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.coverLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 462F));
            this.coverLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.coverLayout.RowCount = 3;
            this.coverLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.coverLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 326F));
            this.coverLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.coverLayout.Controls.Add(this.signInPanel, 1, 1);
            this.coverLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.coverLayout.Name = "coverLayout";
            this.coverLayout.TabIndex = 0;

            this.signInPanel.BackColor = System.Drawing.SystemColors.Window;
            this.signInPanel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.signInPanel.ColumnCount = 1;
            this.signInPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.signInPanel.RowCount = 7;
            this.signInPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 54F));
            this.signInPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 23F));
            this.signInPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40F));
            this.signInPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 23F));
            this.signInPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40F));
            this.signInPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.signInPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 43F));
            this.signInPanel.Controls.Add(this.titleLabel, 0, 0);
            this.signInPanel.Controls.Add(this.accessLabel, 0, 1);
            this.signInPanel.Controls.Add(this.accessTextBox, 0, 2);
            this.signInPanel.Controls.Add(this.verifyLabel, 0, 3);
            this.signInPanel.Controls.Add(this.verifyTextBox, 0, 4);
            this.signInPanel.Controls.Add(this.statusLabel, 0, 5);
            this.signInPanel.Controls.Add(this.buttonLayout, 0, 6);
            this.signInPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.signInPanel.Margin = new System.Windows.Forms.Padding(0);
            this.signInPanel.Name = "signInPanel";
            this.signInPanel.Padding = new System.Windows.Forms.Padding(26, 20, 26, 20);
            this.signInPanel.TabIndex = 0;

            this.titleLabel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.titleLabel.Font = new System.Drawing.Font("Tahoma", 21F, System.Drawing.FontStyle.Regular);
            this.titleLabel.ForeColor = System.Drawing.Color.FromArgb(23, 55, 82);
            this.titleLabel.Margin = new System.Windows.Forms.Padding(0);
            this.titleLabel.Name = "titleLabel";
            this.titleLabel.Text = "Sign in to VistA";
            this.titleLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            this.accessLabel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.accessLabel.ForeColor = System.Drawing.Color.FromArgb(23, 55, 82);
            this.accessLabel.Margin = new System.Windows.Forms.Padding(0);
            this.accessLabel.Name = "accessLabel";
            this.accessLabel.Text = "Access Code";
            this.accessLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            this.accessTextBox.AccessibleName = "Access Code";
            this.accessTextBox.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.accessTextBox.Font = new System.Drawing.Font("Tahoma", 14F, System.Drawing.FontStyle.Regular);
            this.accessTextBox.Margin = new System.Windows.Forms.Padding(0);
            this.accessTextBox.Name = "accessTextBox";
            this.accessTextBox.TabIndex = 0;
            this.accessTextBox.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.accessTextBox.UseSystemPasswordChar = true;

            this.verifyLabel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.verifyLabel.ForeColor = System.Drawing.Color.FromArgb(23, 55, 82);
            this.verifyLabel.Margin = new System.Windows.Forms.Padding(0);
            this.verifyLabel.Name = "verifyLabel";
            this.verifyLabel.Text = "Verify Code";
            this.verifyLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            this.verifyTextBox.AccessibleName = "Verify Code";
            this.verifyTextBox.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.verifyTextBox.Font = new System.Drawing.Font("Tahoma", 14F, System.Drawing.FontStyle.Regular);
            this.verifyTextBox.Margin = new System.Windows.Forms.Padding(0);
            this.verifyTextBox.Name = "verifyTextBox";
            this.verifyTextBox.TabIndex = 1;
            this.verifyTextBox.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.verifyTextBox.UseSystemPasswordChar = true;

            this.statusLabel.AccessibleName = "Sign-in status";
            this.statusLabel.AutoEllipsis = true;
            this.statusLabel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.statusLabel.ForeColor = System.Drawing.Color.FromArgb(69, 94, 118);
            this.statusLabel.Margin = new System.Windows.Forms.Padding(0, 0, 0, 5);
            this.statusLabel.Name = "statusLabel";
            this.statusLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            this.buttonLayout.Controls.Add(this.signInButton);
            this.buttonLayout.Controls.Add(this.cancelButton);
            this.buttonLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.buttonLayout.Margin = new System.Windows.Forms.Padding(0);
            this.buttonLayout.Name = "buttonLayout";
            this.buttonLayout.TabIndex = 2;
            this.buttonLayout.WrapContents = false;

            this.signInButton.BackColor = System.Drawing.Color.FromArgb(165, 68, 30);
            this.signInButton.FlatAppearance.BorderSize = 0;
            this.signInButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.signInButton.ForeColor = System.Drawing.Color.White;
            this.signInButton.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.signInButton.Name = "signInButton";
            this.signInButton.Size = new System.Drawing.Size(112, 38);
            this.signInButton.TabIndex = 0;
            this.signInButton.Text = "Sign in";
            this.signInButton.UseVisualStyleBackColor = false;
            this.signInButton.Click += new System.EventHandler(this.SignInButton_Click);

            this.cancelButton.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.cancelButton.Margin = new System.Windows.Forms.Padding(0);
            this.cancelButton.Name = "cancelButton";
            this.cancelButton.Size = new System.Drawing.Size(98, 38);
            this.cancelButton.TabIndex = 1;
            this.cancelButton.Text = "Cancel";
            this.cancelButton.UseVisualStyleBackColor = true;

            this.AcceptButton = this.signInButton;
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(242, 246, 250);
            this.CancelButton = this.cancelButton;
            this.ClientSize = new System.Drawing.Size(1170, 708);
            this.Controls.Add(this.coverLayout);
            this.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Regular);
            this.MinimumSize = new System.Drawing.Size(542, 410);
            this.Name = "VistaSignInForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "VistA";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Shown += new System.EventHandler(this.VistaSignInForm_Shown);
            this.coverLayout.ResumeLayout(false);
            this.signInPanel.ResumeLayout(false);
            this.signInPanel.PerformLayout();
            this.buttonLayout.ResumeLayout(false);
            this.ResumeLayout(false);
        }
    }
}
