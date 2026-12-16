
using System;
using System.Windows.Forms;

namespace CampusGrade
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            bool exitApplication = false;

            while (!exitApplication)
            {
                // Open the login screen
                using (LoginForm loginForm = new LoginForm())
                {
                    DialogResult loginResult = loginForm.ShowDialog();

                    // Exit if the login screen is closed
                    // without a successful login
                    if (loginResult != DialogResult.OK)
                    {
                        break;
                    }

                    // Open the dashboard with the logged-in student
                    using (MainForm mainForm =
                        new MainForm(loginForm.LoggedInStudent))
                    {
                        Application.Run(mainForm);

                        // Return to login only when the student logs out
                        if (!mainForm.LogoutRequested)
                        {
                            exitApplication = true;
                        }
                    }
                }
            }
        }
    }
}
