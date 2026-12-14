using System.Drawing.Drawing2D;

namespace LeaveTrackerUI
{
    // Central palette so every screen shares the same look.
    public static class Theme
    {
        public static readonly Color Primary = Color.FromArgb(79, 70, 229);
        public static readonly Color PrimaryHover = Color.FromArgb(67, 56, 202);
        public static readonly Color PrimaryPressed = Color.FromArgb(55, 48, 163);
        public static readonly Color PrimarySoft = Color.FromArgb(238, 240, 255);

        public static readonly Color Window = Color.FromArgb(244, 245, 249);
        public static readonly Color Surface = Color.White;
        public static readonly Color Border = Color.FromArgb(226, 229, 236);
        public static readonly Color GridLine = Color.FromArgb(238, 240, 245);
        public static readonly Color HeaderBack = Color.FromArgb(248, 249, 252);

        public static readonly Color Text = Color.FromArgb(17, 24, 39);
        public static readonly Color Muted = Color.FromArgb(107, 114, 128);

        public static readonly Color Danger = Color.FromArgb(220, 38, 38);
        public static readonly Color DangerSoft = Color.FromArgb(254, 242, 242);
        public static readonly Color Success = Color.FromArgb(22, 163, 74);
        public static readonly Color Info = Color.FromArgb(37, 99, 235);
        public static readonly Color InfoSoft = Color.FromArgb(224, 236, 255);

        public static readonly Color Hover = Color.FromArgb(243, 244, 248);
        public static readonly Color Pressed = Color.FromArgb(233, 235, 242);
        public static readonly Color Disabled = Color.FromArgb(243, 244, 246);
        public static readonly Color DisabledText = Color.FromArgb(156, 163, 175);

        public static GraphicsPath RoundRect(RectangleF r, float radius)
        {
            GraphicsPath p = new GraphicsPath();
            float d = Math.Min(radius * 2f, Math.Min(r.Width, r.Height));
            if (d <= 0f)
            {
                p.AddRectangle(r);
                return p;
            }
            p.AddArc(r.X, r.Y, d, d, 180, 90);
            p.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            p.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            p.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            p.CloseFigure();
            return p;
        }
    }

    public class ModernColorTable : ProfessionalColorTable
    {
        private static readonly Color MenuBorderColor = Color.FromArgb(214, 218, 255);

        public ModernColorTable()
        {
            UseSystemColors = false;
        }

        public override Color MenuStripGradientBegin => Color.White;
        public override Color MenuStripGradientEnd => Color.White;
        public override Color ToolStripDropDownBackground => Color.White;
        public override Color ImageMarginGradientBegin => Color.White;
        public override Color ImageMarginGradientMiddle => Color.White;
        public override Color ImageMarginGradientEnd => Color.White;

        public override Color MenuItemSelected => Theme.PrimarySoft;
        public override Color MenuItemSelectedGradientBegin => Theme.PrimarySoft;
        public override Color MenuItemSelectedGradientEnd => Theme.PrimarySoft;
        public override Color MenuItemPressedGradientBegin => Theme.PrimarySoft;
        public override Color MenuItemPressedGradientMiddle => Theme.PrimarySoft;
        public override Color MenuItemPressedGradientEnd => Theme.PrimarySoft;
        public override Color MenuItemBorder => MenuBorderColor;
        public override Color MenuBorder => Theme.Border;

        public override Color SeparatorDark => Theme.Border;
        public override Color SeparatorLight => Color.White;
        public override Color ToolStripBorder => Theme.Border;
        public override Color StatusStripGradientBegin => Color.White;
        public override Color StatusStripGradientEnd => Color.White;
    }

    public class ModernRenderer : ToolStripProfessionalRenderer
    {
        public ModernRenderer() : base(new ModernColorTable())
        {
            RoundedEdges = false;
        }

        protected override void OnRenderItemText(ToolStripItemTextRenderEventArgs e)
        {
            if (e.Item is ToolStripStatusLabel)
                e.TextColor = Theme.Muted;
            else
                e.TextColor = e.Item.Enabled ? Theme.Text : Theme.DisabledText;
            base.OnRenderItemText(e);
        }

        protected override void OnRenderToolStripBorder(ToolStripRenderEventArgs e)
        {
            if (e.ToolStrip is ToolStripDropDown)
            {
                base.OnRenderToolStripBorder(e);
            }
            else if (e.ToolStrip is StatusStrip)
            {
                using Pen pen = new Pen(Theme.Border);
                e.Graphics.DrawLine(pen, 0, 0, e.ToolStrip.Width, 0);
            }
            // The top menu bar gets no border; the header panel under it draws its own line.
        }
    }
}
