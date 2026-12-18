using System.Drawing.Drawing2D;
using LeaveTrackerBusinessLogic;
using LeaveTrackerData;

namespace LeaveTrackerUI
{
    // Team dashboard: month table, attendance cards and leave statistics chart.
    public partial class DashboardPanel : UserControl
    {
        private readonly string[] types = new LeaveLogic().GetLeaveTypes();
        private List<Employee> employees = new List<Employee>();
        private List<LeaveRequest> requests = new List<LeaveRequest>();
        private DateTime month = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
        private bool bars = false;

        public DashboardPanel()
        {
            InitializeComponent();
        }

        // Raised by the buttons and the employee column. Hook them up in MainForm's designer.
        public event EventHandler? EmployeesClicked;
        public event EventHandler? AddLeaveClicked;
        public event EventHandler<EmployeeEventArgs>? EmployeeOpened;

        private void btnPrev_Click(object? sender, EventArgs e) => ChangeMonth(-1);
        private void btnNext_Click(object? sender, EventArgs e) => ChangeMonth(1);
        private void btnEmployees_Click(object? sender, EventArgs e) => EmployeesClicked?.Invoke(this, EventArgs.Empty);
        private void btnAddLeave_Click(object? sender, EventArgs e) => AddLeaveClicked?.Invoke(this, EventArgs.Empty);

        private void btnToggle_Click(object? sender, EventArgs e)
        {
            bars = !bars;
            chart.Invalidate();
        }

        private void chart_Resize(object? sender, EventArgs e) => chart.Invalidate();

        private void grid_SelectionChanged(object? sender, EventArgs e) => grid.ClearSelection();

