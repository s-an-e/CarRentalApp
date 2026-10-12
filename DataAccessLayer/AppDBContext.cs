using Model;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer
{
    public class AppDbContext : DbContext
    {
        public DbSet<Car> Cars { get; set; }

        /// <summary>
        /// Инициализирует новый экземпляр <see cref="AppDbContext"/>.
        /// При создании проверяет существование базы данных и при необходимости создаёт её
        /// вместе со схемой (метод <see cref="DatabaseFacade.EnsureCreated"/>).
        /// </summary>
        public AppDbContext()
        {
            Database.EnsureCreated();
        }

        /// <summary>
        /// Настраивает параметры подключения контекста к базе данных.
        /// Переопределяется для указания конкретного провайдера СУБД и строки подключения.
        /// </summary>
        /// <param name="optionsBuilder">
        /// Построитель параметров, через который задаётся провайдер (например, SQL Server)
        /// и строка подключения.
        /// </param>
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            // Пример под SQL Server LocalDB:
            optionsBuilder.UseSqlServer(
                @"Server=(localdb)\MSSQLLocalDB;Database=AisDb;Trusted_Connection=True;");
        }
    }
}
