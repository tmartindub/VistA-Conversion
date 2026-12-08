namespace VistaStartup
{
    partial class VistaMailComposeForm
    {
        private System.Windows.Forms.TableLayoutPanel composeLayout;
        private System.Windows.Forms.SplitContainer mainSplit;
        private System.Windows.Forms.TableLayoutPanel recipientLayout;
        private System.Windows.Forms.Label recipientSearchLabel;
        private System.Windows.Forms.TableLayoutPanel recipientSearchLayout;
        private System.Windows.Forms.TextBox recipientSearchTextBox;
        private System.Windows.Forms.Button findButton;
        private System.Windows.Forms.ListView recipientList;
        private System.Windows.Forms.ColumnHeader recipientColumn;
        private System.Windows.Forms.TableLayoutPanel messageLayout;
        private System.Windows.Forms.Label toLabel;
        private System.Windows.Forms.Label recipientNameLabel;
        private System.Windows.Forms.Label subjectLabel;
        private System.Windows.Forms.TextBox subjectTextBox;
        private System.Windows.Forms.Label bodyLabel;
        private System.Windows.Forms.TextBox bodyTextBox;
        private System.Windows.Forms.TableLayoutPanel footerLayout;
        private System.Windows.Forms.Label statusLabel;
        private System.Windows.Forms.Button sendButton;
        private System.Windows.Forms.Button closeButton;

        private void InitializeComponent()
        {
            this.composeLayout = new System.Windows.Forms.TableLayoutPanel();
            this.mainSplit = new System.Windows.Forms.SplitContainer();
            this.recipientLayout = new System.Windows.Forms.TableLayoutPanel();
            this.recipientSearchLabel = new System.Windows.Forms.Label();
            this.recipientSearchLayout = new System.Windows.Forms.TableLayoutPanel();
            this.recipientSearchTextBox = new System.Windows.Forms.TextBox();
            this.findButton = new System.Windows.Forms.Button();
            this.recipientList = new System.Windows.Forms.ListView();
            this.recipientColumn = new System.Windows.Forms.ColumnHeader();
            this.messageLayout = new System.Windows.Forms.TableLayoutPanel();
            this.toLabel = new System.Windows.Forms.Label();
            this.recipientNameLabel = new System.Windows.Forms.Label();
            this.subjectLabel = new System.Windows.Forms.Label();
            this.subjectTextBox = new System.Windows.Forms.TextBox();
            this.bodyLabel = new System.Windows.Forms.Label();
            this.bodyTextBox = new System.Windows.Forms.TextBox();
            this.footerLayout = new System.Windows.Forms.TableLayoutPanel();
            this.statusLabel = new System.Windows.Forms.Label();
            this.sendButton = new System.Windows.Forms.Button();
            this.closeButton = new System.Windows.Forms.Button();
            this.composeLayout.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.mainSplit)).BeginInit();
            this.mainSplit.Panel1.SuspendLayout();
            this.mainSplit.Panel2.SuspendLayout();
            this.mainSplit.SuspendLayout();
            this.recipientLayout.SuspendLayout();
            this.recipientSearchLayout.SuspendLayout();
            this.messageLayout.SuspendLayout();
            this.footerLayout.SuspendLayout();
            this.SuspendLayout();

            this.composeLayout.ColumnCount = 1;
            this.composeLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.composeLayout.RowCount = 2;
            this.composeLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.composeLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 45F));
            this.composeLayout.Controls.Add(this.mainSplit, 0, 0);
            this.composeLayout.Controls.Add(this.footerLayout, 0, 1);
            this.composeLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.composeLayout.Margin = new System.Windows.Forms.Padding(0);
            this.composeLayout.Name = "composeLayout";
            this.composeLayout.Padding = new System.Windows.Forms.Padding(14, 12, 14, 8);
            this.composeLayout.TabIndex = 0;

            this.mainSplit.Dock = System.Windows.Forms.DockStyle.Fill;
            this.mainSplit.FixedPanel = System.Windows.Forms.FixedPanel.Panel1;
            this.mainSplit.Margin = new System.Windows.Forms.Padding(0);
            this.mainSplit.Name = "mainSplit";
            this.mainSplit.Panel1.Controls.Add(this.recipientLayout);
            this.mainSplit.Panel2.Controls.Add(this.messageLayout);
            this.mainSplit.Size = new System.Drawing.Size(1172, 715);
            this.mainSplit.Panel1MinSize = 282;
            this.mainSplit.Panel2MinSize = 350;
            this.mainSplit.SplitterDistance = 350;
            this.mainSplit.SplitterWidth = 12;
            this.mainSplit.TabIndex = 0;
            this.mainSplit.TabStop = false;

            this.recipientLayout.ColumnCount = 1;
            this.recipientLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.recipientLayout.RowCount = 3;
            this.recipientLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 28F));
            this.recipientLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 39F));
            this.recipientLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.recipientLayout.Controls.Add(this.recipientSearchLabel, 0, 0);
            this.recipientLayout.Controls.Add(this.recipientSearchLayout, 0, 1);
            this.recipientLayout.Controls.Add(this.recipientList, 0, 2);
            this.recipientLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.recipientLayout.Margin = new System.Windows.Forms.Padding(0);
            this.recipientLayout.Name = "recipientLayout";
            this.recipientLayout.TabIndex = 0;

            this.recipientSearchLabel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.recipientSearchLabel.ForeColor = System.Drawing.Color.FromArgb(23, 55, 82);
            this.recipientSearchLabel.Margin = new System.Windows.Forms.Padding(0);
            this.recipientSearchLabel.Name = "recipientSearchLabel";
            this.recipientSearchLabel.Text = "Find a recipient";
            this.recipientSearchLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.recipientSearchLabel.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);

            this.recipientSearchLayout.ColumnCount = 2;
            this.recipientSearchLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.recipientSearchLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 74F));
            this.recipientSearchLayout.RowCount = 1;
            this.recipientSearchLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.recipientSearchLayout.Controls.Add(this.recipientSearchTextBox, 0, 0);
            this.recipientSearchLayout.Controls.Add(this.findButton, 1, 0);
            this.recipientSearchLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.recipientSearchLayout.Margin = new System.Windows.Forms.Padding(0);
            this.recipientSearchLayout.Name = "recipientSearchLayout";
            this.recipientSearchLayout.TabIndex = 0;

            this.recipientSearchTextBox.AccessibleName = "Find a MailMan recipient";
            this.recipientSearchTextBox.AccessibleDescription = "Type a recipient name and press Enter to search.";
            this.recipientSearchTextBox.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.recipientSearchTextBox.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.recipientSearchTextBox.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.recipientSearchTextBox.Name = "recipientSearchTextBox";
            this.recipientSearchTextBox.TabIndex = 0;
            this.recipientSearchTextBox.TextChanged += new System.EventHandler(this.RecipientSearchTextBox_TextChanged);

            this.findButton.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.findButton.Enabled = false;
            this.findButton.Margin = new System.Windows.Forms.Padding(0);
            this.findButton.Name = "findButton";
            this.findButton.Size = new System.Drawing.Size(74, 31);
            this.findButton.TabIndex = 1;
            this.findButton.Text = "Find";
            this.findButton.UseVisualStyleBackColor = true;
            this.findButton.Click += new System.EventHandler(this.FindButton_Click);

            this.recipientList.AccessibleName = "Eligible MailMan recipients";
            this.recipientList.Dock = System.Windows.Forms.DockStyle.Fill;
            this.recipientList.FullRowSelect = true;
            this.recipientList.HeaderStyle = System.Windows.Forms.ColumnHeaderStyle.None;
            this.recipientList.HideSelection = false;
            this.recipientList.Margin = new System.Windows.Forms.Padding(0, 3, 0, 0);
            this.recipientList.MultiSelect = false;
            this.recipientList.Name = "recipientList";
            this.recipientList.ShowItemToolTips = true;
            this.recipientList.TabIndex = 1;
            this.recipientList.UseCompatibleStateImageBehavior = false;
            this.recipientList.View = System.Windows.Forms.View.Details;
            this.recipientList.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] { this.recipientColumn });
            this.recipientList.SelectedIndexChanged += new System.EventHandler(this.ComposeInputChanged);

            this.recipientColumn.Text = "Recipient";
            this.recipientColumn.Width = 260;

            this.messageLayout.ColumnCount = 1;
            this.messageLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.messageLayout.RowCount = 6;
            this.messageLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 27F));
            this.messageLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 35F));
            this.messageLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 27F));
            this.messageLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 41F));
            this.messageLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 27F));
            this.messageLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.messageLayout.Controls.Add(this.toLabel, 0, 0);
            this.messageLayout.Controls.Add(this.recipientNameLabel, 0, 1);
            this.messageLayout.Controls.Add(this.subjectLabel, 0, 2);
            this.messageLayout.Controls.Add(this.subjectTextBox, 0, 3);
            this.messageLayout.Controls.Add(this.bodyLabel, 0, 4);
            this.messageLayout.Controls.Add(this.bodyTextBox, 0, 5);
            this.messageLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.messageLayout.Margin = new System.Windows.Forms.Padding(0);
            this.messageLayout.Name = "messageLayout";
            this.messageLayout.TabIndex = 0;

            this.toLabel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.toLabel.ForeColor = System.Drawing.Color.FromArgb(23, 55, 82);
            this.toLabel.Margin = new System.Windows.Forms.Padding(0);
            this.toLabel.Name = "toLabel";
            this.toLabel.Text = "To";
            this.toLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            this.recipientNameLabel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.recipientNameLabel.ForeColor = System.Drawing.Color.FromArgb(23, 55, 82);
            this.recipientNameLabel.Margin = new System.Windows.Forms.Padding(0);
            this.recipientNameLabel.Name = "recipientNameLabel";
            this.recipientNameLabel.Text = "";
            this.recipientNameLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.recipientNameLabel.AccessibleName = "Selected recipient";
            this.recipientNameLabel.AutoEllipsis = true;
            this.recipientNameLabel.Font = new System.Drawing.Font("Tahoma", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);

            this.subjectLabel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.subjectLabel.ForeColor = System.Drawing.Color.FromArgb(23, 55, 82);
            this.subjectLabel.Margin = new System.Windows.Forms.Padding(0);
            this.subjectLabel.Name = "subjectLabel";
            this.subjectLabel.Text = "Subject";
            this.subjectLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            this.subjectTextBox.AccessibleName = "Subject";
            this.subjectTextBox.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.subjectTextBox.Font = new System.Drawing.Font("Tahoma", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.subjectTextBox.Margin = new System.Windows.Forms.Padding(0);
            this.subjectTextBox.MaxLength = 65;
            this.subjectTextBox.Name = "subjectTextBox";
            this.subjectTextBox.TabIndex = 0;
            this.subjectTextBox.TextChanged += new System.EventHandler(this.ComposeInputChanged);

            this.bodyLabel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.bodyLabel.ForeColor = System.Drawing.Color.FromArgb(23, 55, 82);
            this.bodyLabel.Margin = new System.Windows.Forms.Padding(0);
            this.bodyLabel.Name = "bodyLabel";
            this.bodyLabel.Text = "Message";
            this.bodyLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            this.bodyTextBox.AccessibleName = "Message body";
            this.bodyTextBox.AcceptsReturn = true;
            this.bodyTextBox.Dock = System.Windows.Forms.DockStyle.Fill;
            this.bodyTextBox.Font = new System.Drawing.Font("Tahoma", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.bodyTextBox.Margin = new System.Windows.Forms.Padding(0, 3, 0, 0);
            this.bodyTextBox.MaxLength = 0;
            this.bodyTextBox.Multiline = true;
            this.bodyTextBox.Name = "bodyTextBox";
            this.bodyTextBox.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.bodyTextBox.TabIndex = 1;
            this.bodyTextBox.WordWrap = true;
            this.bodyTextBox.TextChanged += new System.EventHandler(this.ComposeInputChanged);

            this.footerLayout.ColumnCount = 3;
            this.footerLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.footerLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 92F));
            this.footerLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 100F));
            this.footerLayout.RowCount = 1;
            this.footerLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.footerLayout.Controls.Add(this.statusLabel, 0, 0);
            this.footerLayout.Controls.Add(this.sendButton, 1, 0);
            this.footerLayout.Controls.Add(this.closeButton, 2, 0);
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

            this.sendButton.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.sendButton.BackColor = System.Drawing.Color.FromArgb(165, 68, 30);
            this.sendButton.Enabled = false;
            this.sendButton.FlatAppearance.BorderSize = 0;
            this.sendButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.sendButton.ForeColor = System.Drawing.Color.White;
            this.sendButton.Margin = new System.Windows.Forms.Padding(0);
            this.sendButton.Name = "sendButton";
            this.sendButton.Size = new System.Drawing.Size(92, 32);
            this.sendButton.TabIndex = 0;
            this.sendButton.Text = "Send";
            this.sendButton.UseVisualStyleBackColor = false;
            this.sendButton.Click += new System.EventHandler(this.SendButton_Click);

            this.closeButton.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.closeButton.Margin = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.closeButton.Name = "closeButton";
            this.closeButton.Size = new System.Drawing.Size(92, 32);
            this.closeButton.TabIndex = 1;
            this.closeButton.Text = "Close";
            this.closeButton.UseVisualStyleBackColor = true;
            this.closeButton.Click += new System.EventHandler(this.CloseButton_Click);

            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Window;
            this.CancelButton = this.closeButton;
            this.ClientSize = new System.Drawing.Size(1200, 780);
            this.Controls.Add(this.composeLayout);
            this.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.MinimumSize = new System.Drawing.Size(760, 450);
            this.Name = "VistaMailComposeForm";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Send MailMan Message";
            this.Shown += new System.EventHandler(this.VistaMailComposeForm_Shown);
            this.composeLayout.ResumeLayout(false);
            this.mainSplit.Panel1.ResumeLayout(false);
            this.mainSplit.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.mainSplit)).EndInit();
            this.mainSplit.ResumeLayout(false);
            this.recipientLayout.ResumeLayout(false);
            this.recipientSearchLayout.ResumeLayout(false);
            this.recipientSearchLayout.PerformLayout();
            this.messageLayout.ResumeLayout(false);
            this.messageLayout.PerformLayout();
            this.footerLayout.ResumeLayout(false);
            this.ResumeLayout(false);
        }
    }
}
