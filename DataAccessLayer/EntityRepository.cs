using Model;

namespace DataAccessLayer
{
    public class EntityRepository<T> : IRepository<T> where T : class, IDomainObject
    {
        private readonly AppDbContext _context;

        public EntityRepository()
        {
            _context = new AppDbContext();
        }

        /// <summary>
        /// Добавляет сущность в базу данных и сохраняет изменения.
        /// </summary>
        /// <param name="item">Добавляемая сущность.</param>
        public void Add(T item)
        {
            _context.Set<T>().Add(item);
            _context.SaveChanges();
        }

        /// <summary>
        /// Удаляет сущность из базы данных по её идентификатору.
        /// Если сущность не найдена, операция не выполняется.
        /// </summary>
        /// <param name="id">Идентификатор удаляемой сущности.</param>
        public void Delete(int id)
        {
            var item = _context.Set<T>().Find(id);
            if (item != null)
            {
                _context.Set<T>().Remove(item);
                _context.SaveChanges();
            }
        }

        /// <summary>
        /// Возвращает список всех сущностей из базы данных.
        /// </summary>
        /// <returns>Список всех сущностей типа <typeparamref name="T"/>.</returns>
        public List<T> ReadAll() => _context.Set<T>().ToList();

        /// <summary>
        /// Возвращает сущность по её идентификатору.
        /// </summary>
        /// <param name="id">Идентификатор сущности.</param>
        /// <returns>Найденная сущность или <c>null</c>.</returns>
        public T ReadById(int id) => _context.Set<T>().Find(id);

        /// <summary>
        /// Обновляет сущность в базе данных и сохраняет изменения.
        /// </summary>
        /// <param name="item">Сущность с новыми значениями свойств.</param>
        public void Update(T item)
        {
            _context.Set<T>().Update(item);
            _context.SaveChanges();
        }
    }
}