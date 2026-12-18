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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(RequestLeaveForm));
            pnlEmployeeLabel = new FlowLayoutPanel();
            lblEmployee = new Label();
            lblEmployeeStar = new Label();
            avatar = new Panel();
            cboEmployee = new ComboBox();
            lblSearchHint = new Label();
            pnlTypeLabel = new FlowLayoutPanel();
            lblType = new Label();
            lblTypeStar = new Label();
            cboType = new ComboBox();
            pnlStartLabel = new FlowLayoutPanel();
            lblStart = new Label();
            lblStartStar = new Label();
            dtpStart = new DateTimePicker();
            pnlEndLabel = new FlowLayoutPanel();
            lblEnd = new Label();
            lblEndStar = new Label();
            dtpEnd = new DateTimePicker();
            lblDuration = new Label();
            lblReason = new Label();
            cardReason = new CardPanel();
            txtReason = new TextBox();
            btnSave = new ModernButton();
            pnlEmployeeLabel.SuspendLayout();
            pnlTypeLabel.SuspendLayout();
            pnlStartLabel.SuspendLayout();
            pnlEndLabel.SuspendLayout();
            cardReason.SuspendLayout();
            SuspendLayout();
            // 
            // pnlEmployeeLabel
            // 
            pnlEmployeeLabel.AutoSize = true;
            pnlEmployeeLabel.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            pnlEmployeeLabel.Controls.Add(lblEmployee);
            pnlEmployeeLabel.Controls.Add(lblEmployeeStar);
            pnlEmployeeLabel.Location = new Point(24, 22);
            pnlEmployeeLabel.Margin = new Padding(0);
            pnlEmployeeLabel.Name = "pnlEmployeeLabel";
            pnlEmployeeLabel.Size = new Size(80, 15);
            pnlEmployeeLabel.TabIndex = 0;
            pnlEmployeeLabel.WrapContents = false;
            // 
            // lblEmployee
            // 
            lblEmployee.AutoSize = true;
            lblEmployee.Font = new Font("Segoe UI Semibold", 8.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblEmployee.ForeColor = Color.FromArgb(107, 114, 128);
            lblEmployee.Location = new Point(0, 0);
            lblEmployee.Margin = new Padding(0);
            lblEmployee.Name = "lblEmployee";
            lblEmployee.Size = new Size(65, 15);
            lblEmployee.TabIndex = 0;
            lblEmployee.Text = "EMPLOYEE";
            // 
            // lblEmployeeStar
            // 
            lblEmployeeStar.AutoSize = true;
            lblEmployeeStar.Font = new Font("Segoe UI Semibold", 8.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblEmployeeStar.ForeColor = Color.FromArgb(220, 38, 38);
            lblEmployeeStar.Location = new Point(68, 0);
            lblEmployeeStar.Margin = new Padding(3, 0, 0, 0);
            lblEmployeeStar.Name = "lblEmployeeStar";
            lblEmployeeStar.Size = new Size(12, 15);
            lblEmployeeStar.TabIndex = 1;
            lblEmployeeStar.Text = "*";
            // 
            // avatar
            // 
            avatar.Location = new Point(24, 44);
            avatar.Name = "avatar";
            avatar.Size = new Size(44, 44);
            avatar.TabIndex = 1;
            avatar.Paint += DrawAvatar;
            // 
            // cboEmployee
            // 
            cboEmployee.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            cboEmployee.AutoCompleteSource = AutoCompleteSource.ListItems;
            cboEmployee.BackColor = Color.White;
            cboEmployee.DisplayMember = "Name";
            cboEmployee.FlatStyle = FlatStyle.Flat;
            cboEmployee.FormattingEnabled = true;
            cboEmployee.Location = new Point(76, 54);
            cboEmployee.Name = "cboEmployee";
            cboEmployee.Size = new Size(310, 25);
            cboEmployee.TabIndex = 2;
            cboEmployee.SelectedIndexChanged += cboEmployee_Changed;
            cboEmployee.TextChanged += cboEmployee_Changed;
            // 
            // lblSearchHint
            // 
            lblSearchHint.AutoSize = true;
            lblSearchHint.Font = new Font("Segoe UI", 8.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblSearchHint.ForeColor = Color.FromArgb(107, 114, 128);
            lblSearchHint.Location = new Point(76, 84);
            lblSearchHint.Name = "lblSearchHint";
            lblSearchHint.Size = new Size(124, 15);
            lblSearchHint.TabIndex = 3;
            lblSearchHint.Text = "Type a name to search";
            // 
            // pnlTypeLabel
            // 
            pnlTypeLabel.AutoSize = true;
            pnlTypeLabel.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            pnlTypeLabel.Controls.Add(lblType);
            pnlTypeLabel.Controls.Add(lblTypeStar);
            pnlTypeLabel.Location = new Point(24, 112);
            pnlTypeLabel.Margin = new Padding(0);
            pnlTypeLabel.Name = "pnlTypeLabel";
            pnlTypeLabel.Size = new Size(85, 15);
            pnlTypeLabel.TabIndex = 4;
            pnlTypeLabel.WrapContents = false;
            // 
            // lblType
            // 
            lblType.AutoSize = true;
            lblType.Font = new Font("Segoe UI Semibold", 8.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblType.ForeColor = Color.FromArgb(107, 114, 128);
            lblType.Location = new Point(0, 0);
            lblType.Margin = new Padding(0);
            lblType.Name = "lblType";
            lblType.Size = new Size(70, 15);
            lblType.TabIndex = 0;
            lblType.Text = "LEAVE TYPE";
            // 
            // lblTypeStar
            // 
            lblTypeStar.AutoSize = true;
            lblTypeStar.Font = new Font("Segoe UI Semibold", 8.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTypeStar.ForeColor = Color.FromArgb(220, 38, 38);
            lblTypeStar.Location = new Point(73, 0);
            lblTypeStar.Margin = new Padding(3, 0, 0, 0);
            lblTypeStar.Name = "lblTypeStar";
            lblTypeStar.Size = new Size(12, 15);
            lblTypeStar.TabIndex = 1;
            lblTypeStar.Text = "*";
            // 
            // cboType
            // 
            cboType.BackColor = Color.White;
            cboType.DrawMode = DrawMode.OwnerDrawFixed;
            cboType.DropDownStyle = ComboBoxStyle.DropDownList;
            cboType.FlatStyle = FlatStyle.Flat;
            cboType.FormattingEnabled = true;
            cboType.ItemHeight = 30;
            cboType.Location = new Point(24, 134);
            cboType.Name = "cboType";
            cboType.Size = new Size(362, 36);
            cboType.TabIndex = 5;
            cboType.DrawItem += DrawType;
            // 
            // pnlStartLabel
            // 
            pnlStartLabel.AutoSize = true;
            pnlStartLabel.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            pnlStartLabel.Controls.Add(lblStart);
            pnlStartLabel.Controls.Add(lblStartStar);
            pnlStartLabel.Location = new Point(24, 186);
            pnlStartLabel.Margin = new Padding(0);
            pnlStartLabel.Name = "pnlStartLabel";
            pnlStartLabel.Size = new Size(89, 15);
            pnlStartLabel.TabIndex = 6;
            pnlStartLabel.WrapContents = false;
            // 
            // lblStart
            // 
            lblStart.AutoSize = true;
            lblStart.Font = new Font("Segoe UI Semibold", 8.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblStart.ForeColor = Color.FromArgb(107, 114, 128);
            lblStart.Location = new Point(0, 0);
            lblStart.Margin = new Padding(0);
            lblStart.Name = "lblStart";
            lblStart.Size = new Size(74, 15);
            lblStart.TabIndex = 0;
            lblStart.Text = "START DATE";
            // 
            // lblStartStar
            // 
            lblStartStar.AutoSize = true;
            lblStartStar.Font = new Font("Segoe UI Semibold", 8.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblStartStar.ForeColor = Color.FromArgb(220, 38, 38);
            lblStartStar.Location = new Point(77, 0);
            lblStartStar.Margin = new Padding(3, 0, 0, 0);
            lblStartStar.Name = "lblStartStar";
            lblStartStar.Size = new Size(12, 15);
            lblStartStar.TabIndex = 1;
            lblStartStar.Text = "*";
            // 
            // dtpStart
            // 
            dtpStart.CustomFormat = "dd'/'MMM'/'yyyy";
            dtpStart.Format = DateTimePickerFormat.Custom;
            dtpStart.Location = new Point(24, 208);
            dtpStart.Name = "dtpStart";
            dtpStart.Size = new Size(174, 25);
            dtpStart.TabIndex = 7;
            // 
            // pnlEndLabel
            // 
            pnlEndLabel.AutoSize = true;
            pnlEndLabel.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            pnlEndLabel.Controls.Add(lblEnd);
            pnlEndLabel.Controls.Add(lblEndStar);
            pnlEndLabel.Location = new Point(212, 186);
            pnlEndLabel.Margin = new Padding(0);
            pnlEndLabel.Name = "pnlEndLabel";
            pnlEndLabel.Size = new Size(78, 15);
            pnlEndLabel.TabIndex = 8;
            pnlEndLabel.WrapContents = false;
            // 
            // lblEnd
            // 
            lblEnd.AutoSize = true;
            lblEnd.Font = new Font("Segoe UI Semibold", 8.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblEnd.ForeColor = Color.FromArgb(107, 114, 128);
            lblEnd.Location = new Point(0, 0);
            lblEnd.Margin = new Padding(0);
            lblEnd.Name = "lblEnd";
            lblEnd.Size = new Size(63, 15);
            lblEnd.TabIndex = 0;
            lblEnd.Text = "END DATE";
            // 
            // lblEndStar
            // 
            lblEndStar.AutoSize = true;
            lblEndStar.Font = new Font("Segoe UI Semibold", 8.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblEndStar.ForeColor = Color.FromArgb(220, 38, 38);
            lblEndStar.Location = new Point(66, 0);
            lblEndStar.Margin = new Padding(3, 0, 0, 0);
            lblEndStar.Name = "lblEndStar";
            lblEndStar.Size = new Size(12, 15);
            lblEndStar.TabIndex = 1;
            lblEndStar.Text = "*";
            // 
            // dtpEnd
            // 
            dtpEnd.CustomFormat = "dd'/'MMM'/'yyyy";
            dtpEnd.Format = DateTimePickerFormat.Custom;
            dtpEnd.Location = new Point(212, 208);
            dtpEnd.Name = "dtpEnd";
            dtpEnd.Size = new Size(174, 25);
            dtpEnd.TabIndex = 9;
            // 
            // lblDuration
            // 
            lblDuration.AutoSize = true;
            lblDuration.ForeColor = Color.FromArgb(75, 85, 99);
            lblDuration.Location = new Point(24, 244);
            lblDuration.Name = "lblDuration";
            lblDuration.Size = new Size(159, 19);
            lblDuration.TabIndex = 10;
            lblDuration.Text = "Duration: 1 calendar day";
            // 
            // lblReason
            // 
            lblReason.AutoSize = true;
            lblReason.Font = new Font("Segoe UI Semibold", 8.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblReason.ForeColor = Color.FromArgb(107, 114, 128);
            lblReason.Location = new Point(24, 280);
            lblReason.Name = "lblReason";
            lblReason.Size = new Size(108, 15);
            lblReason.TabIndex = 11;
            lblReason.Text = "REASON (optional)";
            // 
            // cardReason
            // 
            cardReason.BackColor = Color.White;
            cardReason.Controls.Add(txtReason);
            cardReason.Location = new Point(24, 302);
            cardReason.Name = "cardReason";
            cardReason.Padding = new Padding(10, 8, 10, 8);
            cardReason.Radius = 8;
            cardReason.Size = new Size(362, 72);
            cardReason.TabIndex = 12;
            // 
            // txtReason
            // 
            txtReason.BorderStyle = BorderStyle.None;
            txtReason.Dock = DockStyle.Fill;
            txtReason.Location = new Point(10, 8);
            txtReason.Multiline = true;
            txtReason.Name = "txtReason";
            txtReason.Size = new Size(342, 56);
            txtReason.TabIndex = 0;
            // 
            // btnSave
            // 
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.Font = new Font("Segoe UI Semibold", 9.5F);
            btnSave.Location = new Point(24, 394);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(362, 42);
            btnSave.TabIndex = 13;
            btnSave.Text = "Save Leave";
            btnSave.Click += btnSave_Click;
            // 
            // RequestLeaveForm
            // 
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.White;
            ClientSize = new Size(410, 460);
            Controls.Add(pnlEmployeeLabel);
            Controls.Add(avatar);
            Controls.Add(cboEmployee);
            Controls.Add(lblSearchHint);
            Controls.Add(pnlTypeLabel);
            Controls.Add(cboType);
            Controls.Add(pnlStartLabel);
            Controls.Add(dtpStart);
            Controls.Add(pnlEndLabel);
            Controls.Add(dtpEnd);
            Controls.Add(lblDuration);
            Controls.Add(lblReason);
            Controls.Add(cardReason);
            Controls.Add(btnSave);
            Font = new Font("Segoe UI", 10F);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "RequestLeaveForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Request Leave";
            pnlEmployeeLabel.ResumeLayout(false);
            pnlEmployeeLabel.PerformLayout();
            pnlTypeLabel.ResumeLayout(false);
            pnlTypeLabel.PerformLayout();
            pnlStartLabel.ResumeLayout(false);
            pnlStartLabel.PerformLayout();
            pnlEndLabel.ResumeLayout(false);
            pnlEndLabel.PerformLayout();
            cardReason.ResumeLayout(false);
            cardReason.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private FlowLayoutPanel pnlEmployeeLabel;
        private Label lblEmployee;
        private Label lblEmployeeStar;
        private Panel avatar;
        private ComboBox cboEmployee;
        private Label lblSearchHint;
        private FlowLayoutPanel pnlTypeLabel;
        private Label lblType;
        private Label lblTypeStar;
        private ComboBox cboType;
        private FlowLayoutPanel pnlStartLabel;
        private Label lblStart;
        private Label lblStartStar;
        private DateTimePicker dtpStart;
        private FlowLayoutPanel pnlEndLabel;
        private Label lblEnd;
        private Label lblEndStar;
        private DateTimePicker dtpEnd;
        private Label lblDuration;
        private Label lblReason;
        private CardPanel cardReason;
        private TextBox txtReason;
        private ModernButton btnSave;
    }
}
