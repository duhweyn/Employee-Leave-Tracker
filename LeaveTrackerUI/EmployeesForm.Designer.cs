namespace LeaveTrackerUI
{
    partial class EmployeesForm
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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(EmployeesForm));
            pnlTop = new Panel();
            btnDelete = new ModernButton();
            btnEdit = new ModernButton();
            btnAdd = new ModernButton();
            btnView = new ModernButton();
            txtSearch = new ModernTextBox();
            gridCard = new CardPanel();
            grid = new DataGridView();
            lblTotal = new Label();
            pnlTop.SuspendLayout();
            gridCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)grid).BeginInit();
            SuspendLayout();
            // 
            // pnlTop
            // 
            pnlTop.Controls.Add(btnDelete);
            pnlTop.Controls.Add(btnEdit);
            pnlTop.Controls.Add(btnAdd);
            pnlTop.Controls.Add(btnView);
            pnlTop.Controls.Add(txtSearch);
            pnlTop.Dock = DockStyle.Top;
            pnlTop.Location = new Point(16, 16);
            pnlTop.Name = "pnlTop";
            pnlTop.Size = new Size(728, 52);
            pnlTop.TabIndex = 1;
            pnlTop.Click += BlankArea_Click;
            // 
            // btnDelete
            // 
            btnDelete.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnDelete.FlatStyle = FlatStyle.Flat;
            btnDelete.Font = new Font("Segoe UI Semibold", 9.5F);
            btnDelete.Location = new Point(648, 4);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(80, 36);
            btnDelete.TabIndex = 4;
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnEdit
            // 
            btnEdit.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnEdit.FlatStyle = FlatStyle.Flat;
            btnEdit.Font = new Font("Segoe UI Semibold", 9.5F);
            btnEdit.Location = new Point(560, 4);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new Size(80, 36);
            btnEdit.TabIndex = 3;
            btnEdit.Text = "Edit";
            btnEdit.UseVisualStyleBackColor = true;
            btnEdit.Click += btnEdit_Click;
            // 
            // btnAdd
            // 
            btnAdd.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnAdd.FlatStyle = FlatStyle.Flat;
            btnAdd.Font = new Font("Segoe UI Semibold", 9.5F);
            btnAdd.Location = new Point(472, 4);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(80, 36);
            btnAdd.TabIndex = 2;
            btnAdd.Text = "Add";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnView
            // 
            btnView.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnView.FlatStyle = FlatStyle.Flat;
            btnView.Font = new Font("Segoe UI Semibold", 9.5F);
            btnView.Location = new Point(384, 4);
            btnView.Name = "btnView";
            btnView.Size = new Size(80, 36);
            btnView.TabIndex = 1;
            btnView.Text = "View";
            btnView.UseVisualStyleBackColor = true;
            btnView.Click += btnView_Click;
            // 
            // txtSearch
            // 
            txtSearch.Font = new Font("Segoe UI", 10F);
            txtSearch.Location = new Point(0, 4);
            txtSearch.Name = "txtSearch";
            txtSearch.PlaceholderText = "Search by name";
            txtSearch.Size = new Size(280, 36);
            txtSearch.TabIndex = 0;
            txtSearch.TabStop = false;
            txtSearch.TextChanged += txtSearch_TextChanged;
            // 
            // gridCard
            // 
            gridCard.BackColor = Color.White;
            gridCard.Controls.Add(grid);
            gridCard.Dock = DockStyle.Fill;
            gridCard.Location = new Point(16, 68);
            gridCard.Name = "gridCard";
            gridCard.Padding = new Padding(2);
            gridCard.Radius = 10;
            gridCard.Size = new Size(728, 364);
            gridCard.TabIndex = 0;
            gridCard.Click += BlankArea_Click;
            // 
            // grid
            // 
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            grid.AllowUserToResizeRows = false;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grid.BackgroundColor = Color.White;
            grid.BorderStyle = BorderStyle.None;
            grid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(248, 249, 252);
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            dataGridViewCellStyle1.ForeColor = Color.FromArgb(107, 114, 128);
            dataGridViewCellStyle1.Padding = new Padding(10, 0, 0, 0);
            dataGridViewCellStyle1.SelectionBackColor = Color.FromArgb(248, 249, 252);
            dataGridViewCellStyle1.SelectionForeColor = Color.FromArgb(107, 114, 128);
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            grid.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            grid.ColumnHeadersHeight = 40;
            grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.White;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9.5F);
            dataGridViewCellStyle2.ForeColor = Color.FromArgb(17, 24, 39);
            dataGridViewCellStyle2.Padding = new Padding(10, 0, 0, 0);
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(238, 240, 255);
            dataGridViewCellStyle2.SelectionForeColor = Color.FromArgb(79, 70, 229);
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            grid.DefaultCellStyle = dataGridViewCellStyle2;
            grid.Dock = DockStyle.Fill;
            grid.EnableHeadersVisualStyles = false;
            grid.GridColor = Color.FromArgb(238, 240, 245);
            grid.Location = new Point(2, 2);
            grid.MultiSelect = false;
            grid.Name = "grid";
            grid.ReadOnly = true;
            grid.RowHeadersVisible = false;
            grid.RowTemplate.Height = 36;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.Size = new Size(724, 360);
            grid.TabIndex = 0;
            grid.CellDoubleClick += grid_CellDoubleClick;
            grid.MouseDown += grid_MouseDown;
            // 
            // lblTotal
            // 
            lblTotal.Dock = DockStyle.Bottom;
            lblTotal.ForeColor = Color.FromArgb(107, 114, 128);
            lblTotal.Location = new Point(16, 432);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(728, 32);
            lblTotal.TabIndex = 2;
            lblTotal.Text = "Total Employees: 0";
            lblTotal.TextAlign = ContentAlignment.MiddleLeft;
            lblTotal.Click += BlankArea_Click;
            // 
            // EmployeesForm
            // 
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.FromArgb(244, 245, 249);
            ClientSize = new Size(760, 480);
            Controls.Add(gridCard);
            Controls.Add(pnlTop);
            Controls.Add(lblTotal);
            Font = new Font("Segoe UI", 9.5F);
            Icon = (Icon)resources.GetObject("$this.Icon");
            MinimumSize = new Size(640, 400);
            Name = "EmployeesForm";
            Padding = new Padding(16);
            StartPosition = FormStartPosition.CenterParent;
            Text = "Employees";
            Load += EmployeesForm_Load;
            Click += BlankArea_Click;
            pnlTop.ResumeLayout(false);
            gridCard.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)grid).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlTop;
        private ModernTextBox txtSearch;
        private ModernButton btnView;
        private ModernButton btnAdd;
        private ModernButton btnEdit;
        private ModernButton btnDelete;
        private CardPanel gridCard;
        private DataGridView grid;
        private Label lblTotal;
    }
}
