namespace Abstractions
{
    /// <summary>
    /// Базовый интерфейс для всех сущностей предметной области.
    /// Гарантирует наличие уникального идентификатора.
    /// </summary>
    public interface IDomainObject
    {
        int Id { get; set; }
    }
}