using BusinessLogic;
using Ninject;
using System.Windows;

namespace View
{
    /// <summary>
    /// Точка входа WPF-приложения.
    /// Создаёт DI-контейнер и запускает ViewManager.
    /// </summary>
    public partial class App : Application
    {
        private IKernel _kernel;

        /// <summary>
        /// Запускает приложение и создаёт ViewManager.
        /// </summary>
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            _kernel = new StandardKernel(
                new SimpleConfigModule());
            IModel model = _kernel.Get<IModel>();

            ViewManager viewManager =
                new ViewManager(model);
            viewManager.Run();
        }

        /// <summary>
        /// Освобождает DI-контейнер при завершении приложения.
        /// </summary>
        protected override void OnExit(ExitEventArgs e)
        {
            _kernel?.Dispose();
            base.OnExit(e);
        }
    }
}
