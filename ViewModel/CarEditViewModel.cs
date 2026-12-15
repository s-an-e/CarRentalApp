using BusinessLogic;
using Model;
using Shared;
using System;
using System.Globalization;
using System.Windows.Input;

namespace ViewModel
{
    /// <summary>
    /// ViewModel окна добавления или редактирования автомобиля.
    /// Проверяет введённые данные и сохраняет автомобиль
    /// через бизнес-логику.
    /// </summary>
    public class CarEditViewModel : ViewModelBase
    {
        private readonly IModel _model;
        private readonly int _carId;
        private readonly bool _isEditing;

        private string _brand = string.Empty;
        private string _category = string.Empty;
        private string _priceText = string.Empty;
        private string _message = string.Empty;

        /// <summary>
        /// Создаёт ViewModel для добавления нового автомобиля.
        /// </summary>
        /// <param name="model">Модель (фасад бизнес-логики).</param>
        public CarEditViewModel(IModel model)
            : this(model, null)
        {
        }

        /// <summary>
        /// Создаёт ViewModel для редактирования существующего
        /// автомобиля или для добавления, если автомобиль не передан.
        /// </summary>
        /// <param name="model">Модель (фасад бизнес-логики).</param>
        /// <param name="existingCar">
        /// Редактируемый автомобиль или <c>null</c> при добавлении.
        /// </param>
        public CarEditViewModel(IModel model, CarDTO existingCar)
        {
            _model = model ??
                throw new ArgumentNullException(nameof(model));

            if (existingCar != null)
            {
                _isEditing = true;
                _carId = existingCar.Id;
                _brand = existingCar.Brand;
                _category = existingCar.Category;
                _priceText = existingCar.PricePerDay.ToString(
                    CultureInfo.CurrentCulture);
            }

            Categories = new[]
            {
                "Эконом",
                "Средний",
                "Бизнес",
                "Внедорожник"
            };

            SaveCommand = new RelayCommand(Save);
            CancelCommand = new RelayCommand(Cancel);

            Title = _isEditing
                ? "Редактирование автомобиля"
                : "Добавление автомобиля";
        }

        /// <summary>
        /// Заголовок окна.
        /// </summary>
        public string Title { get; }

        /// <summary>
        /// Допустимые классы автомобилей.
        /// </summary>
        public string[] Categories { get; }

        /// <summary>
        /// Марка автомобиля.
        /// </summary>
        public string Brand
        {
            get
            {
                return _brand;
            }
            set
            {
                if (_brand == value)
                {
                    return;
                }

                _brand = value;
                OnPropertyChanged(nameof(Brand));
            }
        }

        /// <summary>
        /// Класс автомобиля.
        /// </summary>
        public string Category
        {
            get
            {
                return _category;
            }
            set
            {
                if (_category == value)
                {
                    return;
                }

                _category = value;
                OnPropertyChanged(nameof(Category));
            }
        }

        /// <summary>
        /// Цена аренды в сутки в виде текста,
        /// введённого пользователем.
        /// </summary>
        public string PriceText
        {
            get
            {
                return _priceText;
            }
            set
            {
                if (_priceText == value)
                {
                    return;
                }

                _priceText = value;
                OnPropertyChanged(nameof(PriceText));
            }
        }

        /// <summary>
        /// Сообщение об ошибке ввода или сохранения.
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
        /// Команда сохранения автомобиля.
        /// </summary>
        public ICommand SaveCommand { get; }

        /// <summary>
        /// Команда закрытия окна без сохранения.
        /// </summary>
        public ICommand CancelCommand { get; }

        /// <summary>
        /// Событие запроса на закрытие окна.
        /// Параметр — <c>true</c>, если данные сохранены.
        /// </summary>
        public event Action<bool> CloseRequested;

        private void Save()
        {
            Message = string.Empty;

            if (string.IsNullOrWhiteSpace(Brand))
            {
                Message = "Введите марку.";
                return;
            }

            if (string.IsNullOrWhiteSpace(Category))
            {
                Message = "Выберите класс.";
                return;
            }

            if (!TryParsePrice(PriceText, out double price))
            {
                Message =
                    "Введите положительную цену " +
                    "(например, 2500 или 2500,50).";
                return;
            }

            Car car = new Car
            {
                Id = _carId,
                Brand = Brand.Trim(),
                Category = Category,
                PricePerDay = price
            };

            try
            {
                if (_isEditing)
                {
                    _model.Update(car);
                }
                else
                {
                    _model.Add(car);
                }

                CloseRequested?.Invoke(true);
            }
            catch (Exception ex)
            {
                Message = ex.Message;
            }
        }

        private void Cancel()
        {
            CloseRequested?.Invoke(false);
        }

        private static bool TryParsePrice(
            string text,
            out double price)
        {
            bool parsed =
                double.TryParse(
                    text,
                    NumberStyles.Float,
                    CultureInfo.CurrentCulture,
                    out price) ||
                double.TryParse(
                    text,
                    NumberStyles.Float,
                    CultureInfo.InvariantCulture,
                    out price);

            return parsed &&
                   price > 0 &&
                   !double.IsInfinity(price);
        }
    }
}
