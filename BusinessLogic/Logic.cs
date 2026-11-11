using Abstractions;
using System;
using System.Collections.Generic;
using System.Linq;
using Model;

namespace BusinessLogic
{
    /// <summary>
    /// Бизнес-логика системы проката: CRUD-операции и функции обработки данных.
    /// Данные хранятся во внешнем репозитории <see cref="IRepository{T}"/>.
    /// </summary>
    public class Logic : ILogic
    {   
        private readonly IRepository<Car> _repository;

        /// <summary>
        /// Создаёт объект бизнес-логики, работающий с указанным репозиторием.
        /// </summary>
        /// <param name="repository">Реализация репозитория для сущности <see cref="Car"/>.</param>
        public Logic(IRepository<Car> repository)
        {
            _repository = repository;
        }

        /// <summary>
        /// Добавляет автомобиль в хранилище.
        /// </summary>
        /// <param name="car">Автомобиль, который нужно добавить.</param>
        public void AddCar(Car car)
        {
            _repository.Add(car);
        }

        /// <summary>
        /// Возвращает список всех автомобилей.
        /// </summary>
        /// <returns>Список объектов <see cref="Car"/>; пустой список, если данных нет.</returns>
        public List<Car> GetAllCars()
        {
            return _repository.ReadAll();
        }

        /// <summary>
        /// Ищет автомобиль по его уникальному идентификатору.
        /// </summary>
        /// <param name="id">Идентификатор искомого автомобиля.</param>
        /// <returns>Найденный автомобиль или <c>null</c>, если такого Id нет.</returns>
        public Car GetCarById(int id)
        {
            return _repository.ReadById(id);
        }

        /// <summary>
        /// Изменяет марку, класс и цену существующего автомобиля.
        /// </summary>
        /// <param name="id">Идентификатор автомобиля, который нужно изменить.</param>
        /// <param name="updatedCar">Объект с новыми значениями марки, класса и цены.</param>
        /// <exception cref="ArgumentException">Автомобиль с таким Id не найден.</exception>
        public void UpdateCar(int id, Car updatedCar)
        {
            var car = _repository.ReadById(id);
            if (car == null)
                throw new ArgumentException($"Автомобиль с Id={id} не найден");

            car.Brand = updatedCar.Brand;
            car.Category = updatedCar.Category;
            car.PricePerDay = updatedCar.PricePerDay;
            _repository.Update(car);
        }

        /// <summary>
        /// Удаляет автомобиль из хранилища по его идентификатору.
        /// </summary>
        /// <param name="id">Идентификатор автомобиля, который нужно удалить.</param>
        /// <exception cref="ArgumentException">Автомобиль с таким Id не найден.</exception>
        public void RemoveCar(int id)
        {
            var car = _repository.ReadById(id);
            if (car == null)
                throw new ArgumentException($"Автомобиль с Id={id} не найден");

            _repository.Delete(id);
        }

        /// <summary>
        /// БИЗНЕС-ФУНКЦИЯ 1. Считает среднюю цену аренды в сутки по всем автомобилям.
        /// </summary>
        /// <returns>Средняя цена; 0, если список пуст.</returns>
        public double GetAveragePrice()
        {
            var cars = _repository.ReadAll();
            if (cars.Count == 0)
                return 0;

            return cars.Average(c => c.PricePerDay);
        }

        /// <summary>
        /// БИЗНЕС-ФУНКЦИЯ 2. Группирует автомобили по правилу, переданному в параметре.
        /// </summary>
        /// <param name="rule">Правило группировки: по нему определяется группа каждого автомобиля.</param>
        /// <returns>
        /// Словарь, где ключ — название группы, а значение — список автомобилей этой группы.
        /// </returns>
        public Dictionary<string, List<Car>> GroupCars(IGroupingRule<Car> rule)
        {
            return _repository.ReadAll()
                              .GroupBy(c => rule.GetGroupKey(c))
                              .ToDictionary(g => g.Key, g => g.ToList());
        }
    }
}