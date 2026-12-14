namespace LeaveTrackerUI
{
    partial class ForgotPasswordForm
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
            btnFind = new Button();
            lblQuestionCaption = new Label();
            lblQuestionText = new Label();
            pnlReset = new Panel();
            lblAnswer = new Label();
            txtAnswer = new TextBox();
            lblNew = new Label();
            txtNew = new TextBox();
            lblConfirm = new Label();
            txtConfirm = new TextBox();
            btnReset = new Button();
            btnCancel = new Button();
            pnlReset.SuspendLayout();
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
            txtUsername.Name = "txtUsername";
            txtUsername.Size = new Size(155, 23);
            txtUsername.TabIndex = 1;
            txtUsername.TextChanged += txtUsername_TextChanged;
            // 
            // btnFind
            // 
            btnFind.Location = new Point(290, 12);
            btnFind.Name = "btnFind";
            btnFind.Size = new Size(70, 26);
            btnFind.TabIndex = 2;
            btnFind.Text = "Find";
            btnFind.UseVisualStyleBackColor = true;
            btnFind.Click += btnFind_Click;
            // 
            // lblQuestionCaption
            // 
            lblQuestionCaption.AutoSize = true;
            lblQuestionCaption.Location = new Point(12, 56);
            lblQuestionCaption.Name = "lblQuestionCaption";
            lblQuestionCaption.Size = new Size(58, 15);
            lblQuestionCaption.TabIndex = 3;
            lblQuestionCaption.Text = "Question:";
            // 
            // lblQuestionText
            // 
            lblQuestionText.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblQuestionText.Location = new Point(125, 56);
            lblQuestionText.Name = "lblQuestionText";
            lblQuestionText.Size = new Size(235, 32);
            lblQuestionText.TabIndex = 4;
            // 
            // pnlReset
            // 
            pnlReset.Controls.Add(txtConfirm);
            pnlReset.Controls.Add(lblConfirm);
            pnlReset.Controls.Add(txtNew);
            pnlReset.Controls.Add(lblNew);
            pnlReset.Controls.Add(txtAnswer);
            pnlReset.Controls.Add(lblAnswer);
            pnlReset.Enabled = false;
            pnlReset.Location = new Point(0, 95);
            pnlReset.Name = "pnlReset";
            pnlReset.Size = new Size(380, 130);
            pnlReset.TabIndex = 5;
            // 
            // lblAnswer
            // 
            lblAnswer.AutoSize = true;
            lblAnswer.Location = new Point(12, 13);
            lblAnswer.Name = "lblAnswer";
            lblAnswer.Size = new Size(48, 15);
            lblAnswer.TabIndex = 0;
            lblAnswer.Text = "Answer:";
            // 
            // txtAnswer
            // 
            txtAnswer.Location = new Point(125, 9);
            txtAnswer.MaxLength = 50;
            txtAnswer.Name = "txtAnswer";
            txtAnswer.Size = new Size(235, 23);
            txtAnswer.TabIndex = 1;
            // 
            // lblNew
            // 
            lblNew.AutoSize = true;
            lblNew.Location = new Point(12, 51);
            lblNew.Name = "lblNew";
            lblNew.Size = new Size(87, 15);
            lblNew.TabIndex = 2;
            lblNew.Text = "New password:";
            // 
            // txtNew
            // 
            txtNew.Location = new Point(125, 47);
            txtNew.Name = "txtNew";
            txtNew.PasswordChar = '*';
            txtNew.PlaceholderText = "At least 6 characters";
            txtNew.Size = new Size(235, 23);
            txtNew.TabIndex = 3;
            // 
            // lblConfirm
            // 
            lblConfirm.AutoSize = true;
            lblConfirm.Location = new Point(12, 89);
            lblConfirm.Name = "lblConfirm";
            lblConfirm.Size = new Size(104, 15);
            lblConfirm.TabIndex = 4;
            lblConfirm.Text = "Confirm password:";
            // 
            // txtConfirm
            // 
            txtConfirm.Location = new Point(125, 85);
            txtConfirm.Name = "txtConfirm";
            txtConfirm.PasswordChar = '*';
            txtConfirm.Size = new Size(235, 23);
            txtConfirm.TabIndex = 5;
            // 
            // btnReset
            // 
            btnReset.Enabled = false;
            btnReset.Location = new Point(190, 240);
            btnReset.Name = "btnReset";
            btnReset.Size = new Size(80, 28);
            btnReset.TabIndex = 6;
            btnReset.Text = "Reset";
            btnReset.UseVisualStyleBackColor = true;
            btnReset.Click += btnReset_Click;
            // 
            // btnCancel
            // 
            btnCancel.DialogResult = DialogResult.Cancel;
            btnCancel.Location = new Point(280, 240);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(80, 28);
            btnCancel.TabIndex = 7;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = true;
            // 
            // ForgotPasswordForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = btnCancel;
            ClientSize = new Size(380, 288);
            Controls.Add(btnCancel);
            Controls.Add(btnReset);
            Controls.Add(pnlReset);
            Controls.Add(lblQuestionText);
            Controls.Add(lblQuestionCaption);
            Controls.Add(btnFind);
            Controls.Add(txtUsername);
            Controls.Add(lblUsername);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "ForgotPasswordForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Forgot Password";
            pnlReset.ResumeLayout(false);
            pnlReset.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblUsername;
        private TextBox txtUsername;
        private Button btnFind;
        private Label lblQuestionCaption;
        private Label lblQuestionText;
        private Panel pnlReset;
        private Label lblAnswer;
        private TextBox txtAnswer;
        private Label lblNew;
        private TextBox txtNew;
        private Label lblConfirm;
        private TextBox txtConfirm;
        private Button btnReset;
        private Button btnCancel;
    }
}
