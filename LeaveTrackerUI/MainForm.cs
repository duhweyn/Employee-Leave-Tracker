using System.Text.Json;
using LeaveTrackerBusinessLogic;
using LeaveTrackerData;

namespace LeaveTrackerUI
{
    public partial class MainForm : Form
    {
        private readonly List<LeaveRequest> requests = new List<LeaveRequest>();
        private readonly LeaveLogic logic = new LeaveLogic();
        private string currentName;
        private string currentFile = "";
        private bool isDirty = false;

        public MainForm(string name)
        {
            InitializeComponent();
            currentName = name;
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            cboFilterType.Items.Add("All");
            cboFilterType.Items.AddRange(logic.GetLeaveTypes());
            cboFilterType.SelectedIndex = 0;

            dtpFrom.Value = DateTime.Today.AddMonths(-1);
            dtpTo.Value = DateTime.Today.AddMonths(1);

            ShowTime();
            tmrClock.Start();

            UpdateTitle();
            ApplyFilter();
        }

        // ---------- display helpers ----------
        private void UpdateTitle()
        {
            string file = currentFile == "" ? "Untitled" : Path.GetFileName(currentFile);
            this.Text = $"Leave Tracker - {currentName} - {file}" + (isDirty ? "*" : "");
        }

        private void SetDirty(bool value)
        {
            isDirty = value;
            UpdateTitle();
        }

        private void ApplyFilter()
        {
            string keyword = txtSearch.Text.Trim().ToLower();

            List<LeaveRequest> shown = requests.Where(r =>
                (cboFilterType.Text == "All" || r.LeaveType == cboFilterType.Text) &&
                (keyword == "" || r.Reason.ToLower().Contains(keyword)) &&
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
            dgvRequests.Columns["StartDate"].DefaultCellStyle.Format = "MMM dd, yyyy";
            dgvRequests.Columns["EndDate"].DefaultCellStyle.Format = "MMM dd, yyyy";
        }

        private void UpdateSummary(List<LeaveRequest> shown)
        {
            lblSummary.Text = $"Records: {shown.Count}    Days filed: {shown.Sum(r => r.Days)}";
            lblRecordCount.Text = $"Records: {shown.Count}";

            int remaining = logic.GetRemaining(requests);
            lblRemaining.Text = $"Remaining: {remaining} of {logic.GetAllowance()} day(s)";
            lblRemaining.ForeColor = remaining <= 3 ? Color.Red : Color.Black;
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

        // ---------- Add / Edit / Delete (shared by menu and toolbar) ----------
        private void addToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int available = logic.GetAvailableDays(requests, null);

            using (LeaveForm form = new LeaveForm(available))
            {
                if (form.ShowDialog(this) == DialogResult.OK)
                {
                    LeaveRequest newRequest = form.GetRequest();
                    newRequest.Id = logic.GetNextId(requests);
                    requests.Add(newRequest);
                    SetDirty(true);
                    ApplyFilter();
                    lblStatus.Text = "Leave request added.";
                }
            }
        }

        private void editToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (dgvRequests.CurrentRow == null)
            {
                MessageBox.Show("Select a leave request to edit.");
                return;
            }

            LeaveRequest selected = (LeaveRequest)dgvRequests.CurrentRow.DataBoundItem;
            int available = logic.GetAvailableDays(requests, selected);

            using (LeaveForm form = new LeaveForm(available, selected))
            {
                if (form.ShowDialog(this) == DialogResult.OK)
                {
                    SetDirty(true);
                    ApplyFilter();
                    lblStatus.Text = "Leave request updated.";
                }
            }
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
        private void newToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (!ConfirmDiscardOrSave()) return;

            requests.Clear();
            currentFile = "";
            SetDirty(false);
            ApplyFilter();
            lblStatus.Text = "New file started.";
        }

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

                currentFile = dialog.FileName;
                SetDirty(false);
                ApplyFilter();
                lblStatus.Text = "File opened.";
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

        // Saves to the current file. With no current file yet, it asks for a file name.
        private bool SaveFile()
        {
            string path = currentFile;

            if (path == "")
            {
                using SaveFileDialog dialog = new SaveFileDialog();
                dialog.Filter = "JSON files (*.json)|*.json|All files (*.*)|*.*";
                dialog.FileName = "leaves.json";
                if (dialog.ShowDialog() != DialogResult.OK) return false;   // user cancelled
                path = dialog.FileName;
            }

            try
            {
                var options = new JsonSerializerOptions { WriteIndented = true };
                string json = JsonSerializer.Serialize(requests, options);
                File.WriteAllText(path, json);

                currentFile = path;
                SetDirty(false);
                lblStatus.Text = "Saved " + Path.GetFileName(path) + ".";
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
    }
}
