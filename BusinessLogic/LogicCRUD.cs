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
    public class LogicCRUD : IRepository<Car>
    {   
        private readonly IRepository<Car> _repository;

        /// <summary>
        /// Создаёт объект бизнес-логики, работающий с указанным репозиторием.
        /// </summary>
        /// <param name="repository">Реализация репозитория для сущности <see cref="Car"/>.</param>
        public LogicCRUD(IRepository<Car> repository)
        {
            _repository = repository;
        }

        /// <summary>
        /// Добавляет автомобиль в хранилище.
        /// </summary>
        /// <param name="car">Автомобиль, который нужно добавить.</param>
        public void Add(Car car)
        {
            _repository.Add(car);
        }

        /// <summary>
        /// Возвращает список всех автомобилей.
        /// </summary>
        /// <returns>Список объектов <see cref="Car"/>; пустой список, если данных нет.</returns>
        public List<Car> ReadAll()
        {
            return _repository.ReadAll();
        }

        /// <summary>
        /// Ищет автомобиль по его уникальному идентификатору.
        /// </summary>
        /// <param name="id">Идентификатор искомого автомобиля.</param>
        /// <returns>Найденный автомобиль или <c>null</c>, если такого Id нет.</returns>
        public Car ReadById(int id)
        {
            return _repository.ReadById(id);
        }

        /// <summary>
        /// Изменяет марку, класс и цену существующего автомобиля.
        /// </summary>
        /// <param name="updatedCar">Объект с новыми значениями марки, класса и цены.</param>
        /// <exception cref="ArgumentException">Автомобиль с таким Id не найден.</exception>
        public void Update(Car updatedCar)
        {
            int id = updatedCar.Id;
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
        public void Delete(int id)
        {
            var car = _repository.ReadById(id);
            if (car == null)
                throw new ArgumentException($"Автомобиль с Id={id} не найден");

            _repository.Delete(id);
        }
    }
}