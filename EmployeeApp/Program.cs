using System;
using System.Windows.Forms;

namespace EmployeeApp
{
    internal static class Program
    {
        /// <summary>
        /// Главная точка входа приложения.
        /// Запускает главную форму.
        /// </summary>
        [STAThread]
        private static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new MainForm());
        }
    }
}
