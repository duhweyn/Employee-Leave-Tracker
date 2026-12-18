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

        private void segToggle_SelectedIndexChanged(object? sender, EventArgs e)
        {
            bars = segToggle.SelectedIndex == 1;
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
            var nameColumn = new DataGridViewTextBoxColumn { HeaderText = "Employees", Width = 170, Frozen = true, SortMode = DataGridViewColumnSortMode.NotSortable };
            nameColumn.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleLeft;
            nameColumn.HeaderCell.Style.Padding = new Padding(12, 0, 0, 0);
            nameColumn.DefaultCellStyle.Padding = new Padding(12, 0, 0, 0);
            grid.Columns.Add(nameColumn);

            for (DateTime d = month; d.Month == month.Month; d = d.AddDays(1))
            {
                var column = new DataGridViewTextBoxColumn { HeaderText = $"{d:ddd}\n{d.Day}", Width = 48, Tag = d, SortMode = DataGridViewColumnSortMode.NotSortable };
                column.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
                if (d == DateTime.Today)
                {
                    column.HeaderCell.Style.BackColor = Theme.Primary;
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

            UpdateSummary();
            chart.Invalidate();
        }

        // Fills the designer labels (stat cards, away list, chart subtitle).
        private void UpdateSummary()
        {
            int elapsed = 0;
            for (DateTime d = month; d.Month == month.Month && d <= DateTime.Today; d = d.AddDays(1)) elapsed++;

            int possible = elapsed * employees.Count;
            lblTotalValue.Text = employees.Count.ToString();
            lblAttendanceValue.Text = possible == 0 ? "—" : $"{100 * (1 - Count(true).Values.Sum() / possible):0.#}%";

            var away = employees.Where(x => LeaveOn(x.Id, DateTime.Today) != null).Select(x => x.Name).ToList();
            lblAway.Text = "Away today: " + (away.Count == 0 ? "No one" : string.Join(", ", away));

            lblChartSubtitle.Text = $"Leave days · {month:MMMM yyyy}: {Count(false).Values.Sum()} total";
        }

        private LeaveRequest? LeaveOn(int employeeId, DateTime day) => requests.FirstOrDefault(r =>
            r.EmployeeId == employeeId && r.StartDate.Date <= day && r.EndDate.Date >= day);

        private void PaintCell(object? sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 1 || e.Graphics == null) return;
            if (grid.Columns[e.ColumnIndex].Tag is not DateTime day || grid.Rows[e.RowIndex].Tag is not Employee employee) return;

            Rectangle cell = e.CellBounds;
            bool weekend = day.DayOfWeek is DayOfWeek.Saturday or DayOfWeek.Sunday;
            Color backColor = day == DateTime.Today || weekend ? Theme.PrimarySoft
                : day < DateTime.Today ? Theme.HeaderBack
                : Color.White;
            using (var back = new SolidBrush(backColor))
                e.Graphics.FillRectangle(back, cell);

            if (LeaveOn(employee.Id, day) is LeaveRequest leave)
            {
                var chip = new Rectangle(cell.X + 3, cell.Y + 7, cell.Width - 7, cell.Height - 15);
                var oldMode = e.Graphics.SmoothingMode;
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using (var path = Theme.RoundRect(chip, 5))
                using (var fill = new SolidBrush(RequestLeaveForm.TypeColor(leave.LeaveType)))
                    e.Graphics.FillPath(fill, path);
                e.Graphics.SmoothingMode = oldMode;

                string text = leave.LeaveType switch { "Vacation" => "Vac", "Sick" => "Sick", "Unpaid" => "Unp", "Half Day" => "Half", _ => "Oth" };
                using var chipFont = new Font("Segoe UI Semibold", 8.5F);
                TextRenderer.DrawText(e.Graphics, text, chipFont, chip, Color.White,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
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
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            int x = 0;
            foreach (string type in types)
            {
                using var fill = new SolidBrush(RequestLeaveForm.TypeColor(type));
                using (var path = Theme.RoundRect(new RectangleF(x, 7, 13, 13), 3))
                    e.Graphics.FillPath(fill, path);
                TextRenderer.DrawText(e.Graphics, type, Font, new Point(x + 18, 4), Theme.Text);
                x += 110;
            }
        }

        // Title, subtitle and the Donut/Bar toggle are designer controls; only the graphic is painted here.
        private void DrawChart(object? sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            var used = Count(false).Where(p => p.Value > 0).ToList();
            double total = used.Sum(p => p.Value);

            const int top = 68;
            const int left = 20;

            if (total == 0)
            {
                TextRenderer.DrawText(g, "No leaves this month.", Font, new Point(left, top + 8), Theme.Muted);
                return;
            }

            int size = Math.Max(40, Math.Min(chart.Height - top - 12, 140));
            float angle = -90;
            int i = 0;
            double max = used.Max(p => p.Value);
            int legendX = left + Math.Max(size, used.Count * 40) + 30;

            foreach (var pair in used)
            {
                using var fill = new SolidBrush(RequestLeaveForm.TypeColor(pair.Key));
                if (bars)
                {
                    float height = (float)(pair.Value / max) * (size - 10);
                    g.FillRectangle(fill, left + i * 40, top + size - height, 30, height);
                }
                else
                {
                    float sweep = (float)(pair.Value / total) * 360;
                    g.FillPie(fill, left, top, size, size, angle, sweep);
                    angle += sweep;
                }
                int y = top + i * 24;
                g.FillEllipse(fill, legendX, y + 4, 11, 11);
                TextRenderer.DrawText(g, $"{pair.Key}: {pair.Value}", Font, new Point(legendX + 18, y), Theme.Text);
                i++;
            }

            if (!bars)
            {
                int hole = (int)(size * 0.62);
                var holeRect = new Rectangle(left + (size - hole) / 2, top + (size - hole) / 2, hole, hole);
                using (var holeBrush = new SolidBrush(chart.BackColor))
                    g.FillEllipse(holeBrush, holeRect);
                using var center = new Font("Segoe UI", 10F, FontStyle.Bold);
                TextRenderer.DrawText(g, $"{total}\ndays", center, holeRect, Theme.Text,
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
