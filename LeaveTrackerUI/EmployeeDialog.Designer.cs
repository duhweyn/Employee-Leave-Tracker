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
            lblName = new Label();
            txtName = new TextBox();
            lblEmail = new Label();
            txtEmail = new TextBox();
            lblJoin = new Label();
            dtpJoin = new DateTimePicker();
            btnSave = new Button();
            SuspendLayout();
            // 
            // lblName
            // 
            lblName.AutoSize = true;
            lblName.Location = new Point(20, 16);
            lblName.Name = "lblName";
            lblName.Size = new Size(51, 19);
            lblName.TabIndex = 0;
            lblName.Text = "Name *";
            // 
            // txtName
            // 
            txtName.Location = new Point(20, 38);
            txtName.MaxLength = 80;
            txtName.Name = "txtName";
            txtName.Size = new Size(300, 25);
            txtName.TabIndex = 1;
            // 
            // lblEmail
            // 
            lblEmail.AutoSize = true;
            lblEmail.Location = new Point(20, 78);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(106, 19);
            lblEmail.TabIndex = 2;
            lblEmail.Text = "Email (optional)";
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(20, 100);
            txtEmail.MaxLength = 120;
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(300, 25);
            txtEmail.TabIndex = 3;
            // 
            // lblJoin
            // 
            lblJoin.AutoSize = true;
            lblJoin.Location = new Point(20, 140);
            lblJoin.Name = "lblJoin";
            lblJoin.Size = new Size(84, 19);
            lblJoin.TabIndex = 4;
            lblJoin.Text = "Joining date";
            // 
            // dtpJoin
            // 
            dtpJoin.Format = DateTimePickerFormat.Long;
            dtpJoin.Location = new Point(20, 162);
            dtpJoin.Name = "dtpJoin";
            dtpJoin.Size = new Size(300, 25);
            dtpJoin.TabIndex = 5;
            // 
            // btnSave
            // 
            btnSave.BackColor = Color.FromArgb(79, 70, 229);
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.ForeColor = Color.White;
            btnSave.Location = new Point(20, 208);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(300, 34);
            btnSave.TabIndex = 6;
            btnSave.Text = "Save";
            btnSave.UseVisualStyleBackColor = false;
            btnSave.Click += btnSave_Click;
            // 
            // EmployeeDialog
            // 
            AcceptButton = btnSave;
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.FromArgb(244, 245, 249);
            ClientSize = new Size(340, 270);
            Controls.Add(lblName);
            Controls.Add(txtName);
            Controls.Add(lblEmail);
            Controls.Add(txtEmail);
            Controls.Add(lblJoin);
            Controls.Add(dtpJoin);
            Controls.Add(btnSave);
            Font = new Font("Segoe UI", 10F);
            FormBorderStyle = FormBorderStyle.FixedDialog;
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
        private TextBox txtName;
        private Label lblEmail;
        private TextBox txtEmail;
        private Label lblJoin;
        private DateTimePicker dtpJoin;
        private Button btnSave;
    }
}
