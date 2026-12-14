namespace ESP8266_CmA
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();
            FormM form = CreateMainFormWithSplash();
            Application.Run(form);
        }

        private static FormM CreateMainFormWithSplash()
        {
            const int splashDurationMs = 3000;
            var splashStart = System.Diagnostics.Stopwatch.StartNew();

            using SplashForm splash = new();
            splash.Show();
            splash.Update();
            Application.DoEvents();

            FormM form;
            try
            {
                form = new FormM(deferRuntimeInitialization: true);
                form.CompleteRuntimeInitialization(status =>
                {
                    splash.SetStatus(status);
                    Application.DoEvents();
                });
            }
            catch
            {
                splash.Close();
                throw;
            }

            while (splashStart.ElapsedMilliseconds < splashDurationMs)
            {
                Application.DoEvents();
                System.Threading.Thread.Sleep(15);
            }

            splash.Close();
            return form;
        }
    }
}
