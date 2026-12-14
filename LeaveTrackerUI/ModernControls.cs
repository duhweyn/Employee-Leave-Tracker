using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Drawing.Drawing2D;

namespace LeaveTrackerUI
{
    // ------------------------------------------------------------------
    // Rounded white panel with a thin border. Used as the "card" look.
    // ------------------------------------------------------------------
    public class CardPanel : Panel
    {
        private int radius = 12;
        private Color borderColor = Theme.Border;

        public CardPanel()
        {
            SetStyle(ControlStyles.ResizeRedraw | ControlStyles.OptimizedDoubleBuffer, true);
            BackColor = Color.White;
        }

        [DefaultValue(12)]
        public int Radius
        {
            get => radius;
            set { radius = value; Invalidate(); }
        }

        public Color BorderColor
        {
            get => borderColor;
            set { borderColor = value; Invalidate(); }
        }

        private bool ShouldSerializeBorderColor() => borderColor != Theme.Border;
        private void ResetBorderColor() => BorderColor = Theme.Border;

        protected override void OnPaintBackground(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.Clear(Parent?.BackColor ?? SystemColors.Control);
            g.SmoothingMode = SmoothingMode.AntiAlias;

            RectangleF r = new RectangleF(0.5f, 0.5f, Width - 1.5f, Height - 1.5f);
            using GraphicsPath path = Theme.RoundRect(r, radius);
            using SolidBrush fill = new SolidBrush(BackColor);
            using Pen pen = new Pen(borderColor);
            g.FillPath(fill, path);
            g.DrawPath(pen, path);
        }
    }

    // White strip across the top of a window with a line underneath.
    public class HeaderPanel : Panel
    {
        public HeaderPanel()
        {
            SetStyle(ControlStyles.ResizeRedraw | ControlStyles.OptimizedDoubleBuffer, true);
            BackColor = Color.White;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            using Pen pen = new Pen(Theme.Border);
            e.Graphics.DrawLine(pen, 0, Height - 1, Width, Height - 1);
        }
    }

    // ------------------------------------------------------------------
    // Flat rounded button: Primary (indigo), Secondary (outlined), Danger.
    // ------------------------------------------------------------------
    public enum ButtonKind
    {
        Primary,
        Secondary,
        Danger
    }

    public class ModernButton : Button
    {
        private bool hover;
        private bool pressed;
        private ButtonKind kind = ButtonKind.Primary;

        public ModernButton()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            FlatStyle = FlatStyle.Flat;
            FlatAppearance.BorderSize = 0;
            Cursor = Cursors.Hand;
            Font = new Font("Segoe UI Semibold", 9.5F);
            Size = new Size(100, 36);
        }

        [DefaultValue(ButtonKind.Primary)]
        public ButtonKind Kind
        {
            get => kind;
            set { kind = value; Invalidate(); }
        }

        protected override void OnMouseEnter(EventArgs e) { hover = true; Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { hover = false; pressed = false; Invalidate(); base.OnMouseLeave(e); }
        protected override void OnMouseDown(MouseEventArgs mevent) { pressed = true; Invalidate(); base.OnMouseDown(mevent); }
        protected override void OnMouseUp(MouseEventArgs mevent) { pressed = false; Invalidate(); base.OnMouseUp(mevent); }
        protected override void OnEnabledChanged(EventArgs e) { Invalidate(); base.OnEnabledChanged(e); }
        protected override void OnGotFocus(EventArgs e) { Invalidate(); base.OnGotFocus(e); }
        protected override void OnLostFocus(EventArgs e) { Invalidate(); base.OnLostFocus(e); }

        protected override void OnPaint(PaintEventArgs pevent)
        {
            Graphics g = pevent.Graphics;
            g.Clear(Parent?.BackColor ?? BackColor);
            g.SmoothingMode = SmoothingMode.AntiAlias;

            Color fill, border, fore;
            if (!Enabled)
            {
                fill = Theme.Disabled;
                border = Theme.Border;
                fore = Theme.DisabledText;
            }
            else if (kind == ButtonKind.Primary)
            {
                fill = pressed ? Theme.PrimaryPressed : hover ? Theme.PrimaryHover : Theme.Primary;
                border = fill;
                fore = Color.White;
            }
            else if (kind == ButtonKind.Danger)
            {
                fill = pressed ? Color.FromArgb(254, 226, 226) : hover ? Theme.DangerSoft : Color.White;
                border = hover || pressed ? Color.FromArgb(252, 165, 165) : Theme.Border;
                fore = Theme.Danger;
            }
            else
            {
                fill = pressed ? Theme.Pressed : hover ? Theme.Hover : Color.White;
                border = Theme.Border;
                fore = Theme.Text;
            }

            if (Enabled && Focused && ShowFocusCues)
                border = kind == ButtonKind.Primary ? Theme.PrimarySoft : Theme.Primary;

            RectangleF r = new RectangleF(0.5f, 0.5f, Width - 1.5f, Height - 1.5f);
            using GraphicsPath path = Theme.RoundRect(r, 8);
            using SolidBrush brush = new SolidBrush(fill);
            using Pen pen = new Pen(border, Enabled && Focused && ShowFocusCues ? 2f : 1f);
            g.FillPath(brush, path);
            g.DrawPath(pen, path);

            TextRenderer.DrawText(g, Text, Font, ClientRectangle, fore,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter |
                TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
        }
    }

    // ------------------------------------------------------------------
    // Rounded text box. Works like a normal TextBox for the members the
    // app uses: Text, TextChanged, PasswordChar, PlaceholderText,
    // MaxLength, Clear() and Focus().
    // ------------------------------------------------------------------
    public class ModernTextBox : UserControl
    {
        private readonly TextBox inner = new TextBox();
        private bool hasFocus;

        public ModernTextBox()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);

            inner.BorderStyle = BorderStyle.None;
            inner.BackColor = Color.White;
            inner.ForeColor = Theme.Text;
            inner.GotFocus += (s, e) => { hasFocus = true; Invalidate(); };
            inner.LostFocus += (s, e) => { hasFocus = false; Invalidate(); };
            inner.TextChanged += (s, e) => OnTextChanged(e);
            Controls.Add(inner);

            Font = new Font("Segoe UI", 10F);
            Cursor = Cursors.IBeam;
            Size = new Size(240, 36);
            TabStop = false;
        }

