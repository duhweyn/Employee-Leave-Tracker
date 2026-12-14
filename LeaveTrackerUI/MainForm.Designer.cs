namespace LeaveTrackerUI
{
    partial class MainForm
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
            components = new System.ComponentModel.Container();
            DataGridViewCellStyle headerStyle = new DataGridViewCellStyle();
            DataGridViewCellStyle cellStyle = new DataGridViewCellStyle();
            menuStrip1 = new MenuStrip();
            fileToolStripMenuItem = new ToolStripMenuItem();
            newToolStripMenuItem = new ToolStripMenuItem();
            openToolStripMenuItem = new ToolStripMenuItem();
            saveToolStripMenuItem = new ToolStripMenuItem();
            toolStripSeparator1 = new ToolStripSeparator();
            exitToolStripMenuItem = new ToolStripMenuItem();
            requestToolStripMenuItem = new ToolStripMenuItem();
            addToolStripMenuItem = new ToolStripMenuItem();
            editToolStripMenuItem = new ToolStripMenuItem();
            deleteToolStripMenuItem = new ToolStripMenuItem();
            helpToolStripMenuItem = new ToolStripMenuItem();
            aboutToolStripMenuItem = new ToolStripMenuItem();
            toolStripSeparator2 = new ToolStripSeparator();
            deleteAccountToolStripMenuItem = new ToolStripMenuItem();
            statusStrip1 = new StatusStrip();
            lblStatus = new ToolStripStatusLabel();
            lblRecordCount = new ToolStripStatusLabel();
            lblClock = new ToolStripStatusLabel();
            pnlHeader = new HeaderPanel();
            logoBadge = new LogoBadge();
            lblTitle = new Label();
            lblSubtitle = new Label();
            lblUser = new ChipLabel();
            tlpContent = new TableLayoutPanel();
            pnlActions = new Panel();
            btnAdd = new ModernButton();
            btnEdit = new ModernButton();
            btnDelete = new ModernButton();
            pnlFilter = new CardPanel();
            lblFilterType = new Label();
            cboFilterType = new ComboBox();
            lblSearch = new Label();
            txtSearch = new ModernTextBox();
            chkDateRange = new CheckBox();
            dtpFrom = new DateTimePicker();
            dtpTo = new DateTimePicker();
            pnlGrid = new CardPanel();
            dgvRequests = new DataGridView();
            pnlSummary = new TableLayoutPanel();
            cardRecords = new StatCard();
            cardDays = new StatCard();
            cardRemaining = new StatCard();
            tmrClock = new System.Windows.Forms.Timer(components);
            menuStrip1.SuspendLayout();
            statusStrip1.SuspendLayout();
            pnlHeader.SuspendLayout();
            tlpContent.SuspendLayout();
            pnlActions.SuspendLayout();
            pnlFilter.SuspendLayout();
            pnlGrid.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvRequests).BeginInit();
            pnlSummary.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.BackColor = Color.White;
            menuStrip1.Font = new Font("Segoe UI", 9.5F);
            menuStrip1.Items.AddRange(new ToolStripItem[] { fileToolStripMenuItem, requestToolStripMenuItem, helpToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Padding = new Padding(10, 4, 0, 4);
            menuStrip1.Renderer = new ModernRenderer();
            menuStrip1.Size = new Size(1000, 30);
            menuStrip1.TabIndex = 0;
            // 
            // fileToolStripMenuItem
            // 
            fileToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { newToolStripMenuItem, openToolStripMenuItem, saveToolStripMenuItem, toolStripSeparator1, exitToolStripMenuItem });
            fileToolStripMenuItem.Name = "fileToolStripMenuItem";
            fileToolStripMenuItem.Text = "&File";
            // 
            // newToolStripMenuItem
            // 
            newToolStripMenuItem.Name = "newToolStripMenuItem";
            newToolStripMenuItem.ShortcutKeys = Keys.Control | Keys.N;
            newToolStripMenuItem.Text = "&New";
            newToolStripMenuItem.Click += newToolStripMenuItem_Click;
            // 
            // openToolStripMenuItem
            // 
            openToolStripMenuItem.Name = "openToolStripMenuItem";
            openToolStripMenuItem.ShortcutKeys = Keys.Control | Keys.O;
            openToolStripMenuItem.Text = "&Import...";
            openToolStripMenuItem.Click += openToolStripMenuItem_Click;
            // 
            // saveToolStripMenuItem
            // 
            saveToolStripMenuItem.Name = "saveToolStripMenuItem";
            saveToolStripMenuItem.ShortcutKeys = Keys.Control | Keys.S;
            saveToolStripMenuItem.Text = "&Save";
            saveToolStripMenuItem.Click += saveToolStripMenuItem_Click;
            // 
            // toolStripSeparator1
            // 
            toolStripSeparator1.Name = "toolStripSeparator1";
            // 
            // exitToolStripMenuItem
            // 
            exitToolStripMenuItem.Name = "exitToolStripMenuItem";
            exitToolStripMenuItem.Text = "E&xit";
            exitToolStripMenuItem.Click += exitToolStripMenuItem_Click;
            // 
            // requestToolStripMenuItem
            // 
            requestToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { addToolStripMenuItem, editToolStripMenuItem, deleteToolStripMenuItem });
            requestToolStripMenuItem.Name = "requestToolStripMenuItem";
            requestToolStripMenuItem.Text = "&Request";
            // 
            // addToolStripMenuItem
            // 
            addToolStripMenuItem.Name = "addToolStripMenuItem";
            addToolStripMenuItem.Text = "&Add";
            addToolStripMenuItem.Click += addToolStripMenuItem_Click;
            // 
            // editToolStripMenuItem
            // 
            editToolStripMenuItem.Name = "editToolStripMenuItem";
            editToolStripMenuItem.Text = "&Edit";
            editToolStripMenuItem.Click += editToolStripMenuItem_Click;
            // 
            // deleteToolStripMenuItem
            // 
            deleteToolStripMenuItem.Name = "deleteToolStripMenuItem";
            deleteToolStripMenuItem.Text = "&Delete";
            deleteToolStripMenuItem.Click += deleteToolStripMenuItem_Click;
            // 
            // helpToolStripMenuItem
            // 
            helpToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { aboutToolStripMenuItem, toolStripSeparator2, deleteAccountToolStripMenuItem });
            helpToolStripMenuItem.Name = "helpToolStripMenuItem";
            helpToolStripMenuItem.Text = "&Help";
            // 
            // aboutToolStripMenuItem
            // 
            aboutToolStripMenuItem.Name = "aboutToolStripMenuItem";
            aboutToolStripMenuItem.Text = "&About";
            aboutToolStripMenuItem.Click += aboutToolStripMenuItem_Click;
            // 
            // toolStripSeparator2
            // 
            toolStripSeparator2.Name = "toolStripSeparator2";
            // 
            // deleteAccountToolStripMenuItem
            // 
            deleteAccountToolStripMenuItem.Name = "deleteAccountToolStripMenuItem";
            deleteAccountToolStripMenuItem.Text = "Delete A&ccount";
            deleteAccountToolStripMenuItem.Click += deleteAccountToolStripMenuItem_Click;
            // 
            // statusStrip1
            // 
            statusStrip1.BackColor = Color.White;
            statusStrip1.Font = new Font("Segoe UI", 9F);
            statusStrip1.Items.AddRange(new ToolStripItem[] { lblStatus, lblRecordCount, lblClock });
            statusStrip1.Location = new Point(0, 638);
            statusStrip1.Name = "statusStrip1";
            statusStrip1.Renderer = new ModernRenderer();
            statusStrip1.Size = new Size(1000, 22);
            statusStrip1.SizingGrip = false;
            statusStrip1.TabIndex = 2;
            // 
            // lblStatus
            // 
            lblStatus.ForeColor = Theme.Muted;
            lblStatus.Name = "lblStatus";
            lblStatus.Spring = true;
            lblStatus.Text = "Ready";
            lblStatus.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblRecordCount
            // 
            lblRecordCount.ForeColor = Theme.Muted;
            lblRecordCount.Name = "lblRecordCount";
            lblRecordCount.Text = "Records: 0";
            // 
            // lblClock
            // 
            lblClock.ForeColor = Theme.Muted;
            lblClock.Name = "lblClock";
            lblClock.Text = "00:00:00 AM";
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.White;
            pnlHeader.Controls.Add(lblUser);
            pnlHeader.Controls.Add(lblSubtitle);
            pnlHeader.Controls.Add(lblTitle);
            pnlHeader.Controls.Add(logoBadge);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 30);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(1000, 80);
            pnlHeader.TabIndex = 1;
            // 
            // logoBadge
            // 
            logoBadge.Location = new Point(24, 15);
            logoBadge.Name = "logoBadge";
            logoBadge.Size = new Size(50, 50);
            logoBadge.TabIndex = 0;
            logoBadge.TabStop = false;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI Semibold", 15F, FontStyle.Bold);
            lblTitle.ForeColor = Theme.Text;
            lblTitle.Location = new Point(86, 14);
            lblTitle.Name = "lblTitle";
            lblTitle.TabIndex = 1;
            lblTitle.Text = "Leave Requests";
            // 
            // lblSubtitle
            // 
            lblSubtitle.AutoSize = true;
            lblSubtitle.Font = new Font("Segoe UI", 9.5F);
            lblSubtitle.ForeColor = Theme.Muted;
            lblSubtitle.Location = new Point(88, 46);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.TabIndex = 2;
            lblSubtitle.Text = "File, review and manage your time off";
            // 
            // lblUser
            // 
            lblUser.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblUser.AutoEllipsis = true;
            lblUser.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            lblUser.Location = new Point(736, 25);
            lblUser.Name = "lblUser";
            lblUser.Size = new Size(240, 30);
            lblUser.TabIndex = 3;
            lblUser.Text = "Signed in";
            lblUser.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // tlpContent
            // 
            tlpContent.BackColor = Theme.Window;
            tlpContent.ColumnCount = 1;
            tlpContent.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpContent.Controls.Add(pnlActions, 0, 0);
            tlpContent.Controls.Add(pnlFilter, 0, 1);
            tlpContent.Controls.Add(pnlGrid, 0, 2);
            tlpContent.Controls.Add(pnlSummary, 0, 3);
            tlpContent.Dock = DockStyle.Fill;
            tlpContent.Location = new Point(0, 110);
            tlpContent.Name = "tlpContent";
            tlpContent.Padding = new Padding(24, 20, 24, 20);
            tlpContent.RowCount = 4;
            tlpContent.RowStyles.Add(new RowStyle(SizeType.Absolute, 50F));
            tlpContent.RowStyles.Add(new RowStyle(SizeType.Absolute, 76F));
            tlpContent.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpContent.RowStyles.Add(new RowStyle(SizeType.Absolute, 88F));
            tlpContent.Size = new Size(1000, 528);
            tlpContent.TabIndex = 3;
            // 
            // pnlActions
            // 
            pnlActions.Controls.Add(btnDelete);
            pnlActions.Controls.Add(btnEdit);
            pnlActions.Controls.Add(btnAdd);
            pnlActions.Dock = DockStyle.Fill;
            pnlActions.Margin = new Padding(0, 0, 0, 12);
            pnlActions.Name = "pnlActions";
            pnlActions.TabIndex = 0;
            // 
            // btnAdd
            // 
            btnAdd.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            btnAdd.Kind = ButtonKind.Primary;
            btnAdd.Location = new Point(0, 0);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(140, 38);
            btnAdd.TabIndex = 0;
            btnAdd.Text = "+  New Request";
            btnAdd.UseVisualStyleBackColor = false;
            btnAdd.Click += addToolStripMenuItem_Click;
            // 
            // btnEdit
            // 
            btnEdit.Kind = ButtonKind.Secondary;
            btnEdit.Location = new Point(150, 0);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new Size(90, 38);
            btnEdit.TabIndex = 1;
            btnEdit.Text = "Edit";
            btnEdit.UseVisualStyleBackColor = false;
            btnEdit.Click += editToolStripMenuItem_Click;
            // 
            // btnDelete
            // 
            btnDelete.Kind = ButtonKind.Danger;
            btnDelete.Location = new Point(250, 0);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(90, 38);
            btnDelete.TabIndex = 2;
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = false;
            btnDelete.Click += deleteToolStripMenuItem_Click;
            // 
            // pnlFilter
            // 
            pnlFilter.BackColor = Color.White;
            pnlFilter.Controls.Add(dtpTo);
            pnlFilter.Controls.Add(dtpFrom);
            pnlFilter.Controls.Add(chkDateRange);
            pnlFilter.Controls.Add(txtSearch);
            pnlFilter.Controls.Add(lblSearch);
            pnlFilter.Controls.Add(cboFilterType);
            pnlFilter.Controls.Add(lblFilterType);
            pnlFilter.Dock = DockStyle.Fill;
            pnlFilter.Margin = new Padding(0, 0, 0, 12);
            pnlFilter.Name = "pnlFilter";
            pnlFilter.TabIndex = 1;
            // 
            // lblFilterType
            // 
            lblFilterType.AutoSize = true;
            lblFilterType.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            lblFilterType.ForeColor = Theme.Muted;
            lblFilterType.Location = new Point(18, 24);
            lblFilterType.Name = "lblFilterType";
            lblFilterType.TabIndex = 0;
            lblFilterType.Text = "Type:";
            // 
            // cboFilterType
            // 
            cboFilterType.BackColor = Color.White;
            cboFilterType.DropDownStyle = ComboBoxStyle.DropDownList;
            cboFilterType.FlatStyle = FlatStyle.Flat;
            cboFilterType.FormattingEnabled = true;
            cboFilterType.Location = new Point(62, 20);
            cboFilterType.Name = "cboFilterType";
            cboFilterType.Size = new Size(130, 23);
            cboFilterType.TabIndex = 1;
            cboFilterType.SelectedIndexChanged += cboFilterType_SelectedIndexChanged;
            // 
            // lblSearch
            // 
            lblSearch.AutoSize = true;
            lblSearch.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            lblSearch.ForeColor = Theme.Muted;
            lblSearch.Location = new Point(214, 24);
            lblSearch.Name = "lblSearch";
            lblSearch.TabIndex = 2;
            lblSearch.Text = "Search:";
            // 
            // txtSearch
            // 
            txtSearch.Font = new Font("Segoe UI", 9.5F);
            txtSearch.Location = new Point(270, 15);
            txtSearch.Name = "txtSearch";
            txtSearch.PlaceholderText = "Search reason";
            txtSearch.Size = new Size(200, 34);
            txtSearch.TabIndex = 3;
            txtSearch.TextChanged += txtSearch_TextChanged;
            // 
            // chkDateRange
            // 
            chkDateRange.AutoSize = true;
            chkDateRange.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            chkDateRange.ForeColor = Theme.Muted;
            chkDateRange.Location = new Point(494, 23);
            chkDateRange.Name = "chkDateRange";
            chkDateRange.TabIndex = 4;
            chkDateRange.Text = "Date range";
            chkDateRange.UseVisualStyleBackColor = true;
            chkDateRange.CheckedChanged += chkDateRange_CheckedChanged;
            // 
            // dtpFrom
            // 
            dtpFrom.Enabled = false;
            dtpFrom.Format = DateTimePickerFormat.Short;
            dtpFrom.Location = new Point(606, 20);
            dtpFrom.Name = "dtpFrom";
            dtpFrom.Size = new Size(120, 23);
            dtpFrom.TabIndex = 5;
            dtpFrom.ValueChanged += dtpFrom_ValueChanged;
            // 
            // dtpTo
            // 
            dtpTo.Enabled = false;
            dtpTo.Format = DateTimePickerFormat.Short;
            dtpTo.Location = new Point(736, 20);
            dtpTo.Name = "dtpTo";
            dtpTo.Size = new Size(120, 23);
            dtpTo.TabIndex = 6;
            dtpTo.ValueChanged += dtpTo_ValueChanged;
            // 
            // pnlGrid
            // 
            pnlGrid.BackColor = Color.White;
            pnlGrid.Controls.Add(dgvRequests);
            pnlGrid.Dock = DockStyle.Fill;
            pnlGrid.Margin = new Padding(0, 0, 0, 12);
            pnlGrid.Name = "pnlGrid";
            pnlGrid.Padding = new Padding(10);
            pnlGrid.TabIndex = 2;
            // 
            // dgvRequests
            // 
            dgvRequests.AllowUserToAddRows = false;
            dgvRequests.AllowUserToDeleteRows = false;
            dgvRequests.AllowUserToResizeRows = false;
            dgvRequests.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvRequests.BackgroundColor = Color.White;
            dgvRequests.BorderStyle = BorderStyle.None;
            dgvRequests.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvRequests.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            headerStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            headerStyle.BackColor = Theme.HeaderBack;
            headerStyle.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            headerStyle.ForeColor = Theme.Muted;
            headerStyle.Padding = new Padding(8, 0, 8, 0);
            headerStyle.SelectionBackColor = Theme.HeaderBack;
            headerStyle.SelectionForeColor = Theme.Muted;
            headerStyle.WrapMode = DataGridViewTriState.False;
            dgvRequests.ColumnHeadersDefaultCellStyle = headerStyle;
            dgvRequests.ColumnHeadersHeight = 40;
            dgvRequests.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            cellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            cellStyle.BackColor = Color.White;
            cellStyle.Font = new Font("Segoe UI", 9.5F);
            cellStyle.ForeColor = Theme.Text;
            cellStyle.Padding = new Padding(8, 0, 8, 0);
            cellStyle.SelectionBackColor = Theme.PrimarySoft;
            cellStyle.SelectionForeColor = Theme.PrimaryPressed;
            cellStyle.WrapMode = DataGridViewTriState.False;
            dgvRequests.DefaultCellStyle = cellStyle;
            dgvRequests.Dock = DockStyle.Fill;
            dgvRequests.EnableHeadersVisualStyles = false;
            dgvRequests.GridColor = Theme.GridLine;
            dgvRequests.MultiSelect = false;
            dgvRequests.Name = "dgvRequests";
            dgvRequests.ReadOnly = true;
            dgvRequests.RowHeadersVisible = false;
            dgvRequests.RowTemplate.Height = 40;
            dgvRequests.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvRequests.TabIndex = 0;
            dgvRequests.CellDoubleClick += dgvRequests_CellDoubleClick;
            // 
            // pnlSummary
            // 
            pnlSummary.ColumnCount = 3;
            pnlSummary.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F));
            pnlSummary.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F));
            pnlSummary.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.34F));
            pnlSummary.Controls.Add(cardRecords, 0, 0);
            pnlSummary.Controls.Add(cardDays, 1, 0);
            pnlSummary.Controls.Add(cardRemaining, 2, 0);
            pnlSummary.Dock = DockStyle.Fill;
            pnlSummary.Margin = new Padding(0);
            pnlSummary.Name = "pnlSummary";
            pnlSummary.RowCount = 1;
            pnlSummary.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            pnlSummary.TabIndex = 3;
            // 
            // cardRecords
            // 
            cardRecords.Accent = Theme.Primary;
            cardRecords.Caption = "Total Records";
            cardRecords.Dock = DockStyle.Fill;
            cardRecords.IconKind = StatIcon.List;
            cardRecords.Margin = new Padding(0, 0, 12, 0);
            cardRecords.Name = "cardRecords";
            cardRecords.TabIndex = 0;
            cardRecords.ValueText = "0";
            // 
            // cardDays
            // 
            cardDays.Accent = Theme.Info;
            cardDays.Caption = "Days Filed";
            cardDays.Dock = DockStyle.Fill;
            cardDays.IconKind = StatIcon.Calendar;
            cardDays.Margin = new Padding(0, 0, 12, 0);
            cardDays.Name = "cardDays";
            cardDays.TabIndex = 1;
            cardDays.ValueText = "0 days";
            // 
            // cardRemaining
            // 
            cardRemaining.Accent = Theme.Primary;
            cardRemaining.Caption = "Remaining Allowance";
            cardRemaining.Dock = DockStyle.Fill;
            cardRemaining.IconKind = StatIcon.Ring;
            cardRemaining.Margin = new Padding(0);
            cardRemaining.Name = "cardRemaining";
            cardRemaining.TabIndex = 2;
            cardRemaining.ValueText = "15 of 15 day(s)";
            // 
            // tmrClock
            // 
            tmrClock.Interval = 1000;
            tmrClock.Tick += tmrClock_Tick;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Theme.Window;
            ClientSize = new Size(1000, 660);
            Controls.Add(tlpContent);
            Controls.Add(statusStrip1);
            Controls.Add(pnlHeader);
            Controls.Add(menuStrip1);
            Font = new Font("Segoe UI", 9.5F);
            MainMenuStrip = menuStrip1;
            MinimumSize = new Size(960, 600);
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Leave Tracker";
            FormClosing += MainForm_FormClosing;
            Load += MainForm_Load;
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            statusStrip1.ResumeLayout(false);
            statusStrip1.PerformLayout();
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            tlpContent.ResumeLayout(false);
            pnlActions.ResumeLayout(false);
            pnlFilter.ResumeLayout(false);
            pnlFilter.PerformLayout();
            pnlGrid.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvRequests).EndInit();
            pnlSummary.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip1;
        private ToolStripMenuItem fileToolStripMenuItem;
        private ToolStripMenuItem newToolStripMenuItem;
        private ToolStripMenuItem openToolStripMenuItem;
        private ToolStripMenuItem saveToolStripMenuItem;
        private ToolStripSeparator toolStripSeparator1;
        private ToolStripMenuItem exitToolStripMenuItem;
        private ToolStripMenuItem requestToolStripMenuItem;
        private ToolStripMenuItem addToolStripMenuItem;
        private ToolStripMenuItem editToolStripMenuItem;
        private ToolStripMenuItem deleteToolStripMenuItem;
        private ToolStripMenuItem helpToolStripMenuItem;
        private ToolStripMenuItem aboutToolStripMenuItem;
        private ToolStripSeparator toolStripSeparator2;
        private ToolStripMenuItem deleteAccountToolStripMenuItem;
        private StatusStrip statusStrip1;
        private ToolStripStatusLabel lblStatus;
        private ToolStripStatusLabel lblRecordCount;
        private ToolStripStatusLabel lblClock;
        private HeaderPanel pnlHeader;
        private LogoBadge logoBadge;
        private Label lblTitle;
        private Label lblSubtitle;
        private ChipLabel lblUser;
        private TableLayoutPanel tlpContent;
        private Panel pnlActions;
        private ModernButton btnAdd;
        private ModernButton btnEdit;
        private ModernButton btnDelete;
        private CardPanel pnlFilter;
        private Label lblFilterType;
        private ComboBox cboFilterType;
        private Label lblSearch;
        private ModernTextBox txtSearch;
        private CheckBox chkDateRange;
        private DateTimePicker dtpFrom;
        private DateTimePicker dtpTo;
        private CardPanel pnlGrid;
        private DataGridView dgvRequests;
        private TableLayoutPanel pnlSummary;
        private StatCard cardRecords;
        private StatCard cardDays;
        private StatCard cardRemaining;
        private System.Windows.Forms.Timer tmrClock;
    }
}
