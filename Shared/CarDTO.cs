
using System.ComponentModel;

namespace Shared
{
    /// <summary>
    /// DTO для передачи информации об автомобиле
    /// между компонентами приложения.
    /// Реализует <see cref="INotifyPropertyChanged"/>,
    /// чтобы WPF автоматически обновлял привязки
    /// при изменении свойств.
    /// </summary>
    public class CarDTO : INotifyPropertyChanged
    {
        private int _id;
        private string _brand;
        private string _category;
        private double _pricePerDay;

        /// <summary>
        /// Событие изменения значения свойства DTO.
        /// </summary>
        public event PropertyChangedEventHandler PropertyChanged;

        /// <summary>
        /// Идентификатор автомобиля.
        /// </summary>
        public int Id
        {
            get
            {
                return _id;
            }
            set
            {
                if (_id == value)
                {
                    return;
                }

                _id = value;
                OnPropertyChanged(nameof(Id));
            }
        }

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
        /// Цена аренды в сутки.
        /// </summary>
        public double PricePerDay
        {
            get
            {
                return _pricePerDay;
            }
            set
            {
                if (_pricePerDay == value)
                {
                    return;
                }

                _pricePerDay = value;
                OnPropertyChanged(nameof(PricePerDay));
            }
        }

        /// <summary>
        /// Конструктор для добавления автомобиля.
        /// </summary>
        public CarDTO(string brand, string category, double pricePerDay)
        {
            Brand = brand;
            Category = category;
            PricePerDay = pricePerDay;
        }

        /// <summary>
        /// Конструктор для удаления автомобиля по Id.
        /// </summary>
        public CarDTO(int id)
        {
            Id = id;
        }

        /// <summary>
        /// Конструктор для передачи полной информации
        /// об автомобиле.
        /// </summary>
        public CarDTO(
            int id,
            string brand,
            string category,
            double pricePerDay)
        {
            Id = id;
            Brand = brand;
            Category = category;
            PricePerDay = pricePerDay;
        }

        /// <summary>
        /// Уведомляет подписчиков об изменении свойства.
        /// </summary>
        /// <param name="propertyName">Имя изменённого свойства.</param>
        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(
                this,
                new PropertyChangedEventArgs(propertyName));
        }
    }
}
