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

        private static readonly JsonSerializerOptions JsonOptions = new JsonSerializerOptions { WriteIndented = true };

        // File > New: wipes all employees (their leaves go with them via ON DELETE CASCADE).
        private void newToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // Cancel is the default button so Enter can't delete anything by accident
            DialogResult answer = MessageBox.Show(
                "This permanently deletes all employees and their leave requests.\n\n" +
                "Yes: export a JSON backup first, then delete\n" +
                "No: delete without a backup\n" +
                "Cancel: keep everything",
                "New", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button3);

            if (answer == DialogResult.Cancel) return;
            if (answer == DialogResult.Yes && !ExportData()) return;   // export cancelled or failed: don't delete

            try
            {
                new EmployeeStore().Save(currentName, new List<Employee>());   // empty list deletes every employee
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not delete the data.\n" + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            requests.Clear();
            SetDirty(false);   // nothing is left to save
            ApplyFilter();
            lblStatus.Text = "All employee data deleted.";
        }

        // File > Import: replaces the current data with the contents of a JSON file.
        private void openToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using OpenFileDialog dialog = new OpenFileDialog();
            dialog.Filter = "JSON files (*.json)|*.json|All files (*.*)|*.*";
            if (dialog.ShowDialog() != DialogResult.OK) return;

            if (MessageBox.Show("Importing replaces your current employees and leave requests. Continue?",
                    "Import", MessageBoxButtons.YesNo, MessageBoxIcon.Warning,
                    MessageBoxDefaultButton.Button2) != DialogResult.Yes) return;

            try
            {
                using JsonDocument doc = JsonDocument.Parse(File.ReadAllText(dialog.FileName));

                if (doc.RootElement.ValueKind == JsonValueKind.Array)
                {
                    // Old format: a plain list of leave requests. Employees stay as they are.
                    requests.Clear();
                    requests.AddRange(doc.RootElement.Deserialize<List<LeaveRequest>>() ?? new List<LeaveRequest>());
                    SetDirty(true);
                    lblStatus.Text = "Imported " + requests.Count + " request(s). Save to keep them.";
                }
                else
                {
                    LeaveTrackerBackup backup = doc.RootElement.Deserialize<LeaveTrackerBackup>() ?? new LeaveTrackerBackup();
                    ImportBackup(backup);
                    lblStatus.Text = $"Imported {backup.Employees.Count} employee(s) and {requests.Count} leave request(s).";
                }
                ApplyFilter();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not import the file.\n" + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // File > Save (Ctrl+S): saves this account's leave requests to the database.
        private void saveToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SaveFile();
        }

        private void ImportBackup(LeaveTrackerBackup backup)
        {
            // The database hands out new employee IDs, so remember the old ones to re-link the leaves.
            List<int> oldIds = backup.Employees.Select(x => x.Id).ToList();
            foreach (Employee employee in backup.Employees) employee.Id = 0;   // 0 = insert as new

            new EmployeeStore().Save(currentName, backup.Employees);   // deletes the old employees, inserts these

            Dictionary<int, int> idMap = new Dictionary<int, int>();
            for (int i = 0; i < backup.Employees.Count; i++)
                idMap[oldIds[i]] = backup.Employees[i].Id;   // Save filled in the new IDs

            requests.Clear();
            foreach (LeaveRequest r in backup.Requests.Where(r => idMap.ContainsKey(r.EmployeeId)))
            {
                r.EmployeeId = idMap[r.EmployeeId];
                requests.Add(r);
            }

            logic.SaveRequests(currentName, requests);   // employees are already in the database, so save the leaves too
            SetDirty(false);
        }

        // Help menu > Export Data
        private void exportToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ExportData();
        }

        // Writes employees and leave requests to a JSON file. Returns false if cancelled or failed.
        private bool ExportData()
        {
            using SaveFileDialog dialog = new SaveFileDialog();
            dialog.Filter = "JSON files (*.json)|*.json";
            dialog.FileName = $"leave-tracker-{currentName}-{DateTime.Today:yyyyMMdd}.json";
            if (dialog.ShowDialog(this) != DialogResult.OK) return false;

            try
            {
                LeaveTrackerBackup backup = new LeaveTrackerBackup
                {
                    Employees = new EmployeeStore().Load(currentName),
                    Requests = requests   // includes unsaved changes
                };
                File.WriteAllText(dialog.FileName, JsonSerializer.Serialize(backup, JsonOptions));
                lblStatus.Text = "Exported to " + dialog.FileName;
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not export the data.\n" + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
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
