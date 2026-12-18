using System.Drawing.Drawing2D;
using LeaveTrackerBusinessLogic;
using LeaveTrackerData;

namespace LeaveTrackerUI
{
    // One employee: month calendar, leave counts and leave history.
    public partial class EmployeeDetailsForm : Form
    {
        private readonly Employee employee;
        private readonly List<LeaveRequest> requests;
        private readonly Action changed;
        private readonly LeaveLogic logic = new LeaveLogic();
        private DateTime month = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);

        public EmployeeDetailsForm(Employee employee, List<LeaveRequest> requests, Action changed)
        {
            InitializeComponent();
            this.employee = employee;
            this.requests = requests;
            this.changed = changed;

            Text = employee.Name;
            lblName.Text = employee.Name;

            // Keep the window inside the screen. The size is in 96-dpi design units,
            // so convert the screen height before comparing.
            float scale = DeviceDpi / 96f;
            int maxHeight = (int)((Screen.PrimaryScreen!.WorkingArea.Height - 60) / scale);
            ClientSize = new Size(470, Math.Min(780, maxHeight));

            RefreshAll();
        }

        private void btnBack_Click(object? sender, EventArgs e) => Close();
        private void btnAddLeave_Click(object? sender, EventArgs e) => OpenLeave(null);
        private void btnPrevMonth_Click(object? sender, EventArgs e) => ChangeMonth(-1);
        private void btnNextMonth_Click(object? sender, EventArgs e) => ChangeMonth(1);
        private void btnEdit_Click(object? sender, EventArgs e) => EditSelected();
        private void btnDelete_Click(object? sender, EventArgs e) => DeleteSelected();
        private void history_DoubleClick(object? sender, EventArgs e) => EditSelected();

        private void ChangeMonth(int months)
        {
            month = month.AddMonths(months);
            RefreshAll();
        }

        private IEnumerable<LeaveRequest> Mine => requests.Where(r => r.EmployeeId == employee.Id);

        private LeaveRequest? LeaveOn(DateTime day) =>
            Mine.FirstOrDefault(r => r.StartDate.Date <= day && r.EndDate.Date >= day);

        private void RefreshAll()
        {
            lblMonth.Text = month.ToString("MMMM yyyy");
            history.Items.Clear();
            foreach (LeaveRequest r in Mine.OrderByDescending(r => r.StartDate))
            {
                history.Items.Add(new ListViewItem(new[]
                {
                    r.LeaveType, r.StartDate.ToString("MMM dd, yyyy"), r.EndDate.ToString("MMM dd, yyyy"), r.Units.ToString()
                })
                { Tag = r });
            }
            calendar.Invalidate();
            summary.Invalidate();
        }

        private void OpenLeave(LeaveRequest? existing)
        {
            var employees = new List<Employee> { employee };
            using var form = new RequestLeaveForm(employees, requests, existing, employee.Id);
            if (form.ShowDialog(this) != DialogResult.OK) return;

            if (existing == null)
            {
                form.Result.Id = logic.GetNextId(requests);
                requests.Add(form.Result);
                month = new DateTime(form.Result.StartDate.Year, form.Result.StartDate.Month, 1);
            }
            changed();
            RefreshAll();
        }

        private LeaveRequest? Selected => history.SelectedItems.Count > 0 ? (LeaveRequest?)history.SelectedItems[0].Tag : null;

        private void EditSelected()
        {
            if (Selected is LeaveRequest r) OpenLeave(r);
            else MessageBox.Show("Select a leave first.");
        }

        private void DeleteSelected()
        {
            if (Selected is not LeaveRequest r) { MessageBox.Show("Select a leave first."); return; }
            if (MessageBox.Show($"Delete this {r.LeaveType} leave?", "Confirm Delete", MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning) != DialogResult.Yes) return;
            requests.Remove(r);
            changed();
            RefreshAll();
        }

