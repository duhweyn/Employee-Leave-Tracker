namespace LeaveTrackerUI
{
    partial class EmployeeDialog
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(EmployeeDialog));
            lblName = new Label();
            txtName = new ModernTextBox();
            lblEmail = new Label();
            txtEmail = new ModernTextBox();
            lblJoin = new Label();
            dtpJoin = new DateTimePicker();
            btnSave = new ModernButton();
            SuspendLayout();
            // 
            // lblName
            // 
            lblName.AutoSize = true;
            lblName.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblName.ForeColor = Color.FromArgb(17, 24, 39);
            lblName.Location = new Point(24, 22);
            lblName.Name = "lblName";
            lblName.Size = new Size(54, 17);
            lblName.TabIndex = 0;
            lblName.Text = "Name *";
            // 
            // txtName
            // 
            txtName.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtName.Location = new Point(24, 44);
            txtName.MaxLength = 80;
            txtName.Name = "txtName";
            txtName.PlaceholderText = "Enter full name";
            txtName.Size = new Size(322, 34);
            txtName.TabIndex = 1;
            txtName.TabStop = false;
            // 
            // lblEmail
            // 
            lblEmail.AutoSize = true;
            lblEmail.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblEmail.ForeColor = Color.FromArgb(17, 24, 39);
            lblEmail.Location = new Point(24, 94);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(102, 17);
            lblEmail.TabIndex = 2;
            lblEmail.Text = "Email (optional)";
            // 
            // txtEmail
            // 
            txtEmail.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtEmail.Location = new Point(24, 116);
            txtEmail.MaxLength = 120;
            txtEmail.Name = "txtEmail";
            txtEmail.PlaceholderText = "Enter email address";
            txtEmail.Size = new Size(322, 34);
            txtEmail.TabIndex = 3;
            txtEmail.TabStop = false;
            // 
            // lblJoin
            // 
            lblJoin.AutoSize = true;
            lblJoin.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblJoin.ForeColor = Color.FromArgb(17, 24, 39);
            lblJoin.Location = new Point(24, 166);
            lblJoin.Name = "lblJoin";
            lblJoin.Size = new Size(82, 17);
            lblJoin.TabIndex = 4;
            lblJoin.Text = "Joining date";
            // 
            // dtpJoin
            // 
            dtpJoin.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dtpJoin.Location = new Point(24, 190);
            dtpJoin.Name = "dtpJoin";
            dtpJoin.Size = new Size(322, 25);
            dtpJoin.TabIndex = 5;
            // 
            // btnSave
            // 
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.Font = new Font("Segoe UI Semibold", 9.5F);
            btnSave.Location = new Point(24, 240);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(322, 40);
            btnSave.TabIndex = 6;
            btnSave.Text = "Save";
            btnSave.Click += btnSave_Click;
            // 
            // EmployeeDialog
            // 
            AcceptButton = btnSave;
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.White;
            ClientSize = new Size(370, 304);
            Controls.Add(lblName);
            Controls.Add(txtName);
            Controls.Add(lblEmail);
            Controls.Add(txtEmail);
            Controls.Add(lblJoin);
            Controls.Add(dtpJoin);
            Controls.Add(btnSave);
            Font = new Font("Segoe UI", 10F);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "EmployeeDialog";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Add Employee";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblName;
        private ModernTextBox txtName;
        private Label lblEmail;
        private ModernTextBox txtEmail;
        private Label lblJoin;
        private DateTimePicker dtpJoin;
        private ModernButton btnSave;
    }
}
