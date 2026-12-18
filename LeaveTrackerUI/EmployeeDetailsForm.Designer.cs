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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(EmployeeDetailsForm));
            root = new TableLayoutPanel();
            pnlBar = new Panel();
            btnPrevMonth = new ModernButton();
            lblMonth = new Label();
            btnNextMonth = new ModernButton();
            btnAddLeave = new ModernButton();
            body = new TableLayoutPanel();
            calendar = new CardPanel();
            btnCalPrev = new ModernButton();
            lblCalMonth = new Label();
            btnCalNext = new ModernButton();
            rightLayout = new TableLayoutPanel();
            summary = new CardPanel();
            legendPanel = new Panel();
            lblTotalValue = new Label();
            lblTotalCaption = new Label();
            lblWorkingValue = new Label();
            lblWorkingCaption = new Label();
            historyCard = new CardPanel();
            history = new ListView();
            colType = new ColumnHeader();
            colStart = new ColumnHeader();
            colEnd = new ColumnHeader();
            colDays = new ColumnHeader();
            pnlActions = new FlowLayoutPanel();
            btnEdit = new ModernButton();
            btnDelete = new ModernButton();
            root.SuspendLayout();
            pnlBar.SuspendLayout();
            body.SuspendLayout();
            calendar.SuspendLayout();
            rightLayout.SuspendLayout();
            summary.SuspendLayout();
            historyCard.SuspendLayout();
            pnlActions.SuspendLayout();
            SuspendLayout();
            // 
            // root
            // 
            root.ColumnCount = 1;
            root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            root.Controls.Add(pnlBar, 0, 0);
            root.Controls.Add(body, 0, 1);
            root.Dock = DockStyle.Fill;
            root.Location = new Point(0, 0);
            root.Name = "root";
            root.Padding = new Padding(16);
            root.RowCount = 2;
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));
            root.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            root.Size = new Size(800, 520);
            root.TabIndex = 0;
            // 
            // pnlBar
            // 
            pnlBar.Controls.Add(btnPrevMonth);
            pnlBar.Controls.Add(lblMonth);
            pnlBar.Controls.Add(btnNextMonth);
            pnlBar.Controls.Add(btnAddLeave);
            pnlBar.Dock = DockStyle.Fill;
            pnlBar.Location = new Point(16, 16);
            pnlBar.Margin = new Padding(0);
            pnlBar.Name = "pnlBar";
            pnlBar.Size = new Size(768, 44);
            pnlBar.TabIndex = 0;
            // 
            // btnPrevMonth
            // 
            btnPrevMonth.FlatStyle = FlatStyle.Flat;
            btnPrevMonth.Font = new Font("Segoe UI Semibold", 9.5F);
            btnPrevMonth.Glyph = ButtonGlyph.ChevronLeft;
            btnPrevMonth.Kind = ButtonKind.Secondary;
            btnPrevMonth.Location = new Point(0, 4);
            btnPrevMonth.Name = "btnPrevMonth";
            btnPrevMonth.Size = new Size(34, 34);
            btnPrevMonth.TabIndex = 0;
            btnPrevMonth.UseVisualStyleBackColor = true;
            btnPrevMonth.Click += btnPrevMonth_Click;
            // 
            // lblMonth
            // 
            lblMonth.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblMonth.ForeColor = Color.FromArgb(17, 24, 39);
            lblMonth.Location = new Point(40, 4);
            lblMonth.Name = "lblMonth";
            lblMonth.Size = new Size(170, 34);
            lblMonth.TabIndex = 1;
            lblMonth.Text = "January 2026";
            lblMonth.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnNextMonth
            // 
            btnNextMonth.FlatStyle = FlatStyle.Flat;
            btnNextMonth.Font = new Font("Segoe UI Semibold", 9.5F);
            btnNextMonth.Glyph = ButtonGlyph.ChevronRight;
            btnNextMonth.Kind = ButtonKind.Secondary;
            btnNextMonth.Location = new Point(216, 4);
            btnNextMonth.Name = "btnNextMonth";
            btnNextMonth.Size = new Size(34, 34);
            btnNextMonth.TabIndex = 2;
            btnNextMonth.UseVisualStyleBackColor = true;
            btnNextMonth.Click += btnNextMonth_Click;
            // 
            // btnAddLeave
            // 
            btnAddLeave.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnAddLeave.FlatStyle = FlatStyle.Flat;
            btnAddLeave.Font = new Font("Segoe UI Semibold", 9.5F);
            btnAddLeave.Glyph = ButtonGlyph.Plus;
            btnAddLeave.Location = new Point(638, 4);
            btnAddLeave.Name = "btnAddLeave";
            btnAddLeave.Size = new Size(130, 34);
            btnAddLeave.TabIndex = 3;
            btnAddLeave.Text = "Add Leave";
            btnAddLeave.UseVisualStyleBackColor = true;
            btnAddLeave.Click += btnAddLeave_Click;
            // 
            // body
            // 
            body.ColumnCount = 2;
            body.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 290F));
            body.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            body.Controls.Add(calendar, 0, 0);
            body.Controls.Add(rightLayout, 1, 0);
            body.Dock = DockStyle.Fill;
            body.Location = new Point(16, 60);
            body.Margin = new Padding(0);
            body.Name = "body";
            body.RowCount = 1;
            body.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            body.Size = new Size(768, 444);
            body.TabIndex = 1;
            // 
            // calendar
            // 
            calendar.BackColor = Color.White;
            calendar.Controls.Add(btnCalPrev);
            calendar.Controls.Add(lblCalMonth);
            calendar.Controls.Add(btnCalNext);
            calendar.Dock = DockStyle.Fill;
            calendar.Location = new Point(0, 0);
            calendar.Margin = new Padding(0, 0, 10, 0);
            calendar.Name = "calendar";
            calendar.Size = new Size(280, 444);
            calendar.TabIndex = 0;
            calendar.Paint += DrawCalendar;
            // 
            // btnCalPrev
            // 
            btnCalPrev.FlatStyle = FlatStyle.Flat;
            btnCalPrev.Font = new Font("Segoe UI Semibold", 9.5F);
            btnCalPrev.Glyph = ButtonGlyph.ChevronLeft;
            btnCalPrev.Kind = ButtonKind.Secondary;
            btnCalPrev.Location = new Point(12, 10);
            btnCalPrev.Name = "btnCalPrev";
            btnCalPrev.Size = new Size(30, 30);
            btnCalPrev.TabIndex = 0;
            btnCalPrev.UseVisualStyleBackColor = true;
            btnCalPrev.Click += btnPrevMonth_Click;
            // 
            // lblCalMonth
            // 
            lblCalMonth.BackColor = Color.Transparent;
            lblCalMonth.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold);
            lblCalMonth.ForeColor = Color.FromArgb(17, 24, 39);
            lblCalMonth.Location = new Point(48, 10);
            lblCalMonth.Name = "lblCalMonth";
            lblCalMonth.Size = new Size(184, 30);
            lblCalMonth.TabIndex = 1;
            lblCalMonth.Text = "January 2026";
            lblCalMonth.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnCalNext
            // 
            btnCalNext.FlatStyle = FlatStyle.Flat;
            btnCalNext.Font = new Font("Segoe UI Semibold", 9.5F);
            btnCalNext.Glyph = ButtonGlyph.ChevronRight;
            btnCalNext.Kind = ButtonKind.Secondary;
            btnCalNext.Location = new Point(238, 10);
            btnCalNext.Name = "btnCalNext";
            btnCalNext.Size = new Size(30, 30);
            btnCalNext.TabIndex = 2;
            btnCalNext.UseVisualStyleBackColor = true;
            btnCalNext.Click += btnNextMonth_Click;
            // 
            // rightLayout
            // 
            rightLayout.ColumnCount = 1;
            rightLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            rightLayout.Controls.Add(summary, 0, 0);
            rightLayout.Controls.Add(historyCard, 0, 1);
            rightLayout.Controls.Add(pnlActions, 0, 2);
            rightLayout.Dock = DockStyle.Fill;
            rightLayout.Location = new Point(290, 0);
            rightLayout.Margin = new Padding(0);
            rightLayout.Name = "rightLayout";
            rightLayout.RowCount = 3;
            rightLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 160F));
            rightLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            rightLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));
            rightLayout.Size = new Size(478, 444);
            rightLayout.TabIndex = 1;
            // 
            // summary
            // 
            summary.BackColor = Color.White;
            summary.Controls.Add(legendPanel);
            summary.Controls.Add(lblTotalValue);
            summary.Controls.Add(lblTotalCaption);
            summary.Controls.Add(lblWorkingValue);
            summary.Controls.Add(lblWorkingCaption);
            summary.Dock = DockStyle.Fill;
            summary.Location = new Point(0, 0);
            summary.Margin = new Padding(0, 0, 0, 10);
            summary.Name = "summary";
            summary.Size = new Size(478, 150);
            summary.TabIndex = 0;
            // 
            // legendPanel
            // 
            legendPanel.BackColor = Color.Transparent;
            legendPanel.Location = new Point(10, 8);
            legendPanel.Name = "legendPanel";
            legendPanel.Size = new Size(456, 78);
            legendPanel.TabIndex = 0;
            legendPanel.Paint += DrawLegend;
            // 
            // lblTotalValue
            // 
            lblTotalValue.BackColor = Color.Transparent;
            lblTotalValue.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblTotalValue.ForeColor = Color.FromArgb(79, 70, 229);
            lblTotalValue.Location = new Point(14, 88);
            lblTotalValue.Name = "lblTotalValue";
            lblTotalValue.Size = new Size(150, 36);
            lblTotalValue.TabIndex = 1;
            lblTotalValue.Text = "0";
            // 
            // lblTotalCaption
            // 
            lblTotalCaption.BackColor = Color.Transparent;
            lblTotalCaption.ForeColor = Color.FromArgb(107, 114, 128);
            lblTotalCaption.Location = new Point(16, 122);
            lblTotalCaption.Name = "lblTotalCaption";
            lblTotalCaption.Size = new Size(150, 20);
            lblTotalCaption.TabIndex = 2;
            lblTotalCaption.Text = "Total Leaves";
            // 
            // lblWorkingValue
            // 
            lblWorkingValue.BackColor = Color.Transparent;
            lblWorkingValue.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblWorkingValue.ForeColor = Color.FromArgb(79, 70, 229);
            lblWorkingValue.Location = new Point(230, 88);
            lblWorkingValue.Name = "lblWorkingValue";
            lblWorkingValue.Size = new Size(150, 36);
            lblWorkingValue.TabIndex = 3;
            lblWorkingValue.Text = "0";
            // 
            // lblWorkingCaption
            // 
            lblWorkingCaption.BackColor = Color.Transparent;
            lblWorkingCaption.ForeColor = Color.FromArgb(107, 114, 128);
            lblWorkingCaption.Location = new Point(232, 122);
            lblWorkingCaption.Name = "lblWorkingCaption";
            lblWorkingCaption.Size = new Size(150, 20);
            lblWorkingCaption.TabIndex = 4;
            lblWorkingCaption.Text = "Working Days";
            // 
            // historyCard
            // 
            historyCard.BackColor = Color.White;
            historyCard.Controls.Add(history);
            historyCard.Dock = DockStyle.Fill;
            historyCard.Location = new Point(0, 160);
            historyCard.Margin = new Padding(0);
            historyCard.Name = "historyCard";
            historyCard.Padding = new Padding(2);
            historyCard.Radius = 10;
            historyCard.Size = new Size(478, 240);
            historyCard.TabIndex = 1;
            // 
            // history
            // 
            history.BorderStyle = BorderStyle.None;
            history.Columns.AddRange(new ColumnHeader[] { colType, colStart, colEnd, colDays });
            history.Dock = DockStyle.Fill;
            history.ForeColor = Color.FromArgb(17, 24, 39);
            history.FullRowSelect = true;
            history.Location = new Point(2, 2);
            history.MultiSelect = false;
            history.Name = "history";
            history.Size = new Size(474, 236);
            history.TabIndex = 0;
            history.UseCompatibleStateImageBehavior = false;
            history.View = View.Details;
            history.DoubleClick += history_DoubleClick;
            // 
            // colType
            // 
            colType.Text = "Type";
            colType.Width = 120;
            // 
            // colStart
            // 
            colStart.Text = "Start";
            colStart.Width = 130;
            // 
            // colEnd
            // 
            colEnd.Text = "End";
            colEnd.Width = 130;
            // 
            // colDays
            // 
            colDays.Text = "Days";
            colDays.Width = 80;
            // 
            // pnlActions
            // 
            pnlActions.Controls.Add(btnEdit);
            pnlActions.Controls.Add(btnDelete);
            pnlActions.Dock = DockStyle.Fill;
            pnlActions.Location = new Point(0, 400);
            pnlActions.Margin = new Padding(0);
            pnlActions.Name = "pnlActions";
            pnlActions.Padding = new Padding(0, 10, 0, 0);
            pnlActions.Size = new Size(478, 44);
            pnlActions.TabIndex = 2;
            // 
            // btnEdit
            // 
            btnEdit.FlatStyle = FlatStyle.Flat;
            btnEdit.Font = new Font("Segoe UI Semibold", 9.5F);
            btnEdit.Kind = ButtonKind.Secondary;
            btnEdit.Location = new Point(0, 10);
            btnEdit.Margin = new Padding(0, 0, 8, 0);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new Size(110, 34);
            btnEdit.TabIndex = 0;
            btnEdit.Text = "Edit Leave";
            btnEdit.UseVisualStyleBackColor = true;
            btnEdit.Click += btnEdit_Click;
            // 
            // btnDelete
            // 
            btnDelete.FlatStyle = FlatStyle.Flat;
            btnDelete.Font = new Font("Segoe UI Semibold", 9.5F);
            btnDelete.Kind = ButtonKind.Secondary;
            btnDelete.Location = new Point(118, 10);
            btnDelete.Margin = new Padding(0);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(120, 34);
            btnDelete.TabIndex = 1;
            btnDelete.Text = "Delete Leave";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // 
            // EmployeeDetailsForm
            // 
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.FromArgb(244, 245, 249);
            ClientSize = new Size(800, 520);
            Controls.Add(root);
            Font = new Font("Segoe UI", 9.5F);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximizeBox = false;
            Name = "EmployeeDetailsForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Employee";
            root.ResumeLayout(false);
            pnlBar.ResumeLayout(false);
            body.ResumeLayout(false);
            calendar.ResumeLayout(false);
            rightLayout.ResumeLayout(false);
            summary.ResumeLayout(false);
            historyCard.ResumeLayout(false);
            pnlActions.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel root;
        private Panel pnlBar;
        private ModernButton btnPrevMonth;
        private Label lblMonth;
        private ModernButton btnNextMonth;
        private ModernButton btnAddLeave;
        private TableLayoutPanel body;
        private CardPanel calendar;
        private ModernButton btnCalPrev;
        private Label lblCalMonth;
        private ModernButton btnCalNext;
        private TableLayoutPanel rightLayout;
        private CardPanel summary;
        private Panel legendPanel;
        private Label lblTotalValue;
        private Label lblTotalCaption;
        private Label lblWorkingValue;
        private Label lblWorkingCaption;
        private CardPanel historyCard;
        private ListView history;
        private ColumnHeader colType;
        private ColumnHeader colStart;
        private ColumnHeader colEnd;
        private ColumnHeader colDays;
        private FlowLayoutPanel pnlActions;
        private ModernButton btnEdit;
        private ModernButton btnDelete;
    }
}