        [AllowNull]
        [DefaultValue("")]
        public override string Text
        {
            get => inner.Text;
            set => inner.Text = value ?? "";
        }

        [DefaultValue('\0')]
        public char PasswordChar
        {
            get => inner.PasswordChar;
            set => inner.PasswordChar = value;
        }

        [DefaultValue("")]
        public string PlaceholderText
        {
            get => inner.PlaceholderText;
            set => inner.PlaceholderText = value;
        }

        [DefaultValue(32767)]
        public int MaxLength
        {
            get => inner.MaxLength;
            set => inner.MaxLength = value;
        }

        public void Clear() => inner.Clear();

        public new bool Focus() => inner.Focus();

        protected override void OnGotFocus(EventArgs e)
        {
            base.OnGotFocus(e);
            if (!inner.Focused) inner.Focus();
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            inner.Focus();
        }

        protected override void OnFontChanged(EventArgs e)
        {
            base.OnFontChanged(e);
            inner.Font = Font;
            PerformLayout();
        }

        protected override void OnEnabledChanged(EventArgs e)
        {
            base.OnEnabledChanged(e);
            inner.BackColor = Enabled ? Color.White : Theme.Disabled;
            Invalidate();
        }

        protected override void OnLayout(LayoutEventArgs e)
        {
            base.OnLayout(e);
            inner.Left = 12;
            inner.Width = Math.Max(10, Width - 24);
            inner.Top = Math.Max(0, (Height - inner.Height) / 2);
        }

