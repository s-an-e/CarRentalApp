namespace Abstractions
{
    /// <summary>
    /// Правило группировки автомобилей: определяет, в какую группу попадает автомобиль.
    /// </summary>
    public interface IGroupingRule<T> where T : IDomainObject
    {
        /// <summary>
        /// Возвращает название группы, в которую попадает автомобиль.
        /// </summary>
        /// <param name="model">Автомобиль, для которого определяется группа.</param>
        /// <returns>Название группы.</returns>
        string GetGroupKey(T model);
    }
}