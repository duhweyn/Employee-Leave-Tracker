using System.Drawing.Drawing2D;
using LeaveTrackerBusinessLogic;
using LeaveTrackerData;

namespace LeaveTrackerUI
{
    // One employee: month calendar, leave counts and leave history.
    public class EmployeeDetailsForm : Form
    {
        private readonly Employee employee;
        private readonly List<LeaveRequest> requests;
        private readonly Action changed;
        private readonly LeaveLogic logic = new LeaveLogic();
        private DateTime month = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);

        private readonly Label lblMonth = new Label { Size = new Size(320, 32), TextAlign = ContentAlignment.MiddleCenter, Font = new Font("Segoe UI", 13F, FontStyle.Bold) };
        private readonly Panel calendar = new Panel { Size = new Size(420, 300), BackColor = Color.White };
        private readonly Panel summary = new Panel { Size = new Size(420, 170), BackColor = Color.White };
        private readonly ListView history = new ListView { Size = new Size(420, 140), View = View.Details, FullRowSelect = true, MultiSelect = false, HideSelection = false };

        public EmployeeDetailsForm(Employee employee, List<LeaveRequest> requests, Action changed)
        {
            this.employee = employee;
            this.requests = requests;
            this.changed = changed;

            Text = employee.Name;
            ClientSize = new Size(470, Math.Min(780, Screen.PrimaryScreen!.WorkingArea.Height - 60));
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Theme.Window;
            Font = new Font("Segoe UI", 10F);

            history.Columns.Add("Type", 90);
            history.Columns.Add("Start", 110);
            history.Columns.Add("End", 110);
            history.Columns.Add("Days", 80);

            var name = new Label { Text = employee.Name, Size = new Size(230, 32), AutoEllipsis = true, TextAlign = ContentAlignment.MiddleLeft, Font = new Font("Segoe UI", 12F, FontStyle.Bold) };
            var layout = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.TopDown, WrapContents = false, AutoScroll = true, Padding = new Padding(14) };
            layout.Controls.AddRange(new Control[]
            {
                Row(MakeButton("←", 50, Close), name, MakeButton("Add Leave", 110, () => OpenLeave(null))),
                Row(MakeButton("<", 40, () => ChangeMonth(-1)), lblMonth, MakeButton(">", 40, () => ChangeMonth(1))),
                calendar, summary, history,
                Row(MakeButton("Edit Leave", 110, EditSelected), MakeButton("Delete Leave", 110, DeleteSelected))
            });
            Controls.Add(layout);

            calendar.Paint += DrawCalendar;
            summary.Paint += DrawSummary;
            history.DoubleClick += (s, e) => EditSelected();
            RefreshAll();
        }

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
                }) { Tag = r });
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

        private static Button MakeButton(string text, int width, Action onClick)
        {
            var button = new Button { Text = text, Size = new Size(width, 32), FlatStyle = FlatStyle.Flat, BackColor = Theme.PrimarySoft, ForeColor = Theme.Primary };
            button.Click += (s, e) => onClick();
            return button;
        }

        private static FlowLayoutPanel Row(params Control[] controls)
        {
            var row = new FlowLayoutPanel { AutoSize = true, WrapContents = false, Margin = Padding.Empty };
            row.Controls.AddRange(controls);
            return row;
        }
    }
}
