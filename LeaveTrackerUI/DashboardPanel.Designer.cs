namespace LeaveTrackerUI
{
    partial class DashboardPanel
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

        #region Component Designer generated code

        private void InitializeComponent()
        {
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            layout = new TableLayoutPanel();
            pnlBar = new Panel();
            btnPrev = new ModernButton();
            lblMonth = new Label();
            btnNext = new ModernButton();
            btnEmployees = new ModernButton();
            btnAddLeave = new ModernButton();
            gridCard = new CardPanel();
            grid = new DataGridView();
            legend = new Panel();
            cardsLayout = new TableLayoutPanel();
            cardTotal = new CardPanel();
            lblTotalCaption = new Label();
            lblTotalValue = new Label();
            cardAttendance = new CardPanel();
            lblAttendanceCaption = new Label();
            lblAttendanceValue = new Label();
            lblAway = new Label();
            chart = new CardPanel();
            lblChartTitle = new Label();
            lblChartSubtitle = new Label();
            segToggle = new SegmentedControl();
            layout.SuspendLayout();
            pnlBar.SuspendLayout();
            gridCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)grid).BeginInit();
            cardsLayout.SuspendLayout();
            cardTotal.SuspendLayout();
            cardAttendance.SuspendLayout();
            chart.SuspendLayout();
            SuspendLayout();
            // 
            // layout
            // 
            layout.ColumnCount = 2;
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 380F));
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            layout.Controls.Add(pnlBar, 0, 0);
            layout.Controls.Add(gridCard, 0, 1);
            layout.Controls.Add(legend, 0, 2);
            layout.Controls.Add(cardsLayout, 0, 3);
            layout.Controls.Add(chart, 1, 3);
            layout.Dock = DockStyle.Fill;
            layout.Location = new Point(16, 8);
            layout.Name = "layout";
            layout.RowCount = 4;
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 28F));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 210F));
            layout.Size = new Size(1068, 604);
            layout.TabIndex = 0;
            // 
            // pnlBar
            // 
            layout.SetColumnSpan(pnlBar, 2);
            pnlBar.Controls.Add(btnPrev);
            pnlBar.Controls.Add(lblMonth);
            pnlBar.Controls.Add(btnNext);
            pnlBar.Controls.Add(btnEmployees);
            pnlBar.Controls.Add(btnAddLeave);
            pnlBar.Dock = DockStyle.Fill;
            pnlBar.Location = new Point(3, 3);
            pnlBar.Name = "pnlBar";
            pnlBar.Size = new Size(1062, 38);
            pnlBar.TabIndex = 0;
            // 
            // btnPrev
            // 
            btnPrev.Glyph = ButtonGlyph.ChevronLeft;
            btnPrev.Kind = ButtonKind.Secondary;
            btnPrev.Location = new Point(0, 2);
            btnPrev.Name = "btnPrev";
            btnPrev.Size = new Size(38, 34);
            btnPrev.TabIndex = 0;
            btnPrev.UseVisualStyleBackColor = true;
            btnPrev.Click += btnPrev_Click;
            // 
            // lblMonth
            // 
            lblMonth.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblMonth.ForeColor = Color.FromArgb(17, 24, 39);
            lblMonth.Location = new Point(44, 2);
            lblMonth.Name = "lblMonth";
            lblMonth.Size = new Size(190, 34);
            lblMonth.TabIndex = 1;
            lblMonth.Text = "January 2026";
            lblMonth.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnNext
            // 
            btnNext.Glyph = ButtonGlyph.ChevronRight;
            btnNext.Kind = ButtonKind.Secondary;
            btnNext.Location = new Point(240, 2);
            btnNext.Name = "btnNext";
            btnNext.Size = new Size(38, 34);
            btnNext.TabIndex = 2;
            btnNext.UseVisualStyleBackColor = true;
            btnNext.Click += btnNext_Click;
            // 
            // btnEmployees
            // 
            btnEmployees.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnEmployees.Glyph = ButtonGlyph.People;
            btnEmployees.Kind = ButtonKind.Secondary;
            btnEmployees.Location = new Point(801, 2);
            btnEmployees.Name = "btnEmployees";
            btnEmployees.Size = new Size(124, 34);
            btnEmployees.TabIndex = 3;
            btnEmployees.Text = "Employees";
            btnEmployees.UseVisualStyleBackColor = true;
            btnEmployees.Click += btnEmployees_Click;
            // 
            // btnAddLeave
            // 
            btnAddLeave.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnAddLeave.Glyph = ButtonGlyph.Plus;
            btnAddLeave.Location = new Point(932, 2);
            btnAddLeave.Name = "btnAddLeave";
            btnAddLeave.Size = new Size(130, 34);
            btnAddLeave.TabIndex = 4;
            btnAddLeave.Text = "Add Leave";
            btnAddLeave.UseVisualStyleBackColor = true;
            btnAddLeave.Click += btnAddLeave_Click;
            // 
            // gridCard
            // 
            layout.SetColumnSpan(gridCard, 2);
            gridCard.Controls.Add(grid);
            gridCard.Dock = DockStyle.Fill;
            gridCard.Location = new Point(3, 47);
            gridCard.Name = "gridCard";
            gridCard.Padding = new Padding(2);
            gridCard.Radius = 10;
            gridCard.Size = new Size(1062, 316);
            gridCard.TabIndex = 1;
            // 
            // grid
            // 
            grid.AllowUserToAddRows = false;
            grid.AllowUserToResizeColumns = false;
            grid.AllowUserToResizeRows = false;
            grid.BackgroundColor = Color.White;
            grid.BorderStyle = BorderStyle.None;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(248, 249, 252);
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            dataGridViewCellStyle1.ForeColor = Color.FromArgb(107, 114, 128);
            dataGridViewCellStyle1.SelectionBackColor = Color.FromArgb(248, 249, 252);
            dataGridViewCellStyle1.SelectionForeColor = Color.FromArgb(107, 114, 128);
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            grid.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            grid.ColumnHeadersHeight = 46;
            grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridViewCellStyle2.BackColor = Color.White;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9.5F);
            dataGridViewCellStyle2.ForeColor = Color.FromArgb(17, 24, 39);
            dataGridViewCellStyle2.SelectionBackColor = Color.White;
            dataGridViewCellStyle2.SelectionForeColor = Color.FromArgb(17, 24, 39);
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            grid.DefaultCellStyle = dataGridViewCellStyle2;
            grid.Dock = DockStyle.Fill;
            grid.EnableHeadersVisualStyles = false;
            grid.GridColor = Color.FromArgb(238, 240, 245);
            grid.Location = new Point(2, 2);
            grid.Name = "grid";
            grid.ReadOnly = true;
            grid.RowHeadersVisible = false;
            grid.Size = new Size(1058, 312);
            grid.TabIndex = 0;
            grid.CellClick += grid_CellClick;
            grid.CellPainting += PaintCell;
            grid.SelectionChanged += grid_SelectionChanged;
            // 
            // legend
            // 
            layout.SetColumnSpan(legend, 2);
            legend.Dock = DockStyle.Fill;
            legend.Location = new Point(3, 369);
            legend.Name = "legend";
            legend.Size = new Size(1062, 22);
            legend.TabIndex = 2;
            legend.Paint += DrawLegend;
            // 
            // cardsLayout
            // 
            cardsLayout.ColumnCount = 2;
            cardsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            cardsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            cardsLayout.Controls.Add(cardTotal, 0, 0);
            cardsLayout.Controls.Add(cardAttendance, 1, 0);
            cardsLayout.Controls.Add(lblAway, 0, 1);
            cardsLayout.Dock = DockStyle.Fill;
            cardsLayout.Location = new Point(3, 397);
            cardsLayout.Margin = new Padding(3, 3, 7, 3);
            cardsLayout.Name = "cardsLayout";
            cardsLayout.RowCount = 2;
            cardsLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 100F));
            cardsLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            cardsLayout.Size = new Size(370, 204);
            cardsLayout.TabIndex = 3;
            // 
            // cardTotal
            // 
            cardTotal.Controls.Add(lblTotalCaption);
            cardTotal.Controls.Add(lblTotalValue);
            cardTotal.Dock = DockStyle.Fill;
            cardTotal.Location = new Point(3, 3);
            cardTotal.Name = "cardTotal";
            cardTotal.Size = new Size(179, 94);
            cardTotal.TabIndex = 0;
            // 
            // lblTotalCaption
            // 
            lblTotalCaption.BackColor = Color.Transparent;
            lblTotalCaption.ForeColor = Color.FromArgb(107, 114, 128);
            lblTotalCaption.Location = new Point(16, 58);
            lblTotalCaption.Name = "lblTotalCaption";
            lblTotalCaption.Size = new Size(150, 20);
            lblTotalCaption.TabIndex = 1;
            lblTotalCaption.Text = "Total Employees";
            // 
            // lblTotalValue
            // 
            lblTotalValue.BackColor = Color.Transparent;
            lblTotalValue.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
            lblTotalValue.ForeColor = Color.FromArgb(17, 24, 39);
            lblTotalValue.Location = new Point(14, 12);
            lblTotalValue.Name = "lblTotalValue";
            lblTotalValue.Size = new Size(150, 42);
            lblTotalValue.TabIndex = 0;
            lblTotalValue.Text = "0";
            // 
            // cardAttendance
            // 
            cardAttendance.Controls.Add(lblAttendanceCaption);
            cardAttendance.Controls.Add(lblAttendanceValue);
            cardAttendance.Dock = DockStyle.Fill;
            cardAttendance.Location = new Point(188, 3);
            cardAttendance.Name = "cardAttendance";
            cardAttendance.Size = new Size(179, 94);
            cardAttendance.TabIndex = 1;
            // 
            // lblAttendanceCaption
            // 
            lblAttendanceCaption.BackColor = Color.Transparent;
            lblAttendanceCaption.ForeColor = Color.FromArgb(107, 114, 128);
            lblAttendanceCaption.Location = new Point(16, 58);
            lblAttendanceCaption.Name = "lblAttendanceCaption";
            lblAttendanceCaption.Size = new Size(150, 20);
            lblAttendanceCaption.TabIndex = 1;
            lblAttendanceCaption.Text = "Monthly Attendance";
            // 
            // lblAttendanceValue
            // 
            lblAttendanceValue.BackColor = Color.Transparent;
            lblAttendanceValue.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
            lblAttendanceValue.ForeColor = Color.FromArgb(17, 24, 39);
            lblAttendanceValue.Location = new Point(14, 12);
            lblAttendanceValue.Name = "lblAttendanceValue";
            lblAttendanceValue.Size = new Size(150, 42);
            lblAttendanceValue.TabIndex = 0;
            lblAttendanceValue.Text = "—";
            // 
            // lblAway
            // 
            cardsLayout.SetColumnSpan(lblAway, 2);
            lblAway.Dock = DockStyle.Fill;
            lblAway.ForeColor = Color.FromArgb(17, 24, 39);
            lblAway.Location = new Point(3, 100);
            lblAway.Name = "lblAway";
            lblAway.Padding = new Padding(4, 8, 4, 0);
            lblAway.Size = new Size(364, 104);
            lblAway.TabIndex = 2;
            lblAway.Text = "Away today: No one";
            // 
            // chart
            // 
            chart.BackColor = Color.White;
            chart.Controls.Add(lblChartTitle);
            chart.Controls.Add(lblChartSubtitle);
            chart.Controls.Add(segToggle);
            chart.Dock = DockStyle.Fill;
            chart.Location = new Point(383, 397);
            chart.Name = "chart";
            chart.Size = new Size(682, 204);
            chart.TabIndex = 4;
            chart.Paint += DrawChart;
            chart.Resize += chart_Resize;
            // 
            // lblChartTitle
            // 
            lblChartTitle.AutoSize = true;
            lblChartTitle.BackColor = Color.Transparent;
            lblChartTitle.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            lblChartTitle.ForeColor = Color.FromArgb(17, 24, 39);
            lblChartTitle.Location = new Point(16, 12);
            lblChartTitle.Name = "lblChartTitle";
            lblChartTitle.Size = new Size(125, 21);
            lblChartTitle.TabIndex = 0;
            lblChartTitle.Text = "Leave Statistics";
            // 
            // lblChartSubtitle
            // 
            lblChartSubtitle.BackColor = Color.Transparent;
            lblChartSubtitle.ForeColor = Color.FromArgb(107, 114, 128);
            lblChartSubtitle.Location = new Point(16, 36);
            lblChartSubtitle.Name = "lblChartSubtitle";
            lblChartSubtitle.Size = new Size(400, 20);
            lblChartSubtitle.TabIndex = 1;
            lblChartSubtitle.Text = "Leave days";
            // 
            // segToggle
            // 
            segToggle.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            segToggle.LeftText = "Donut";
            segToggle.Location = new Point(556, 12);
            segToggle.Name = "segToggle";
            segToggle.RightText = "Bar";
            segToggle.Size = new Size(110, 30);
            segToggle.TabIndex = 2;
            segToggle.SelectedIndexChanged += segToggle_SelectedIndexChanged;
            // 
            // DashboardPanel
            // 
            BackColor = Color.FromArgb(244, 245, 249);
            Controls.Add(layout);
            Font = new Font("Segoe UI", 9.5F);
            Name = "DashboardPanel";
            Padding = new Padding(16, 8, 16, 8);
            Size = new Size(1100, 620);
            layout.ResumeLayout(false);
            pnlBar.ResumeLayout(false);
            gridCard.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)grid).EndInit();
            cardsLayout.ResumeLayout(false);
            cardTotal.ResumeLayout(false);
            cardAttendance.ResumeLayout(false);
            chart.ResumeLayout(false);
            chart.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel layout;
        private Panel pnlBar;
        private ModernButton btnPrev;
        private Label lblMonth;
        private ModernButton btnNext;
        private ModernButton btnEmployees;
        private ModernButton btnAddLeave;
        private CardPanel gridCard;
        private DataGridView grid;
        private Panel legend;
        private TableLayoutPanel cardsLayout;
        private CardPanel cardTotal;
        private Label lblTotalCaption;
        private Label lblTotalValue;
        private CardPanel cardAttendance;
        private Label lblAttendanceCaption;
        private Label lblAttendanceValue;
        private Label lblAway;
        private CardPanel chart;
        private Label lblChartTitle;
        private Label lblChartSubtitle;
        private SegmentedControl segToggle;
    }
}
