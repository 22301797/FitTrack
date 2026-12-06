namespace FitTrack
{
    internal static class Program
    {
        // Starting point of the app: set up Windows Forms, catch unexpected errors, open the main window.
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            // Dark title bar, scrollbars and calendar pop-up, to match the dark design.
            // (Microsoft still marks this as "experimental", so we hide that warning.)
#pragma warning disable WFO5001
            Application.SetColorMode(SystemColorMode.Dark);
#pragma warning restore WFO5001

            // If something unexpected goes wrong, show a message instead of crashing the app.
            Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
            Application.ThreadException += ShowUnexpectedError;

            Application.Run(new MainForm());
        }

        // Shows a friendly message for any error we did not expect, so the app keeps running.
        private static void ShowUnexpectedError(object sender, ThreadExceptionEventArgs e)
        {
            MessageBox.Show("Something went wrong:\n" + e.Exception.Message,
                "FitTrack", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
