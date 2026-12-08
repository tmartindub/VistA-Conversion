namespace VistaStartup
{
    partial class VistaKernelInformationControl
    {
        private System.Windows.Forms.TableLayoutPanel layout;
        private System.Windows.Forms.Label titleLabel;
        private System.Windows.Forms.SplitContainer contentSplit;
        private System.Windows.Forms.TextBox bodyTextBox;
        private System.Windows.Forms.TableLayoutPanel relatedLayout;
        private System.Windows.Forms.Label relatedLabel;
        private System.Windows.Forms.ListView relatedList;
        private System.Windows.Forms.ColumnHeader keywordColumn;
        private System.Windows.Forms.TableLayoutPanel footer;
        private System.Windows.Forms.Label statusLabel;
        private System.Windows.Forms.Button previousButton;
        private System.Windows.Forms.Button closeButton;

        private void InitializeComponent()
        {
            this.layout = new System.Windows.Forms.TableLayoutPanel();
            this.titleLabel = new System.Windows.Forms.Label();
            this.contentSplit = new System.Windows.Forms.SplitContainer();
            this.bodyTextBox = new System.Windows.Forms.TextBox();
            this.relatedLayout = new System.Windows.Forms.TableLayoutPanel();
            this.relatedLabel = new System.Windows.Forms.Label();
            this.relatedList = new System.Windows.Forms.ListView();
            this.keywordColumn = new System.Windows.Forms.ColumnHeader();
            this.footer = new System.Windows.Forms.TableLayoutPanel();
            this.statusLabel = new System.Windows.Forms.Label();
            this.previousButton = new System.Windows.Forms.Button();
            this.closeButton = new System.Windows.Forms.Button();
            this.layout.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.contentSplit)).BeginInit();
            this.contentSplit.Panel1.SuspendLayout();
            this.contentSplit.Panel2.SuspendLayout();
            this.contentSplit.SuspendLayout();
            this.relatedLayout.SuspendLayout();
            this.footer.SuspendLayout();
            this.SuspendLayout();

            this.layout.ColumnCount = 1;
            this.layout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.layout.RowCount = 3;
            this.layout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 62F));
            this.layout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.layout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 50F));
            this.layout.Controls.Add(this.titleLabel, 0, 0);
            this.layout.Controls.Add(this.contentSplit, 0, 1);
            this.layout.Controls.Add(this.footer, 0, 2);
            this.layout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.layout.Padding = new System.Windows.Forms.Padding(22, 12, 22, 12);
            this.layout.Name = "layout";
            this.layout.TabIndex = 0;

            this.titleLabel.AutoEllipsis = true;
            this.titleLabel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.titleLabel.Font = new System.Drawing.Font("Segoe UI", 19F, System.Drawing.FontStyle.Bold);
            this.titleLabel.ForeColor = System.Drawing.Color.FromArgb(23, 44, 64);
            this.titleLabel.Margin = new System.Windows.Forms.Padding(0);
            this.titleLabel.Name = "titleLabel";
            this.titleLabel.Text = "Kernel Help";
            this.titleLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            this.contentSplit.Dock = System.Windows.Forms.DockStyle.Fill;
            this.contentSplit.FixedPanel = System.Windows.Forms.FixedPanel.Panel2;
            this.contentSplit.Margin = new System.Windows.Forms.Padding(0);
            this.contentSplit.Name = "contentSplit";
            this.contentSplit.Panel1.Controls.Add(this.bodyTextBox);
            this.contentSplit.Panel2.Controls.Add(this.relatedLayout);
            this.contentSplit.Size = new System.Drawing.Size(1120, 550);
            this.contentSplit.SplitterDistance = 805;
            this.contentSplit.SplitterWidth = 12;
            this.contentSplit.TabIndex = 0;

            this.bodyTextBox.AccessibleName = "Kernel option output";
            this.bodyTextBox.BackColor = System.Drawing.SystemColors.Window;
            this.bodyTextBox.Dock = System.Windows.Forms.DockStyle.Fill;
            this.bodyTextBox.Font = new System.Drawing.Font("Tahoma", 15F, System.Drawing.FontStyle.Regular);
            this.bodyTextBox.Multiline = true;
            this.bodyTextBox.Name = "bodyTextBox";
            this.bodyTextBox.ReadOnly = true;
            this.bodyTextBox.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.bodyTextBox.TabIndex = 0;

            this.relatedLayout.ColumnCount = 1;
            this.relatedLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.relatedLayout.RowCount = 2;
            this.relatedLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 32F));
            this.relatedLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.relatedLayout.Controls.Add(this.relatedLabel, 0, 0);
            this.relatedLayout.Controls.Add(this.relatedList, 0, 1);
            this.relatedLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.relatedLayout.Name = "relatedLayout";

            this.relatedLabel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.relatedLabel.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.relatedLabel.ForeColor = System.Drawing.Color.FromArgb(23, 44, 64);
            this.relatedLabel.Margin = new System.Windows.Forms.Padding(0);
            this.relatedLabel.Name = "relatedLabel";
            this.relatedLabel.Text = "Related help";
            this.relatedLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            this.relatedList.AccessibleName = "Related help";
            this.relatedList.Activation = System.Windows.Forms.ItemActivation.OneClick;
            this.relatedList.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] { this.keywordColumn });
            this.relatedList.Dock = System.Windows.Forms.DockStyle.Fill;
            this.relatedList.FullRowSelect = true;
            this.relatedList.HeaderStyle = System.Windows.Forms.ColumnHeaderStyle.None;
            this.relatedList.Margin = new System.Windows.Forms.Padding(0);
            this.relatedList.MultiSelect = false;
            this.relatedList.Name = "relatedList";
            this.relatedList.TabIndex = 0;
            this.relatedList.UseCompatibleStateImageBehavior = false;
            this.relatedList.View = System.Windows.Forms.View.Details;
            this.relatedList.ItemActivate += new System.EventHandler(this.RelatedList_ItemActivate);

            this.keywordColumn.Text = "Keyword";
            this.keywordColumn.Width = 272;

            this.footer.ColumnCount = 3;
            this.footer.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.footer.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 121F));
            this.footer.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 80F));
            this.footer.RowCount = 1;
            this.footer.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.footer.Controls.Add(this.statusLabel, 0, 0);
            this.footer.Controls.Add(this.previousButton, 1, 0);
            this.footer.Controls.Add(this.closeButton, 2, 0);
            this.footer.Dock = System.Windows.Forms.DockStyle.Fill;
            this.footer.Margin = new System.Windows.Forms.Padding(0);
            this.footer.Name = "footer";
            this.footer.TabIndex = 1;

            this.statusLabel.AutoEllipsis = true;
            this.statusLabel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.statusLabel.ForeColor = System.Drawing.Color.FromArgb(80, 102, 123);
            this.statusLabel.Name = "statusLabel";
            this.statusLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            this.previousButton.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.previousButton.Enabled = false;
            this.previousButton.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.previousButton.Name = "previousButton";
            this.previousButton.Size = new System.Drawing.Size(113, 32);
            this.previousButton.TabIndex = 0;
            this.previousButton.Text = "Previous page";
            this.previousButton.UseVisualStyleBackColor = true;
            this.previousButton.Click += new System.EventHandler(this.PreviousButton_Click);

            this.closeButton.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.closeButton.Margin = new System.Windows.Forms.Padding(0);
            this.closeButton.Name = "closeButton";
            this.closeButton.Size = new System.Drawing.Size(80, 32);
            this.closeButton.TabIndex = 1;
            this.closeButton.Text = "Close";
            this.closeButton.UseVisualStyleBackColor = true;
            this.closeButton.Click += new System.EventHandler(this.CloseButton_Click);

            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Window;
            this.Controls.Add(this.layout);
            this.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Regular);
            this.Name = "VistaKernelInformationControl";
            this.Size = new System.Drawing.Size(1170, 708);
            this.layout.ResumeLayout(false);
            this.contentSplit.Panel1.ResumeLayout(false);
            this.contentSplit.Panel1.PerformLayout();
            this.contentSplit.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.contentSplit)).EndInit();
            this.contentSplit.ResumeLayout(false);
            this.relatedLayout.ResumeLayout(false);
            this.footer.ResumeLayout(false);
            this.ResumeLayout(false);
        }
    }
}
