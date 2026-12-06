namespace FitTrack
{
    // A normal DateTimePicker that draws itself dark. Windows always draws the normal one white.
    // Clicking it still opens the same calendar, and .Value works exactly the same.
    public class DarkDatePicker : DateTimePicker
    {
        // Tells Windows that this control paints itself.
        public DarkDatePicker()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer, true);
        }

        // Removes the white 3D border Windows puts around the control (our rounded frame replaces it).
        protected override CreateParams CreateParams
        {
            get
            {
                const int WS_BORDER = 0x00800000;
                const int WS_EX_CLIENTEDGE = 0x00000200;
                CreateParams settings = base.CreateParams;
                settings.Style &= ~WS_BORDER;
                settings.ExStyle &= ~WS_EX_CLIENTEDGE;
                return settings;
            }
        }

        // Draws the date text on a dark background, with a small arrow on the right.
        protected override void OnPaint(PaintEventArgs e)
        {
            e.Graphics.Clear(Theme.Input);

            Rectangle textArea = new Rectangle(2, 0, Width - 24, Height);
            TextRenderer.DrawText(e.Graphics, Text, Font, textArea, Theme.Text,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter);

            Rectangle arrowArea = new Rectangle(Width - 22, 0, 22, Height);
            TextRenderer.DrawText(e.Graphics, "▾", Font, arrowArea, Theme.Muted,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        }

        // The date changed: redraw so the new date shows.
        protected override void OnValueChanged(EventArgs eventargs)
        {
            base.OnValueChanged(eventargs);
            Invalidate();
        }
    }
}
