namespace VistaStartup
{
    partial class VistaOptionReportForm
    {
        private System.Windows.Forms.TableLayoutPanel reportLayout;
        private System.Windows.Forms.TableLayoutPanel queryLayout;
        private System.Windows.Forms.Label queryLabel;
        private System.Windows.Forms.TextBox queryTextBox;
        private System.Windows.Forms.Button showReportButton;
        private System.Windows.Forms.TextBox reportTextBox;
        private System.Windows.Forms.TableLayoutPanel footerLayout;
        private System.Windows.Forms.Label statusLabel;
        private System.Windows.Forms.Button closeButton;

        private void InitializeComponent()
        {
            this.reportLayout = new System.Windows.Forms.TableLayoutPanel();
            this.queryLayout = new System.Windows.Forms.TableLayoutPanel();
            this.queryLabel = new System.Windows.Forms.Label();
            this.queryTextBox = new System.Windows.Forms.TextBox();
            this.showReportButton = new System.Windows.Forms.Button();
            this.reportTextBox = new System.Windows.Forms.TextBox();
            this.footerLayout = new System.Windows.Forms.TableLayoutPanel();
            this.statusLabel = new System.Windows.Forms.Label();
            this.closeButton = new System.Windows.Forms.Button();
            this.reportLayout.SuspendLayout();
            this.queryLayout.SuspendLayout();
            this.footerLayout.SuspendLayout();
            this.SuspendLayout();

            this.reportLayout.ColumnCount = 1;
            this.reportLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.reportLayout.RowCount = 3;
            this.reportLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.reportLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.reportLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 45F));
            this.reportLayout.Controls.Add(this.queryLayout, 0, 0);
            this.reportLayout.Controls.Add(this.reportTextBox, 0, 1);
            this.reportLayout.Controls.Add(this.footerLayout, 0, 2);
            this.reportLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.reportLayout.Name = "reportLayout";
            this.reportLayout.Padding = new System.Windows.Forms.Padding(14, 12, 14, 8);
            this.reportLayout.TabIndex = 0;

            this.queryLayout.AutoSize = true;
            this.queryLayout.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.queryLayout.ColumnCount = 3;
            this.queryLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.AutoSize));
            this.queryLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.queryLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 110F));
            this.queryLayout.RowCount = 1;
            this.queryLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 39F));
            this.queryLayout.Controls.Add(this.queryLabel, 0, 0);
            this.queryLayout.Controls.Add(this.queryTextBox, 1, 0);
            this.queryLayout.Controls.Add(this.showReportButton, 2, 0);
            this.queryLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.queryLayout.Margin = new System.Windows.Forms.Padding(0, 0, 0, 5);
            this.queryLayout.Name = "queryLayout";
            this.queryLayout.TabIndex = 0;

            this.queryLabel.AutoSize = true;
            this.queryLabel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.queryLabel.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular);
            this.queryLabel.ForeColor = System.Drawing.Color.FromArgb(23, 55, 82);
            this.queryLabel.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.queryLabel.Name = "queryLabel";
            this.queryLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            this.queryTextBox.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.queryTextBox.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular);
            this.queryTextBox.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.queryTextBox.Name = "queryTextBox";
            this.queryTextBox.TabIndex = 0;

            this.showReportButton.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.showReportButton.BackColor = System.Drawing.Color.FromArgb(165, 68, 30);
            this.showReportButton.FlatAppearance.BorderSize = 0;
            this.showReportButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.showReportButton.ForeColor = System.Drawing.Color.White;
            this.showReportButton.Margin = new System.Windows.Forms.Padding(0);
            this.showReportButton.Name = "showReportButton";
            this.showReportButton.Size = new System.Drawing.Size(110, 32);
            this.showReportButton.TabIndex = 1;
            this.showReportButton.Text = "Show report";
            this.showReportButton.UseVisualStyleBackColor = false;
            this.showReportButton.Click += new System.EventHandler(this.ShowReportButton_Click);

            this.reportTextBox.AccessibleName = "Report output";
            this.reportTextBox.AcceptsReturn = true;
            this.reportTextBox.BackColor = System.Drawing.SystemColors.Window;
            this.reportTextBox.Dock = System.Windows.Forms.DockStyle.Fill;
            this.reportTextBox.Font = new System.Drawing.Font("Tahoma", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.reportTextBox.Margin = new System.Windows.Forms.Padding(0);
            this.reportTextBox.Multiline = true;
            this.reportTextBox.Name = "reportTextBox";
            this.reportTextBox.ReadOnly = true;
            this.reportTextBox.ScrollBars = System.Windows.Forms.ScrollBars.Both;
            this.reportTextBox.TabIndex = 1;
            this.reportTextBox.WordWrap = false;

            this.footerLayout.ColumnCount = 2;
            this.footerLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.footerLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 92F));
            this.footerLayout.RowCount = 1;
            this.footerLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.footerLayout.Controls.Add(this.statusLabel, 0, 0);
            this.footerLayout.Controls.Add(this.closeButton, 1, 0);
            this.footerLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.footerLayout.Margin = new System.Windows.Forms.Padding(0);
            this.footerLayout.Name = "footerLayout";
            this.footerLayout.TabIndex = 2;

            this.statusLabel.AutoEllipsis = true;
            this.statusLabel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.statusLabel.ForeColor = System.Drawing.Color.FromArgb(80, 102, 123);
            this.statusLabel.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.statusLabel.Name = "statusLabel";
            this.statusLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            this.closeButton.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.closeButton.Margin = new System.Windows.Forms.Padding(0);
            this.closeButton.Name = "closeButton";
            this.closeButton.Size = new System.Drawing.Size(92, 32);
            this.closeButton.TabIndex = 0;
            this.closeButton.Text = "Close";
            this.closeButton.UseVisualStyleBackColor = true;
            this.closeButton.Click += new System.EventHandler(this.CloseButton_Click);

            this.AcceptButton = this.showReportButton;
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Window;
            this.CancelButton = this.closeButton;
            this.ClientSize = new System.Drawing.Size(1200, 780);
            this.Controls.Add(this.reportLayout);
            this.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Regular);
            this.MinimumSize = new System.Drawing.Size(760, 450);
            this.Name = "VistaOptionReportForm";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "VistA Report";
            this.Shown += new System.EventHandler(this.VistaOptionReportForm_Shown);
            this.reportLayout.ResumeLayout(false);
            this.reportLayout.PerformLayout();
            this.queryLayout.ResumeLayout(false);
            this.queryLayout.PerformLayout();
            this.footerLayout.ResumeLayout(false);
            this.ResumeLayout(false);
        }
    }
}
