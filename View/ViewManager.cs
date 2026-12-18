using BusinessLogic;
using System;
using System.Collections.Generic;
using System.Windows;
using ViewModel;

namespace View
{
    /// <summary>
    /// Управляет окнами приложения: получает готовые ViewModel
    /// от ViewModelManager и выбирает для них соответствующие View.
    /// Соответствие ViewModel и View хранится в словаре.
    /// </summary>
    public class ViewManager
    {
        private readonly ViewModelManager _viewModelManager;
        private readonly Dictionary<ViewModelBase, ViewBase> _views;
        private MainView _mainView;

        /// <summary>
        /// Создаёт ViewManager, создаёт ViewModelManager
        /// и подписывается на его события.
        /// </summary>
        /// <param name="model">Модель (фасад бизнес-логики).</param>
        public ViewManager(IModel model)
        {
            _views = new Dictionary<ViewModelBase, ViewBase>();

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
            _mainView = (MainView)GetView(viewModel);

            Application.Current.MainWindow = _mainView;
            _mainView.Show();
        }

        private void ViewModelManager_CarEditViewModelReady(
            CarEditViewModel viewModel)
        {
            CarEditView view = (CarEditView)GetView(viewModel);
            view.Owner = _mainView;

            Action<bool> closeHandler = saved =>
            {
                view.DialogResult = saved;
            };

            viewModel.CloseRequested += closeHandler;
            view.ShowDialog();
            viewModel.CloseRequested -= closeHandler;
            _views.Remove(viewModel);
        }

        private ViewBase GetView(ViewModelBase viewModel)
        {
            ViewBase view;

            if (_views.TryGetValue(viewModel, out view))
            {
                return view;
            }

            if (viewModel is MainViewModel)
            {
                view = new MainView();
            }
            else if (viewModel is CarEditViewModel)
            {
                view = new CarEditView();
            }
            else
            {
                throw new InvalidOperationException(
                    "Для данной ViewModel не зарегистрировано представление.");
            }

            view.DataContext = viewModel;
            _views.Add(viewModel, view);
            return view;
        }
    }
}
