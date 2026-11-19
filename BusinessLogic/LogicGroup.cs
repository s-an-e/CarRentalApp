using Abstractions;
using Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLogic
{
    public class LogicGroup : ILogicGroup<Car>
    {
        private readonly IRepository<Car> _repository;

        /// <summary>
        /// Создаёт объект бизнес-логики, работающий с указанным репозиторием.
        /// </summary>
        /// <param name="repository">Реализация репозитория для сущности <see cref="Car"/>.</param>
        public LogicGroup(IRepository<Car> repository)
        {
            _repository = repository;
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
