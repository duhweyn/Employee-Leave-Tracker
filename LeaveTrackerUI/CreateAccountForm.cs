using LeaveTrackerBusinessLogic;

namespace LeaveTrackerUI
{
    public partial class CreateAccountForm : Form
    {
        private readonly AuthLogic auth;

        // The login screen reads this to pre-fill the username after a successful sign-up.
        public string CreatedUsername { get; private set; } = "";

        public CreateAccountForm(AuthLogic auth)
        {
            InitializeComponent();
            this.auth = auth;

            cboQuestion.Items.AddRange(auth.GetSecurityQuestions());
            cboQuestion.SelectedIndex = 0;
        }

        private void btnCreate_Click(object sender, EventArgs e)
        {
            if (txtPassword.Text != txtConfirm.Text)
            {
                MessageBox.Show("Passwords do not match.", "Create Account",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtConfirm.Clear();
                txtConfirm.Focus();
                return;
            }

            if (!auth.CreateAccount(txtUsername.Text, txtPassword.Text, cboQuestion.Text, txtAnswer.Text, out string message))
            {
                MessageBox.Show(message, "Create Account", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            CreatedUsername = txtUsername.Text.Trim();
            MessageBox.Show("Account created. You can now log in.", "Create Account",
                MessageBoxButtons.OK, MessageBoxIcon.Information);

            this.DialogResult = DialogResult.OK;   // closes this form and returns OK
        }
    }
}
