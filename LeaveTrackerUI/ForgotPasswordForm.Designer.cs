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
            txtUsername = new ModernTextBox();
            btnFind = new ModernButton();
            lblQuestionCaption = new Label();
            lblQuestionText = new ChipLabel();
            pnlReset = new Panel();
            lblAnswer = new Label();
            txtAnswer = new ModernTextBox();
            lblNew = new Label();
            txtNew = new ModernTextBox();
            lblConfirm = new Label();
            txtConfirm = new ModernTextBox();
            btnReset = new ModernButton();
            btnCancel = new ModernButton();
            pnlReset.SuspendLayout();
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
            txtUsername.Name = "txtUsername";
            txtUsername.Size = new Size(196, 34);
            txtUsername.TabIndex = 1;
            txtUsername.TextChanged += txtUsername_TextChanged;
            // 
            // btnFind
            // 
            btnFind.Kind = ButtonKind.Secondary;
            btnFind.Location = new Point(366, 24);
            btnFind.Name = "btnFind";
            btnFind.Size = new Size(74, 34);
            btnFind.TabIndex = 2;
            btnFind.Text = "Find";
            btnFind.UseVisualStyleBackColor = false;
            btnFind.Click += btnFind_Click;
            // 
            // lblQuestionCaption
            // 
            lblQuestionCaption.AutoSize = true;
            lblQuestionCaption.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            lblQuestionCaption.ForeColor = Theme.Text;
            lblQuestionCaption.Location = new Point(28, 87);
            lblQuestionCaption.Name = "lblQuestionCaption";
            lblQuestionCaption.TabIndex = 3;
            lblQuestionCaption.Text = "Question:";
            // 
            // lblQuestionText
            // 
            lblQuestionText.FillColor = Theme.HeaderBack;
            lblQuestionText.Font = new Font("Segoe UI", 9.5F);
            lblQuestionText.ForeColor = Theme.Text;
            lblQuestionText.Location = new Point(160, 80);
            lblQuestionText.Name = "lblQuestionText";
            lblQuestionText.Radius = 8;
            lblQuestionText.Size = new Size(280, 34);
            lblQuestionText.TabIndex = 4;
            lblQuestionText.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // pnlReset
            // 
            pnlReset.BackColor = Color.White;
            pnlReset.Controls.Add(txtConfirm);
            pnlReset.Controls.Add(lblConfirm);
            pnlReset.Controls.Add(txtNew);
            pnlReset.Controls.Add(lblNew);
            pnlReset.Controls.Add(txtAnswer);
            pnlReset.Controls.Add(lblAnswer);
            pnlReset.Enabled = false;
            pnlReset.Location = new Point(0, 132);
            pnlReset.Name = "pnlReset";
            pnlReset.Size = new Size(468, 160);
            pnlReset.TabIndex = 5;
            // 
            // lblAnswer
            // 
            lblAnswer.AutoSize = true;
            lblAnswer.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            lblAnswer.ForeColor = Theme.Text;
            lblAnswer.Location = new Point(28, 13);
            lblAnswer.Name = "lblAnswer";
            lblAnswer.TabIndex = 0;
            lblAnswer.Text = "Answer:";
            // 
            // txtAnswer
            // 
            txtAnswer.Location = new Point(160, 6);
            txtAnswer.MaxLength = 50;
            txtAnswer.Name = "txtAnswer";
            txtAnswer.Size = new Size(280, 34);
            txtAnswer.TabIndex = 1;
            // 
            // lblNew
            // 
            lblNew.AutoSize = true;
            lblNew.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            lblNew.ForeColor = Theme.Text;
            lblNew.Location = new Point(28, 65);
            lblNew.Name = "lblNew";
            lblNew.TabIndex = 2;
            lblNew.Text = "New password:";
            // 
            // txtNew
            // 
            txtNew.Location = new Point(160, 58);
            txtNew.Name = "txtNew";
            txtNew.PasswordChar = '●';
            txtNew.PlaceholderText = "At least 6 characters";
            txtNew.Size = new Size(280, 34);
            txtNew.TabIndex = 3;
            // 
            // lblConfirm
            // 
            lblConfirm.AutoSize = true;
            lblConfirm.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            lblConfirm.ForeColor = Theme.Text;
            lblConfirm.Location = new Point(28, 117);
            lblConfirm.Name = "lblConfirm";
            lblConfirm.TabIndex = 4;
            lblConfirm.Text = "Confirm password:";
            // 
            // txtConfirm
            // 
            txtConfirm.Location = new Point(160, 110);
            txtConfirm.Name = "txtConfirm";
            txtConfirm.PasswordChar = '●';
            txtConfirm.Size = new Size(280, 34);
            txtConfirm.TabIndex = 5;
            // 
            // btnReset
            // 
            btnReset.Enabled = false;
            btnReset.Kind = ButtonKind.Primary;
            btnReset.Location = new Point(310, 306);
            btnReset.Name = "btnReset";
            btnReset.Size = new Size(130, 38);
            btnReset.TabIndex = 6;
            btnReset.Text = "Reset Password";
            btnReset.UseVisualStyleBackColor = false;
            btnReset.Click += btnReset_Click;
            // 
            // btnCancel
            // 
            btnCancel.DialogResult = DialogResult.Cancel;
            btnCancel.Kind = ButtonKind.Secondary;
            btnCancel.Location = new Point(200, 306);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(100, 38);
            btnCancel.TabIndex = 7;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = false;
            // 
            // ForgotPasswordForm
            // 
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.White;
            CancelButton = btnCancel;
            ClientSize = new Size(468, 368);
            Controls.Add(btnCancel);
            Controls.Add(btnReset);
            Controls.Add(pnlReset);
            Controls.Add(lblQuestionText);
            Controls.Add(lblQuestionCaption);
            Controls.Add(btnFind);
            Controls.Add(txtUsername);
            Controls.Add(lblUsername);
            Font = new Font("Segoe UI", 9.5F);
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
        private ModernTextBox txtUsername;
        private ModernButton btnFind;
        private Label lblQuestionCaption;
        private ChipLabel lblQuestionText;
        private Panel pnlReset;
        private Label lblAnswer;
        private ModernTextBox txtAnswer;
        private Label lblNew;
        private ModernTextBox txtNew;
        private Label lblConfirm;
        private ModernTextBox txtConfirm;
        private ModernButton btnReset;
        private ModernButton btnCancel;
    }
}
