using LeaveTrackerBusinessLogic;   // top of the file

namespace LeaveTrackerUI
{
    public partial class LoginForm : Form
    {
        AuthLogic auth = new AuthLogic();
        int attempts = 0;

        public LoginForm()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // textBox1 = username, textBox2 = password (your Designer names)
            int index = auth.Login(textBox1.Text, textBox2.Text);

            if (index != -1)
            {
                // open the main window, wait until it closes, then end the program
                MainForm main = new MainForm(auth.GetUsername(index));
                this.Hide();
                main.ShowDialog();
                this.Close();
                return;
            }

            attempts++;

            if (attempts >= 3)
            {
                MessageBox.Show("Too many failed attempts.");
                Close();   // closing the only form ends the program
                return;
            }

            MessageBox.Show($"Wrong username or password. Attempts left: {3 - attempts}");
            textBox2.Clear();
            textBox2.Focus();
        }

        private void linkCreate_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            using (CreateAccountForm form = new CreateAccountForm(auth))
            {
                if (form.ShowDialog(this) == DialogResult.OK)
                {
                    // fill in the new username so the user only has to type the password
                    textBox1.Text = form.CreatedUsername;
                    textBox2.Clear();
                    textBox2.Focus();
                }
            }
        }

        private void linkForgot_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            using (ForgotPasswordForm form = new ForgotPasswordForm(auth, textBox1.Text.Trim()))
            {
                if (form.ShowDialog(this) == DialogResult.OK)
                {
                    textBox1.Text = form.ResetUsername;
                    textBox2.Clear();
                    textBox2.Focus();
                }
            }
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void logoBadge_Click(object sender, EventArgs e)
        {

        }
    }
}
