namespace VistaStartup
{
    partial class VistaKernelTerminalForm
    {
        private System.Windows.Forms.TableLayoutPanel terminalLayout;
        private Microsoft.Web.WebView2.WinForms.WebView2 terminalView;
        private System.Windows.Forms.TableLayoutPanel footerLayout;
        private System.Windows.Forms.Label statusLabel;
        private System.Windows.Forms.Button closeButton;

        private void InitializeComponent()
        {
            this.terminalLayout = new System.Windows.Forms.TableLayoutPanel();
            this.terminalView = new Microsoft.Web.WebView2.WinForms.WebView2();
            this.footerLayout = new System.Windows.Forms.TableLayoutPanel();
            this.statusLabel = new System.Windows.Forms.Label();
            this.closeButton = new System.Windows.Forms.Button();
            this.terminalLayout.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.terminalView)).BeginInit();
            this.footerLayout.SuspendLayout();
            this.SuspendLayout();

            this.terminalLayout.ColumnCount = 1;
            this.terminalLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.terminalLayout.RowCount = 2;
            this.terminalLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.terminalLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 45F));
            this.terminalLayout.Controls.Add(this.terminalView, 0, 0);
            this.terminalLayout.Controls.Add(this.footerLayout, 0, 1);
            this.terminalLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.terminalLayout.Name = "terminalLayout";
            this.terminalLayout.Padding = new System.Windows.Forms.Padding(14, 12, 14, 8);
            this.terminalLayout.TabIndex = 0;

            this.terminalView.AccessibleName = "VistA Kernel terminal";
            this.terminalView.AllowExternalDrop = false;
            this.terminalView.DefaultBackgroundColor = System.Drawing.Color.FromArgb(17, 25, 35);
            this.terminalView.Dock = System.Windows.Forms.DockStyle.Fill;
            this.terminalView.Margin = new System.Windows.Forms.Padding(0);
            this.terminalView.Name = "terminalView";
            this.terminalView.TabIndex = 0;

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
            this.statusLabel.Text = "Loading terminal display...";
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
            this.ClientSize = new System.Drawing.Size(1200, 780);
            this.Controls.Add(this.terminalLayout);
            this.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Regular);
            this.MinimumSize = new System.Drawing.Size(760, 450);
            this.Name = "VistaKernelTerminalForm";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "VistA Terminal";
            this.Shown += new System.EventHandler(this.VistaKernelTerminalForm_Shown);
            this.terminalLayout.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.terminalView)).EndInit();
            this.footerLayout.ResumeLayout(false);
            this.ResumeLayout(false);
        }
    }
}
