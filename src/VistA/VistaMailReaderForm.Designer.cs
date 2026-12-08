namespace VistaStartup
{
    partial class VistaMailReaderForm
    {
        private System.Windows.Forms.TableLayoutPanel readerLayout;
        private System.Windows.Forms.SplitContainer mailSplit;
        private System.Windows.Forms.TableLayoutPanel inboxLayout;
        private System.Windows.Forms.Label inboxLabel;
        private System.Windows.Forms.ListView inboxList;
        private System.Windows.Forms.ColumnHeader subjectColumn;
        private System.Windows.Forms.ColumnHeader senderColumn;
        private System.Windows.Forms.FlowLayoutPanel pagingLayout;
        private System.Windows.Forms.Button newerButton;
        private System.Windows.Forms.Button olderButton;
        private System.Windows.Forms.TableLayoutPanel messageLayout;
        private System.Windows.Forms.Label subjectLabel;
        private System.Windows.Forms.Label senderLabel;
        private System.Windows.Forms.Label senderValueLabel;
        private System.Windows.Forms.Label sentLabel;
        private System.Windows.Forms.Label sentValueLabel;
        private System.Windows.Forms.TextBox messageBody;
        private System.Windows.Forms.TableLayoutPanel footerLayout;
        private System.Windows.Forms.Label statusLabel;
        private System.Windows.Forms.Button closeButton;

        private void InitializeComponent()
        {
            this.readerLayout = new System.Windows.Forms.TableLayoutPanel();
            this.mailSplit = new System.Windows.Forms.SplitContainer();
            this.inboxLayout = new System.Windows.Forms.TableLayoutPanel();
            this.inboxLabel = new System.Windows.Forms.Label();
            this.inboxList = new System.Windows.Forms.ListView();
            this.subjectColumn = new System.Windows.Forms.ColumnHeader();
            this.senderColumn = new System.Windows.Forms.ColumnHeader();
            this.pagingLayout = new System.Windows.Forms.FlowLayoutPanel();
            this.newerButton = new System.Windows.Forms.Button();
            this.olderButton = new System.Windows.Forms.Button();
            this.messageLayout = new System.Windows.Forms.TableLayoutPanel();
            this.subjectLabel = new System.Windows.Forms.Label();
            this.senderLabel = new System.Windows.Forms.Label();
            this.senderValueLabel = new System.Windows.Forms.Label();
            this.sentLabel = new System.Windows.Forms.Label();
            this.sentValueLabel = new System.Windows.Forms.Label();
            this.messageBody = new System.Windows.Forms.TextBox();
            this.footerLayout = new System.Windows.Forms.TableLayoutPanel();
            this.statusLabel = new System.Windows.Forms.Label();
            this.closeButton = new System.Windows.Forms.Button();
            this.readerLayout.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.mailSplit)).BeginInit();
            this.mailSplit.Panel1.SuspendLayout();
            this.mailSplit.Panel2.SuspendLayout();
            this.mailSplit.SuspendLayout();
            this.inboxLayout.SuspendLayout();
            this.pagingLayout.SuspendLayout();
            this.messageLayout.SuspendLayout();
            this.footerLayout.SuspendLayout();
            this.SuspendLayout();

            this.readerLayout.ColumnCount = 1;
            this.readerLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.readerLayout.RowCount = 2;
            this.readerLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.readerLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 45F));
            this.readerLayout.Controls.Add(this.mailSplit, 0, 0);
            this.readerLayout.Controls.Add(this.footerLayout, 0, 1);
            this.readerLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.readerLayout.Name = "readerLayout";
            this.readerLayout.Padding = new System.Windows.Forms.Padding(14, 12, 14, 8);
            this.readerLayout.TabIndex = 0;

            this.mailSplit.Dock = System.Windows.Forms.DockStyle.Fill;
            this.mailSplit.FixedPanel = System.Windows.Forms.FixedPanel.Panel1;
            this.mailSplit.Margin = new System.Windows.Forms.Padding(0);
            this.mailSplit.Name = "mailSplit";
            this.mailSplit.Panel1.Controls.Add(this.inboxLayout);
            this.mailSplit.Panel2.Controls.Add(this.messageLayout);
            this.mailSplit.Size = new System.Drawing.Size(1022, 635);
            this.mailSplit.Panel1MinSize = 275;
            this.mailSplit.Panel2MinSize = 350;
            this.mailSplit.SplitterDistance = 362;
            this.mailSplit.SplitterWidth = 10;
            this.mailSplit.TabIndex = 0;
            this.mailSplit.TabStop = false;

            this.inboxLayout.ColumnCount = 1;
            this.inboxLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.inboxLayout.RowCount = 3;
            this.inboxLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 33F));
            this.inboxLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.inboxLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 39F));
            this.inboxLayout.Controls.Add(this.inboxLabel, 0, 0);
            this.inboxLayout.Controls.Add(this.inboxList, 0, 1);
            this.inboxLayout.Controls.Add(this.pagingLayout, 0, 2);
            this.inboxLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.inboxLayout.Name = "inboxLayout";
            this.inboxLayout.TabIndex = 0;

            this.inboxLabel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.inboxLabel.Font = new System.Drawing.Font("Tahoma", 13F, System.Drawing.FontStyle.Regular);
            this.inboxLabel.ForeColor = System.Drawing.Color.FromArgb(23, 55, 82);
            this.inboxLabel.Margin = new System.Windows.Forms.Padding(0);
            this.inboxLabel.Name = "inboxLabel";
            this.inboxLabel.Text = "IN";
            this.inboxLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            this.inboxList.AccessibleName = "MailMan IN basket messages";
            this.inboxList.AccessibleDescription = "An asterisk marks a new message. Select a message and press Enter to read it.";
            this.inboxList.Activation = System.Windows.Forms.ItemActivation.OneClick;
            this.inboxList.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] { this.subjectColumn, this.senderColumn });
            this.inboxList.Dock = System.Windows.Forms.DockStyle.Fill;
            this.inboxList.FullRowSelect = true;
            this.inboxList.HeaderStyle = System.Windows.Forms.ColumnHeaderStyle.Nonclickable;
            this.inboxList.HideSelection = false;
            this.inboxList.Margin = new System.Windows.Forms.Padding(0);
            this.inboxList.MultiSelect = false;
            this.inboxList.Name = "inboxList";
            this.inboxList.ShowItemToolTips = false;
            this.inboxList.TabIndex = 0;
            this.inboxList.UseCompatibleStateImageBehavior = false;
            this.inboxList.View = System.Windows.Forms.View.Details;
            this.inboxList.ItemActivate += new System.EventHandler(this.InboxList_ItemActivate);
            this.inboxList.SelectedIndexChanged += new System.EventHandler(this.InboxList_SelectedIndexChanged);

            this.subjectColumn.Text = "Subject";
            this.subjectColumn.Width = 192;
            this.senderColumn.Text = "From";
            this.senderColumn.Width = 144;

            this.pagingLayout.Controls.Add(this.newerButton);
            this.pagingLayout.Controls.Add(this.olderButton);
            this.pagingLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pagingLayout.Margin = new System.Windows.Forms.Padding(0);
            this.pagingLayout.Name = "pagingLayout";
            this.pagingLayout.TabIndex = 1;
            this.pagingLayout.WrapContents = false;

            this.newerButton.Enabled = false;
            this.newerButton.Margin = new System.Windows.Forms.Padding(0, 6, 8, 0);
            this.newerButton.Name = "newerButton";
            this.newerButton.Size = new System.Drawing.Size(122, 30);
            this.newerButton.TabIndex = 0;
            this.newerButton.Text = "Newer messages";
            this.newerButton.UseVisualStyleBackColor = true;
            this.newerButton.Click += new System.EventHandler(this.NewerButton_Click);

            this.olderButton.Enabled = false;
            this.olderButton.Margin = new System.Windows.Forms.Padding(0, 6, 0, 0);
            this.olderButton.Name = "olderButton";
            this.olderButton.Size = new System.Drawing.Size(112, 30);
            this.olderButton.TabIndex = 1;
            this.olderButton.Text = "Older messages";
            this.olderButton.UseVisualStyleBackColor = true;
            this.olderButton.Click += new System.EventHandler(this.OlderButton_Click);

            this.messageLayout.ColumnCount = 2;
            this.messageLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 50F));
            this.messageLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.messageLayout.RowCount = 4;
            this.messageLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 33F));
            this.messageLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 23F));
            this.messageLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 23F));
            this.messageLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.messageLayout.Controls.Add(this.subjectLabel, 0, 0);
            this.messageLayout.SetColumnSpan(this.subjectLabel, 2);
            this.messageLayout.Controls.Add(this.senderLabel, 0, 1);
            this.messageLayout.Controls.Add(this.senderValueLabel, 1, 1);
            this.messageLayout.Controls.Add(this.sentLabel, 0, 2);
            this.messageLayout.Controls.Add(this.sentValueLabel, 1, 2);
            this.messageLayout.Controls.Add(this.messageBody, 0, 3);
            this.messageLayout.SetColumnSpan(this.messageBody, 2);
            this.messageLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.messageLayout.Name = "messageLayout";
            this.messageLayout.TabIndex = 0;

            this.subjectLabel.AccessibleName = "Message subject";
            this.subjectLabel.AutoEllipsis = true;
            this.subjectLabel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.subjectLabel.Font = new System.Drawing.Font("Tahoma", 15F, System.Drawing.FontStyle.Regular);
            this.subjectLabel.ForeColor = System.Drawing.Color.FromArgb(23, 55, 82);
            this.subjectLabel.Margin = new System.Windows.Forms.Padding(0);
            this.subjectLabel.Name = "subjectLabel";
            this.subjectLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            this.senderLabel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.senderLabel.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Regular);
            this.senderLabel.Margin = new System.Windows.Forms.Padding(0);
            this.senderLabel.Name = "senderLabel";
            this.senderLabel.Text = "From";
            this.senderLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            this.senderValueLabel.AutoEllipsis = true;
            this.senderValueLabel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.senderValueLabel.Margin = new System.Windows.Forms.Padding(0);
            this.senderValueLabel.Name = "senderValueLabel";
            this.senderValueLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            this.sentLabel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.sentLabel.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Regular);
            this.sentLabel.Margin = new System.Windows.Forms.Padding(0);
            this.sentLabel.Name = "sentLabel";
            this.sentLabel.Text = "Sent";
            this.sentLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            this.sentValueLabel.AutoEllipsis = true;
            this.sentValueLabel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.sentValueLabel.Margin = new System.Windows.Forms.Padding(0);
            this.sentValueLabel.Name = "sentValueLabel";
            this.sentValueLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            this.messageBody.AccessibleName = "Message text";
            this.messageBody.BackColor = System.Drawing.SystemColors.Window;
            this.messageBody.Dock = System.Windows.Forms.DockStyle.Fill;
            this.messageBody.Font = new System.Drawing.Font("Tahoma", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.messageBody.Margin = new System.Windows.Forms.Padding(0, 5, 0, 0);
            this.messageBody.Multiline = true;
            this.messageBody.Name = "messageBody";
            this.messageBody.ReadOnly = true;
            this.messageBody.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.messageBody.TabIndex = 0;
            this.messageBody.WordWrap = true;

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

            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Window;
            this.CancelButton = this.closeButton;
            this.ClientSize = new System.Drawing.Size(1200, 780);
            this.Controls.Add(this.readerLayout);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.MinimumSize = new System.Drawing.Size(690, 430);
            this.Name = "VistaMailReaderForm";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "MailMan - Read/Manage Messages";
            this.Shown += new System.EventHandler(this.VistaMailReaderForm_Shown);
            this.readerLayout.ResumeLayout(false);
            this.mailSplit.Panel1.ResumeLayout(false);
            this.mailSplit.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.mailSplit)).EndInit();
            this.mailSplit.ResumeLayout(false);
            this.inboxLayout.ResumeLayout(false);
            this.pagingLayout.ResumeLayout(false);
            this.messageLayout.ResumeLayout(false);
            this.messageLayout.PerformLayout();
            this.footerLayout.ResumeLayout(false);
            this.ResumeLayout(false);
        }
    }
}
