using System.ComponentModel;
using System.Drawing.Drawing2D;

namespace FitTrack
{
    // The three looks a PillButton can have.
    public enum PillStyle
    {
        Chip,     // dark grey round button (like "Chest", "Back" in the design)
        Primary,  // lime button for the main action (Add)
        Ghost     // outline only (like "New chat")
    }

    // A button with rounded corners that we draw ourselves, because the normal
    // Windows button cannot be rounded or colored like the design.
    public class PillButton : Button
    {
        private bool isHovered = false;
        private bool isActive = false;

        [DefaultValue(PillStyle.Chip)]
        public PillStyle Style { get; set; } = PillStyle.Chip;

        // 0 means "fully round ends". Any other number is the corner size in pixels.
        [DefaultValue(0)]
        public int CornerRadius { get; set; } = 0;

        // An active chip turns lime. Used for the selected view (Workouts / Body weight).
        [DefaultValue(false)]
        public bool IsActive
        {
            get { return isActive; }
            set { isActive = value; Invalidate(); }
        }

        // Tells Windows that this button paints itself, and shows a hand cursor on hover.
        // FlatStyle.Flat stops Windows dark mode from drawing its own square button over ours.
        public PillButton()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            FlatStyle = FlatStyle.Flat;
            FlatAppearance.BorderSize = 0;
            Cursor = Cursors.Hand;
        }

        // Mouse moved onto the button: redraw it in the hover color.
        protected override void OnMouseEnter(EventArgs e)
        {
            base.OnMouseEnter(e);
            isHovered = true;
            Invalidate();
        }

        // Mouse left the button: redraw it in the normal color.
        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            isHovered = false;
            Invalidate();
        }

        // Draws the rounded button and its text.
        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.Clear(Parent != null ? Parent.BackColor : Theme.Card);
            g.SmoothingMode = SmoothingMode.AntiAlias;

            GetColors(out Color fill, out Color border, out Color text);
            if (Focused && ShowFocusCues)
            {
                border = Theme.Accent; // keyboard users can see which button is selected
            }

            Rectangle box = new Rectangle(0, 0, Width - 1, Height - 1);
            int radius = CornerRadius > 0 ? CornerRadius : Height / 2;
            using GraphicsPath shape = Theme.RoundedRectangle(box, radius);
            using SolidBrush brush = new SolidBrush(fill);
            using Pen pen = new Pen(border);
            g.FillPath(brush, shape);
            g.DrawPath(pen, shape);

            TextRenderer.DrawText(g, Text, Font, box, text,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine);
        }

        // Picks the fill, border and text colors for the current style and state.
        private void GetColors(out Color fill, out Color border, out Color text)
        {
            if (Style == PillStyle.Primary || IsActive)
            {
                fill = isHovered ? Theme.AccentHover : Theme.Accent;
                border = fill;
                text = Theme.AccentText;
            }
            else if (Style == PillStyle.Ghost)
            {
                fill = isHovered ? Theme.Chip : (Parent != null ? Parent.BackColor : Theme.Card);
                border = Theme.BorderStrong;
                text = Theme.Text;
            }
            else
            {
                fill = isHovered ? Theme.ChipHover : Theme.Chip;
                border = Theme.BorderStrong;
                text = Theme.Text;
            }
        }
    }
}
