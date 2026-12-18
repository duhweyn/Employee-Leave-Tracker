using System.Text.Json;
using LeaveTrackerBusinessLogic;
using LeaveTrackerData;

namespace LeaveTrackerUI
{
    public partial class MainForm : Form
    {
        private readonly List<LeaveRequest> requests = new List<LeaveRequest>();
        private readonly LeaveLogic logic = new LeaveLogic();
        private readonly AuthLogic auth = new AuthLogic();
        private string currentName;
        private bool isDirty = false;

        public MainForm(string name)
        {
            InitializeComponent();
            currentName = name;
            WindowState = FormWindowState.Maximized;
        }

        // ---------- dashboard / menu ----------
        private void dashboard_EmployeesClicked(object? sender, EventArgs e) => OpenEmployees();

        private void dashboard_AddLeaveClicked(object? sender, EventArgs e) =>
            addToolStripMenuItem_Click(this, EventArgs.Empty);

        private void dashboard_EmployeeOpened(object? sender, EmployeeEventArgs e) => OpenDetails(e.Employee);

        private void employeesToolStripMenuItem_Click(object? sender, EventArgs e) => OpenEmployees();

        private void OpenEmployees()
        {
            using var form = new EmployeesForm(currentName, requests, () => SetDirty(true));
            form.ShowDialog(this);

            // drop the leaves of deleted employees
            var ids = new EmployeeStore().Load(currentName).Select(x => x.Id).ToHashSet();
            if (requests.RemoveAll(r => r.EmployeeId != 0 && !ids.Contains(r.EmployeeId)) > 0) SetDirty(true);
            ApplyFilter();
        }

        private void OpenDetails(Employee employee)
        {
            using var form = new EmployeeDetailsForm(employee, requests, () => SetDirty(true));
            form.ShowDialog(this);
            ApplyFilter();
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            lblUser.Text = "Signed in as " + currentName;

            ShowTime();
            tmrClock.Start();

            // load this account's saved leave requests
            try
            {
                requests.AddRange(logic.LoadRequests(currentName));
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not load your saved leave requests.\n" + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            UpdateTitle();
            ApplyFilter();
            lblStatus.Text = requests.Count > 0 ? "Loaded your saved leave requests." : "Ready";
        }

        // ---------- display helpers ----------
        private void UpdateTitle()
        {
            this.Text = $"Leave Tracker - {currentName}" + (isDirty ? "*" : "");
        }

        private void SetDirty(bool value)
        {
            isDirty = value;
            UpdateTitle();
        }

        // Refreshes the dashboard after any change
        private void ApplyFilter()
        {
            List<Employee> employees = new EmployeeStore().Load(currentName);
            var ids = employees.Select(x => x.Id).ToHashSet();
            dashboard.ShowData(employees, requests.Where(r => ids.Contains(r.EmployeeId)).ToList());
            lblRecordCount.Text = $"Records: {requests.Count(r => ids.Contains(r.EmployeeId))}";
        }

        private void ShowTime()
        {
            lblClock.Text = DateTime.Now.ToString("hh:mm:ss tt");
        }

        private void tmrClock_Tick(object sender, EventArgs e)
        {
            ShowTime();
        }

        // ---------- Add leave ----------
        private void addToolStripMenuItem_Click(object sender, EventArgs e)
        {
            List<Employee> employees = new EmployeeStore().Load(currentName);
            if (employees.Count == 0)
            {
                MessageBox.Show("Add an employee first (Employees menu).");
                return;
            }

            using var form = new RequestLeaveForm(employees, requests);
            if (form.ShowDialog(this) != DialogResult.OK) return;

            form.Result.Id = logic.GetNextId(requests);
            requests.Add(form.Result);
            SetDirty(true);
            ApplyFilter();
            lblStatus.Text = "Leave added. Press Save to keep it.";
        }

        // ---------- unsaved changes ----------
        // Returns true if it is safe to continue (saved, discarded, or nothing to save)
        private bool ConfirmDiscardOrSave()
        {
            if (!isDirty) return true;

            DialogResult answer = MessageBox.Show(
                "You have unsaved changes. Save first?", "Unsaved Changes",
                MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);

            if (answer == DialogResult.Cancel) return false;
            if (answer == DialogResult.Yes) return SaveFile();
            return true;   // No: discard
        }

        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (!ConfirmDiscardOrSave()) e.Cancel = true;
        }

        // ---------- File menu ----------
        // Starts with an empty list. Press Save to make it replace the account's saved requests.
        private void newToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (!ConfirmDiscardOrSave()) return;

            bool hadData = requests.Count > 0;
            requests.Clear();
            SetDirty(hadData);
            ApplyFilter();
            lblStatus.Text = "New list started.";
        }

        // Import: reads leave requests from any JSON file into this account.
        // They are only kept once the user saves.
        private void openToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (!ConfirmDiscardOrSave()) return;

            using OpenFileDialog dialog = new OpenFileDialog();
            dialog.Filter = "JSON files (*.json)|*.json|All files (*.*)|*.*";
            if (dialog.ShowDialog() != DialogResult.OK) return;

            try
            {
                string json = File.ReadAllText(dialog.FileName);
                List<LeaveRequest>? loaded = JsonSerializer.Deserialize<List<LeaveRequest>>(json);

                requests.Clear();
                if (loaded != null)
                {
                    foreach (LeaveRequest r in loaded) requests.Add(r);
                }

                SetDirty(true);
                ApplyFilter();
                lblStatus.Text = "Imported " + requests.Count + " request(s). Save to keep them.";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not open the file.\n" + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void saveToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SaveFile();
        }

        // Saves to this account's own file (no file dialog needed).
        private bool SaveFile()
        {
            try
            {
                logic.SaveRequests(currentName, requests);
                SetDirty(false);
                lblStatus.Text = "Saved.";
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not save the file.\n" + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();   // FormClosing asks about unsaved changes
        }

        private void aboutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Employee Leave Tracker\n\nStephen Dwayne M. Basterechia", "About",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // ---------- Help > Delete Account ----------
        private void deleteAccountToolStripMenuItem_Click(object sender, EventArgs e)
        {
            DialogResult answer = MessageBox.Show(
                $"Delete the account \"{currentName}\"?\n\nThis permanently removes your login and all of your saved leave requests. It cannot be undone.",
                "Delete Account", MessageBoxButtons.YesNo, MessageBoxIcon.Warning,
                MessageBoxDefaultButton.Button2);   // "No" is the default button

            if (answer != DialogResult.Yes) return;

            if (!auth.DeleteAccount(currentName))
            {
                MessageBox.Show("This account could not be found.", "Delete Account",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            MessageBox.Show("Your account has been deleted.", "Delete Account",
                MessageBoxButtons.OK, MessageBoxIcon.Information);

            this.Close();   // back out; the login window closes too and the program ends
        }
    }
}
