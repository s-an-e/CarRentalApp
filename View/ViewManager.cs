using BusinessLogic;
using System;
using System.Windows;
using ViewModel;

namespace View
{
    /// <summary>
    /// Управляет окнами приложения: получает готовые ViewModel
    /// от ViewModelManager и создаёт для них соответствующие View.
    /// </summary>
    public class ViewManager
    {
        private readonly ViewModelManager _viewModelManager;
        private MainView _mainView;

        /// <summary>
        /// Создаёт ViewManager, создаёт ViewModelManager
        /// и подписывается на его события.
        /// </summary>
        /// <param name="model">Модель (фасад бизнес-логики).</param>
        public ViewManager(IModel model)
        {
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
            _mainView = new MainView
            {
                DataContext = viewModel
            };

            Application.Current.MainWindow = _mainView;
            _mainView.Show();
        }

        private void ViewModelManager_CarEditViewModelReady(
            CarEditViewModel viewModel)
        {
            CarEditView view = new CarEditView
            {
                DataContext = viewModel,
                Owner = _mainView
            };

            Action<bool> closeHandler = saved =>
            {
                view.DialogResult = saved;
            };

            viewModel.CloseRequested += closeHandler;
            view.ShowDialog();
            viewModel.CloseRequested -= closeHandler;
        }
    }
}
