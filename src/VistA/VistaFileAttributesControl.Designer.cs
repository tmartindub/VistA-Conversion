namespace VistaStartup
{
    partial class VistaFileAttributesControl
    {
        private System.Windows.Forms.TableLayoutPanel layout;
        private System.Windows.Forms.Label titleLabel;
        private System.Windows.Forms.SplitContainer fileSplit;
        private System.Windows.Forms.TableLayoutPanel searchPane;
        private System.Windows.Forms.Label queryLabel;
        private System.Windows.Forms.TableLayoutPanel queryLayout;
        private System.Windows.Forms.TextBox queryTextBox;
        private System.Windows.Forms.Button searchButton;
        private System.Windows.Forms.ListView resultsList;
        private System.Windows.Forms.ColumnHeader fileNameColumn;
        private System.Windows.Forms.ColumnHeader fileNumberColumn;
        private System.Windows.Forms.FlowLayoutPanel filePagingPanel;
        private System.Windows.Forms.Button previousFilePageButton;
        private System.Windows.Forms.Button nextFilePageButton;
        private System.Windows.Forms.TableLayoutPanel detailsPane;
        private System.Windows.Forms.Label fileLabel;
        private System.Windows.Forms.TextBox attributesTextBox;
        private System.Windows.Forms.FlowLayoutPanel fieldPagingPanel;
        private System.Windows.Forms.Button previousFieldPageButton;
        private System.Windows.Forms.Button nextFieldPageButton;
        private System.Windows.Forms.TableLayoutPanel footerLayout;
        private System.Windows.Forms.Label statusLabel;
        private System.Windows.Forms.Button closeButton;

        private void InitializeComponent()
        {
            this.layout = new System.Windows.Forms.TableLayoutPanel();
            this.titleLabel = new System.Windows.Forms.Label();
            this.fileSplit = new System.Windows.Forms.SplitContainer();
            this.searchPane = new System.Windows.Forms.TableLayoutPanel();
            this.queryLabel = new System.Windows.Forms.Label();
            this.queryLayout = new System.Windows.Forms.TableLayoutPanel();
            this.queryTextBox = new System.Windows.Forms.TextBox();
            this.searchButton = new System.Windows.Forms.Button();
            this.resultsList = new System.Windows.Forms.ListView();
            this.fileNameColumn = new System.Windows.Forms.ColumnHeader();
            this.fileNumberColumn = new System.Windows.Forms.ColumnHeader();
            this.filePagingPanel = new System.Windows.Forms.FlowLayoutPanel();
            this.previousFilePageButton = new System.Windows.Forms.Button();
            this.nextFilePageButton = new System.Windows.Forms.Button();
            this.detailsPane = new System.Windows.Forms.TableLayoutPanel();
            this.fileLabel = new System.Windows.Forms.Label();
            this.attributesTextBox = new System.Windows.Forms.TextBox();
            this.fieldPagingPanel = new System.Windows.Forms.FlowLayoutPanel();
            this.previousFieldPageButton = new System.Windows.Forms.Button();
            this.nextFieldPageButton = new System.Windows.Forms.Button();
            this.footerLayout = new System.Windows.Forms.TableLayoutPanel();
            this.statusLabel = new System.Windows.Forms.Label();
            this.closeButton = new System.Windows.Forms.Button();
            this.layout.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.fileSplit)).BeginInit();
            this.fileSplit.Panel1.SuspendLayout();
            this.fileSplit.Panel2.SuspendLayout();
            this.fileSplit.SuspendLayout();
            this.searchPane.SuspendLayout();
            this.filePagingPanel.SuspendLayout();
            this.fieldPagingPanel.SuspendLayout();
            this.queryLayout.SuspendLayout();
            this.detailsPane.SuspendLayout();
            this.footerLayout.SuspendLayout();
            this.SuspendLayout();

            this.layout.ColumnCount = 1;
            this.layout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.layout.RowCount = 3;
            this.layout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 38F));
            this.layout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.layout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 45F));
            this.layout.Controls.Add(this.titleLabel, 0, 0);
            this.layout.Controls.Add(this.fileSplit, 0, 1);
            this.layout.Controls.Add(this.footerLayout, 0, 2);
            this.layout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.layout.Margin = new System.Windows.Forms.Padding(0);
            this.layout.Name = "layout";
            this.layout.Padding = new System.Windows.Forms.Padding(14, 8, 14, 8);
            this.layout.TabIndex = 0;

            this.titleLabel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.titleLabel.ForeColor = System.Drawing.Color.FromArgb(23, 55, 82);
            this.titleLabel.Margin = new System.Windows.Forms.Padding(0);
            this.titleLabel.Name = "titleLabel";
            this.titleLabel.Text = "File Attributes";
            this.titleLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.titleLabel.Font = new System.Drawing.Font("Tahoma", 17F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);

            this.fileSplit.Dock = System.Windows.Forms.DockStyle.Fill;
            this.fileSplit.FixedPanel = System.Windows.Forms.FixedPanel.Panel1;
            this.fileSplit.Margin = new System.Windows.Forms.Padding(0);
            this.fileSplit.Name = "fileSplit";
            this.fileSplit.Panel1.Controls.Add(this.searchPane);
            this.fileSplit.Panel2.Controls.Add(this.detailsPane);
            this.fileSplit.Size = new System.Drawing.Size(1142, 611);
            this.fileSplit.Panel1MinSize = 250;
            this.fileSplit.Panel2MinSize = 340;
            this.fileSplit.SplitterDistance = 360;
            this.fileSplit.SplitterWidth = 12;
            this.fileSplit.TabIndex = 0;
            this.fileSplit.TabStop = false;

            this.searchPane.ColumnCount = 1;
            this.searchPane.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.searchPane.RowCount = 4;
            this.searchPane.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 27F));
            this.searchPane.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 39F));
            this.searchPane.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.searchPane.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.searchPane.Controls.Add(this.queryLabel, 0, 0);
            this.searchPane.Controls.Add(this.queryLayout, 0, 1);
            this.searchPane.Controls.Add(this.resultsList, 0, 2);
            this.searchPane.Controls.Add(this.filePagingPanel, 0, 3);
            this.searchPane.Dock = System.Windows.Forms.DockStyle.Fill;
            this.searchPane.Margin = new System.Windows.Forms.Padding(0);
            this.searchPane.Name = "searchPane";
            this.searchPane.TabIndex = 0;

            this.queryLabel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.queryLabel.ForeColor = System.Drawing.Color.FromArgb(23, 55, 82);
            this.queryLabel.Margin = new System.Windows.Forms.Padding(0);
            this.queryLabel.Name = "queryLabel";
            this.queryLabel.Text = "File name or number";
            this.queryLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.queryLabel.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);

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

            this.queryTextBox.AccessibleName = "File name or number";
            this.queryTextBox.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.queryTextBox.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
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

            this.resultsList.AccessibleName = "FileMan files";
            this.resultsList.AccessibleDescription = "Use the arrow keys to choose a file, then press Enter to view its attributes.";
            this.resultsList.Activation = System.Windows.Forms.ItemActivation.Standard;
            this.resultsList.Dock = System.Windows.Forms.DockStyle.Fill;
            this.resultsList.Font = new System.Drawing.Font("Tahoma", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.resultsList.FullRowSelect = true;
            this.resultsList.HeaderStyle = System.Windows.Forms.ColumnHeaderStyle.Nonclickable;
            this.resultsList.HideSelection = false;
            this.resultsList.Margin = new System.Windows.Forms.Padding(0, 3, 0, 0);
            this.resultsList.MultiSelect = false;
            this.resultsList.Name = "resultsList";
            this.resultsList.ShowItemToolTips = true;
            this.resultsList.TabIndex = 1;
            this.resultsList.UseCompatibleStateImageBehavior = false;
            this.resultsList.View = System.Windows.Forms.View.Details;
            this.resultsList.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] { this.fileNameColumn, this.fileNumberColumn });
            this.resultsList.Enter += new System.EventHandler(this.ResultsList_Enter);
            this.resultsList.ItemActivate += new System.EventHandler(this.ResultsList_ItemActivate);
            this.resultsList.SelectedIndexChanged += new System.EventHandler(this.ResultsList_SelectedIndexChanged);

            this.fileNameColumn.Text = "File";
            this.fileNameColumn.Width = 245;

            this.fileNumberColumn.Text = "Number";
            this.fileNumberColumn.Width = 90;

            this.filePagingPanel.AutoSize = true;
            this.filePagingPanel.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.filePagingPanel.Controls.Add(this.previousFilePageButton);
            this.filePagingPanel.Controls.Add(this.nextFilePageButton);
            this.filePagingPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.filePagingPanel.Margin = new System.Windows.Forms.Padding(0);
            this.filePagingPanel.Name = "filePagingPanel";
            this.filePagingPanel.TabIndex = 2;
            this.filePagingPanel.Visible = false;
            this.filePagingPanel.WrapContents = false;

            this.previousFilePageButton.Margin = new System.Windows.Forms.Padding(0, 6, 6, 0);
            this.previousFilePageButton.Name = "previousFilePageButton";
            this.previousFilePageButton.Size = new System.Drawing.Size(108, 31);
            this.previousFilePageButton.TabIndex = 0;
            this.previousFilePageButton.Text = "Previous files";
            this.previousFilePageButton.UseVisualStyleBackColor = true;
            this.previousFilePageButton.Click += new System.EventHandler(this.PreviousFilePageButton_Click);

            this.nextFilePageButton.Margin = new System.Windows.Forms.Padding(0, 6, 0, 0);
            this.nextFilePageButton.Name = "nextFilePageButton";
            this.nextFilePageButton.Size = new System.Drawing.Size(100, 31);
            this.nextFilePageButton.TabIndex = 1;
            this.nextFilePageButton.Text = "Next files";
            this.nextFilePageButton.UseVisualStyleBackColor = true;
            this.nextFilePageButton.Click += new System.EventHandler(this.NextFilePageButton_Click);

            this.detailsPane.ColumnCount = 1;
            this.detailsPane.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.detailsPane.RowCount = 3;
            this.detailsPane.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 33F));
            this.detailsPane.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.detailsPane.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.detailsPane.Controls.Add(this.fileLabel, 0, 0);
            this.detailsPane.Controls.Add(this.attributesTextBox, 0, 1);
            this.detailsPane.Controls.Add(this.fieldPagingPanel, 0, 2);
            this.detailsPane.Dock = System.Windows.Forms.DockStyle.Fill;
            this.detailsPane.Margin = new System.Windows.Forms.Padding(0);
            this.detailsPane.Name = "detailsPane";
            this.detailsPane.TabIndex = 0;

            this.fileLabel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.fileLabel.ForeColor = System.Drawing.Color.FromArgb(23, 55, 82);
            this.fileLabel.Margin = new System.Windows.Forms.Padding(0);
            this.fileLabel.Name = "fileLabel";
            this.fileLabel.Text = "";
            this.fileLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.fileLabel.AutoEllipsis = true;
            this.fileLabel.Font = new System.Drawing.Font("Tahoma", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);

            this.attributesTextBox.AccessibleName = "FileMan file and field attributes";
            this.attributesTextBox.BackColor = System.Drawing.SystemColors.Window;
            this.attributesTextBox.Dock = System.Windows.Forms.DockStyle.Fill;
            this.attributesTextBox.Font = new System.Drawing.Font("Tahoma", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.attributesTextBox.Margin = new System.Windows.Forms.Padding(0, 3, 0, 0);
            this.attributesTextBox.Multiline = true;
            this.attributesTextBox.Name = "attributesTextBox";
            this.attributesTextBox.ReadOnly = true;
            this.attributesTextBox.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.attributesTextBox.TabIndex = 0;
            this.attributesTextBox.WordWrap = true;

            this.fieldPagingPanel.AutoSize = true;
            this.fieldPagingPanel.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.fieldPagingPanel.Controls.Add(this.previousFieldPageButton);
            this.fieldPagingPanel.Controls.Add(this.nextFieldPageButton);
            this.fieldPagingPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.fieldPagingPanel.Margin = new System.Windows.Forms.Padding(0);
            this.fieldPagingPanel.Name = "fieldPagingPanel";
            this.fieldPagingPanel.TabIndex = 1;
            this.fieldPagingPanel.Visible = false;
            this.fieldPagingPanel.WrapContents = false;

            this.previousFieldPageButton.Margin = new System.Windows.Forms.Padding(0, 6, 6, 0);
            this.previousFieldPageButton.Name = "previousFieldPageButton";
            this.previousFieldPageButton.Size = new System.Drawing.Size(108, 31);
            this.previousFieldPageButton.TabIndex = 0;
            this.previousFieldPageButton.Text = "Previous fields";
            this.previousFieldPageButton.UseVisualStyleBackColor = true;
            this.previousFieldPageButton.Click += new System.EventHandler(this.PreviousFieldPageButton_Click);

            this.nextFieldPageButton.Margin = new System.Windows.Forms.Padding(0, 6, 0, 0);
            this.nextFieldPageButton.Name = "nextFieldPageButton";
            this.nextFieldPageButton.Size = new System.Drawing.Size(100, 31);
            this.nextFieldPageButton.TabIndex = 1;
            this.nextFieldPageButton.Text = "Next fields";
            this.nextFieldPageButton.UseVisualStyleBackColor = true;
            this.nextFieldPageButton.Click += new System.EventHandler(this.NextFieldPageButton_Click);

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

            this.statusLabel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.statusLabel.ForeColor = System.Drawing.Color.FromArgb(80, 102, 123);
            this.statusLabel.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.statusLabel.Name = "statusLabel";
            this.statusLabel.Text = "";
            this.statusLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.statusLabel.AutoEllipsis = true;

            this.closeButton.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.closeButton.Margin = new System.Windows.Forms.Padding(0);
            this.closeButton.Name = "closeButton";
            this.closeButton.Size = new System.Drawing.Size(92, 32);
            this.closeButton.TabIndex = 0;
            this.closeButton.Text = "Close";
            this.closeButton.UseVisualStyleBackColor = true;
            this.closeButton.Click += new System.EventHandler(this.CloseButton_Click);

            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Window;
            this.Controls.Add(this.layout);
            this.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Regular);
            this.Name = "VistaFileAttributesControl";
            this.Size = new System.Drawing.Size(1170, 708);
            this.layout.ResumeLayout(false);
            this.fileSplit.Panel1.ResumeLayout(false);
            this.fileSplit.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.fileSplit)).EndInit();
            this.fileSplit.ResumeLayout(false);
            this.filePagingPanel.ResumeLayout(false);
            this.fieldPagingPanel.ResumeLayout(false);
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
