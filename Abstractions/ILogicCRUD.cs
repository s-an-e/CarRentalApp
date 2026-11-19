namespace Abstractions
{
    /// <summary>
    /// Бизнес-логика работы с данными: добавление, чтение, изменение и удаление сущностей.
    /// Отдельный интерфейс нужен, чтобы DI-контейнер отличал логику от самого репозитория.
    /// </summary>
    /// <typeparam name="T">Тип сущности предметной области.</typeparam>
    public interface ILogicCRUD<T> : IRepository<T> where T : IDomainObject
    {
    }
}