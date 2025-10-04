using System;
using System.Windows.Forms;
using UniversityWinForms.Forms;
using UniversityWinForms.Services;

namespace UniversityWinForms
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            AppDomain.CurrentDomain.UnhandledException += (s, e) =>
            {
                MessageBox.Show($"שגיאה כללית: {((Exception)e.ExceptionObject).Message}", "שגיאה", MessageBoxButtons.OK, MessageBoxIcon.Error);
            };
            Application.ThreadException += (s, e) =>
            {
                MessageBox.Show($"שגיאת תצוגה: {e.Exception.Message}", "שגיאה", MessageBoxButtons.OK, MessageBoxIcon.Error);
            };

            DataService.EnsureDataFiles();
            Application.Run(new LoginForm());
        }
    }
}
