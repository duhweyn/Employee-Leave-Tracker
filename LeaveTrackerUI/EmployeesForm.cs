using LeaveTrackerData;

namespace LeaveTrackerUI
{
    // HR screen: list, search, add, edit and delete employees. Changes save immediately.
    public class EmployeesForm : Form
    {
        private readonly EmployeeStore store = new EmployeeStore();
        private readonly string username;
        private List<Employee> employees = new List<Employee>();

        private readonly TextBox txtSearch = new TextBox { Width = 260, PlaceholderText = "Search by name" };
        private readonly DataGridView grid = new DataGridView
        {
            Dock = DockStyle.Fill,
            ReadOnly = true,
            AllowUserToAddRows = false,
            AllowUserToDeleteRows = false,
            AllowUserToResizeRows = false,
            MultiSelect = false,
            RowHeadersVisible = false,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            BackgroundColor = Theme.Surface,
            BorderStyle = BorderStyle.None,
            GridColor = Theme.GridLine
        };
        private readonly Label lblTotal = new Label { Dock = DockStyle.Bottom, Height = 32, ForeColor = Theme.Muted, TextAlign = ContentAlignment.MiddleLeft };

        private readonly List<LeaveRequest> requests;
        private readonly Action changed;

        public EmployeesForm(string username, List<LeaveRequest> requests, Action changed)
        {
            this.requests = requests;
            this.changed = changed;
            this.username = username;
            Text = "Employees";
            ClientSize = new Size(760, 480);
            MinimumSize = new Size(640, 400);
            StartPosition = FormStartPosition.CenterParent;
            BackColor = Theme.Window;
            Font = new Font("Segoe UI", 10F);
            Padding = new Padding(16);

            var bar = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 48 };
            bar.Controls.Add(txtSearch);
            bar.Controls.Add(MakeButton("View", (s, e) => ViewEmployee()));
            bar.Controls.Add(MakeButton("Add", (s, e) => AddEmployee()));
            bar.Controls.Add(MakeButton("Edit", (s, e) => EditEmployee()));
            bar.Controls.Add(MakeButton("Delete", (s, e) => DeleteEmployee()));

            Controls.Add(grid);      // Fill must be added first
            Controls.Add(bar);
            Controls.Add(lblTotal);

            txtSearch.TextChanged += (s, e) => ShowList();
            grid.CellDoubleClick += (s, e) => { if (e.RowIndex >= 0) ViewEmployee(); };
            Load += (s, e) =>
            {
                try { employees = store.Load(username); }
                catch (Exception ex)
                {
                    MessageBox.Show("Could not load employees.\n" + ex.Message);
                    Close();
                    return;
                }
                ShowList();
            };
        }

        private static Button MakeButton(string text, EventHandler onClick)
        {
            var button = new Button
            {
                Text = text,
                Size = new Size(90, 30),
                FlatStyle = FlatStyle.Flat,
                BackColor = Theme.Primary,
                ForeColor = Color.White
            };
            button.Click += onClick;
            return button;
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

    // Small Add / Edit dialog.
    public class EmployeeDialog : Form
    {
        private readonly TextBox txtName = new TextBox { Width = 300, MaxLength = 80 };
        private readonly TextBox txtEmail = new TextBox { Width = 300, MaxLength = 120 };
        private readonly DateTimePicker dtpJoin = new DateTimePicker { Width = 300, Format = DateTimePickerFormat.Long };

        public Employee Result { get; }

        public EmployeeDialog(List<Employee> all, Employee? existing)
        {
            Result = existing ?? new Employee();
            Text = existing == null ? "Add Employee" : "Edit Employee";
            ClientSize = new Size(340, 270);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = MinimizeBox = false;
            StartPosition = FormStartPosition.CenterParent;
            BackColor = Theme.Window;
            Font = new Font("Segoe UI", 10F);

            txtName.Text = Result.Name;
            txtEmail.Text = Result.Email;
            dtpJoin.Value = Result.JoinDate;

            var layout = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.TopDown, Padding = new Padding(16), WrapContents = false };
            var save = new Button { Text = "Save", Size = new Size(300, 34), FlatStyle = FlatStyle.Flat, BackColor = Theme.Primary, ForeColor = Color.White, Margin = new Padding(3, 14, 3, 3) };
            layout.Controls.AddRange(new Control[]
            {
                new Label { Text = "Name *", AutoSize = true }, txtName,
                new Label { Text = "Email (optional)", AutoSize = true }, txtEmail,
                new Label { Text = "Joining date", AutoSize = true }, dtpJoin,
                save
            });
            Controls.Add(layout);
            AcceptButton = save;

            save.Click += (s, e) =>
            {
                string name = txtName.Text.Trim();
                if (name == "") { MessageBox.Show("Name is required."); return; }
                if (all.Any(x => x != existing && x.Name.Equals(name, StringComparison.OrdinalIgnoreCase)))
                {
                    MessageBox.Show("An employee with that name already exists.");
                    return;
                }

                Result.Name = name;
                Result.Email = txtEmail.Text.Trim();
                Result.JoinDate = dtpJoin.Value.Date;
                DialogResult = DialogResult.OK;
            };
        }
    }
}
