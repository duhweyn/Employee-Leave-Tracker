using System.Drawing.Drawing2D;
using LeaveTrackerBusinessLogic;
using LeaveTrackerData;

namespace LeaveTrackerUI
{
    public partial class RequestLeaveForm : Form
    {
        private readonly List<Employee> employees;
        private readonly List<LeaveRequest> requests;
        private readonly LeaveRequest? existing;
        private readonly LeaveLogic logic = new LeaveLogic();
        private bool ended;

        public LeaveRequest Result { get; }

        public RequestLeaveForm(List<Employee> employees, List<LeaveRequest> requests,
            LeaveRequest? existing = null, int employeeId = 0)
        {
            InitializeComponent();
            txtReason.MaxLength = 500;
            this.employees = employees;
            this.requests = requests;
            this.existing = existing;
            Result = existing ?? new LeaveRequest();

            Text = existing == null ? "Request Leave" : "Edit Leave";

            cboEmployee.Items.AddRange(employees.OrderBy(x => x.Name).ToArray());
            cboType.Items.AddRange(logic.GetLeaveTypes());

            // Dates before today's system date can't be picked
            DateTime today = DateTime.Today;
            if (existing == null)
            {
                dtpStart.MinDate = today;
                dtpEnd.MinDate = today;
                cboType.SelectedIndex = 0;
            }
            else
            {
                DateTime start = existing.StartDate.Date, end = existing.EndDate.Date;
                bool started = start < today;
                ended = end < today;

                dtpStart.MinDate = started ? start : today;
                dtpStart.Value = start;
                dtpStart.Enabled = !started;   // a started leave keeps its start date
                dtpEnd.MinDate = started && !ended ? today : start;
                dtpEnd.Value = end;
                cboType.SelectedItem = existing.LeaveType;
                if (cboType.SelectedIndex < 0) cboType.SelectedItem = "Other";
                txtReason.Text = existing.Reason;
                employeeId = existing.EmployeeId;
            }
            cboEmployee.SelectedItem = employees.FirstOrDefault(x => x.Id == employeeId);

            // Attached after the initial values are set, so setting them doesn't trigger these.
            dtpStart.ValueChanged += (s, e) =>
            {
                DateTime min = dtpStart.Value.Date;
                dtpEnd.MinDate = min < DateTime.Today ? DateTime.Today : min;
                UpdateDuration();
            };
            dtpEnd.ValueChanged += (s, e) => UpdateDuration();
            cboType.SelectedIndexChanged += (s, e) => UpdateDuration();
            UpdateDuration();
        }

        private bool IsHalfDay => cboType.Text == "Half Day";

        private void cboEmployee_Changed(object? sender, EventArgs e) => avatar.Invalidate();

        private void btnSave_Click(object? sender, EventArgs e)
        {
            Employee? employee = employees.FirstOrDefault(x =>
                x.Name.Equals(cboEmployee.Text.Trim(), StringComparison.OrdinalIgnoreCase));
            if (employee == null) { MessageBox.Show("Select an employee."); return; }

            DateTime start = dtpStart.Value.Date;
            DateTime end = IsHalfDay ? start : dtpEnd.Value.Date;
            if (logic.Overlaps(requests, employee.Id, start, end, existing))
            {
                MessageBox.Show($"{employee.Name} already has a leave on those dates.");
                return;
            }

            Result.EmployeeId = employee.Id;
            Result.LeaveType = cboType.Text;
            Result.StartDate = start;
            Result.Days = (end - start).Days + 1;
            Result.Reason = txtReason.Text.Trim();
            DialogResult = DialogResult.OK;
        }

        private void UpdateDuration()
        {
            dtpEnd.Enabled = !IsHalfDay && !ended;
            if (IsHalfDay && dtpStart.Value.Date >= dtpEnd.MinDate) dtpEnd.Value = dtpStart.Value;

            int days = (dtpEnd.Value.Date - dtpStart.Value.Date).Days + 1;
            lblDuration.Text = IsHalfDay ? "Duration: half day (0.5)"
                : $"Duration: {days} calendar day{(days == 1 ? "" : "s")}";
        }

        public static Color TypeColor(string type) => type switch
        {
            "Vacation" => Color.FromArgb(45, 110, 218),
            "Sick" => Color.FromArgb(250, 128, 112),
            "Unpaid" => Color.FromArgb(200, 162, 0),
            "Half Day" => Color.FromArgb(102, 204, 51),
            _ => Color.FromArgb(250, 163, 182)
        };

        private void DrawType(object? sender, DrawItemEventArgs e)
        {
            e.DrawBackground();
            if (e.Index < 0) return;
            string type = (string)cboType.Items[e.Index]!;

            using var brush = new SolidBrush(TypeColor(type));
            e.Graphics.FillRectangle(brush, e.Bounds.X + 8, e.Bounds.Y + 8, 14, 14);
            TextRenderer.DrawText(e.Graphics, type, Font, new Point(e.Bounds.X + 30, e.Bounds.Y + 5), e.ForeColor);
            TextRenderer.DrawText(e.Graphics, type == "Half Day" ? "0.5 day" : "1 day", Font,
                new Point(e.Bounds.Right - 70, e.Bounds.Y + 5), e.ForeColor);
        }

        private void DrawAvatar(object? sender, PaintEventArgs e)
        {
            string name = cboEmployee.Text.Trim();
            var area = new Rectangle(0, 0, 43, 43);
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using var brush = new SolidBrush(Theme.Primary);
            e.Graphics.FillEllipse(brush, area);
            TextRenderer.DrawText(e.Graphics, name == "" ? "?" : name[..1].ToUpper(), Font, area, Color.White,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        }
    }
}