        private void DrawCalendar(object? sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            float w = calendar.Width / 7f, h = calendar.Height / 7f;
            string[] days = { "Mon", "Tue", "Wed", "Thu", "Fri", "Sat", "Sun" };
            for (int i = 0; i < 7; i++) Center(g, days[i], new RectangleF(i * w, 0, w, h), Theme.Muted);

            // start on the Monday on or before the 1st
            DateTime day = month.AddDays(-(((int)month.DayOfWeek + 6) % 7));
            float size = Math.Min(w, h) - 4;
            using var dots = new HatchBrush(HatchStyle.Percent10, Color.Gainsboro, Color.White);

            for (int i = 0; i < 42; i++, day = day.AddDays(1))
            {
                var cell = new RectangleF(i % 7 * w, (i / 7 + 1) * h, w, h);
                var circle = new RectangleF(cell.X + (w - size) / 2, cell.Y + (h - size) / 2, size, size);
                bool inMonth = day.Month == month.Month;
                Color text = inMonth ? Theme.Text : Theme.DisabledText;

                if (inMonth && LeaveOn(day) is LeaveRequest leave)
                {
                    using var fill = new SolidBrush(RequestLeaveForm.TypeColor(leave.LeaveType));
                    g.FillEllipse(fill, circle);
                    text = Color.White;
                }
                else if (inMonth && day < DateTime.Today)
                {
                    g.FillEllipse(dots, circle);
                    text = Theme.Muted;
                }
                Center(g, day.Day.ToString(), cell, text);

                if (day == DateTime.Today)
                {
                    using var today = new SolidBrush(Color.BlueViolet);
                    g.FillEllipse(today, cell.X + w / 2 - 3, circle.Bottom - 7, 6, 6);
                }
            }
        }

        private void DrawSummary(object? sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            var counts = logic.GetLeaveTypes().ToDictionary(t => t, t => 0.0);
            double total = 0;
            int working = 0;

            for (DateTime d = month; d.Month == month.Month; d = d.AddDays(1))
            {
                // weekdays from today to the end of the month
                if (d >= DateTime.Today && d.DayOfWeek != DayOfWeek.Saturday && d.DayOfWeek != DayOfWeek.Sunday) working++;

                if (LeaveOn(d) is LeaveRequest leave)
                {
                    double units = leave.LeaveType == "Half Day" ? 0.5 : 1;
                    counts[leave.LeaveType] = counts.GetValueOrDefault(leave.LeaveType) + units;
                    total += units;
                }
            }

            int i = 0;
            foreach (string type in logic.GetLeaveTypes())
            {
                int x = 16 + i % 2 * 200, y = 10 + i / 2 * 26;
                using var fill = new SolidBrush(RequestLeaveForm.TypeColor(type));
                g.FillRectangle(fill, x, y + 3, 14, 14);
                TextRenderer.DrawText(g, type, Font, new Point(x + 22, y), Theme.Text);
                TextRenderer.DrawText(g, counts[type].ToString(), Font, new Point(x + 140, y), Theme.Text);
                i++;
            }

            using var big = new Font("Segoe UI", 18F, FontStyle.Bold);
            TextRenderer.DrawText(g, total.ToString(), big, new Point(16, 94), Color.BlueViolet);
            TextRenderer.DrawText(g, "Total Leaves", Font, new Point(18, 134), Theme.Muted);
            TextRenderer.DrawText(g, working.ToString(), big, new Point(216, 94), Color.BlueViolet);
            TextRenderer.DrawText(g, "Working Days", Font, new Point(218, 134), Theme.Muted);
        }

        private void Center(Graphics g, string text, RectangleF area, Color color) =>
            TextRenderer.DrawText(g, text, Font, Rectangle.Round(area), color,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);

        private void lblName_Click(object sender, EventArgs e)
        {

        }

        private void lblName_Click_1(object sender, EventArgs e)
        {

        }
    }
}
