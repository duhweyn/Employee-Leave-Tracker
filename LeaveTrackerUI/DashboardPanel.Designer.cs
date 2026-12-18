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
            layout = new TableLayoutPanel();
            pnlBar = new Panel();
            btnPrev = new Button();
            lblMonth = new Label();
            btnNext = new Button();
            btnEmployees = new Button();
            btnAddLeave = new Button();
            grid = new DataGridView();
            legend = new Panel();
            cards = new Panel();
            chart = new Panel();
            btnToggle = new Button();
            layout.SuspendLayout();
            pnlBar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)grid).BeginInit();
            chart.SuspendLayout();
            SuspendLayout();
            // 
            // layout
            // 
            layout.ColumnCount = 2;
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 380F));
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            layout.Controls.Add(pnlBar, 0, 0);
            layout.Controls.Add(grid, 0, 1);
            layout.Controls.Add(legend, 0, 2);
            layout.Controls.Add(cards, 0, 3);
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
            btnPrev.BackColor = Color.FromArgb(238, 240, 255);
            btnPrev.FlatStyle = FlatStyle.Flat;
            btnPrev.ForeColor = Color.FromArgb(79, 70, 229);
            btnPrev.Location = new Point(3, 3);
            btnPrev.Name = "btnPrev";
            btnPrev.Size = new Size(40, 32);
            btnPrev.TabIndex = 0;
            btnPrev.Text = "<";
            btnPrev.UseVisualStyleBackColor = false;
            btnPrev.Click += btnPrev_Click;
            // 
            // lblMonth
            // 
            lblMonth.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblMonth.Location = new Point(49, 3);
            lblMonth.Name = "lblMonth";
            lblMonth.Size = new Size(190, 32);
            lblMonth.TabIndex = 1;
            lblMonth.Text = "January 2026";
            lblMonth.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnNext
            // 
            btnNext.BackColor = Color.FromArgb(238, 240, 255);
            btnNext.FlatStyle = FlatStyle.Flat;
            btnNext.ForeColor = Color.FromArgb(79, 70, 229);
            btnNext.Location = new Point(245, 3);
            btnNext.Name = "btnNext";
            btnNext.Size = new Size(40, 32);
            btnNext.TabIndex = 2;
            btnNext.Text = ">";
            btnNext.UseVisualStyleBackColor = false;
            btnNext.Click += btnNext_Click;
            // 
            // btnEmployees
            // 
            btnEmployees.BackColor = Color.FromArgb(238, 240, 255);
            btnEmployees.FlatStyle = FlatStyle.Flat;
            btnEmployees.ForeColor = Color.FromArgb(79, 70, 229);
            btnEmployees.Location = new Point(291, 3);
            btnEmployees.Name = "btnEmployees";
            btnEmployees.Size = new Size(110, 32);
            btnEmployees.TabIndex = 3;
            btnEmployees.Text = "Employees";
            btnEmployees.UseVisualStyleBackColor = false;
            btnEmployees.Click += btnEmployees_Click;
            // 
            // btnAddLeave
            // 
            btnAddLeave.BackColor = Color.FromArgb(238, 240, 255);
            btnAddLeave.FlatStyle = FlatStyle.Flat;
            btnAddLeave.ForeColor = Color.FromArgb(79, 70, 229);
            btnAddLeave.Location = new Point(407, 3);
            btnAddLeave.Name = "btnAddLeave";
            btnAddLeave.Size = new Size(110, 32);
            btnAddLeave.TabIndex = 4;
            btnAddLeave.Text = "Add Leave";
            btnAddLeave.UseVisualStyleBackColor = false;
            btnAddLeave.Click += btnAddLeave_Click;
            // 
            // grid
            // 
            grid.AllowUserToAddRows = false;
            grid.AllowUserToResizeColumns = false;
            grid.AllowUserToResizeRows = false;
            grid.BackgroundColor = Color.White;
            grid.BorderStyle = BorderStyle.None;
            layout.SetColumnSpan(grid, 2);
            grid.ColumnHeadersHeight = 46;
            grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            grid.Dock = DockStyle.Fill;
            grid.EnableHeadersVisualStyles = false;
            grid.GridColor = Color.FromArgb(238, 240, 245);
            grid.Location = new Point(3, 47);
            grid.Name = "grid";
            grid.ReadOnly = true;
            grid.RowHeadersVisible = false;
            grid.Size = new Size(1062, 316);
            grid.TabIndex = 1;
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
            // cards
            // 
            cards.Dock = DockStyle.Fill;
            cards.Location = new Point(3, 397);
            cards.Name = "cards";
            cards.Size = new Size(374, 204);
            cards.TabIndex = 3;
            cards.Paint += DrawCards;
            // 
            // chart
            // 
            chart.BackColor = Color.White;
            chart.Controls.Add(btnToggle);
            chart.Dock = DockStyle.Fill;
            chart.Location = new Point(383, 397);
            chart.Name = "chart";
            chart.Size = new Size(682, 204);
            chart.TabIndex = 4;
            chart.Paint += DrawChart;
            chart.Resize += chart_Resize;
            // 
            // btnToggle
            // 
            btnToggle.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnToggle.BackColor = Color.FromArgb(238, 240, 255);
            btnToggle.FlatStyle = FlatStyle.Flat;
            btnToggle.ForeColor = Color.FromArgb(79, 70, 229);
            btnToggle.Location = new Point(574, 8);
            btnToggle.Name = "btnToggle";
            btnToggle.Size = new Size(100, 32);
            btnToggle.TabIndex = 0;
            btnToggle.Text = "Donut / Bar";
            btnToggle.UseVisualStyleBackColor = false;
            btnToggle.Click += btnToggle_Click;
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
            ((System.ComponentModel.ISupportInitialize)grid).EndInit();
            chart.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel layout;
        private Panel pnlBar;
        private Button btnPrev;
        private Label lblMonth;
        private Button btnNext;
        private Button btnEmployees;
        private Button btnAddLeave;
        private DataGridView grid;
        private Panel legend;
        private Panel cards;
        private Panel chart;
        private Button btnToggle;
    }
}
