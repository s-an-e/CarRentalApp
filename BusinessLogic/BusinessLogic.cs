using Abstractions;
using Model;
using System.Collections.Generic;

namespace BusinessLogic
{
    /// <summary>
    /// Единая точка доступа к бизнес-логике: сама ничего не вычисляет,
    /// а передаёт вызовы отдельным классам (CRUD, аналитика, группировка).
    /// </summary>
    public class Logic : ILogic<Car>
    {
        private readonly ILogicCRUD<Car> _crud;
        private readonly ILogicAnalitic _analytics;
        private readonly ILogicGroup<Car> _grouping;

        /// <summary>
        /// Создаёт объект, получая все три части логики от DI-контейнера.
        /// </summary>
        /// <param name="crud">Логика добавления, чтения, изменения и удаления.</param>
        /// <param name="analytics">Логика расчёта аналитики (средняя цена).</param>
        /// <param name="grouping">Логика группировки автомобилей.</param>
        public Logic(ILogicCRUD<Car> crud, ILogicAnalitic analytics, ILogicGroup<Car> grouping)
            => (_crud, _analytics, _grouping) = (crud, analytics, grouping);

        /// <summary>Добавляет автомобиль.</summary>
        public void Add(Car car) => _crud.Add(car);

        /// <summary>Возвращает список всех автомобилей.</summary>
        public List<Car> ReadAll() => _crud.ReadAll();

        /// <summary>Ищет автомобиль по Id; <c>null</c>, если не найден.</summary>
        public Car ReadById(int id) => _crud.ReadById(id);

        /// <summary>Изменяет существующий автомобиль.</summary>
        public void Update(Car updatedCar) => _crud.Update(updatedCar);

        /// <summary>Удаляет автомобиль по Id.</summary>
        public void Delete(int id) => _crud.Delete(id);

        /// <summary>Возвращает среднюю цену аренды в сутки.</summary>
        public double GetAveragePrice() => _analytics.GetAveragePrice();

        /// <summary>Группирует автомобили по переданному правилу.</summary>
        public Dictionary<string, List<Car>> GroupCars(IGroupingRule<Car> rule) => _grouping.GroupCars(rule);
    }
}