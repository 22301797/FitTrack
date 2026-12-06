using System.Drawing.Drawing2D;

namespace FitTrack
{
    // The FitTrack logo: a lime rounded square with a dark dumbbell, drawn with simple shapes.
    public class LogoIcon : Control
    {
        // Turns on smooth drawing, and redraws the logo whenever it changes size.
        public LogoIcon()
        {
            DoubleBuffered = true;
            ResizeRedraw = true;
        }

        // Draws the square, then the dumbbell: one bar in the middle and two plates on each side.
        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.Clear(Parent != null ? Parent.BackColor : Theme.Card);
            g.SmoothingMode = SmoothingMode.AntiAlias;

            Rectangle box = new Rectangle(0, 0, Width - 1, Height - 1);
            using GraphicsPath square = Theme.RoundedRectangle(box, Width / 4);
            using SolidBrush lime = new SolidBrush(Theme.Accent);
            g.FillPath(lime, square);

            // The drawing is planned for a 44 x 44 logo, then scaled to the real size.
            float s = Width / 44f;
            float cx = Width / 2f;
            float cy = Height / 2f;
            using SolidBrush dark = new SolidBrush(Theme.AccentText);
            g.FillRectangle(dark, cx - 8 * s, cy - 1.5f * s, 16 * s, 3 * s);      // bar
            g.FillRectangle(dark, cx - 11 * s, cy - 6 * s, 3 * s, 12 * s);        // left big plate
            g.FillRectangle(dark, cx + 8 * s, cy - 6 * s, 3 * s, 12 * s);         // right big plate
            g.FillRectangle(dark, cx - 14 * s, cy - 3.5f * s, 2.5f * s, 7 * s);   // left small plate
            g.FillRectangle(dark, cx + 11.5f * s, cy - 3.5f * s, 2.5f * s, 7 * s); // right small plate
        }
    }
}
