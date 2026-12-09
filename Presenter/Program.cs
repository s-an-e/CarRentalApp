using System;
using BusinessLogic;
using Shared;
using ConsoleApp;
using Ninject;

namespace Presenter
{
    /// <summary>
    /// Точка входа консольного приложения.
    /// </summary>
    internal static class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            using (IKernel kernel =
                new StandardKernel(new SimpleConfigModule()))
            {
                IModel model = kernel.Get<IModel>();

                IView view = new ConsoleView();

                CarPresenter presenter =
                    new CarPresenter(view, model);

                view.Run();
            }
        }
    }
}
