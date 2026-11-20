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
        private readonly IGroupingRule<Car> _rule;

        /// <summary>
        /// Создаёт объект бизнес-логики, работающий с указанным репозиторием и правилом группировки.
        /// </summary>
        /// <param name="repository">Реализация репозитория для сущности <see cref="Car"/>.</param>
        /// <param name="rule">Правило группировки: по нему определяется группа каждого автомобиля.</param>
        public LogicGroup(IRepository<Car> repository, IGroupingRule<Car> rule)
        {
            _repository = repository;
            _rule = rule;
        }

        /// <summary>
        /// БИЗНЕС-ФУНКЦИЯ 2. Группирует автомобили по правилу группировки, заданному в конструкторе.
        /// </summary>
        /// <returns>
        /// Словарь, где ключ — название группы, а значение — список автомобилей этой группы.
        /// </returns>
        public Dictionary<string, List<Car>> GroupCars()
        {
            return _repository.ReadAll()
                              .GroupBy(c => _rule.GetGroupKey(c))
                              .ToDictionary(g => g.Key, g => g.ToList());
        }
    }
}