        protected override void OnPaintBackground(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.Clear(Parent?.BackColor ?? Color.White);
            g.SmoothingMode = SmoothingMode.AntiAlias;

            RectangleF r = new RectangleF(0.5f, 0.5f, Width - 1.5f, Height - 1.5f);
            using GraphicsPath path = Theme.RoundRect(r, 8);
            using SolidBrush fill = new SolidBrush(Enabled ? Color.White : Theme.Disabled);
            using Pen pen = new Pen(hasFocus ? Theme.Primary : Theme.Border, hasFocus ? 1.6f : 1f);
            g.FillPath(fill, path);
            g.DrawPath(pen, path);
        }
    }

    // ------------------------------------------------------------------
    // Label drawn as a rounded pill / box (user chip, "Available" chip,
    // security question box).
    // ------------------------------------------------------------------
    public class ChipLabel : Label
    {
        private Color fillColor = Theme.PrimarySoft;
        private int radius = -1;   // -1 = fully rounded pill

        public ChipLabel()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.ResizeRedraw, true);
            AutoSize = false;
            Padding = new Padding(12, 0, 12, 0);
            ForeColor = Theme.Primary;
        }

        public Color FillColor
        {
            get => fillColor;
            set { fillColor = value; Invalidate(); }
        }

        private bool ShouldSerializeFillColor() => fillColor != Theme.PrimarySoft;
        private void ResetFillColor() => FillColor = Theme.PrimarySoft;

        [DefaultValue(-1)]
        public int Radius
        {
            get => radius;
            set { radius = value; Invalidate(); }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.Clear(Parent?.BackColor ?? BackColor);
            g.SmoothingMode = SmoothingMode.AntiAlias;

            RectangleF r = new RectangleF(0, 0, Width - 1, Height - 1);
            float rad = radius < 0 ? Height / 2f : radius;
            using GraphicsPath path = Theme.RoundRect(r, rad);
            using SolidBrush brush = new SolidBrush(fillColor);
            g.FillPath(brush, path);

            TextFormatFlags flags = TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine |
                                    TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix;
            switch (TextAlign)
            {
                case ContentAlignment.TopLeft:
                case ContentAlignment.MiddleLeft:
                case ContentAlignment.BottomLeft:
                    flags |= TextFormatFlags.Left;
                    break;
                case ContentAlignment.TopRight:
                case ContentAlignment.MiddleRight:
                case ContentAlignment.BottomRight:
                    flags |= TextFormatFlags.Right;
                    break;
                default:
                    flags |= TextFormatFlags.HorizontalCenter;
                    break;
            }

            Rectangle textRect = new Rectangle(Padding.Left, 0, Math.Max(1, Width - Padding.Horizontal), Height);
            TextRenderer.DrawText(g, Text, Font, textRect, ForeColor, flags);
        }
    }

    // ------------------------------------------------------------------
    // Small calendar-with-check badge shown on the login and main screens.
    // ------------------------------------------------------------------
    public class LogoBadge : Control
    {
        public LogoBadge()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.ResizeRedraw, true);
            Size = new Size(72, 72);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.Clear(Parent?.BackColor ?? BackColor);
            g.SmoothingMode = SmoothingMode.AntiAlias;

            float s = Math.Min(Width, Height) - 1f;

            using (GraphicsPath tile = Theme.RoundRect(new RectangleF(0, 0, s, s), s * 0.28f))
            using (SolidBrush tileBrush = new SolidBrush(Theme.PrimarySoft))
                g.FillPath(tileBrush, tile);

            // calendar body
            RectangleF body = new RectangleF(s * 0.22f, s * 0.27f, s * 0.54f, s * 0.46f);
            using (GraphicsPath bodyPath = Theme.RoundRect(body, s * 0.07f))
            {
                using (SolidBrush white = new SolidBrush(Color.White))
                    g.FillPath(white, bodyPath);

                g.SetClip(bodyPath);
                using (SolidBrush head = new SolidBrush(Theme.Primary))
                    g.FillRectangle(head, body.X, body.Y, body.Width, s * 0.13f);
                g.ResetClip();

                using Pen outline = new Pen(Theme.Primary, Math.Max(1.5f, s * 0.03f));
                g.DrawPath(outline, bodyPath);
            }

            // binder rings
            using (Pen ring = new Pen(Theme.Primary, Math.Max(2f, s * 0.04f)))
            {
                ring.StartCap = LineCap.Round;
                ring.EndCap = LineCap.Round;
                g.DrawLine(ring, s * 0.36f, s * 0.21f, s * 0.36f, s * 0.31f);
                g.DrawLine(ring, s * 0.62f, s * 0.21f, s * 0.62f, s * 0.31f);
            }

            // date dots
            using (SolidBrush dot = new SolidBrush(Color.FromArgb(150, Theme.Primary)))
            {
                float d = s * 0.055f;
                for (int row = 0; row < 2; row++)
                    for (int col = 0; col < 3; col++)
                        g.FillEllipse(dot, s * 0.30f + col * s * 0.13f, s * 0.47f + row * s * 0.10f, d, d);
            }

            // check badge
            float cs = s * 0.34f;
            RectangleF circle = new RectangleF(s * 0.60f, s * 0.58f, cs, cs);
            using (SolidBrush ringBrush = new SolidBrush(Color.White))
                g.FillEllipse(ringBrush, circle.X - 2, circle.Y - 2, cs + 4, cs + 4);
            using (SolidBrush teal = new SolidBrush(Color.FromArgb(20, 184, 166)))
                g.FillEllipse(teal, circle);

            float cx = circle.X + cs / 2f;
            float cy = circle.Y + cs / 2f;
            using Pen tick = new Pen(Color.White, Math.Max(2f, s * 0.04f));
            tick.StartCap = LineCap.Round;
            tick.EndCap = LineCap.Round;
            tick.LineJoin = LineJoin.Round;
            g.DrawLines(tick, new PointF[]
            {
                new PointF(cx - cs * 0.22f, cy),
                new PointF(cx - cs * 0.05f, cy + cs * 0.17f),
                new PointF(cx + cs * 0.24f, cy - cs * 0.16f)
            });
        }
    }

    // ------------------------------------------------------------------
    // Summary card (icon + caption + big value) for the bottom of the main screen.
    // ------------------------------------------------------------------
    public enum StatIcon
    {
        List,
        Calendar,
        Ring
    }

    public class StatCard : CardPanel
    {
        private readonly Font captionFont = new Font("Segoe UI", 9F);
        private readonly Font valueFont = new Font("Segoe UI Semibold", 14F);
        private string caption = "";
        private string valueText = "";
        private Color valueColor = Theme.Text;
        private Color accent = Theme.Primary;
        private float progress = 1f;
        private StatIcon iconKind = StatIcon.List;

        [DefaultValue("")]
        public string Caption { get => caption; set { caption = value; Invalidate(); } }

        [DefaultValue("")]
        public string ValueText { get => valueText; set { valueText = value; Invalidate(); } }

        public Color ValueColor { get => valueColor; set { valueColor = value; Invalidate(); } }
        private bool ShouldSerializeValueColor() => valueColor != Theme.Text;
        private void ResetValueColor() => ValueColor = Theme.Text;

        public Color Accent { get => accent; set { accent = value; Invalidate(); } }
        private bool ShouldSerializeAccent() => accent != Theme.Primary;
        private void ResetAccent() => Accent = Theme.Primary;

        [DefaultValue(1f)]
        public float Progress
        {
            get => progress;
            set { progress = Math.Clamp(value, 0f, 1f); Invalidate(); }
        }

        [DefaultValue(StatIcon.List)]
        public StatIcon IconKind { get => iconKind; set { iconKind = value; Invalidate(); } }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                captionFont.Dispose();
                valueFont.Dispose();
            }
            base.Dispose(disposing);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            const float size = 46f;
            RectangleF tile = new RectangleF(18, (Height - size) / 2f, size, size);

            if (iconKind == StatIcon.Ring)
            {
                DrawRing(g, tile);
            }
            else
            {
                using (GraphicsPath path = Theme.RoundRect(tile, 12))
                using (SolidBrush soft = new SolidBrush(Color.FromArgb(30, accent)))
                    g.FillPath(soft, path);

                if (iconKind == StatIcon.List) DrawList(g, tile);
                else DrawCalendar(g, tile);
            }

            int tx = (int)(tile.Right + 14);
            int top = (Height - 46) / 2;
            TextFormatFlags flags = TextFormatFlags.Left | TextFormatFlags.Top | TextFormatFlags.SingleLine |
                                    TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix;
            int w = Math.Max(10, Width - tx - 10);
            TextRenderer.DrawText(g, caption, captionFont, new Rectangle(tx, top, w, 18), Theme.Muted, flags);
            TextRenderer.DrawText(g, valueText, valueFont, new Rectangle(tx, top + 19, w, 28), valueColor, flags);
        }

        private void DrawRing(Graphics g, RectangleF tile)
        {
            RectangleF r = RectangleF.Inflate(tile, -4, -4);
            using Pen track = new Pen(Color.FromArgb(232, 234, 244), 6f);
            g.DrawEllipse(track, r);
            if (progress > 0f)
            {
                using Pen arc = new Pen(accent, 6f);
                arc.StartCap = LineCap.Round;
                arc.EndCap = LineCap.Round;
                g.DrawArc(arc, r, -90f, Math.Min(359.9f, 360f * progress));
            }
        }

        private void DrawList(Graphics g, RectangleF tile)
        {
            int[] alphas = { 255, 170, 110 };
            float barW = 22f;
            float x = tile.X + (tile.Width - barW) / 2f;
            for (int i = 0; i < 3; i++)
            {
                RectangleF bar = new RectangleF(x, tile.Y + 12 + i * 8, barW, 6);
                using GraphicsPath p = Theme.RoundRect(bar, 3);
                using SolidBrush b = new SolidBrush(Color.FromArgb(alphas[i], accent));
                g.FillPath(b, p);
            }
        }

        private void DrawCalendar(Graphics g, RectangleF tile)
        {
            RectangleF body = new RectangleF(tile.X + 11, tile.Y + 13, 24, 22);
            using GraphicsPath p = Theme.RoundRect(body, 4);
            using Pen pen = new Pen(accent, 2f);
            g.DrawPath(pen, p);
            g.DrawLine(pen, body.X, body.Y + 7, body.Right, body.Y + 7);

            pen.StartCap = LineCap.Round;
            pen.EndCap = LineCap.Round;
            g.DrawLine(pen, body.X + 7, body.Y - 3, body.X + 7, body.Y + 2);
            g.DrawLine(pen, body.Right - 7, body.Y - 3, body.Right - 7, body.Y + 2);

            using SolidBrush dot = new SolidBrush(accent);
            g.FillEllipse(dot, body.X + 5, body.Y + 12, 3.5f, 3.5f);
            g.FillEllipse(dot, body.X + 10.5f, body.Y + 12, 3.5f, 3.5f);
            g.FillEllipse(dot, body.X + 16, body.Y + 12, 3.5f, 3.5f);
        }
    }
}
