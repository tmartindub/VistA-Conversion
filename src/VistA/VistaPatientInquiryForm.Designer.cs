namespace VistaStartup
{
    partial class VistaPatientInquiryForm
    {
        private System.Windows.Forms.TableLayoutPanel inquiryLayout;
        private System.Windows.Forms.SplitContainer inquirySplit;
        private System.Windows.Forms.TableLayoutPanel searchPane;
        private System.Windows.Forms.Label queryLabel;
        private System.Windows.Forms.TableLayoutPanel queryLayout;
        private System.Windows.Forms.TextBox queryTextBox;
        private System.Windows.Forms.Button searchButton;
        private System.Windows.Forms.TextBox helpTextBox;
        private System.Windows.Forms.ListView resultsList;
        private System.Windows.Forms.FlowLayoutPanel browsePagingPanel;
        private System.Windows.Forms.Button previousBrowseButton;
        private System.Windows.Forms.Button nextBrowseButton;
        private System.Windows.Forms.ColumnHeader nameColumn;
        private System.Windows.Forms.ColumnHeader birthDateColumn;
        private System.Windows.Forms.TableLayoutPanel detailsPane;
        private System.Windows.Forms.Label patientNameLabel;
        private System.Windows.Forms.TextBox detailsTextBox;
        private System.Windows.Forms.TableLayoutPanel footerLayout;
        private System.Windows.Forms.Label statusLabel;
        private System.Windows.Forms.Button closeButton;

        private void InitializeComponent()
        {
            this.inquiryLayout = new System.Windows.Forms.TableLayoutPanel();
            this.inquirySplit = new System.Windows.Forms.SplitContainer();
            this.searchPane = new System.Windows.Forms.TableLayoutPanel();
            this.queryLabel = new System.Windows.Forms.Label();
            this.queryLayout = new System.Windows.Forms.TableLayoutPanel();
            this.queryTextBox = new System.Windows.Forms.TextBox();
            this.searchButton = new System.Windows.Forms.Button();
            this.helpTextBox = new System.Windows.Forms.TextBox();
            this.resultsList = new System.Windows.Forms.ListView();
            this.browsePagingPanel = new System.Windows.Forms.FlowLayoutPanel();
            this.previousBrowseButton = new System.Windows.Forms.Button();
            this.nextBrowseButton = new System.Windows.Forms.Button();
            this.nameColumn = new System.Windows.Forms.ColumnHeader();
            this.birthDateColumn = new System.Windows.Forms.ColumnHeader();
            this.detailsPane = new System.Windows.Forms.TableLayoutPanel();
            this.patientNameLabel = new System.Windows.Forms.Label();
            this.detailsTextBox = new System.Windows.Forms.TextBox();
            this.footerLayout = new System.Windows.Forms.TableLayoutPanel();
            this.statusLabel = new System.Windows.Forms.Label();
            this.closeButton = new System.Windows.Forms.Button();
            this.inquiryLayout.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.inquirySplit)).BeginInit();
            this.inquirySplit.Panel1.SuspendLayout();
            this.inquirySplit.Panel2.SuspendLayout();
            this.inquirySplit.SuspendLayout();
            this.searchPane.SuspendLayout();
            this.queryLayout.SuspendLayout();
            this.browsePagingPanel.SuspendLayout();
            this.detailsPane.SuspendLayout();
            this.footerLayout.SuspendLayout();
            this.SuspendLayout();

            this.inquiryLayout.ColumnCount = 1;
            this.inquiryLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.inquiryLayout.RowCount = 2;
            this.inquiryLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.inquiryLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 45F));
            this.inquiryLayout.Controls.Add(this.inquirySplit, 0, 0);
            this.inquiryLayout.Controls.Add(this.footerLayout, 0, 1);
            this.inquiryLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.inquiryLayout.Name = "inquiryLayout";
            this.inquiryLayout.Padding = new System.Windows.Forms.Padding(14, 12, 14, 8);
            this.inquiryLayout.TabIndex = 0;

            this.inquirySplit.Dock = System.Windows.Forms.DockStyle.Fill;
            this.inquirySplit.FixedPanel = System.Windows.Forms.FixedPanel.Panel1;
            this.inquirySplit.Margin = new System.Windows.Forms.Padding(0);
            this.inquirySplit.Name = "inquirySplit";
            this.inquirySplit.Panel1.Controls.Add(this.searchPane);
            this.inquirySplit.Panel2.Controls.Add(this.detailsPane);
            this.inquirySplit.Size = new System.Drawing.Size(1172, 715);
            this.inquirySplit.Panel1MinSize = 300;
            this.inquirySplit.Panel2MinSize = 360;
            this.inquirySplit.SplitterDistance = 406;
            this.inquirySplit.SplitterWidth = 12;
            this.inquirySplit.TabIndex = 0;
            this.inquirySplit.TabStop = false;

            this.searchPane.ColumnCount = 1;
            this.searchPane.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.searchPane.RowCount = 5;
            this.searchPane.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 27F));
            this.searchPane.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 42F));
            this.searchPane.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.searchPane.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.searchPane.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.searchPane.Controls.Add(this.queryLabel, 0, 0);
            this.searchPane.Controls.Add(this.queryLayout, 0, 1);
            this.searchPane.Controls.Add(this.helpTextBox, 0, 2);
            this.searchPane.Controls.Add(this.resultsList, 0, 3);
            this.searchPane.Controls.Add(this.browsePagingPanel, 0, 4);
            this.searchPane.Dock = System.Windows.Forms.DockStyle.Fill;
            this.searchPane.Name = "searchPane";
            this.searchPane.TabIndex = 0;

            this.queryLabel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.queryLabel.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular);
            this.queryLabel.Margin = new System.Windows.Forms.Padding(0);
            this.queryLabel.Name = "queryLabel";
            this.queryLabel.Text = "Patient name";
            this.queryLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            this.queryLayout.ColumnCount = 2;
            this.queryLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.queryLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 82F));
            this.queryLayout.RowCount = 1;
            this.queryLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.queryLayout.Controls.Add(this.queryTextBox, 0, 0);
            this.queryLayout.Controls.Add(this.searchButton, 1, 0);
            this.queryLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.queryLayout.Margin = new System.Windows.Forms.Padding(0);
            this.queryLayout.Name = "queryLayout";
            this.queryLayout.TabIndex = 0;

            this.queryTextBox.AccessibleName = "Patient name";
            this.queryTextBox.AccessibleDescription = "Type a patient name, then press Enter to search. Enter one question mark for field help or two to browse eligible patients.";
            this.queryTextBox.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.queryTextBox.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular);
            this.queryTextBox.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.queryTextBox.Name = "queryTextBox";
            this.queryTextBox.TabIndex = 0;

            this.searchButton.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.searchButton.BackColor = System.Drawing.Color.FromArgb(165, 68, 30);
            this.searchButton.FlatAppearance.BorderSize = 0;
            this.searchButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.searchButton.ForeColor = System.Drawing.Color.White;
            this.searchButton.Margin = new System.Windows.Forms.Padding(0);
            this.searchButton.Name = "searchButton";
            this.searchButton.Size = new System.Drawing.Size(82, 31);
            this.searchButton.TabIndex = 1;
            this.searchButton.TabStop = false;
            this.searchButton.Text = "Search";
            this.searchButton.UseVisualStyleBackColor = false;
            this.searchButton.Click += new System.EventHandler(this.SearchButton_Click);

            this.helpTextBox.AccessibleName = "FileMan patient name field help";
            this.helpTextBox.BackColor = System.Drawing.SystemColors.Window;
            this.helpTextBox.Dock = System.Windows.Forms.DockStyle.Fill;
            this.helpTextBox.Margin = new System.Windows.Forms.Padding(0, 2, 0, 4);
            this.helpTextBox.Multiline = true;
            this.helpTextBox.Name = "helpTextBox";
            this.helpTextBox.ReadOnly = true;
            this.helpTextBox.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.helpTextBox.Size = new System.Drawing.Size(406, 86);
            this.helpTextBox.TabIndex = 3;
            this.helpTextBox.Visible = false;

            this.resultsList.AccessibleName = "Patient search results";
            this.resultsList.AccessibleDescription = "Use the arrow keys to select a patient, then press Enter to view details.";
            this.resultsList.Activation = System.Windows.Forms.ItemActivation.Standard;
            this.resultsList.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] { this.nameColumn, this.birthDateColumn });
            this.resultsList.Dock = System.Windows.Forms.DockStyle.Fill;
            this.resultsList.FullRowSelect = true;
            this.resultsList.HeaderStyle = System.Windows.Forms.ColumnHeaderStyle.Nonclickable;
            this.resultsList.HideSelection = false;
            this.resultsList.Margin = new System.Windows.Forms.Padding(0, 3, 0, 0);
            this.resultsList.MultiSelect = false;
            this.resultsList.Name = "resultsList";
            this.resultsList.TabIndex = 1;
            this.resultsList.UseCompatibleStateImageBehavior = false;
            this.resultsList.View = System.Windows.Forms.View.Details;
            this.resultsList.Enter += new System.EventHandler(this.ResultsList_Enter);
            this.resultsList.ItemActivate += new System.EventHandler(this.ResultsList_ItemActivate);
            this.resultsList.SelectedIndexChanged += new System.EventHandler(this.ResultsList_SelectedIndexChanged);

            this.browsePagingPanel.AutoSize = true;
            this.browsePagingPanel.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.browsePagingPanel.Controls.Add(this.previousBrowseButton);
            this.browsePagingPanel.Controls.Add(this.nextBrowseButton);
            this.browsePagingPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.browsePagingPanel.Margin = new System.Windows.Forms.Padding(0);
            this.browsePagingPanel.Name = "browsePagingPanel";
            this.browsePagingPanel.TabIndex = 2;
            this.browsePagingPanel.Visible = false;
            this.browsePagingPanel.WrapContents = false;

            this.previousBrowseButton.AccessibleName = "Previous page of eligible patients";
            this.previousBrowseButton.Margin = new System.Windows.Forms.Padding(0, 6, 6, 0);
            this.previousBrowseButton.Name = "previousBrowseButton";
            this.previousBrowseButton.Size = new System.Drawing.Size(92, 32);
            this.previousBrowseButton.TabIndex = 0;
            this.previousBrowseButton.Text = "Previous";
            this.previousBrowseButton.UseVisualStyleBackColor = true;
            this.previousBrowseButton.Click += new System.EventHandler(this.PreviousBrowseButton_Click);

            this.nextBrowseButton.AccessibleName = "Next page of eligible patients";
            this.nextBrowseButton.Margin = new System.Windows.Forms.Padding(0, 6, 0, 0);
            this.nextBrowseButton.Name = "nextBrowseButton";
            this.nextBrowseButton.Size = new System.Drawing.Size(92, 32);
            this.nextBrowseButton.TabIndex = 1;
            this.nextBrowseButton.Text = "Next";
            this.nextBrowseButton.UseVisualStyleBackColor = true;
            this.nextBrowseButton.Click += new System.EventHandler(this.NextBrowseButton_Click);

            this.nameColumn.Text = "Patient";
            this.nameColumn.Width = 250;
            this.birthDateColumn.Text = "Date of birth";
            this.birthDateColumn.Width = 126;

            this.detailsPane.ColumnCount = 1;
            this.detailsPane.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.detailsPane.RowCount = 2;
            this.detailsPane.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 33F));
            this.detailsPane.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.detailsPane.Controls.Add(this.patientNameLabel, 0, 0);
            this.detailsPane.Controls.Add(this.detailsTextBox, 0, 1);
            this.detailsPane.Dock = System.Windows.Forms.DockStyle.Fill;
            this.detailsPane.Name = "detailsPane";
            this.detailsPane.TabIndex = 0;

            this.patientNameLabel.AutoEllipsis = true;
            this.patientNameLabel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.patientNameLabel.Font = new System.Drawing.Font("Tahoma", 15F, System.Drawing.FontStyle.Regular);
            this.patientNameLabel.ForeColor = System.Drawing.Color.FromArgb(23, 55, 82);
            this.patientNameLabel.Margin = new System.Windows.Forms.Padding(0);
            this.patientNameLabel.Name = "patientNameLabel";
            this.patientNameLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            this.detailsTextBox.AccessibleName = "Patient inquiry details";
            this.detailsTextBox.BackColor = System.Drawing.SystemColors.Window;
            this.detailsTextBox.Dock = System.Windows.Forms.DockStyle.Fill;
            this.detailsTextBox.Font = new System.Drawing.Font("Tahoma", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.detailsTextBox.Margin = new System.Windows.Forms.Padding(0, 5, 0, 0);
            this.detailsTextBox.Multiline = true;
            this.detailsTextBox.Name = "detailsTextBox";
            this.detailsTextBox.ReadOnly = true;
            this.detailsTextBox.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.detailsTextBox.TabIndex = 0;
            this.detailsTextBox.WordWrap = true;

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
            this.footerLayout.TabIndex = 1;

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

            this.AcceptButton = this.searchButton;
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Window;
            this.CancelButton = this.closeButton;
            this.ClientSize = new System.Drawing.Size(1200, 780);
            this.Controls.Add(this.inquiryLayout);
            this.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Regular);
            this.MinimumSize = new System.Drawing.Size(760, 450);
            this.Name = "VistaPatientInquiryForm";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Patient Inquiry";
            this.Shown += new System.EventHandler(this.VistaPatientInquiryForm_Shown);
            this.inquiryLayout.ResumeLayout(false);
            this.inquirySplit.Panel1.ResumeLayout(false);
            this.inquirySplit.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.inquirySplit)).EndInit();
            this.inquirySplit.ResumeLayout(false);
            this.browsePagingPanel.ResumeLayout(false);
            this.searchPane.ResumeLayout(false);
            this.searchPane.PerformLayout();
            this.queryLayout.ResumeLayout(false);
            this.queryLayout.PerformLayout();
            this.detailsPane.ResumeLayout(false);
            this.detailsPane.PerformLayout();
            this.footerLayout.ResumeLayout(false);
            this.ResumeLayout(false);
        }
    }
}
