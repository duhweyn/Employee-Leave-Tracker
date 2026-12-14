using LeaveTrackerBusinessLogic;

namespace LeaveTrackerUI
{
    public partial class ForgotPasswordForm : Form
    {
        private readonly AuthLogic auth;
        private int attempts = 0;

        // The login screen reads this to pre-fill the username after a successful reset.
        public string ResetUsername { get; private set; } = "";

        public ForgotPasswordForm(AuthLogic auth, string username = "")
        {
            InitializeComponent();
            this.auth = auth;
            txtUsername.Text = username;
        }

        // Changing the username invalidates the question that was shown, so start over.
        private void txtUsername_TextChanged(object sender, EventArgs e)
        {
            lblQuestionText.Text = "";
            pnlReset.Enabled = false;
            btnReset.Enabled = false;
        }

        // Step 1: look up the account and show its security question.
        private void btnFind_Click(object sender, EventArgs e)
        {
            string? question = auth.GetSecurityQuestion(txtUsername.Text);

            if (question == null)
            {
                MessageBox.Show("No account was found with that username.", "Forgot Password",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            lblQuestionText.Text = question;
            pnlReset.Enabled = true;
            btnReset.Enabled = true;
            txtAnswer.Focus();
        }

        // Step 2: check the answer and save the new password.
        private void btnReset_Click(object sender, EventArgs e)
        {
            if (txtNew.Text != txtConfirm.Text)
            {
                MessageBox.Show("Passwords do not match.", "Forgot Password",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtConfirm.Clear();
                txtConfirm.Focus();
                return;
            }

            string? passwordError = auth.ValidatePassword(txtNew.Text);
            if (passwordError != null)
            {
                MessageBox.Show(passwordError, "Forgot Password",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNew.Focus();
                return;
            }

            switch (auth.ResetPassword(txtUsername.Text, txtAnswer.Text, txtNew.Text))
            {
                case ResetResult.Success:
                    ResetUsername = txtUsername.Text.Trim();
                    MessageBox.Show("Password changed. You can now log in.", "Forgot Password",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.DialogResult = DialogResult.OK;
                    break;

                case ResetResult.WrongAnswer:
                    attempts++;
                    if (attempts >= 3)
                    {
                        MessageBox.Show("Too many wrong answers.", "Forgot Password",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        this.DialogResult = DialogResult.Cancel;
                        return;
                    }
                    MessageBox.Show($"Wrong answer. Attempts left: {3 - attempts}", "Forgot Password",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtAnswer.Clear();
                    txtAnswer.Focus();
                    break;

                default:   // UnknownAccount or WeakPassword (already checked above)
                    MessageBox.Show("Could not reset the password.", "Forgot Password",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    break;
            }
        }
    }
}
