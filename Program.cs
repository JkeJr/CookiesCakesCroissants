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
                DialogResult result = MessageBox.Show("Before you can access, login is required", "Login Required", MessageBoxButtons.OKCancel);
                if (result != DialogResult.OK)
                {
                    mainForm.Close();
                    return;
                }

                // OK opens your existing LoginForm.
                using (LoginForm login = new LoginForm())
                {
                    DialogResult loginResult = login.ShowDialog(mainForm);

                    // Exit if login is cancelled or unsuccessful.
                    if (loginResult != DialogResult.OK)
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