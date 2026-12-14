namespace LeaveTrackerUI
{
    partial class LoginForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(LoginForm));
            pnlCard = new CardPanel();
            linkCreate = new LinkLabel();
            linkForgot = new LinkLabel();
            button1 = new ModernButton();
            textBox2 = new ModernTextBox();
            label2 = new Label();
            textBox1 = new ModernTextBox();
            label1 = new Label();
            lblSubtitle = new Label();
            label3 = new Label();
            logoBadge = new PictureBox();
            pnlCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)logoBadge).BeginInit();
            SuspendLayout();
            // 
            // pnlCard
            // 
            pnlCard.BackColor = Color.White;
            pnlCard.Controls.Add(linkCreate);
            pnlCard.Controls.Add(linkForgot);
            pnlCard.Controls.Add(button1);
            pnlCard.Controls.Add(textBox2);
            pnlCard.Controls.Add(label2);
            pnlCard.Controls.Add(textBox1);
            pnlCard.Controls.Add(label1);
            pnlCard.Controls.Add(lblSubtitle);
            pnlCard.Controls.Add(label3);
            pnlCard.Controls.Add(logoBadge);
            pnlCard.Location = new Point(24, 24);
            pnlCard.Name = "pnlCard";
            pnlCard.Radius = 14;
            pnlCard.Size = new Size(352, 436);
            pnlCard.TabIndex = 0;
            // 
            // linkCreate
            // 
            linkCreate.ActiveLinkColor = Color.FromArgb(55, 48, 163);
            linkCreate.Font = new Font("Segoe UI", 9F);
            linkCreate.LinkBehavior = LinkBehavior.HoverUnderline;
            linkCreate.LinkColor = Color.FromArgb(79, 70, 229);
            linkCreate.Location = new Point(180, 400);
            linkCreate.Name = "linkCreate";
            linkCreate.Size = new Size(140, 20);
            linkCreate.TabIndex = 9;
            linkCreate.TabStop = true;
            linkCreate.Text = "Create account";
            linkCreate.TextAlign = ContentAlignment.TopRight;
            linkCreate.VisitedLinkColor = Color.FromArgb(79, 70, 229);
            linkCreate.LinkClicked += linkCreate_LinkClicked;
            // 
            // linkForgot
            // 
            linkForgot.ActiveLinkColor = Color.FromArgb(55, 48, 163);
            linkForgot.Font = new Font("Segoe UI", 9F);
            linkForgot.LinkBehavior = LinkBehavior.HoverUnderline;
            linkForgot.LinkColor = Color.FromArgb(79, 70, 229);
            linkForgot.Location = new Point(32, 400);
            linkForgot.Name = "linkForgot";
            linkForgot.Size = new Size(140, 20);
            linkForgot.TabIndex = 8;
            linkForgot.TabStop = true;
            linkForgot.Text = "Forgot password?";
            linkForgot.VisitedLinkColor = Color.FromArgb(79, 70, 229);
            linkForgot.LinkClicked += linkForgot_LinkClicked;
            // 
            // button1
            // 
            button1.FlatStyle = FlatStyle.Flat;
            button1.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            button1.Location = new Point(32, 342);
            button1.Name = "button1";
            button1.Size = new Size(288, 42);
            button1.TabIndex = 7;
            button1.Text = "Sign In";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // textBox2
            // 
            textBox2.Font = new Font("Segoe UI", 10F);
            textBox2.Location = new Point(32, 282);
            textBox2.Name = "textBox2";
            textBox2.PasswordChar = '●';
            textBox2.PlaceholderText = "Enter your password";
            textBox2.Size = new Size(288, 38);
            textBox2.TabIndex = 6;
            textBox2.TabStop = false;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            label2.ForeColor = Color.FromArgb(17, 24, 39);
            label2.Location = new Point(32, 262);
            label2.Name = "label2";
            label2.Size = new Size(57, 15);
            label2.TabIndex = 5;
            label2.Text = "Password";
            // 
            // textBox1
            // 
            textBox1.Font = new Font("Segoe UI", 10F);
            textBox1.Location = new Point(32, 212);
            textBox1.Name = "textBox1";
            textBox1.PlaceholderText = "Enter your username";
            textBox1.Size = new Size(288, 38);
            textBox1.TabIndex = 4;
            textBox1.TabStop = false;
            textBox1.TextChanged += textBox1_TextChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            label1.ForeColor = Color.FromArgb(17, 24, 39);
            label1.Location = new Point(32, 192);
            label1.Name = "label1";
            label1.Size = new Size(60, 15);
            label1.TabIndex = 3;
            label1.Text = "Username";
            // 
            // lblSubtitle
            // 
            lblSubtitle.Font = new Font("Segoe UI", 9.5F);
            lblSubtitle.ForeColor = Color.FromArgb(107, 114, 128);
            lblSubtitle.Location = new Point(0, 148);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(352, 20);
            lblSubtitle.TabIndex = 2;
            lblSubtitle.Text = "Sign in to manage your leave requests";
            lblSubtitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label3
            // 
            label3.Font = new Font("Segoe UI Semibold", 17F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.FromArgb(17, 24, 39);
            label3.Location = new Point(0, 112);
            label3.Name = "label3";
            label3.Size = new Size(352, 34);
            label3.TabIndex = 1;
            label3.Text = "Employee Leave Tracker";
            label3.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // logoBadge
            // 
            logoBadge.Image = Properties.Resources.logo;
            logoBadge.Location = new Point(140, 28);
            logoBadge.Name = "logoBadge";
            logoBadge.Size = new Size(72, 72);
            logoBadge.SizeMode = PictureBoxSizeMode.Zoom;
            logoBadge.TabIndex = 0;
            logoBadge.TabStop = false;
            // 
            // LoginForm
            // 
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.FromArgb(244, 245, 249);
            ClientSize = new Size(400, 484);
            Controls.Add(pnlCard);
            Font = new Font("Segoe UI", 9.5F);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximizeBox = false;
            Name = "LoginForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Login";
            pnlCard.ResumeLayout(false);
            pnlCard.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)logoBadge).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private CardPanel pnlCard;
        private PictureBox logoBadge;
        private Label label3;
        private Label lblSubtitle;
        private Label label1;
        private ModernTextBox textBox1;
        private Label label2;
        private ModernTextBox textBox2;
        private ModernButton button1;
        private LinkLabel linkForgot;
        private LinkLabel linkCreate;
    }
}
