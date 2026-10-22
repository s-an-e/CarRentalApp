using System.Collections.Generic;
using Model;

namespace DataAccessLayer
{
    /// <summary>
    /// Обобщённый интерфейс репозитория, описывающий базовые CRUD-операции
    /// над сущностями, реализующими <see cref="IDomainObject"/>.
    /// </summary>
    /// <typeparam name="T">
    /// Тип сущности, с которой работает репозиторий.
    /// Должен реализовывать <see cref="IDomainObject"/>.
    /// </typeparam>
    public interface IRepository<T> where T : IDomainObject
    {
        /// <summary>
        /// Добавляет новую сущность в хранилище.
        /// </summary>
        /// <param name="item">Экземпляр сущности для добавления.</param>
        void Add(T item);

        /// <summary>
        /// Удаляет сущность из хранилища по её идентификатору.
        /// </summary>
        /// <param name="id">Идентификатор удаляемой сущности.</param>
        void Delete(int id);

        /// <summary>
        /// Возвращает список всех сущностей из хранилища.
        /// </summary>
        /// <returns>Список всех сущностей типа <typeparamref name="T"/>.</returns>
        List<T> ReadAll();

        /// <summary>
        /// Возвращает сущность по её идентификатору.
        /// </summary>
        /// <param name="id">Идентификатор искомой сущности.</param>
        /// <returns>
        /// Найденная сущность или <c>null</c>, если сущность с таким идентификатором не найдена.
        /// </returns>
        T ReadById(int id);

        /// <summary>
        /// Обновляет существующую сущность в хранилище.
        /// </summary>
        /// <param name="item">Сущность с изменёнными значениями свойств.</param>
        void Update(T item);
    }
}