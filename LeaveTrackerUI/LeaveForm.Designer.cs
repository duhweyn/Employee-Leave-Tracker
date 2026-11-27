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
            lblStart = new Label();
            dtpStart = new DateTimePicker();
            lblDays = new Label();
            nudDays = new NumericUpDown();
            lblType = new Label();
            cboType = new ComboBox();
            lblReason = new Label();
            txtReason = new TextBox();
            lblAvailable = new Label();
            btnSave = new Button();
            btnCancel = new Button();
            errProvider = new ErrorProvider(components);
            ((System.ComponentModel.ISupportInitialize)nudDays).BeginInit();
            ((System.ComponentModel.ISupportInitialize)errProvider).BeginInit();
            SuspendLayout();
            // 
            // lblStart
            // 
            lblStart.AutoSize = true;
            lblStart.Location = new Point(12, 18);
            lblStart.Name = "lblStart";
            lblStart.Size = new Size(60, 15);
            lblStart.TabIndex = 0;
            lblStart.Text = "Start date:";
            // 
            // dtpStart
            // 
            dtpStart.Format = DateTimePickerFormat.Short;
            dtpStart.Location = new Point(110, 14);
            dtpStart.Name = "dtpStart";
            dtpStart.Size = new Size(220, 23);
            dtpStart.TabIndex = 1;
            // 
            // lblDays
            // 
            lblDays.AutoSize = true;
            lblDays.Location = new Point(12, 56);
            lblDays.Name = "lblDays";
            lblDays.Size = new Size(35, 15);
            lblDays.TabIndex = 2;
            lblDays.Text = "Days:";
            // 
            // nudDays
            // 
            nudDays.Location = new Point(110, 52);
            nudDays.Maximum = new decimal(new int[] { 365, 0, 0, 0 });
            nudDays.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudDays.Name = "nudDays";
            nudDays.Size = new Size(80, 23);
            nudDays.TabIndex = 3;
            nudDays.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // lblType
            // 
            lblType.AutoSize = true;
            lblType.Location = new Point(12, 94);
            lblType.Name = "lblType";
            lblType.Size = new Size(65, 15);
            lblType.TabIndex = 4;
            lblType.Text = "Leave type:";
            // 
            // cboType
            // 
            cboType.DropDownStyle = ComboBoxStyle.DropDownList;
            cboType.FormattingEnabled = true;
            cboType.Location = new Point(110, 90);
            cboType.Name = "cboType";
            cboType.Size = new Size(220, 23);
            cboType.TabIndex = 5;
            // 
            // lblReason
            // 
            lblReason.AutoSize = true;
            lblReason.Location = new Point(12, 132);
            lblReason.Name = "lblReason";
            lblReason.Size = new Size(48, 15);
            lblReason.TabIndex = 6;
            lblReason.Text = "Reason:";
            // 
            // txtReason
            // 
            txtReason.Location = new Point(110, 128);
            txtReason.MaxLength = 50;
            txtReason.Name = "txtReason";
            txtReason.Size = new Size(220, 23);
            txtReason.TabIndex = 7;
            // 
            // lblAvailable
            // 
            lblAvailable.AutoSize = true;
            lblAvailable.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblAvailable.Location = new Point(12, 172);
            lblAvailable.Name = "lblAvailable";
            lblAvailable.Size = new Size(98, 15);
            lblAvailable.TabIndex = 8;
            lblAvailable.Text = "Available: 0 day(s)";
            // 
            // btnSave
            // 
            btnSave.Location = new Point(160, 215);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(80, 28);
            btnSave.TabIndex = 9;
            btnSave.Text = "Save";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            // 
            // btnCancel
            // 
            btnCancel.DialogResult = DialogResult.Cancel;
            btnCancel.Location = new Point(250, 215);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(80, 28);
            btnCancel.TabIndex = 10;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = true;
            // 
            // errProvider
            // 
            errProvider.ContainerControl = this;
            // 
            // LeaveForm
            // 
            AcceptButton = btnSave;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = btnCancel;
            ClientSize = new Size(350, 265);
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
            FormBorderStyle = FormBorderStyle.FixedDialog;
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
        private TextBox txtReason;
        private Label lblAvailable;
        private Button btnSave;
        private Button btnCancel;
        private ErrorProvider errProvider;
    }
}
