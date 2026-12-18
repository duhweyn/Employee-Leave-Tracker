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

            // Keep the window inside the screen. The size is in 96-dpi design units,
            // so convert the screen height before comparing.
            float scale = DeviceDpi / 96f;
            int maxHeight = (int)((Screen.PrimaryScreen!.WorkingArea.Height - 60) / scale);
            ClientSize = new Size(800, Math.Min(520, maxHeight));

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
            lblCalMonth.Text = lblMonth.Text;
            history.Items.Clear();
            foreach (LeaveRequest r in Mine.OrderByDescending(r => r.StartDate))
            {
                history.Items.Add(new ListViewItem(new[]
                {
                    r.LeaveType, r.StartDate.ToString("MMM dd, yyyy"), r.EndDate.ToString("MMM dd, yyyy"), r.Units.ToString()
                })
                { Tag = r });
            }
            UpdateSummary();
            calendar.Invalidate();
            legendPanel.Invalidate();
        }

        // Leave units per type for the shown month (used by the legend and the total).
        private Dictionary<string, double> counts = new Dictionary<string, double>();

        private void UpdateSummary()
        {
            counts = logic.GetLeaveTypes().ToDictionary(t => t, t => 0.0);
            double total = 0;
            double working = 0;

            for (DateTime d = month; d.Month == month.Month; d = d.AddDays(1))
            {
                // weekdays from today to the end of the month, minus the days this employee is on leave
                bool workday = d >= DateTime.Today && d.DayOfWeek != DayOfWeek.Saturday && d.DayOfWeek != DayOfWeek.Sunday;
                if (workday) working++;

                if (LeaveOn(d) is LeaveRequest leave)
                {
                    double units = leave.LeaveType == "Half Day" ? 0.5 : 1;
                    counts[leave.LeaveType] = counts.GetValueOrDefault(leave.LeaveType) + units;
                    total += units;
                    if (workday) working -= units;
                }
            }

            lblTotalValue.Text = total.ToString();
            lblWorkingValue.Text = working.ToString();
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

        // The calendar card holds the month title and arrows (designer controls); the day grid is painted below them.
        private void DrawCalendar(object? sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            const int headerHeight = 52, pad = 12;
            float w = (calendar.Width - pad * 2) / 7f;
            float h = (calendar.Height - headerHeight - pad) / 7f;
            string[] days = { "Mon", "Tue", "Wed", "Thu", "Fri", "Sat", "Sun" };
            for (int i = 0; i < 7; i++) Center(g, days[i], new RectangleF(pad + i * w, headerHeight, w, h), Theme.Muted);

            // start on the Monday on or before the 1st
            DateTime day = month.AddDays(-(((int)month.DayOfWeek + 6) % 7));
            float size = Math.Min(w, h) - 6;

            for (int i = 0; i < 42; i++, day = day.AddDays(1))
            {
                var cell = new RectangleF(pad + i % 7 * w, headerHeight + (i / 7 + 1) * h, w, h);
                var circle = new RectangleF(cell.X + (w - size) / 2, cell.Y + (h - size) / 2, size, size);
                bool inMonth = day.Month == month.Month;
                Color text = inMonth ? Theme.Text : Theme.DisabledText;

                if (inMonth && LeaveOn(day) is LeaveRequest leave)
                {
                    using var fill = new SolidBrush(RequestLeaveForm.TypeColor(leave.LeaveType));
                    g.FillEllipse(fill, circle);
                    text = Color.White;
                }
                else if (day == DateTime.Today)
                {
                    using var soft = new SolidBrush(Theme.PrimarySoft);
                    g.FillEllipse(soft, circle);
                    text = Theme.Primary;
                }
                Center(g, day.Day.ToString(), cell, text);
            }
        }

        // Leave types and their counts, two columns; the totals underneath are designer labels.
        private void DrawLegend(object? sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            int i = 0;
            foreach (string type in logic.GetLeaveTypes())
            {
                int x = 6 + i % 2 * 226, y = 2 + i / 2 * 24;
                using var fill = new SolidBrush(RequestLeaveForm.TypeColor(type));
                using (var path = Theme.RoundRect(new RectangleF(x, y + 3, 14, 14), 3))
                    g.FillPath(fill, path);
                TextRenderer.DrawText(g, type, Font, new Point(x + 22, y), Theme.Text);
                TextRenderer.DrawText(g, counts.GetValueOrDefault(type).ToString(), Font, new Point(x + 140, y), Theme.Text);
                i++;
            }
        }

        private void Center(Graphics g, string text, RectangleF area, Color color) =>
            TextRenderer.DrawText(g, text, Font, Rectangle.Round(area), color,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
    }
}
