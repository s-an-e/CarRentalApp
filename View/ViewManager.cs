using BusinessLogic;
using System;
using System.Collections.Generic;
using System.Windows;
using ViewModel;

namespace View
{
    /// <summary>
    /// Управляет окнами приложения: получает готовые ViewModel
    /// от ViewModelManager и создаёт для них соответствующие View.
    /// Соответствие ViewModel и View хранится в словаре фабрик.
    /// </summary>
    public class ViewManager
    {
        private readonly ViewModelManager _viewModelManager;
        private readonly Dictionary<Type, Func<ViewModelBase, ViewBase>>
            _viewFactories;
        private MainView _mainView;

        /// <summary>
        /// Создаёт ViewManager, создаёт ViewModelManager
        /// и подписывается на его события.
        /// </summary>
        /// <param name="model">Модель (фасад бизнес-логики).</param>
        public ViewManager(IModel model)
        {
            _viewFactories =
                new Dictionary<Type, Func<ViewModelBase, ViewBase>>
                {
                    {
                        typeof(MainViewModel),
                        viewModel => new MainView
                        {
                            DataContext = viewModel
                        }
                    },
                    {
                        typeof(CarEditViewModel),
                        viewModel => new CarEditView
                        {
                            DataContext = viewModel
                        }
                    }
                };

            _viewModelManager = new ViewModelManager(model);
            _viewModelManager.MainViewModelReady +=
                ViewModelManager_MainViewModelReady;
            _viewModelManager.CarEditViewModelReady +=
                ViewModelManager_CarEditViewModelReady;
        }

        /// <summary>
        /// Запускает создание ViewModel.
        /// </summary>
        public void Run()
        {
            _viewModelManager.Start();
        }

        private void ViewModelManager_MainViewModelReady(
            MainViewModel viewModel)
        {
            _mainView = (MainView)CreateView(viewModel);

            Application.Current.MainWindow = _mainView;
            _mainView.Show();
        }

        private void ViewModelManager_CarEditViewModelReady(
            CarEditViewModel viewModel)
        {
            CarEditView view = (CarEditView)CreateView(viewModel);
            view.Owner = _mainView;

            Action<bool> closeHandler = saved =>
            {
                view.DialogResult = saved;
            };

            viewModel.CloseRequested += closeHandler;
            view.ShowDialog();
            viewModel.CloseRequested -= closeHandler;
        }

        private ViewBase CreateView<TViewModel>(TViewModel viewModel)
            where TViewModel : ViewModelBase
        {
            Type viewModelType = typeof(TViewModel);
            Func<ViewModelBase, ViewBase> factory;

            if (!_viewFactories.TryGetValue(
                viewModelType,
                out factory))
            {
                throw new InvalidOperationException(
                    "Для ViewModel " + viewModelType.Name +
                    " не зарегистрировано представление.");
            }

            return factory(viewModel);
        }
    }
}
