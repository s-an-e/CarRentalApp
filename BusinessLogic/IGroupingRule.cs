using Model;

namespace BusinessLogic
{
    /// <summary>
    /// Правило группировки автомобилей: определяет, в какую группу попадает автомобиль.
    /// </summary>
    public interface IGroupingRule
    {
        /// <summary>
        /// Возвращает название группы, в которую попадает автомобиль.
        /// </summary>
        /// <param name="car">Автомобиль, для которого определяется группа.</param>
        /// <returns>Название группы.</returns>
        string GetGroupKey(Car car);
    }
}