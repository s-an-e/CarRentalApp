using Abstractions;
using Model;

namespace BusinessLogic
{
    /// <summary>
    /// Группировка автомобилей по классу.
    /// </summary>
    public class CategoryGroupingRule : IGroupingRule<Car>
    {
        /// <summary>
        /// Возвращает класс автомобиля как название группы.
        /// </summary>
        /// <param name="car">Автомобиль, для которого определяется группа.</param>
        /// <returns>Класс автомобиля.</returns>
        public string GetGroupKey(Car car)
        {
            return car.Category;
        }
    }
}