namespace CookiesCakesCroissants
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
            //Application.Run(new GroupAdminConsoleForm());
            // Create your main application form.
            GroupAdminConsoleForm mainForm = new GroupAdminConsoleForm();

            // Wait until the main form appears.
            mainForm.Shown += (sender, e) =>
            {
                // Display AdminChecker in front of the main form.
                using (AdminChecker checker = new AdminChecker())
                {
                    DialogResult result = checker.ShowDialog(mainForm);

                    // Cancel closes the entire application.
                    if (result != DialogResult.OK)
                    {
                        mainForm.Close();
                        return;
                    }
                }

                // OK opens your existing LoginForm.
                using (LoginForm login = new LoginForm())
                {
                    DialogResult result = login.ShowDialog(mainForm);

                    // Exit if login is cancelled or unsuccessful.
                    if (result != DialogResult.OK)
                    {
                        mainForm.Close();
                        return;
                    }
                    mainForm.SetUsername(login.LoggedInUsername);
                }
            };

            // Start the main application.
            Application.Run(mainForm);
        }
    }
    
}