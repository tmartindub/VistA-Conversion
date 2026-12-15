namespace VistaStartup
{
    partial class VistaDentalLineEditForm
    {
        private System.Windows.Forms.TableLayoutPanel layout;
        private System.Windows.Forms.Label heading;
        private System.Windows.Forms.Label directions;
        private System.Windows.Forms.DataGridView fields;
        private System.Windows.Forms.DataGridViewTextBoxColumn fieldName;
        private System.Windows.Forms.DataGridViewTextBoxColumn currentValue;
        private System.Windows.Forms.DataGridViewTextBoxColumn newValue;
        private System.Windows.Forms.TableLayoutPanel lookupLayout;
        private System.Windows.Forms.TextBox lookupTerm;
        private System.Windows.Forms.Button lookup;
        private System.Windows.Forms.Button applyValue;
        private System.Windows.Forms.ListBox lookupResults;
        private System.Windows.Forms.Label status;
        private System.Windows.Forms.FlowLayoutPanel actions;
        private System.Windows.Forms.Button save;
        private System.Windows.Forms.Button cancel;

        private void InitializeComponent()
        {
            this.layout = new System.Windows.Forms.TableLayoutPanel();
            this.heading = new System.Windows.Forms.Label();
            this.directions = new System.Windows.Forms.Label();
            this.fields = new System.Windows.Forms.DataGridView();
            this.fieldName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.currentValue = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.newValue = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lookupLayout = new System.Windows.Forms.TableLayoutPanel();
            this.lookupTerm = new System.Windows.Forms.TextBox();
            this.lookup = new System.Windows.Forms.Button();
            this.applyValue = new System.Windows.Forms.Button();
            this.lookupResults = new System.Windows.Forms.ListBox();
            this.status = new System.Windows.Forms.Label();
            this.actions = new System.Windows.Forms.FlowLayoutPanel();
            this.save = new System.Windows.Forms.Button();
            this.cancel = new System.Windows.Forms.Button();
            this.layout.SuspendLayout();
            this.lookupLayout.SuspendLayout();
            this.actions.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)this.fields).BeginInit();
            this.SuspendLayout();
            //
            // layout
            //
            this.layout.ColumnCount = 1;
            this.layout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.layout.RowCount = 6;
            this.layout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.layout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.layout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.layout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.layout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.layout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.layout.Controls.Add(this.heading, 0, 0);
            this.layout.Controls.Add(this.directions, 0, 1);
            this.layout.Controls.Add(this.fields, 0, 2);
            this.layout.Controls.Add(this.lookupLayout, 0, 3);
            this.layout.Controls.Add(this.status, 0, 4);
            this.layout.Controls.Add(this.actions, 0, 5);
            this.layout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.layout.Name = "layout";
            this.layout.Padding = new System.Windows.Forms.Padding(20, 16, 20, 14);
            //
            // heading
            //
            this.heading.AutoSize = true;
            this.heading.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.heading.Margin = new System.Windows.Forms.Padding(0, 0, 0, 8);
            this.heading.Name = "heading";
            this.heading.Text = "Edit Dental Treatment";
            //
            // directions
            //
            this.directions.AutoSize = true;
            this.directions.Margin = new System.Windows.Forms.Padding(0, 0, 0, 10);
            this.directions.Name = "directions";
            this.directions.Text = "Change a value in the third column. Find values for the selected field when lookup is available.";
            //
            // fields
            //
            this.fields.AccessibleName = "Treatment fields";
            this.fields.AllowUserToAddRows = false;
            this.fields.AllowUserToDeleteRows = false;
            this.fields.AllowUserToResizeRows = false;
            this.fields.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.fields.BackgroundColor = System.Drawing.Color.White;
            this.fields.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.fields.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.fields.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
                this.fieldName, this.currentValue, this.newValue });
            this.fields.Dock = System.Windows.Forms.DockStyle.Fill;
            this.fields.MultiSelect = false;
            this.fields.Name = "fields";
            this.fields.RowHeadersVisible = false;
            this.fields.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.CellSelect;
            this.fields.TabIndex = 0;
            this.fields.CurrentCellChanged += new System.EventHandler(this.FieldSelectionChanged);
            //
            // fieldName
            //
            this.fieldName.FillWeight = 39F;
            this.fieldName.HeaderText = "Field";
            this.fieldName.Name = "fieldName";
            this.fieldName.ReadOnly = true;
            this.fieldName.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            //
            // currentValue
            //
            this.currentValue.FillWeight = 36F;
            this.currentValue.HeaderText = "Current value";
            this.currentValue.Name = "currentValue";
            this.currentValue.ReadOnly = true;
            this.currentValue.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            //
            // newValue
            //
            this.newValue.FillWeight = 25F;
            this.newValue.HeaderText = "New value";
            this.newValue.MaxInputLength = 80;
            this.newValue.Name = "newValue";
            this.newValue.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            //
            // lookupLayout
            //
            this.lookupLayout.AutoSize = true;
            this.lookupLayout.ColumnCount = 3;
            this.lookupLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.lookupLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.AutoSize));
            this.lookupLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.AutoSize));
            this.lookupLayout.RowCount = 2;
            this.lookupLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.lookupLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.lookupLayout.Controls.Add(this.lookupTerm, 0, 0);
            this.lookupLayout.Controls.Add(this.lookup, 1, 0);
            this.lookupLayout.Controls.Add(this.applyValue, 2, 0);
            this.lookupLayout.Controls.Add(this.lookupResults, 0, 1);
            this.lookupLayout.SetColumnSpan(this.lookupResults, 3);
            this.lookupLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lookupLayout.Margin = new System.Windows.Forms.Padding(0, 10, 0, 0);
            this.lookupLayout.Name = "lookupLayout";
            this.lookupLayout.TabIndex = 1;
            //
            // lookupTerm
            //
            this.lookupTerm.AccessibleName = "Search values for selected field";
            this.lookupTerm.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lookupTerm.MaxLength = 80;
            this.lookupTerm.Name = "lookupTerm";
            this.lookupTerm.TabIndex = 0;
            this.lookupTerm.KeyDown += new System.Windows.Forms.KeyEventHandler(this.LookupTerm_KeyDown);
            //
            // lookup
            //
            this.lookup.AutoSize = true;
            this.lookup.Name = "lookup";
            this.lookup.TabIndex = 1;
            this.lookup.Text = "Find values";
            this.lookup.UseVisualStyleBackColor = true;
            this.lookup.Click += new System.EventHandler(this.Lookup_Click);
            //
            // applyValue
            //
            this.applyValue.AutoSize = true;
            this.applyValue.Name = "applyValue";
            this.applyValue.TabIndex = 3;
            this.applyValue.Text = "Use value";
            this.applyValue.UseVisualStyleBackColor = true;
            this.applyValue.Click += new System.EventHandler(this.ApplyValue_Click);
            //
            // lookupResults
            //
            this.lookupResults.AccessibleName = "Matching values";
            this.lookupResults.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lookupResults.FormattingEnabled = true;
            this.lookupResults.Height = 94;
            this.lookupResults.HorizontalScrollbar = true;
            this.lookupResults.IntegralHeight = false;
            this.lookupResults.Name = "lookupResults";
            this.lookupResults.TabIndex = 2;
            this.lookupResults.SelectedIndexChanged += new System.EventHandler(this.LookupSelectionChanged);
            this.lookupResults.DoubleClick += new System.EventHandler(this.ApplyValue_Click);
            //
            // status
            //
            this.status.AutoSize = true;
            this.status.MaximumSize = new System.Drawing.Size(710, 0);
            this.status.Name = "status";
            this.status.Padding = new System.Windows.Forms.Padding(0, 8, 0, 4);
            this.status.Text = "Opening treatment…";
            //
            // actions
            //
            this.actions.AutoSize = true;
            this.actions.Controls.Add(this.cancel);
            this.actions.Controls.Add(this.save);
            this.actions.Dock = System.Windows.Forms.DockStyle.Fill;
            this.actions.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft;
            this.actions.Name = "actions";
            this.actions.Padding = new System.Windows.Forms.Padding(0, 4, 0, 0);
            this.actions.TabIndex = 2;
            this.actions.WrapContents = false;
            //
            // save
            //
            this.save.AutoSize = true;
            this.save.BackColor = System.Drawing.Color.FromArgb(158, 62, 28);
            this.save.Enabled = false;
            this.save.ForeColor = System.Drawing.Color.White;
            this.save.Name = "save";
            this.save.TabIndex = 0;
            this.save.Text = "Save changes";
            this.save.UseVisualStyleBackColor = false;
            this.save.Click += new System.EventHandler(this.Save_Click);
            //
            // cancel
            //
            this.cancel.AutoSize = true;
            this.cancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.cancel.Name = "cancel";
            this.cancel.TabIndex = 1;
            this.cancel.Text = "Cancel";
            this.cancel.UseVisualStyleBackColor = true;
            this.cancel.Click += new System.EventHandler(this.Cancel_Click);
            //
            // VistaDentalLineEditForm
            //
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.CancelButton = this.cancel;
            this.ClientSize = new System.Drawing.Size(970, 706);
            this.Controls.Add(this.layout);
            this.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.ForeColor = System.Drawing.Color.FromArgb(23, 44, 64);
            this.MinimumSize = new System.Drawing.Size(755, 510);
            this.Name = "VistaDentalLineEditForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Edit Dental Treatment";
            ((System.ComponentModel.ISupportInitialize)this.fields).EndInit();
            this.lookupLayout.ResumeLayout(false);
            this.lookupLayout.PerformLayout();
            this.actions.ResumeLayout(false);
            this.actions.PerformLayout();
            this.layout.ResumeLayout(false);
            this.layout.PerformLayout();
            this.ResumeLayout(false);
        }
    }
}
