namespace VistaStartup
{
    partial class VistaInlineReportControl
    {
        private System.Windows.Forms.TableLayoutPanel layout;
        private System.Windows.Forms.Label titleLabel;
        private System.Windows.Forms.TableLayoutPanel queryLayout;
        private System.Windows.Forms.Label queryLabel;
        private System.Windows.Forms.TextBox queryTextBox;
        private System.Windows.Forms.Button showReportButton;
        private System.Windows.Forms.TextBox outputTextBox;
        private System.Windows.Forms.TableLayoutPanel footer;
        private System.Windows.Forms.Label statusLabel;
        private System.Windows.Forms.LinkLabel medicationGuideLink;
        private System.Windows.Forms.Button previousPageButton;
        private System.Windows.Forms.Button nextPageButton;
        private System.Windows.Forms.Button closeButton;

        private void InitializeComponent()
        {
            this.layout = new System.Windows.Forms.TableLayoutPanel();
            this.titleLabel = new System.Windows.Forms.Label();
            this.queryLayout = new System.Windows.Forms.TableLayoutPanel();
            this.queryLabel = new System.Windows.Forms.Label();
            this.queryTextBox = new System.Windows.Forms.TextBox();
            this.showReportButton = new System.Windows.Forms.Button();
            this.outputTextBox = new System.Windows.Forms.TextBox();
            this.footer = new System.Windows.Forms.TableLayoutPanel();
            this.statusLabel = new System.Windows.Forms.Label();
            this.medicationGuideLink = new System.Windows.Forms.LinkLabel();
            this.previousPageButton = new System.Windows.Forms.Button();
            this.nextPageButton = new System.Windows.Forms.Button();
            this.closeButton = new System.Windows.Forms.Button();
            this.layout.SuspendLayout();
            this.queryLayout.SuspendLayout();
            this.footer.SuspendLayout();
            this.SuspendLayout();

            this.layout.ColumnCount = 1;
            this.layout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.layout.RowCount = 4;
            this.layout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 55F));
            this.layout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.layout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.layout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 48F));
            this.layout.Controls.Add(this.titleLabel, 0, 0);
            this.layout.Controls.Add(this.queryLayout, 0, 1);
            this.layout.Controls.Add(this.outputTextBox, 0, 2);
            this.layout.Controls.Add(this.footer, 0, 3);
            this.layout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.layout.Padding = new System.Windows.Forms.Padding(22, 12, 22, 12);
            this.layout.Name = "layout";
            this.layout.TabIndex = 0;

            this.titleLabel.AutoEllipsis = true;
            this.titleLabel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.titleLabel.Font = new System.Drawing.Font("Tahoma", 19F, System.Drawing.FontStyle.Regular);
            this.titleLabel.ForeColor = System.Drawing.Color.FromArgb(23, 44, 64);
            this.titleLabel.Margin = new System.Windows.Forms.Padding(0);
            this.titleLabel.Name = "titleLabel";
            this.titleLabel.Text = "Report";
            this.titleLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            this.queryLayout.AutoSize = true;
            this.queryLayout.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.queryLayout.ColumnCount = 2;
            this.queryLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.queryLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 130F));
            this.queryLayout.RowCount = 2;
            this.queryLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.queryLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 37F));
            this.queryLayout.Controls.Add(this.queryLabel, 0, 0);
            this.queryLayout.SetColumnSpan(this.queryLabel, 2);
            this.queryLayout.Controls.Add(this.queryTextBox, 0, 1);
            this.queryLayout.Controls.Add(this.showReportButton, 1, 1);
            this.queryLayout.Dock = System.Windows.Forms.DockStyle.Top;
            this.queryLayout.Margin = new System.Windows.Forms.Padding(0, 0, 0, 10);
            this.queryLayout.Name = "queryLayout";
            this.queryLayout.TabIndex = 0;

            this.queryLabel.AutoSize = true;
            this.queryLabel.Dock = System.Windows.Forms.DockStyle.Top;
            this.queryLabel.ForeColor = System.Drawing.Color.FromArgb(23, 44, 64);
            this.queryLabel.Margin = new System.Windows.Forms.Padding(0, 0, 0, 4);
            this.queryLabel.Name = "queryLabel";
            this.queryLabel.Text = "Report selection";

            this.queryTextBox.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.queryTextBox.Font = new System.Drawing.Font("Tahoma", 15F, System.Drawing.FontStyle.Regular);
            this.queryTextBox.Margin = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.queryTextBox.Name = "queryTextBox";
            this.queryTextBox.TabIndex = 0;

            this.showReportButton.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.showReportButton.Margin = new System.Windows.Forms.Padding(0);
            this.showReportButton.Name = "showReportButton";
            this.showReportButton.Size = new System.Drawing.Size(130, 34);
            this.showReportButton.TabIndex = 1;
            this.showReportButton.Text = "Show report";
            this.showReportButton.UseVisualStyleBackColor = true;
            this.showReportButton.Click += new System.EventHandler(this.ShowReportButton_Click);

            this.outputTextBox.AccessibleName = "Report output";
            this.outputTextBox.BackColor = System.Drawing.SystemColors.Window;
            this.outputTextBox.Dock = System.Windows.Forms.DockStyle.Fill;
            this.outputTextBox.Font = new System.Drawing.Font("Tahoma", 15F, System.Drawing.FontStyle.Regular);
            this.outputTextBox.Margin = new System.Windows.Forms.Padding(0);
            this.outputTextBox.Multiline = true;
            this.outputTextBox.Name = "outputTextBox";
            this.outputTextBox.ReadOnly = true;
            this.outputTextBox.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.outputTextBox.TabIndex = 1;

            this.footer.ColumnCount = 5;
            this.footer.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.footer.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.AutoSize));
            this.footer.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.AutoSize));
            this.footer.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.AutoSize));
            this.footer.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 80F));
            this.footer.RowCount = 1;
            this.footer.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.footer.Controls.Add(this.statusLabel, 0, 0);
            this.footer.Controls.Add(this.medicationGuideLink, 1, 0);
            this.footer.Controls.Add(this.previousPageButton, 2, 0);
            this.footer.Controls.Add(this.nextPageButton, 3, 0);
            this.footer.Controls.Add(this.closeButton, 4, 0);
            this.footer.Dock = System.Windows.Forms.DockStyle.Fill;
            this.footer.Margin = new System.Windows.Forms.Padding(0);
            this.footer.Name = "footer";
            this.footer.TabIndex = 2;

            this.statusLabel.AutoEllipsis = true;
            this.statusLabel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.statusLabel.ForeColor = System.Drawing.Color.FromArgb(80, 102, 123);
            this.statusLabel.Margin = new System.Windows.Forms.Padding(0, 0, 12, 0);
            this.statusLabel.Name = "statusLabel";
            this.statusLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            this.medicationGuideLink.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.medicationGuideLink.AutoSize = true;
            this.medicationGuideLink.LinkColor = System.Drawing.Color.FromArgb(24, 79, 128);
            this.medicationGuideLink.Margin = new System.Windows.Forms.Padding(0, 0, 12, 0);
            this.medicationGuideLink.Name = "medicationGuideLink";
            this.medicationGuideLink.TabIndex = 0;
            this.medicationGuideLink.Text = "Open guide in browser";
            this.medicationGuideLink.Visible = false;
            this.medicationGuideLink.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.MedicationGuideLink_LinkClicked);

            this.previousPageButton.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.previousPageButton.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.previousPageButton.Name = "previousPageButton";
            this.previousPageButton.Size = new System.Drawing.Size(98, 32);
            this.previousPageButton.TabIndex = 1;
            this.previousPageButton.Text = "Previous";
            this.previousPageButton.Visible = false;
            this.previousPageButton.UseVisualStyleBackColor = true;
            this.previousPageButton.Click += new System.EventHandler(this.PreviousPageButton_Click);

            this.nextPageButton.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.nextPageButton.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.nextPageButton.Name = "nextPageButton";
            this.nextPageButton.Size = new System.Drawing.Size(98, 32);
            this.nextPageButton.TabIndex = 2;
            this.nextPageButton.Text = "Next";
            this.nextPageButton.Visible = false;
            this.nextPageButton.UseVisualStyleBackColor = true;
            this.nextPageButton.Click += new System.EventHandler(this.NextPageButton_Click);

            this.closeButton.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.closeButton.Margin = new System.Windows.Forms.Padding(0);
            this.closeButton.Name = "closeButton";
            this.closeButton.Size = new System.Drawing.Size(80, 32);
            this.closeButton.TabIndex = 3;
            this.closeButton.Text = "Close";
            this.closeButton.UseVisualStyleBackColor = true;
            this.closeButton.Click += new System.EventHandler(this.CloseButton_Click);

            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 18F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Window;
            this.Controls.Add(this.layout);
            this.Font = new System.Drawing.Font("Tahoma", 11F, System.Drawing.FontStyle.Regular);
            this.Name = "VistaInlineReportControl";
            this.Size = new System.Drawing.Size(1170, 708);
            this.layout.ResumeLayout(false);
            this.layout.PerformLayout();
            this.queryLayout.ResumeLayout(false);
            this.queryLayout.PerformLayout();
            this.footer.ResumeLayout(false);
            this.ResumeLayout(false);
        }
    }
}