        private void grid_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.ColumnIndex == 0 && grid.Rows[e.RowIndex].Tag is Employee employee)
                EmployeeOpened?.Invoke(this, new EmployeeEventArgs(employee));
        }

        public void ShowData(List<Employee> employees, List<LeaveRequest> requests)
        {
            this.employees = employees.OrderBy(x => x.Name).ToList();
            this.requests = requests;
            Rebuild();
        }

        private void ChangeMonth(int months)
        {
            month = month.AddMonths(months);
            Rebuild();
        }

        private void Rebuild()
        {
            lblMonth.Text = month.ToString("MMMM yyyy");
            grid.Columns.Clear();
            grid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Employees", Width = 170, Frozen = true, SortMode = DataGridViewColumnSortMode.NotSortable });

            for (DateTime d = month; d.Month == month.Month; d = d.AddDays(1))
            {
                var column = new DataGridViewTextBoxColumn { HeaderText = $"{d:ddd}\n{d.Day}", Width = 48, Tag = d, SortMode = DataGridViewColumnSortMode.NotSortable };
                column.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
                if (d == DateTime.Today)
                {
                    column.HeaderCell.Style.BackColor = Color.BlueViolet;
                    column.HeaderCell.Style.ForeColor = Color.White;
                }
                grid.Columns.Add(column);
            }

            foreach (Employee employee in employees)
            {
                int row = grid.Rows.Add(employee.Name);
                grid.Rows[row].Tag = employee;
                grid.Rows[row].Height = 36;
            }

            // scroll so that today is visible
            if (grid.Rows.Count > 0 && month.Month == DateTime.Today.Month && month.Year == DateTime.Today.Year && DateTime.Today.Day > 2)
                try { grid.FirstDisplayedScrollingColumnIndex = DateTime.Today.Day - 1; }
                catch (InvalidOperationException) { }   // window not laid out yet

            cards.Invalidate();
            chart.Invalidate();
        }

        private LeaveRequest? LeaveOn(int employeeId, DateTime day) => requests.FirstOrDefault(r =>
            r.EmployeeId == employeeId && r.StartDate.Date <= day && r.EndDate.Date >= day);

        private void PaintCell(object? sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 1 || e.Graphics == null) return;
            if (grid.Columns[e.ColumnIndex].Tag is not DateTime day || grid.Rows[e.RowIndex].Tag is not Employee employee) return;

            Rectangle cell = e.CellBounds;
            bool weekend = day.DayOfWeek is DayOfWeek.Saturday or DayOfWeek.Sunday;
            using (Brush back = day < DateTime.Today
                ? new HatchBrush(HatchStyle.Percent10, Color.Silver, Color.White)
                : new SolidBrush(day == DateTime.Today || weekend ? Theme.PrimarySoft : Color.White))
                e.Graphics.FillRectangle(back, cell);

            if (LeaveOn(employee.Id, day) is LeaveRequest leave)
            {
                var chip = new Rectangle(cell.X + 3, cell.Y + 6, cell.Width - 7, cell.Height - 13);
                using var fill = new SolidBrush(RequestLeaveForm.TypeColor(leave.LeaveType));
                e.Graphics.FillRectangle(fill, chip);
                string text = leave.LeaveType switch { "Vacation" => "Vac", "Sick" => "Sick", "Unpaid" => "Unp", "Half Day" => "Half", _ => "Oth" };
                TextRenderer.DrawText(e.Graphics, text, Font, chip, Color.White,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            }
            e.Paint(cell, DataGridViewPaintParts.Border);
            e.Handled = true;
        }

        // Leave units per type for the shown month, optionally only up to today
        private Dictionary<string, double> Count(bool toDateOnly)
        {
            var counts = types.ToDictionary(t => t, t => 0.0);
            foreach (Employee employee in employees)
                for (DateTime d = month; d.Month == month.Month; d = d.AddDays(1))
                {
                    if (toDateOnly && d > DateTime.Today) break;
                    if (LeaveOn(employee.Id, d) is LeaveRequest leave)
                        counts[leave.LeaveType] = counts.GetValueOrDefault(leave.LeaveType) + (leave.LeaveType == "Half Day" ? 0.5 : 1);
                }
            return counts;
        }

        private void DrawLegend(object? sender, PaintEventArgs e)
        {
            int x = 0;
            foreach (string type in types)
            {
                using var fill = new SolidBrush(RequestLeaveForm.TypeColor(type));
                e.Graphics.FillRectangle(fill, x, 7, 13, 13);
                TextRenderer.DrawText(e.Graphics, type, Font, new Point(x + 18, 4), Theme.Muted);
                x += 110;
            }
        }

        private void DrawCards(object? sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            int elapsed = 0;
            for (DateTime d = month; d.Month == month.Month && d <= DateTime.Today; d = d.AddDays(1)) elapsed++;

            int possible = elapsed * employees.Count;
            string attendance = possible == 0 ? "—" : $"{100 * (1 - Count(true).Values.Sum() / possible):0.#}%";
            var away = employees.Where(x => LeaveOn(x.Id, DateTime.Today) != null).Select(x => x.Name).ToList();

            g.FillRectangle(Brushes.White, 0, 0, 180, 120);
            g.FillRectangle(Brushes.White, 190, 0, 180, 120);
            using var big = new Font("Segoe UI", 22F, FontStyle.Bold);
            TextRenderer.DrawText(g, employees.Count.ToString(), big, new Point(14, 24), Theme.Text);
            TextRenderer.DrawText(g, "Total Employees", Font, new Point(16, 80), Theme.Muted);
            TextRenderer.DrawText(g, attendance, big, new Point(204, 24), Theme.Text);
            TextRenderer.DrawText(g, "Monthly Attendance", Font, new Point(206, 80), Theme.Muted);

            string names = away.Count == 0 ? "No one" : string.Join(", ", away);
            TextRenderer.DrawText(g, "Away today: " + names, Font, new Rectangle(0, 130, 370, 70), Theme.Text,
                TextFormatFlags.WordBreak | TextFormatFlags.EndEllipsis);
        }

        private void DrawChart(object? sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            var used = Count(false).Where(p => p.Value > 0).ToList();
            double total = used.Sum(p => p.Value);

            using var title = new Font("Segoe UI", 12F, FontStyle.Bold);
            TextRenderer.DrawText(g, "Leave Statistics", title, new Point(12, 8), Theme.Text);
            TextRenderer.DrawText(g, $"Leave days · {month:MMMM yyyy}: {total} total", Font, new Point(12, 32), Theme.Muted);

            if (total == 0)
            {
                TextRenderer.DrawText(g, "No leaves this month.", Font, new Point(12, 100), Theme.Muted);
                return;
            }

            float angle = -90;
            int i = 0;
            double max = used.Max(p => p.Value);
            foreach (var pair in used)
            {
                using var fill = new SolidBrush(RequestLeaveForm.TypeColor(pair.Key));
                if (bars)
                {
                    float height = (float)(pair.Value / max) * 120;
                    g.FillRectangle(fill, 20 + i * 36, 185 - height, 26, height);
                }
                else
                {
                    float sweep = (float)(pair.Value / total) * 360;
                    g.FillPie(fill, 20, 62, 135, 135, angle, sweep);
                    angle += sweep;
                }
                int y = 66 + i * 24;
                g.FillEllipse(fill, 220, y + 4, 11, 11);
                TextRenderer.DrawText(g, $"{pair.Key}: {pair.Value}", Font, new Point(238, y), Theme.Text);
                i++;
            }

            if (!bars)
            {
                g.FillEllipse(Brushes.White, 45, 87, 85, 85);   // donut hole
                TextRenderer.DrawText(g, $"{total}\ndays", title, new Rectangle(45, 87, 85, 85), Theme.Text,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            }
        }
    }

    public class EmployeeEventArgs : EventArgs
    {
        public Employee Employee { get; }

        public EmployeeEventArgs(Employee employee)
        {
            Employee = employee;
        }
    }
}
