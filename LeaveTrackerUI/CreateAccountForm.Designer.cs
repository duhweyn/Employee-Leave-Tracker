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
            txtUsername = new TextBox();
            lblPassword = new Label();
            txtPassword = new TextBox();
            lblConfirm = new Label();
            txtConfirm = new TextBox();
            lblQuestion = new Label();
            cboQuestion = new ComboBox();
            lblAnswer = new Label();
            txtAnswer = new TextBox();
            btnCreate = new Button();
            btnCancel = new Button();
            SuspendLayout();
            // 
            // lblUsername
            // 
            lblUsername.AutoSize = true;
            lblUsername.Location = new Point(12, 18);
            lblUsername.Name = "lblUsername";
            lblUsername.Size = new Size(63, 15);
            lblUsername.TabIndex = 0;
            lblUsername.Text = "Username:";
            // 
            // txtUsername
            // 
            txtUsername.Location = new Point(125, 14);
            txtUsername.MaxLength = 20;
            txtUsername.Name = "txtUsername";
            txtUsername.PlaceholderText = "3-20 letters or numbers";
            txtUsername.Size = new Size(235, 23);
            txtUsername.TabIndex = 1;
            // 
            // lblPassword
            // 
            lblPassword.AutoSize = true;
            lblPassword.Location = new Point(12, 56);
            lblPassword.Name = "lblPassword";
            lblPassword.Size = new Size(60, 15);
            lblPassword.TabIndex = 2;
            lblPassword.Text = "Password:";
            // 
            // txtPassword
            // 
            txtPassword.Location = new Point(125, 52);
            txtPassword.Name = "txtPassword";
            txtPassword.PasswordChar = '*';
            txtPassword.PlaceholderText = "At least 6 characters";
            txtPassword.Size = new Size(235, 23);
            txtPassword.TabIndex = 3;
            // 
            // lblConfirm
            // 
            lblConfirm.AutoSize = true;
            lblConfirm.Location = new Point(12, 94);
            lblConfirm.Name = "lblConfirm";
            lblConfirm.Size = new Size(104, 15);
            lblConfirm.TabIndex = 4;
            lblConfirm.Text = "Confirm password:";
            // 
            // txtConfirm
            // 
            txtConfirm.Location = new Point(125, 90);
            txtConfirm.Name = "txtConfirm";
            txtConfirm.PasswordChar = '*';
            txtConfirm.Size = new Size(235, 23);
            txtConfirm.TabIndex = 5;
            // 
            // lblQuestion
            // 
            lblQuestion.AutoSize = true;
            lblQuestion.Location = new Point(12, 132);
            lblQuestion.Name = "lblQuestion";
            lblQuestion.Size = new Size(98, 15);
            lblQuestion.TabIndex = 6;
            lblQuestion.Text = "Security question:";
            // 
            // cboQuestion
            // 
            cboQuestion.DropDownStyle = ComboBoxStyle.DropDownList;
            cboQuestion.DropDownWidth = 260;
            cboQuestion.FormattingEnabled = true;
            cboQuestion.Location = new Point(125, 128);
            cboQuestion.Name = "cboQuestion";
            cboQuestion.Size = new Size(235, 23);
            cboQuestion.TabIndex = 7;
            // 
            // lblAnswer
            // 
            lblAnswer.AutoSize = true;
            lblAnswer.Location = new Point(12, 170);
            lblAnswer.Name = "lblAnswer";
            lblAnswer.Size = new Size(48, 15);
            lblAnswer.TabIndex = 8;
            lblAnswer.Text = "Answer:";
            // 
            // txtAnswer
            // 
            txtAnswer.Location = new Point(125, 166);
            txtAnswer.MaxLength = 50;
            txtAnswer.Name = "txtAnswer";
            txtAnswer.Size = new Size(235, 23);
            txtAnswer.TabIndex = 9;
            // 
            // btnCreate
            // 
            btnCreate.Location = new Point(190, 220);
            btnCreate.Name = "btnCreate";
            btnCreate.Size = new Size(80, 28);
            btnCreate.TabIndex = 10;
            btnCreate.Text = "Create";
            btnCreate.UseVisualStyleBackColor = true;
            btnCreate.Click += btnCreate_Click;
            // 
            // btnCancel
            // 
            btnCancel.DialogResult = DialogResult.Cancel;
            btnCancel.Location = new Point(280, 220);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(80, 28);
            btnCancel.TabIndex = 11;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = true;
            // 
            // CreateAccountForm
            // 
            AcceptButton = btnCreate;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = btnCancel;
            ClientSize = new Size(380, 268);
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
        private TextBox txtUsername;
        private Label lblPassword;
        private TextBox txtPassword;
        private Label lblConfirm;
        private TextBox txtConfirm;
        private Label lblQuestion;
        private ComboBox cboQuestion;
        private Label lblAnswer;
        private TextBox txtAnswer;
        private Button btnCreate;
        private Button btnCancel;
    }
}
