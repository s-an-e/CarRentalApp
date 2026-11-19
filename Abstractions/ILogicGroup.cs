using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.ConstrainedExecution;
using System.Text;
using System.Threading.Tasks;

namespace Abstractions
{
    public interface ILogicGroup<T> where T : IDomainObject
    {
        /// <summary>
        /// БИЗНЕС-ФУНКЦИЯ 2. Группирует автомобили по правилу, переданному в параметре.
        /// </summary>
        /// <param name="rule">Правило группировки: по нему определяется группа каждого автомобиля.</param>
        /// <returns>
        /// Словарь, где ключ — название группы, а значение — список автомобилей этой группы.
        /// </returns>
        Dictionary<string, List<T>> GroupCars(IGroupingRule<T> rule);
    }
}
