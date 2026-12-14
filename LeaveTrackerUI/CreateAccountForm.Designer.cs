namespace LeaveTrackerUI
{
    partial class CreateAccountForm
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
            lblUsername = new Label();
            txtUsername = new ModernTextBox();
            lblPassword = new Label();
            txtPassword = new ModernTextBox();
            lblConfirm = new Label();
            txtConfirm = new ModernTextBox();
            lblQuestion = new Label();
            cboQuestion = new ComboBox();
            lblAnswer = new Label();
            txtAnswer = new ModernTextBox();
            btnCreate = new ModernButton();
            btnCancel = new ModernButton();
            SuspendLayout();
            // 
            // lblUsername
            // 
            lblUsername.AutoSize = true;
            lblUsername.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            lblUsername.ForeColor = Theme.Text;
            lblUsername.Location = new Point(28, 31);
            lblUsername.Name = "lblUsername";
            lblUsername.TabIndex = 0;
            lblUsername.Text = "Username:";
            // 
            // txtUsername
            // 
            txtUsername.Location = new Point(160, 24);
            txtUsername.MaxLength = 20;
            txtUsername.Name = "txtUsername";
            txtUsername.PlaceholderText = "3-20 letters or numbers";
            txtUsername.Size = new Size(280, 34);
            txtUsername.TabIndex = 1;
            // 
            // lblPassword
            // 
            lblPassword.AutoSize = true;
            lblPassword.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            lblPassword.ForeColor = Theme.Text;
            lblPassword.Location = new Point(28, 83);
            lblPassword.Name = "lblPassword";
            lblPassword.TabIndex = 2;
            lblPassword.Text = "Password:";
            // 
            // txtPassword
            // 
            txtPassword.Location = new Point(160, 76);
            txtPassword.Name = "txtPassword";
            txtPassword.PasswordChar = '●';
            txtPassword.PlaceholderText = "At least 6 characters";
            txtPassword.Size = new Size(280, 34);
            txtPassword.TabIndex = 3;
            // 
            // lblConfirm
            // 
            lblConfirm.AutoSize = true;
            lblConfirm.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            lblConfirm.ForeColor = Theme.Text;
            lblConfirm.Location = new Point(28, 135);
            lblConfirm.Name = "lblConfirm";
            lblConfirm.TabIndex = 4;
            lblConfirm.Text = "Confirm password:";
            // 
            // txtConfirm
            // 
            txtConfirm.Location = new Point(160, 128);
            txtConfirm.Name = "txtConfirm";
            txtConfirm.PasswordChar = '●';
            txtConfirm.Size = new Size(280, 34);
            txtConfirm.TabIndex = 5;
            // 
            // lblQuestion
            // 
            lblQuestion.AutoSize = true;
            lblQuestion.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            lblQuestion.ForeColor = Theme.Text;
            lblQuestion.Location = new Point(28, 191);
            lblQuestion.Name = "lblQuestion";
            lblQuestion.TabIndex = 6;
            lblQuestion.Text = "Security question:";
            // 
            // cboQuestion
            // 
            cboQuestion.BackColor = Color.White;
            cboQuestion.DropDownStyle = ComboBoxStyle.DropDownList;
            cboQuestion.DropDownWidth = 300;
            cboQuestion.FlatStyle = FlatStyle.Flat;
            cboQuestion.FormattingEnabled = true;
            cboQuestion.Location = new Point(160, 187);
            cboQuestion.Name = "cboQuestion";
            cboQuestion.Size = new Size(280, 25);
            cboQuestion.TabIndex = 7;
            // 
            // lblAnswer
            // 
            lblAnswer.AutoSize = true;
            lblAnswer.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            lblAnswer.ForeColor = Theme.Text;
            lblAnswer.Location = new Point(28, 243);
            lblAnswer.Name = "lblAnswer";
            lblAnswer.TabIndex = 8;
            lblAnswer.Text = "Answer:";
            // 
            // txtAnswer
            // 
            txtAnswer.Location = new Point(160, 236);
            txtAnswer.MaxLength = 50;
            txtAnswer.Name = "txtAnswer";
            txtAnswer.Size = new Size(280, 34);
            txtAnswer.TabIndex = 9;
            // 
            // btnCreate
            // 
            btnCreate.Kind = ButtonKind.Primary;
            btnCreate.Location = new Point(310, 296);
            btnCreate.Name = "btnCreate";
            btnCreate.Size = new Size(130, 38);
            btnCreate.TabIndex = 10;
            btnCreate.Text = "Create Account";
            btnCreate.UseVisualStyleBackColor = false;
            btnCreate.Click += btnCreate_Click;
            // 
            // btnCancel
            // 
            btnCancel.DialogResult = DialogResult.Cancel;
            btnCancel.Kind = ButtonKind.Secondary;
            btnCancel.Location = new Point(200, 296);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(100, 38);
            btnCancel.TabIndex = 11;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = false;
            // 
            // CreateAccountForm
            // 
            AcceptButton = btnCreate;
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.White;
            CancelButton = btnCancel;
            ClientSize = new Size(468, 358);
            Controls.Add(btnCancel);
            Controls.Add(btnCreate);
            Controls.Add(txtAnswer);
            Controls.Add(lblAnswer);
            Controls.Add(cboQuestion);
            Controls.Add(lblQuestion);
            Controls.Add(txtConfirm);
            Controls.Add(lblConfirm);
            Controls.Add(txtPassword);
            Controls.Add(lblPassword);
            Controls.Add(txtUsername);
            Controls.Add(lblUsername);
            Font = new Font("Segoe UI", 9.5F);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "CreateAccountForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Create Account";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblUsername;
        private ModernTextBox txtUsername;
        private Label lblPassword;
        private ModernTextBox txtPassword;
        private Label lblConfirm;
        private ModernTextBox txtConfirm;
        private Label lblQuestion;
        private ComboBox cboQuestion;
        private Label lblAnswer;
        private ModernTextBox txtAnswer;
        private ModernButton btnCreate;
        private ModernButton btnCancel;
    }
}
