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

            var employeesMenu = new ToolStripMenuItem("Employees");
            employeesMenu.Click += (s, e) =>
            {
                using var form = new EmployeesForm(currentName, requests, () => SetDirty(true));
                form.ShowDialog(this);

                // drop the leaves of deleted employees
                var ids = new EmployeeStore().Load(currentName).Select(x => x.Id).ToHashSet();
                if (requests.RemoveAll(r => r.EmployeeId != 0 && !ids.Contains(r.EmployeeId)) > 0) SetDirty(true);
                ApplyFilter();
            };
            menuStrip1.Items.Insert(1, employeesMenu);
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            cboFilterType.Items.Add("All");
            cboFilterType.Items.AddRange(logic.GetLeaveTypes());
            cboFilterType.SelectedIndex = 0;

            dtpFrom.Value = DateTime.Today.AddMonths(-1);
            dtpTo.Value = DateTime.Today.AddMonths(1);

            lblUser.Text = "Signed in as " + currentName;

            // clicking empty space deselects the current row
            dgvRequests.MouseDown += dgvRequests_MouseDown;
            pnlFilter.Click += BlankArea_Click;
            pnlSummary.Click += BlankArea_Click;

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

        private void ApplyFilter()
        {
            string keyword = txtSearch.Text.Trim().ToLower();

            var names = new EmployeeStore().Load(currentName).ToDictionary(x => x.Id, x => x.Name);
            foreach (LeaveRequest r in requests) r.EmployeeName = names.GetValueOrDefault(r.EmployeeId, "");

            List<LeaveRequest> shown = requests.Where(r => r.EmployeeName != "" &&
                (cboFilterType.Text == "All" || r.LeaveType == cboFilterType.Text) &&
                (keyword == "" || r.Reason.ToLower().Contains(keyword) || r.EmployeeName.ToLower().Contains(keyword)) &&
                (!chkDateRange.Checked ||
                    (r.StartDate.Date >= dtpFrom.Value.Date && r.StartDate.Date <= dtpTo.Value.Date)))
                .OrderByDescending(r => r.StartDate)   // newest dates on top
                .ToList();

            dgvRequests.DataSource = shown;
            FormatGrid();
            UpdateSummary(shown);
        }

        private void FormatGrid()
        {
            if (dgvRequests.Columns.Count == 0) return;
            dgvRequests.Columns["Id"].Visible = false;
            dgvRequests.Columns["EmployeeName"].DisplayIndex = 0;
            dgvRequests.Columns["StartDate"].DefaultCellStyle.Format = "MMM dd, yyyy";
            dgvRequests.Columns["EndDate"].DefaultCellStyle.Format = "MMM dd, yyyy";
        }

        // Same numbers as before, now shown on the three summary cards.
        private void UpdateSummary(List<LeaveRequest> shown)
        {
            double daysFiled = shown.Sum(r => r.Units);
            cardRemaining.Visible = false;   // HR view has no personal allowance
            cardRecords.ValueText = shown.Count.ToString();
            cardDays.ValueText = $"{daysFiled} day(s)";
            lblRecordCount.Text = $"Records: {shown.Count}";
        }

        private void ShowTime()
        {
            lblClock.Text = DateTime.Now.ToString("hh:mm:ss tt");
        }

        private void tmrClock_Tick(object sender, EventArgs e)
        {
            ShowTime();
        }

        // ---------- filter events ----------
        private void cboFilterType_SelectedIndexChanged(object sender, EventArgs e)
        {
            ApplyFilter();
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            ApplyFilter();
        }

        private void chkDateRange_CheckedChanged(object sender, EventArgs e)
        {
            dtpFrom.Enabled = chkDateRange.Checked;
            dtpTo.Enabled = chkDateRange.Checked;
            ApplyFilter();
        }

        private void dtpFrom_ValueChanged(object sender, EventArgs e)
        {
            ApplyFilter();
        }

        private void dtpTo_ValueChanged(object sender, EventArgs e)
        {
            ApplyFilter();
        }

        // ---------- Add / Edit / Delete (shared by menu and buttons) ----------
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

        private void editToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (dgvRequests.CurrentRow?.DataBoundItem is not LeaveRequest selected)
            {
                MessageBox.Show("Select a leave request to edit.");
                return;
            }

            using var form = new RequestLeaveForm(new EmployeeStore().Load(currentName), requests, selected);
            if (form.ShowDialog(this) != DialogResult.OK) return;

            SetDirty(true);
            ApplyFilter();
            lblStatus.Text = "Leave updated. Press Save to keep it.";
        }

        private void deleteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (dgvRequests.CurrentRow == null)
            {
                MessageBox.Show("Select a leave request to delete.");
                return;
            }

            LeaveRequest selected = (LeaveRequest)dgvRequests.CurrentRow.DataBoundItem;
            DialogResult answer = MessageBox.Show(
                $"Delete the {selected.LeaveType} leave starting {selected.StartDate:MMM dd, yyyy}?",
                "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (answer == DialogResult.Yes)
            {
                requests.Remove(selected);
                SetDirty(true);
                ApplyFilter();
                lblStatus.Text = "Leave request deleted.";
            }
        }

        // Double-clicking a row works like clicking Edit
        private void dgvRequests_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0) editToolStripMenuItem_Click(sender, e);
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

        // ---------- deselect rows (Esc or click on empty space) ----------
        private void ClearRowSelection()
        {
            dgvRequests.ClearSelection();
            dgvRequests.CurrentCell = null;   // Edit/Delete use the current row, so clear it too
        }

        // Clicking the empty area of the grid (below the last row) deselects
        private void dgvRequests_MouseDown(object? sender, MouseEventArgs e)
        {
            if (dgvRequests.HitTest(e.X, e.Y).Type == DataGridViewHitTestType.None)
            {
                ClearRowSelection();
            }
        }

        // Clicking the blank parts of the filter and summary bars deselects too
        private void BlankArea_Click(object? sender, EventArgs e)
        {
            ClearRowSelection();
        }

        // Escape deselects the current row
        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.Escape && dgvRequests.CurrentCell != null)
            {
                ClearRowSelection();
                return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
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
