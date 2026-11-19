namespace Abstractions
{
    /// <summary>
    /// Вся бизнес-логика приложения: CRUD-операции, аналитика и группировка.
    /// </summary>
    /// <typeparam name="T">Тип сущности предметной области.</typeparam>
    public interface ILogic<T> : ILogicCRUD<T>, ILogicAnalitic, ILogicGroup<T> where T : IDomainObject
    {

    }
}