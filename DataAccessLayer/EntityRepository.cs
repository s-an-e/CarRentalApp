using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using Abstractions;

namespace DataAccessLayer
{
    /// <summary>
    /// Репозиторий на основе Entity Framework: SQL-запросы генерирует сам EF
    /// </summary>
    /// <typeparam name="T">Тип сущности, реализующий IDomainObject</typeparam>
    public class EntityRepository<T> : IRepository<T> where T : class, IDomainObject
    {
        private readonly AppDbContext _context;

        /// <summary>
        /// Создаёт репозиторий и контекст базы данных, с которым он будет работать
        /// </summary>
        public EntityRepository()
        {
            _context = new AppDbContext();
        }

        /// <summary>
        /// Добавляет сущность в базу данных. После сохранения EF записывает присвоенный базой Id в объект
        /// </summary>
        /// <param name="item">Добавляемая сущность</param>
        public void Add(T item)
        {
            _context.Set<T>().Add(item);
            _context.SaveChanges();
        }

        /// <summary>
        /// Удаляет сущность по Id. Если такой сущности нет, ничего не делает
        /// </summary>
        /// <param name="id">Id удаляемой сущности</param>
        public void Delete(int id)
        {
            T item = _context.Set<T>().Find(id);
            if (item != null)
            {
                _context.Set<T>().Remove(item);
                _context.SaveChanges();
            }
        }

        /// <summary>
        /// Возвращает все сущности из таблицы
        /// </summary>
        /// <returns>Список сущностей, при отсутствии данных - пустой список</returns>
        public List<T> ReadAll()
        {
            return _context.Set<T>().ToList();
        }

        /// <summary>
        /// Ищет сущность по Id
        /// </summary>
        /// <param name="id">Id искомой сущности</param>
        /// <returns>Найденная сущность или null</returns>
        public T ReadById(int id)
        {
            return _context.Set<T>().Find(id);
        }

        /// <summary>
        /// Сохраняет изменённые значения сущности в базе данных
        /// </summary>
        /// <param name="item">Сущность с новыми значениями</param>
        public void Update(T item)
        {
            _context.Entry(item).State = EntityState.Modified;
            _context.SaveChanges();
        }
    }
}
