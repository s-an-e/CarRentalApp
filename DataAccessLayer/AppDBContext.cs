using System.Data.Entity;
using Model;

namespace DataAccessLayer
{
    /// <summary>
    /// Контекст Entity Framework: описывает подключение к базе данных и набор таблиц.
    /// Выполняет роль Unit of Work: накапливает изменения и отправляет их в БД при вызове SaveChanges
    /// </summary>
    public class AppDbContext : DbContext
    {
        /// <summary>
        /// Таблица автомобилей (Cars) в базе данных
        /// </summary>
        public DbSet<Car> Cars { get; set; }

        /// <summary>
        /// Создаёт контекст, использующий строку подключения "AisDb" из App.config.
        /// Если базы данных ещё нет, EF создаёт её вместе с таблицей при первом обращении
        /// </summary>
        public AppDbContext() : base("name=AisDb")
        {
        }
    }
}