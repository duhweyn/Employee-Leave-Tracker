using LeaveTrackerData;

namespace LeaveTrackerUI
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            if (!Db.CanConnect(out string error))
            {
                MessageBox.Show("Cannot reach the database.\n\n" + error +
                    "\n\nSee Database\\README.md for setup steps.", "Leave Tracker",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            Application.Run(new LoginForm());
        }
    }
}