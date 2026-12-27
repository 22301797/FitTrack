using System.Drawing.Drawing2D;
using System.Runtime.InteropServices;

namespace FitTrack
{
    // All colors of the app in one place, plus two small drawing helpers.
    // To change the look of the whole app, change the colors here.
    public static class Theme
    {
        public static readonly Color Background = Color.FromArgb(11, 15, 12);    // behind the cards
        public static readonly Color Card = Color.FromArgb(18, 23, 20);          // the two big cards
        public static readonly Color CardAlt = Color.FromArgb(21, 27, 23);       // every second table row
        public static readonly Color Input = Color.FromArgb(22, 28, 24);         // text boxes
        public static readonly Color Chip = Color.FromArgb(26, 32, 28);          // round grey buttons
        public static readonly Color ChipHover = Color.FromArgb(36, 44, 38);
        public static readonly Color Border = Color.FromArgb(38, 46, 40);
        public static readonly Color BorderStrong = Color.FromArgb(52, 62, 54);
        public static readonly Color Text = Color.FromArgb(234, 239, 235);
        public static readonly Color Muted = Color.FromArgb(142, 154, 145);      // small grey text
        public static readonly Color Accent = Color.FromArgb(200, 242, 58);      // lime green
        public static readonly Color AccentHover = Color.FromArgb(216, 248, 110);
        public static readonly Color AccentText = Color.FromArgb(14, 18, 10);    // dark text on lime
        public static readonly Color SelectedRow = Color.FromArgb(36, 46, 22);

        // Windows function that changes how a window's title bar looks.
        [DllImport("dwmapi.dll")]
        private static extern int DwmSetWindowAttribute(IntPtr window, int attribute, ref int value, int size);

        // Makes the title bar of a window dark (works on Windows 10 and 11, ignored on older Windows).
        public static void UseDarkTitleBar(Form form)
        {
            int on = 1;
            DwmSetWindowAttribute(form.Handle, 20, ref on, sizeof(int));   // 20 = "use dark mode"
        }

        // Builds a rectangle shape with rounded corners. Every rounded control uses it.
        public static GraphicsPath RoundedRectangle(Rectangle box, int radius)
        {
            var path = new GraphicsPath();
            int diameter = Math.Min(radius * 2, Math.Min(box.Width, box.Height));
            if (diameter <= 0)
            {
                path.AddRectangle(box);
                return path;
            }

            path.AddArc(box.X, box.Y, diameter, diameter, 180, 90);                                // top-left
            path.AddArc(box.Right - diameter, box.Y, diameter, diameter, 270, 90);                 // top-right
            path.AddArc(box.Right - diameter, box.Bottom - diameter, diameter, diameter, 0, 90);   // bottom-right
            path.AddArc(box.X, box.Bottom - diameter, diameter, diameter, 90, 90);                 // bottom-left
            path.CloseFigure();
            return path;
        }

        // Gives a table (DataGridView) the dark look: dark rows, grey headers, lime selected row.
        public static void StyleGrid(DataGridView grid)
        {
            grid.BorderStyle = BorderStyle.None;
            grid.BackgroundColor = Card;
            grid.GridColor = Border;
            grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            grid.EnableHeadersVisualStyles = false; // otherwise Windows draws light headers
            grid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            grid.ColumnHeadersHeight = 40;
            grid.RowTemplate.Height = 40;

            grid.ColumnHeadersDefaultCellStyle.BackColor = Card;
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Muted;
            grid.ColumnHeadersDefaultCellStyle.SelectionBackColor = Card;
            grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            grid.ColumnHeadersDefaultCellStyle.Padding = new Padding(10, 0, 0, 0);

            grid.DefaultCellStyle.BackColor = Card;
            grid.DefaultCellStyle.ForeColor = Text;
            grid.DefaultCellStyle.SelectionBackColor = SelectedRow;
            grid.DefaultCellStyle.SelectionForeColor = Accent;
            grid.DefaultCellStyle.Font = new Font("Segoe UI", 10F);
            grid.DefaultCellStyle.Padding = new Padding(10, 0, 0, 0);
            grid.AlternatingRowsDefaultCellStyle.BackColor = CardAlt;
        }
    }
}
