namespace LeaveTrackerUI
{
    partial class RequestLeaveForm
    {
        private System.ComponentModel.IContainer? components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            lblEmployee = new Label();
            avatar = new Panel();
            cboEmployee = new ComboBox();
            lblSearchHint = new Label();
            lblType = new Label();
            cboType = new ComboBox();
            lblStart = new Label();
            dtpStart = new DateTimePicker();
            lblEnd = new Label();
            dtpEnd = new DateTimePicker();
            lblDuration = new Label();
            lblReason = new Label();
            txtReason = new TextBox();
            btnSave = new Button();
            SuspendLayout();
            // 
            // lblEmployee
            // 
            lblEmployee.AutoSize = true;
            lblEmployee.ForeColor = Color.FromArgb(107, 114, 128);
            lblEmployee.Location = new Point(20, 30);
            lblEmployee.Name = "lblEmployee";
            lblEmployee.Size = new Size(87, 19);
            lblEmployee.TabIndex = 0;
            lblEmployee.Text = "EMPLOYEE *";
            // 
            // avatar
            // 
            avatar.Location = new Point(20, 51);
            avatar.Name = "avatar";
            avatar.Size = new Size(44, 44);
            avatar.TabIndex = 1;
            avatar.Paint += DrawAvatar;
            // 
            // cboEmployee
            // 
            cboEmployee.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            cboEmployee.AutoCompleteSource = AutoCompleteSource.ListItems;
            cboEmployee.DisplayMember = "Name";
            cboEmployee.FormattingEnabled = true;
            cboEmployee.Location = new Point(72, 60);
            cboEmployee.Name = "cboEmployee";
            cboEmployee.Size = new Size(318, 25);
            cboEmployee.TabIndex = 2;
            cboEmployee.SelectedIndexChanged += cboEmployee_Changed;
            cboEmployee.TextChanged += cboEmployee_Changed;
            // 
            // lblSearchHint
            // 
            lblSearchHint.AutoSize = true;
            lblSearchHint.ForeColor = Color.FromArgb(107, 114, 128);
            lblSearchHint.Location = new Point(20, 98);
            lblSearchHint.Name = "lblSearchHint";
            lblSearchHint.Size = new Size(146, 19);
            lblSearchHint.TabIndex = 3;
            lblSearchHint.Text = "Type a name to search";
            // 
            // lblType
            // 
            lblType.AutoSize = true;
            lblType.ForeColor = Color.FromArgb(107, 114, 128);
            lblType.Location = new Point(20, 128);
            lblType.Name = "lblType";
            lblType.Size = new Size(91, 19);
            lblType.TabIndex = 4;
            lblType.Text = "LEAVE TYPE *";
            // 
            // cboType
            // 
            cboType.DrawMode = DrawMode.OwnerDrawFixed;
            cboType.DropDownStyle = ComboBoxStyle.DropDownList;
            cboType.FormattingEnabled = true;
            cboType.ItemHeight = 30;
            cboType.Location = new Point(20, 152);
            cboType.Name = "cboType";
            cboType.Size = new Size(370, 36);
            cboType.TabIndex = 5;
            cboType.DrawItem += DrawType;
            // 
            // lblStart
            // 
            lblStart.AutoSize = true;
            lblStart.ForeColor = Color.FromArgb(107, 114, 128);
            lblStart.Location = new Point(20, 201);
            lblStart.Name = "lblStart";
            lblStart.Size = new Size(91, 19);
            lblStart.TabIndex = 6;
            lblStart.Text = "START DATE *";
            // 
            // dtpStart
            // 
            dtpStart.CustomFormat = "dd'/'MMM'/'yyyy";
            dtpStart.Format = DateTimePickerFormat.Custom;
            dtpStart.Location = new Point(20, 225);
            dtpStart.Name = "dtpStart";
            dtpStart.Size = new Size(180, 25);
            dtpStart.TabIndex = 7;
            // 
            // lblEnd
            // 
            lblEnd.AutoSize = true;
            lblEnd.ForeColor = Color.FromArgb(107, 114, 128);
            lblEnd.Location = new Point(210, 201);
            lblEnd.Name = "lblEnd";
            lblEnd.Size = new Size(82, 19);
            lblEnd.TabIndex = 8;
            lblEnd.Text = "END DATE *";
            // 
            // dtpEnd
            // 
            dtpEnd.CustomFormat = "dd'/'MMM'/'yyyy";
            dtpEnd.Format = DateTimePickerFormat.Custom;
            dtpEnd.Location = new Point(210, 225);
            dtpEnd.Name = "dtpEnd";
            dtpEnd.Size = new Size(180, 25);
            dtpEnd.TabIndex = 9;
            // 
            // lblDuration
            // 
            lblDuration.AutoSize = true;
            lblDuration.ForeColor = Color.FromArgb(107, 114, 128);
            lblDuration.Location = new Point(20, 258);
            lblDuration.Name = "lblDuration";
            lblDuration.Size = new Size(159, 19);
            lblDuration.TabIndex = 10;
            lblDuration.Text = "Duration: 1 calendar day";
            // 
            // lblReason
            // 
            lblReason.AutoSize = true;
            lblReason.ForeColor = Color.FromArgb(107, 114, 128);
            lblReason.Location = new Point(20, 288);
            lblReason.Name = "lblReason";
            lblReason.Size = new Size(123, 19);
            lblReason.TabIndex = 11;
            lblReason.Text = "REASON (optional)";
            // 
            // txtReason
            // 
            txtReason.Location = new Point(20, 312);
            txtReason.Multiline = true;
            txtReason.Name = "txtReason";
            txtReason.Size = new Size(370, 60);
            txtReason.TabIndex = 12;
            // 
            // btnSave
            // 
            btnSave.BackColor = Color.FromArgb(79, 70, 229);
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.ForeColor = Color.White;
            btnSave.Location = new Point(20, 389);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(370, 38);
            btnSave.TabIndex = 13;
            btnSave.Text = "Save Leave";
            btnSave.UseVisualStyleBackColor = false;
            btnSave.Click += btnSave_Click;
            // 
            // RequestLeaveForm
            // 
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.FromArgb(244, 245, 249);
            ClientSize = new Size(410, 480);
            Controls.Add(lblEmployee);
            Controls.Add(avatar);
            Controls.Add(cboEmployee);
            Controls.Add(lblSearchHint);
            Controls.Add(lblType);
            Controls.Add(cboType);
            Controls.Add(lblStart);
            Controls.Add(dtpStart);
            Controls.Add(lblEnd);
            Controls.Add(dtpEnd);
            Controls.Add(lblDuration);
            Controls.Add(lblReason);
            Controls.Add(txtReason);
            Controls.Add(btnSave);
            Font = new Font("Segoe UI", 10F);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "RequestLeaveForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Request Leave";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblEmployee;
        private Panel avatar;
        private ComboBox cboEmployee;
        private Label lblSearchHint;
        private Label lblType;
        private ComboBox cboType;
        private Label lblStart;
        private DateTimePicker dtpStart;
        private Label lblEnd;
        private DateTimePicker dtpEnd;
        private Label lblDuration;
        private Label lblReason;
        private TextBox txtReason;
        private Button btnSave;
    }
}
