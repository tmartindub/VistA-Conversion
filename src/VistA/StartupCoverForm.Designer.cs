namespace VistaStartup
{
    partial class StartupCoverForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.TableLayoutPanel coverLayout;
        private System.Windows.Forms.PictureBox coverArtwork;
        private System.Windows.Forms.Button signInButton;
        private System.Windows.Forms.Label enterLabel;
        private System.Windows.Forms.Label statusLabel;
        private System.Windows.Forms.Timer signInTimer;

        protected override void Dispose(bool disposing)
        {
            if (disposing && this.components != null)
            {
                this.components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(StartupCoverForm));
            this.coverLayout = new System.Windows.Forms.TableLayoutPanel();
            this.coverArtwork = new System.Windows.Forms.PictureBox();
            this.signInButton = new System.Windows.Forms.Button();
            this.enterLabel = new System.Windows.Forms.Label();
            this.statusLabel = new System.Windows.Forms.Label();
            this.signInTimer = new System.Windows.Forms.Timer(this.components);
            this.coverLayout.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.coverArtwork)).BeginInit();
            this.SuspendLayout();

            this.coverLayout.ColumnCount = 3;
            this.coverLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 14F));
            this.coverLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 72F));
            this.coverLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 14F));
            this.coverLayout.RowCount = 6;
            this.coverLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 17F));
            this.coverLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 55F));
            this.coverLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 58F));
            this.coverLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 25F));
            this.coverLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 46F));
            this.coverLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 28F));
            this.coverLayout.Controls.Add(this.coverArtwork, 1, 1);
            this.coverLayout.Controls.Add(this.signInButton, 1, 2);
            this.coverLayout.Controls.Add(this.enterLabel, 1, 3);
            this.coverLayout.Controls.Add(this.statusLabel, 1, 4);
            this.coverLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.coverLayout.Name = "coverLayout";
            this.coverLayout.Padding = new System.Windows.Forms.Padding(24);
            this.coverLayout.TabIndex = 0;

            this.coverArtwork.Dock = System.Windows.Forms.DockStyle.Fill;
            this.coverArtwork.Image = ((System.Drawing.Image)(resources.GetObject("coverArtwork.Image")));
            this.coverArtwork.Margin = new System.Windows.Forms.Padding(0, 0, 0, 12);
            this.coverArtwork.Name = "coverArtwork";
            this.coverArtwork.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.coverArtwork.TabIndex = 0;
            this.coverArtwork.TabStop = false;

            this.signInButton.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.signInButton.BackColor = System.Drawing.Color.FromArgb(184, 76, 18);
            this.signInButton.FlatAppearance.BorderSize = 0;
            this.signInButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.signInButton.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.signInButton.ForeColor = System.Drawing.Color.White;
            this.signInButton.Margin = new System.Windows.Forms.Padding(0);
            this.signInButton.Name = "signInButton";
            this.signInButton.Size = new System.Drawing.Size(212, 46);
            this.signInButton.TabIndex = 1;
            this.signInButton.Text = "Sign in to VistA";
            this.signInButton.UseVisualStyleBackColor = false;
            this.signInButton.Click += new System.EventHandler(this.SignInButton_Click);

            this.enterLabel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.enterLabel.ForeColor = System.Drawing.Color.FromArgb(20, 74, 117);
            this.enterLabel.Margin = new System.Windows.Forms.Padding(0);
            this.enterLabel.Name = "enterLabel";
            this.enterLabel.TabIndex = 2;
            this.enterLabel.Text = "or press Enter";
            this.enterLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            this.statusLabel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.statusLabel.ForeColor = System.Drawing.Color.FromArgb(20, 74, 117);
            this.statusLabel.Margin = new System.Windows.Forms.Padding(0);
            this.statusLabel.Name = "statusLabel";
            this.statusLabel.TabIndex = 3;
            this.statusLabel.Text = "";
            this.statusLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            this.signInTimer.Interval = 100;
            this.signInTimer.Tick += new System.EventHandler(this.SignInTimer_Tick);

            this.AcceptButton = this.signInButton;
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1200, 720);
            this.Controls.Add(this.coverLayout);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Sizable;
            this.MinimumSize = new System.Drawing.Size(580, 390);
            this.Name = "StartupCoverForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "VistA";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.StartupCoverForm_FormClosing);
            ((System.ComponentModel.ISupportInitialize)(this.coverArtwork)).EndInit();
            this.coverLayout.ResumeLayout(false);
            this.ResumeLayout(false);
        }
    }
}
