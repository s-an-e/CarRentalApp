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
        /// БИЗНЕС-ФУНКЦИЯ 2. Группирует автомобили по правилу группировки, заданному в логике.
        /// </summary>
        /// <returns>
        /// Словарь, где ключ — название группы, а значение — список автомобилей этой группы.
        /// </returns>
        Dictionary<string, List<T>> GroupCars();
    }
}