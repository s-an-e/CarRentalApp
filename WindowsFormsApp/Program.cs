using System;
using System.Windows.Forms;
using BusinessLogic;
using Ninject;
using Presenter;

namespace WindowsFormsApp
{
    internal static class Program
    {
        /// <summary>
        /// Главная точка входа приложения.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Создаём DI-контейнер и регистрируем зависимости.
            using (IKernel kernel =
                new StandardKernel(new SimpleConfigModule()))
            {
                // Получаем модель через Ninject.
                IModel model = kernel.Get<IModel>();

                // Создаём представление.
                Form1 view = new Form1();

                // Связываем представление и модель через Presenter.
                new CarPresenter(view, model);

                // Запускаем приложение.
                Application.Run(view);
            }
        }
    }
}
