namespace LeaveTrackerUI
{
    partial class EmployeeDetailsForm
    {
        private System.ComponentModel.IContainer? components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            pnlContent = new Panel();
            lblName = new Label();
            btnAddLeave = new Button();
            btnPrevMonth = new Button();
            lblMonth = new Label();
            btnNextMonth = new Button();
            calendar = new Panel();
            summary = new Panel();
            history = new ListView();
            colType = new ColumnHeader();
            colStart = new ColumnHeader();
            colEnd = new ColumnHeader();
            colDays = new ColumnHeader();
            btnEdit = new Button();
            btnDelete = new Button();
            pnlContent.SuspendLayout();
            SuspendLayout();
            // 
            // pnlContent
            // 
            pnlContent.AutoScroll = true;
            pnlContent.AutoScrollMargin = new Size(14, 14);
            pnlContent.Controls.Add(lblName);
            pnlContent.Controls.Add(btnAddLeave);
            pnlContent.Controls.Add(btnPrevMonth);
            pnlContent.Controls.Add(lblMonth);
            pnlContent.Controls.Add(btnNextMonth);
            pnlContent.Controls.Add(calendar);
            pnlContent.Controls.Add(summary);
            pnlContent.Controls.Add(history);
            pnlContent.Controls.Add(btnEdit);
            pnlContent.Controls.Add(btnDelete);
            pnlContent.Dock = DockStyle.Fill;
            pnlContent.Location = new Point(0, 0);
            pnlContent.Name = "pnlContent";
            pnlContent.Size = new Size(470, 780);
            pnlContent.TabIndex = 0;
            // 
            // lblName
            // 
            lblName.AutoEllipsis = true;
            lblName.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblName.Location = new Point(21, 19);
            lblName.Name = "lblName";
            lblName.Size = new Size(312, 32);
            lblName.TabIndex = 1;
            lblName.Text = "Employee Name";
            lblName.TextAlign = ContentAlignment.MiddleLeft;
            lblName.Click += lblName_Click_1;
            // 
            // btnAddLeave
            // 
            btnAddLeave.BackColor = Color.FromArgb(238, 240, 255);
            btnAddLeave.FlatStyle = FlatStyle.Flat;
            btnAddLeave.ForeColor = Color.FromArgb(79, 70, 229);
            btnAddLeave.Location = new Point(339, 19);
            btnAddLeave.Name = "btnAddLeave";
            btnAddLeave.Size = new Size(110, 32);
            btnAddLeave.TabIndex = 2;
            btnAddLeave.Text = "Add Leave";
            btnAddLeave.UseVisualStyleBackColor = false;
            btnAddLeave.Click += btnAddLeave_Click;
            // 
            // btnPrevMonth
            // 
            btnPrevMonth.BackColor = Color.FromArgb(238, 240, 255);
            btnPrevMonth.FlatStyle = FlatStyle.Flat;
            btnPrevMonth.ForeColor = Color.FromArgb(79, 70, 229);
            btnPrevMonth.Location = new Point(21, 56);
            btnPrevMonth.Name = "btnPrevMonth";
            btnPrevMonth.Size = new Size(40, 32);
            btnPrevMonth.TabIndex = 3;
            btnPrevMonth.Text = "<";
            btnPrevMonth.UseVisualStyleBackColor = false;
            btnPrevMonth.Click += btnPrevMonth_Click;
            // 
            // lblMonth
            // 
            lblMonth.Font = new Font("Segoe UI", 12.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblMonth.Location = new Point(67, 56);
            lblMonth.Name = "lblMonth";
            lblMonth.Size = new Size(336, 32);
            lblMonth.TabIndex = 4;
            lblMonth.Text = "January 2026";
            lblMonth.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnNextMonth
            // 
            btnNextMonth.BackColor = Color.FromArgb(238, 240, 255);
            btnNextMonth.FlatStyle = FlatStyle.Flat;
            btnNextMonth.ForeColor = Color.FromArgb(79, 70, 229);
            btnNextMonth.Location = new Point(409, 56);
            btnNextMonth.Name = "btnNextMonth";
            btnNextMonth.Size = new Size(40, 32);
            btnNextMonth.TabIndex = 5;
            btnNextMonth.Text = ">";
            btnNextMonth.UseVisualStyleBackColor = false;
            btnNextMonth.Click += btnNextMonth_Click;
            // 
            // calendar
            // 
            calendar.BackColor = Color.White;
            calendar.Location = new Point(21, 93);
            calendar.Name = "calendar";
            calendar.Size = new Size(428, 300);
            calendar.TabIndex = 6;
            calendar.Paint += DrawCalendar;
            // 
            // summary
            // 
            summary.BackColor = Color.White;
            summary.Location = new Point(21, 399);
            summary.Name = "summary";
            summary.Size = new Size(428, 170);
            summary.TabIndex = 7;
            summary.Paint += DrawSummary;
            // 
            // history
            // 
            history.Columns.AddRange(new ColumnHeader[] { colType, colStart, colEnd, colDays });
            history.FullRowSelect = true;
            history.Location = new Point(21, 575);
            history.MultiSelect = false;
            history.Name = "history";
            history.Size = new Size(428, 140);
            history.TabIndex = 8;
            history.UseCompatibleStateImageBehavior = false;
            history.View = View.Details;
            history.DoubleClick += history_DoubleClick;
            // 
            // colType
            // 
            colType.Text = "Type";
            colType.Width = 90;
            // 
            // colStart
            // 
            colStart.Text = "Start";
            colStart.Width = 110;
            // 
            // colEnd
            // 
            colEnd.Text = "End";
            colEnd.Width = 110;
            // 
            // colDays
            // 
            colDays.Text = "Days";
            colDays.Width = 80;
            // 
            // btnEdit
            // 
            btnEdit.BackColor = Color.FromArgb(238, 240, 255);
            btnEdit.FlatStyle = FlatStyle.Flat;
            btnEdit.ForeColor = Color.FromArgb(79, 70, 229);
            btnEdit.Location = new Point(21, 721);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new Size(110, 32);
            btnEdit.TabIndex = 9;
            btnEdit.Text = "Edit Leave";
            btnEdit.UseVisualStyleBackColor = false;
            btnEdit.Click += btnEdit_Click;
            // 
            // btnDelete
            // 
            btnDelete.BackColor = Color.FromArgb(238, 240, 255);
            btnDelete.FlatStyle = FlatStyle.Flat;
            btnDelete.ForeColor = Color.FromArgb(79, 70, 229);
            btnDelete.Location = new Point(137, 721);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(110, 32);
            btnDelete.TabIndex = 10;
            btnDelete.Text = "Delete Leave";
            btnDelete.UseVisualStyleBackColor = false;
            btnDelete.Click += btnDelete_Click;
            // 
            // EmployeeDetailsForm
            // 
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.FromArgb(244, 245, 249);
            ClientSize = new Size(470, 780);
            Controls.Add(pnlContent);
            Font = new Font("Segoe UI", 10F);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "EmployeeDetailsForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Employee";
            pnlContent.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlContent;
        private Label lblName;
        private Button btnAddLeave;
        private Button btnPrevMonth;
        private Label lblMonth;
        private Button btnNextMonth;
        private Panel calendar;
        private Panel summary;
        private ListView history;
        private ColumnHeader colType;
        private ColumnHeader colStart;
        private ColumnHeader colEnd;
        private ColumnHeader colDays;
        private Button btnEdit;
        private Button btnDelete;
    }
}
