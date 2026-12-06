using System.ComponentModel;
using System.Drawing.Drawing2D;

namespace FitTrack
{
    // A panel with rounded corners and a thin border. Used for the two big cards,
    // the "Last time" card, and the frame around every text box.
    public class RoundedPanel : Panel
    {
        private bool childHasFocus = false;

        [DefaultValue(16)]
        public int CornerRadius { get; set; } = 16;

        // Draws the border as a dashed line (like the "What I remember" card).
        [DefaultValue(false)]
        public bool DashedBorder { get; set; } = false;

        // Turns the border lime while the text box inside has focus, so the user sees where they type.
        [DefaultValue(false)]
        public bool HighlightOnFocus { get; set; } = false;

        // Turns on smooth drawing, and redraws the panel whenever it changes size.
        public RoundedPanel()
        {
            DoubleBuffered = true;
            ResizeRedraw = true;
        }

        // Draws the rounded background. The corners outside the curve get the parent's color.
        protected override void OnPaintBackground(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.Clear(Parent != null ? Parent.BackColor : BackColor);
            g.SmoothingMode = SmoothingMode.AntiAlias;

            Rectangle box = new Rectangle(0, 0, Width - 1, Height - 1);
            using GraphicsPath shape = Theme.RoundedRectangle(box, CornerRadius);
            using SolidBrush fill = new SolidBrush(BackColor);
            using Pen border = new Pen(childHasFocus ? Theme.Accent : Theme.Border);
            if (DashedBorder)
            {
                border.DashStyle = DashStyle.Dash;
            }

            g.FillPath(fill, shape);
            g.DrawPath(border, shape);
        }

        // When a control is put inside this panel, listen for it getting and losing focus.
        protected override void OnControlAdded(ControlEventArgs e)
        {
            base.OnControlAdded(e);
            e.Control.Enter += Child_Enter;
            e.Control.Leave += Child_Leave;
        }

        // The text box inside got focus: draw the lime border.
        private void Child_Enter(object sender, EventArgs e)
        {
            if (HighlightOnFocus)
            {
                childHasFocus = true;
                Invalidate();
            }
        }

        // The text box inside lost focus: back to the normal border.
        private void Child_Leave(object sender, EventArgs e)
        {
            childHasFocus = false;
            Invalidate();
        }

        // Clicking the frame (not exactly on the text) still puts the cursor in the text box.
        protected override void OnClick(EventArgs e)
        {
            base.OnClick(e);
            if (Controls.Count > 0)
            {
                Controls[0].Focus();
            }
        }
    }
}
