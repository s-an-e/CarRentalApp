using BusinessLogic;
using Model;
using Shared;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Windows.Input;

namespace ViewModel
{
    /// <summary>
    /// ViewModel главного окна приложения.
    /// Хранит список автомобилей в DTO, среднюю цену,
    /// выбранный автомобиль и команды пользователя.
    /// </summary>
    public class MainViewModel : ViewModelBase
    {
        private readonly IModel _model;
        private readonly RelayCommand _editCommand;
        private readonly RelayCommand _deleteCommand;

        private BindingList<CarDTO> _cars;
        private BindingList<CarGroup> _groups;
        private CarDTO _selectedCar;
        private double _averagePrice;
        private string _message;

        /// <summary>
        /// Создаёт ViewModel, подписывается на изменения модели
        /// и загружает начальные данные.
        /// </summary>
        /// <param name="model">Модель (фасад бизнес-логики).</param>
        public MainViewModel(IModel model)
        {
            _model = model ??
                throw new ArgumentNullException(nameof(model));

            _cars = new BindingList<CarDTO>();
            _groups = new BindingList<CarGroup>();
            _message = string.Empty;

            AddCommand = new RelayCommand(RequestAdd);
            _editCommand = new RelayCommand(
                RequestEdit,
                CanEditOrDelete);
            EditCommand = _editCommand;
            _deleteCommand = new RelayCommand(
                DeleteCar,
                CanEditOrDelete);
            DeleteCommand = _deleteCommand;
            GroupCommand = new RelayCommand(GroupCars);

            _model.DataChanged += Model_DataChanged;
            _model.OnDataChanged();
        }

        /// <summary>
        /// Список автомобилей для отображения.
        /// </summary>
        public BindingList<CarDTO> Cars
        {
            get
            {
                return _cars;
            }
            private set
            {
                _cars = value;
                OnPropertyChanged(nameof(Cars));
            }
        }

        /// <summary>
        /// Сгруппированные автомобили для панели группировки.
        /// </summary>
        public BindingList<CarGroup> Groups
        {
            get
            {
                return _groups;
            }
            private set
            {
                _groups = value;
                OnPropertyChanged(nameof(Groups));
            }
        }

        /// <summary>
        /// Автомобиль, выбранный в таблице.
        /// </summary>
        public CarDTO SelectedCar
        {
            get
            {
                return _selectedCar;
            }
            set
            {
                if (_selectedCar == value)
                {
                    return;
                }

                _selectedCar = value;
                OnPropertyChanged(nameof(SelectedCar));
                _editCommand.RaiseCanExecuteChanged();
                _deleteCommand.RaiseCanExecuteChanged();
            }
        }

        /// <summary>
        /// Средняя стоимость аренды автомобилей за сутки.
        /// </summary>
        public double AveragePrice
        {
            get
            {
                return _averagePrice;
            }
            private set
            {
                if (_averagePrice == value)
                {
                    return;
                }

                _averagePrice = value;
                OnPropertyChanged(nameof(AveragePrice));
            }
        }

        /// <summary>
        /// Сообщение пользователю об ошибке или результате операции.
        /// </summary>
        public string Message
        {
            get
            {
                return _message;
            }
            private set
            {
                if (_message == value)
                {
                    return;
                }

                _message = value;
                OnPropertyChanged(nameof(Message));
            }
        }

        /// <summary>
        /// Команда добавления автомобиля.
        /// </summary>
        public ICommand AddCommand { get; }

        /// <summary>
        /// Команда изменения выбранного автомобиля.
        /// </summary>
        public ICommand EditCommand { get; }

        /// <summary>
        /// Команда удаления выбранного автомобиля.
        /// </summary>
        public ICommand DeleteCommand { get; }

        /// <summary>
        /// Команда группировки автомобилей по классам.
        /// </summary>
        public ICommand GroupCommand { get; }

        /// <summary>
        /// Событие запроса на открытие окна добавления.
        /// ViewModel не создаёт представление самостоятельно.
        /// </summary>
        public event Action AddRequested;

        /// <summary>
        /// Событие запроса на открытие окна редактирования.
        /// </summary>
        public event Action<CarDTO> EditRequested;

        private bool CanEditOrDelete()
        {
            return SelectedCar != null;
        }

        private void RequestAdd()
        {
            Message = string.Empty;
            AddRequested?.Invoke();
        }

        private void RequestEdit()
        {
            if (SelectedCar == null)
            {
                Message = "Выберите автомобиль в таблице.";
                return;
            }

            Message = string.Empty;
            EditRequested?.Invoke(SelectedCar);
        }

        private void DeleteCar()
        {
            if (SelectedCar == null)
            {
                Message = "Выберите автомобиль в таблице.";
                return;
            }

            try
            {
                _model.Delete(SelectedCar.Id);
                Message = "Автомобиль удалён.";
            }
            catch (Exception ex)
            {
                Message = ex.Message;
            }
        }

        private void GroupCars()
        {
            try
            {
                Dictionary<string, List<Car>> groupedCars =
                    _model.GroupCars();

                List<CarGroup> groups = groupedCars
                    .Select(group => new CarGroup(
                        group.Key,
                        group.Value.ToDtoList()))
                    .ToList();

                Groups = new BindingList<CarGroup>(groups);
                Message = groups.Count == 0
                    ? "Список пуст."
                    : string.Empty;
            }
            catch (Exception ex)
            {
                Message = ex.Message;
            }
        }

        private void Model_DataChanged(
            object sender,
            CarsChangedEventArgs e)
        {
            Cars = new BindingList<CarDTO>(
                e.Cars.ToDtoList());
            AveragePrice = e.AveragePrice;
            Groups = new BindingList<CarGroup>();
            SelectedCar = null;
        }
    }
}
