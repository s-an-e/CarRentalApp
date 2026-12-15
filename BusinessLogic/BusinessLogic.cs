
using Abstractions;
using Model;
using System;
using System.Collections.Generic;

namespace BusinessLogic
{
    public class CarsChangedEventArgs : EventArgs
    {
        public IReadOnlyList<Car> Cars { get; }
        public double AveragePrice { get; }

        public CarsChangedEventArgs(IReadOnlyList<Car> cars, double averagePrice)
        {
            Cars = cars;
            AveragePrice = averagePrice;
        }
    }
    /// <summary>
    /// Единая точка доступа к бизнес-логике:
    /// передаёт вызовы отдельным классам CRUD, аналитики и группировки.
    /// Также реализует интерфейс IModel для взаимодействия с Presenter.
    /// </summary>
    public class Logic : ILogic<Car>, IModel
    {
        private readonly ILogicCRUD<Car> _crud;
        private readonly ILogicAnalitic _analytics;
        private readonly ILogicGroup<Car> _grouping;

        /// <summary>
        /// Событие, возникающее после изменения данных автомобилей.
        /// </summary>
        public event EventHandler<CarsChangedEventArgs> DataChanged;

        /// <summary>
        /// Создаёт объект, получая все три части логики от DI-контейнера.
        /// </summary>
        /// <param name="crud">Логика добавления, чтения, изменения и удаления.</param>
        /// <param name="analytics">Логика расчёта средней цены.</param>
        /// <param name="grouping">Логика группировки автомобилей.</param>
        public Logic(
            ILogicCRUD<Car> crud,
            ILogicAnalitic analytics,
            ILogicGroup<Car> grouping)
        {
            _crud = crud;
            _analytics = analytics;
            _grouping = grouping;
        }

        /// <summary>
        /// Сообщает подписчикам об изменении данных.
        /// </summary>
        public void OnDataChanged()
        {
            DataChanged?.Invoke(this, new CarsChangedEventArgs(
                _crud.ReadAll(),
                _analytics.GetAveragePrice()));
        }

        /// <summary>
        /// Добавляет автомобиль.
        /// </summary>
        public void Add(Car car)
        {
            _crud.Add(car);
            OnDataChanged();
        }

        /// <summary>
        /// Возвращает список всех автомобилей.
        /// </summary>
        public List<Car> ReadAll()
        {
            return _crud.ReadAll();
        }

        /// <summary>
        /// Ищет автомобиль по Id.
        /// </summary>
        public Car ReadById(int id)
        {
            return _crud.ReadById(id);
        }

        /// <summary>
        /// Изменяет существующий автомобиль.
        /// </summary>
        public void Update(Car updatedCar)
        {
            _crud.Update(updatedCar);
            OnDataChanged();
        }

        /// <summary>
        /// Удаляет автомобиль по Id.
        /// </summary>
        public void Delete(int id)
        {
            _crud.Delete(id);
            OnDataChanged();
        }

        /// <summary>
        /// Возвращает среднюю цену аренды в сутки.
        /// </summary>
        public double GetAveragePrice()
        {
            return _analytics.GetAveragePrice();
        }

        /// <summary>
        /// Группирует автомобили по правилу группировки.
        /// </summary>
        public Dictionary<string, List<Car>> GroupCars()
        {
            return _grouping.GroupCars();
        }
    }
}
