namespace LeaveTrackerUI
{
    partial class LeaveForm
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
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(LeaveForm));
            lblStart = new Label();
            dtpStart = new DateTimePicker();
            lblDays = new Label();
            nudDays = new NumericUpDown();
            lblType = new Label();
            cboType = new ComboBox();
            lblReason = new Label();
            txtReason = new ModernTextBox();
            lblAvailable = new ChipLabel();
            btnSave = new ModernButton();
            btnCancel = new ModernButton();
            errProvider = new ErrorProvider(components);
            ((System.ComponentModel.ISupportInitialize)nudDays).BeginInit();
            ((System.ComponentModel.ISupportInitialize)errProvider).BeginInit();
            SuspendLayout();
            // 
            // lblStart
            // 
            lblStart.AutoSize = true;
            lblStart.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            lblStart.ForeColor = Color.FromArgb(17, 24, 39);
            lblStart.Location = new Point(28, 34);
            lblStart.Name = "lblStart";
            lblStart.Size = new Size(71, 17);
            lblStart.TabIndex = 0;
            lblStart.Text = "Start date:";
            // 
            // dtpStart
            // 
            dtpStart.Format = DateTimePickerFormat.Short;
            dtpStart.Location = new Point(140, 30);
            dtpStart.Name = "dtpStart";
            dtpStart.Size = new Size(252, 24);
            dtpStart.TabIndex = 1;
            // 
            // lblDays
            // 
            lblDays.AutoSize = true;
            lblDays.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            lblDays.ForeColor = Color.FromArgb(17, 24, 39);
            lblDays.Location = new Point(28, 86);
            lblDays.Name = "lblDays";
            lblDays.Size = new Size(40, 17);
            lblDays.TabIndex = 2;
            lblDays.Text = "Days:";
            // 
            // nudDays
            // 
            nudDays.BorderStyle = BorderStyle.FixedSingle;
            nudDays.Location = new Point(140, 82);
            nudDays.Maximum = new decimal(new int[] { 365, 0, 0, 0 });
            nudDays.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudDays.Name = "nudDays";
            nudDays.Size = new Size(110, 24);
            nudDays.TabIndex = 3;
            nudDays.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // lblType
            // 
            lblType.AutoSize = true;
            lblType.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            lblType.ForeColor = Color.FromArgb(17, 24, 39);
            lblType.Location = new Point(28, 138);
            lblType.Name = "lblType";
            lblType.Size = new Size(76, 17);
            lblType.TabIndex = 4;
            lblType.Text = "Leave type:";
            // 
            // cboType
            // 
            cboType.BackColor = Color.White;
            cboType.DropDownStyle = ComboBoxStyle.DropDownList;
            cboType.FlatStyle = FlatStyle.Flat;
            cboType.FormattingEnabled = true;
            cboType.Location = new Point(140, 134);
            cboType.Name = "cboType";
            cboType.Size = new Size(252, 25);
            cboType.TabIndex = 5;
            // 
            // lblReason
            // 
            lblReason.AutoSize = true;
            lblReason.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            lblReason.ForeColor = Color.FromArgb(17, 24, 39);
            lblReason.Location = new Point(28, 191);
            lblReason.Name = "lblReason";
            lblReason.Size = new Size(55, 17);
            lblReason.TabIndex = 6;
            lblReason.Text = "Reason:";
            // 
            // txtReason
            // 
            txtReason.Font = new Font("Segoe UI", 10F);
            txtReason.Location = new Point(140, 183);
            txtReason.MaxLength = 50;
            txtReason.Name = "txtReason";
            txtReason.Size = new Size(252, 34);
            txtReason.TabIndex = 7;
            txtReason.TabStop = false;
            // 
            // lblAvailable
            // 
            lblAvailable.FillColor = Color.FromArgb(224, 236, 255);
            lblAvailable.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            lblAvailable.ForeColor = Color.FromArgb(37, 99, 235);
            lblAvailable.Location = new Point(140, 234);
            lblAvailable.Name = "lblAvailable";
            lblAvailable.Padding = new Padding(12, 0, 12, 0);
            lblAvailable.Size = new Size(200, 28);
            lblAvailable.TabIndex = 8;
            lblAvailable.Text = "Available: 0 day(s)";
            lblAvailable.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnSave
            // 
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.Font = new Font("Segoe UI Semibold", 9.5F);
            btnSave.Location = new Point(282, 288);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(110, 38);
            btnSave.TabIndex = 9;
            btnSave.Text = "Save";
            btnSave.UseVisualStyleBackColor = false;
            btnSave.Click += btnSave_Click;
            // 
            // btnCancel
            // 
            btnCancel.DialogResult = DialogResult.Cancel;
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.Font = new Font("Segoe UI Semibold", 9.5F);
            btnCancel.Kind = ButtonKind.Secondary;
            btnCancel.Location = new Point(172, 288);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(100, 38);
            btnCancel.TabIndex = 10;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = false;
            // 
            // errProvider
            // 
            errProvider.ContainerControl = this;
            // 
            // LeaveForm
            // 
            AcceptButton = btnSave;
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.White;
            CancelButton = btnCancel;
            ClientSize = new Size(420, 350);
            Controls.Add(btnCancel);
            Controls.Add(btnSave);
            Controls.Add(lblAvailable);
            Controls.Add(txtReason);
            Controls.Add(lblReason);
            Controls.Add(cboType);
            Controls.Add(lblType);
            Controls.Add(nudDays);
            Controls.Add(lblDays);
            Controls.Add(dtpStart);
            Controls.Add(lblStart);
            Font = new Font("Segoe UI", 9.5F);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "LeaveForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Leave Request";
            ((System.ComponentModel.ISupportInitialize)nudDays).EndInit();
            ((System.ComponentModel.ISupportInitialize)errProvider).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblStart;
        private DateTimePicker dtpStart;
        private Label lblDays;
        private NumericUpDown nudDays;
        private Label lblType;
        private ComboBox cboType;
        private Label lblReason;
        private ModernTextBox txtReason;
        private ChipLabel lblAvailable;
        private ModernButton btnSave;
        private ModernButton btnCancel;
        private ErrorProvider errProvider;
    }
}
