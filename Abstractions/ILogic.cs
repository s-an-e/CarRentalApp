using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.ConstrainedExecution;
using System.Text;
using System.Threading.Tasks;

namespace Abstractions
{
    public interface ILogic
    {
        /// <summary>
        /// БИЗНЕС-ФУНКЦИЯ 1. Считает среднюю цену аренды в сутки по всем автомобилям.
        /// </summary>
        /// <returns>Средняя цена; 0, если список пуст.</returns>
        double GetAveragePrice();

        /// <summary>
        /// БИЗНЕС-ФУНКЦИЯ 2. Группирует автомобили по правилу, переданному в параметре.
        /// </summary>
        /// <param name="rule">Правило группировки: по нему определяется группа каждого автомобиля.</param>
        /// <returns>
        /// Словарь, где ключ — название группы, а значение — список автомобилей этой группы.
        /// </returns>
        Dictionary<string, List<T>> GroupCars(IGroupingRule<IDomainObject> rule);
    }
}
