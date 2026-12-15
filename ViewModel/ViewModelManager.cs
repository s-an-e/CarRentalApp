using BusinessLogic;
using Shared;
using System;

namespace ViewModel
{
    /// <summary>
    /// Создаёт ViewModel и уведомляет ViewManager
    /// о готовности ViewModel к отображению.
    /// </summary>
    public class ViewModelManager
    {
        private readonly IModel _model;
        private MainViewModel _mainViewModel;

        /// <summary>
        /// Создаёт менеджер ViewModel.
        /// </summary>
        /// <param name="model">Модель (фасад бизнес-логики).</param>
        public ViewModelManager(IModel model)
        {
            _model = model ??
                throw new ArgumentNullException(nameof(model));
        }

        /// <summary>
        /// Событие готовности основной ViewModel.
        /// </summary>
        public event Action<MainViewModel> MainViewModelReady;

        /// <summary>
        /// Событие готовности ViewModel окна
        /// добавления или редактирования.
        /// </summary>
        public event Action<CarEditViewModel> CarEditViewModelReady;

        /// <summary>
        /// Создаёт основную ViewModel и сообщает о её готовности.
        /// </summary>
        public void Start()
        {
            if (_mainViewModel != null)
            {
                return;
            }

            _mainViewModel = new MainViewModel(_model);
            _mainViewModel.AddRequested +=
                MainViewModel_AddRequested;
            _mainViewModel.EditRequested +=
                MainViewModel_EditRequested;

            MainViewModelReady?.Invoke(_mainViewModel);
        }

        private void MainViewModel_AddRequested()
        {
            CarEditViewModel viewModel =
                new CarEditViewModel(_model);
            CarEditViewModelReady?.Invoke(viewModel);
        }

        private void MainViewModel_EditRequested(CarDTO car)
        {
            CarEditViewModel viewModel =
                new CarEditViewModel(_model, car);
            CarEditViewModelReady?.Invoke(viewModel);
        }
    }
}
