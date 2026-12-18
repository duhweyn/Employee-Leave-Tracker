using LeaveTrackerData;

namespace LeaveTrackerUI
{
    // HR screen: list, search, add, edit and delete employees. Changes save immediately.
    public partial class EmployeesForm : Form
    {
        private readonly EmployeeStore store = new EmployeeStore();
        private readonly string username;
        private List<Employee> employees = new List<Employee>();

        private readonly List<LeaveRequest> requests;
        private readonly Action changed;

        public EmployeesForm(string username, List<LeaveRequest> requests, Action changed)
        {
            InitializeComponent();
            this.requests = requests;
            this.changed = changed;
            this.username = username;
        }

        private void EmployeesForm_Load(object? sender, EventArgs e)
        {
            try { employees = store.Load(username); }
            catch (Exception ex)
            {
                MessageBox.Show("Could not load employees.\n" + ex.Message);
                Close();
                return;
            }
            ShowList();
        }

        private void txtSearch_TextChanged(object? sender, EventArgs e) => ShowList();

        private void grid_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0) ViewEmployee();
        }

        private void btnView_Click(object? sender, EventArgs e) => ViewEmployee();
        private void btnAdd_Click(object? sender, EventArgs e) => AddEmployee();
        private void btnEdit_Click(object? sender, EventArgs e) => EditEmployee();
        private void btnDelete_Click(object? sender, EventArgs e) => DeleteEmployee();

        // ---------- deselect (click on empty space or press Esc) ----------
        private void ClearSelection()
        {
            grid.ClearSelection();
            grid.CurrentCell = null;   // View/Edit/Delete use the current row, so clear it too
        }

        // Clicking the empty area of the grid (below the last row) deselects
        private void grid_MouseDown(object? sender, MouseEventArgs e)
        {
            if (grid.HitTest(e.X, e.Y).Type == DataGridViewHitTestType.None)
                ClearSelection();
        }

        // Clicking the blank parts of the form, top bar or total label deselects too
        private void BlankArea_Click(object? sender, EventArgs e) => ClearSelection();

        // Escape deselects the current row
        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.Escape && grid.CurrentCell != null)
            {
                ClearSelection();
                return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        private Employee? Selected => grid.CurrentRow?.DataBoundItem as Employee;

        private void ShowList()
        {
            string keyword = txtSearch.Text.Trim();
            grid.DataSource = employees
                .Where(e => e.Name.Contains(keyword, StringComparison.OrdinalIgnoreCase))
                .OrderBy(e => e.Name)
                .ToList();
            if (grid.Columns["JoinDate"] is DataGridViewColumn column)
                column.DefaultCellStyle.Format = "MMM dd, yyyy";
            lblTotal.Text = $"Total Employees: {employees.Count}";
        }

        private void ViewEmployee()
        {
            Employee? selected = Selected;
            if (selected == null) { MessageBox.Show("Select an employee to view."); return; }

            using var details = new EmployeeDetailsForm(selected, requests, changed);
            details.ShowDialog(this);
        }

        private void AddEmployee()
        {
            using var dialog = new EmployeeDialog(employees, null);
            if (dialog.ShowDialog(this) != DialogResult.OK) return;

            dialog.Result.Id = (int)DateTimeOffset.UtcNow.ToUnixTimeSeconds();
            employees.Add(dialog.Result);
            SaveAndRefresh();
        }

        private void EditEmployee()
        {
            Employee? selected = Selected;
            if (selected == null) { MessageBox.Show("Select an employee to edit."); return; }

            using var dialog = new EmployeeDialog(employees, selected);
            if (dialog.ShowDialog(this) == DialogResult.OK) SaveAndRefresh();
        }

        private void DeleteEmployee()
        {
            Employee? selected = Selected;
            if (selected == null) { MessageBox.Show("Select an employee to delete."); return; }

            if (MessageBox.Show($"Delete {selected.Name}?", "Confirm Delete", MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2) != DialogResult.Yes) return;

            employees.Remove(selected);
            SaveAndRefresh();
        }

        private void SaveAndRefresh()
        {
            try { store.Save(username, employees); }
            catch (Exception ex) { MessageBox.Show("Could not save.\n" + ex.Message); }
            ShowList();
        }
    }
}
