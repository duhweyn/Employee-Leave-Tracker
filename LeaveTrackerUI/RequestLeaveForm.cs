using System.Drawing.Drawing2D;
using LeaveTrackerBusinessLogic;
using LeaveTrackerData;

namespace LeaveTrackerUI
{
    public class RequestLeaveForm : Form
    {
        private readonly ComboBox cboEmployee = new ComboBox
        {
            Width = 316, DropDownStyle = ComboBoxStyle.DropDown,
            AutoCompleteMode = AutoCompleteMode.SuggestAppend, AutoCompleteSource = AutoCompleteSource.ListItems
        };
        private readonly ComboBox cboType = new ComboBox
        {
            Width = 370, DropDownStyle = ComboBoxStyle.DropDownList,
            DrawMode = DrawMode.OwnerDrawFixed, ItemHeight = 30
        };
        private readonly DateTimePicker dtpStart = MakePicker();
        private readonly DateTimePicker dtpEnd = MakePicker();
        private readonly Label lblDuration = new Label { AutoSize = true, ForeColor = Theme.Muted };
        private readonly TextBox txtReason = new TextBox { Width = 370, Height = 60, Multiline = true };
        private readonly Panel avatar = new Panel { Size = new Size(44, 44), Margin = new Padding(0, 0, 8, 0) };
        private bool ended;

        public LeaveRequest Result { get; }

        public RequestLeaveForm(List<Employee> employees, List<LeaveRequest> requests,
            LeaveRequest? existing = null, int employeeId = 0)
        {
            var logic = new LeaveLogic();
            Result = existing ?? new LeaveRequest();

            Text = existing == null ? "Request Leave" : "Edit Leave";
            ClientSize = new Size(410, 480);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = MinimizeBox = false;
            StartPosition = FormStartPosition.CenterParent;
            BackColor = Theme.Window;
            Font = new Font("Segoe UI", 10F);

            cboEmployee.DisplayMember = "Name";
            cboEmployee.Items.AddRange(employees.OrderBy(e => e.Name).ToArray());
            cboType.Items.AddRange(logic.GetLeaveTypes());

            var employeeRow = Row(avatar, cboEmployee);
            cboEmployee.Margin = new Padding(0, 9, 0, 0);
            var dates = Row(Column("START DATE *", dtpStart), Column("END DATE *", dtpEnd));

            var save = new Button { Text = "Save Leave", Size = new Size(370, 38), FlatStyle = FlatStyle.Flat, BackColor = Theme.Primary, ForeColor = Color.White, Margin = new Padding(0, 14, 0, 0) };

            var layout = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.TopDown, WrapContents = false, Padding = new Padding(20) };
            layout.Controls.AddRange(new Control[]
            {
                Caption("EMPLOYEE *"), employeeRow,
                new Label { Text = "Type a name to search", AutoSize = true, ForeColor = Theme.Muted },
                Caption("LEAVE TYPE *"), cboType,
                dates, lblDuration,
                Caption("REASON (optional)"), txtReason,
                save
            });
            Controls.Add(layout);

            avatar.Paint += DrawAvatar;
            cboEmployee.SelectedIndexChanged += (s, e) => avatar.Invalidate();
            cboEmployee.TextChanged += (s, e) => avatar.Invalidate();
            cboType.DrawItem += DrawType;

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
            cboEmployee.SelectedItem = employees.FirstOrDefault(e => e.Id == employeeId);

            dtpStart.ValueChanged += (s, e) =>
            {
                DateTime min = dtpStart.Value.Date;
                dtpEnd.MinDate = min < DateTime.Today ? DateTime.Today : min;
                UpdateDuration();
            };
            dtpEnd.ValueChanged += (s, e) => UpdateDuration();
            cboType.SelectedIndexChanged += (s, e) => UpdateDuration();
            UpdateDuration();

            save.Click += (s, e) =>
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
            };
        }

        private bool IsHalfDay => cboType.Text == "Half Day";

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
            using var brush = new LinearGradientBrush(area, Color.BlueViolet, Color.HotPink, 45f);
            e.Graphics.FillEllipse(brush, area);
            TextRenderer.DrawText(e.Graphics, name == "" ? "?" : name[..1].ToUpper(), Font, area, Color.White,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        }

        private static DateTimePicker MakePicker() => new DateTimePicker
        {
            Width = 180, Format = DateTimePickerFormat.Custom, CustomFormat = "dd'/'MMM'/'yyyy"
        };

        private static Label Caption(string text) => new Label
        {
            Text = text, AutoSize = true, ForeColor = Theme.Muted, Margin = new Padding(0, 10, 0, 4)
        };

        private static FlowLayoutPanel Row(params Control[] controls)
        {
            var row = new FlowLayoutPanel { AutoSize = true, WrapContents = false, Margin = Padding.Empty };
            row.Controls.AddRange(controls);
            return row;
        }

        private static FlowLayoutPanel Column(string caption, Control control)
        {
            var column = Row(Caption(caption), control);
            column.FlowDirection = FlowDirection.TopDown;
            column.Margin = new Padding(0, 0, 10, 0);
            return column;
        }
    }
}
