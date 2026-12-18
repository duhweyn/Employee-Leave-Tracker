using LeaveTrackerData;

namespace LeaveTrackerUI
{
    // Small Add / Edit dialog.
    public partial class EmployeeDialog : Form
    {
        private readonly List<Employee> all;
        private readonly Employee? existing;

        public Employee Result { get; }

        public EmployeeDialog(List<Employee> all, Employee? existing)
        {
            InitializeComponent();
            this.all = all;
            this.existing = existing;

            Result = existing ?? new Employee();
            Text = existing == null ? "Add Employee" : "Edit Employee";

            txtName.Text = Result.Name;
            txtEmail.Text = Result.Email;
            dtpJoin.Value = Result.JoinDate;
        }

        private void btnSave_Click(object? sender, EventArgs e)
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
        }
    }
}
