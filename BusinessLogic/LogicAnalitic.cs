using Abstractions;
using Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLogic
{
    public class LogicAnalitic : ILogicAnalitic
    {
        private readonly IRepository<Car> _repository;

        /// <summary>
        /// Создаёт объект бизнес-логики, работающий с указанным репозиторием.
        /// </summary>
        /// <param name="repository">Реализация репозитория для сущности <see cref="Car"/>.</param>
        public LogicAnalitic(IRepository<Car> repository)
        {
            _repository = repository;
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
    }
}
