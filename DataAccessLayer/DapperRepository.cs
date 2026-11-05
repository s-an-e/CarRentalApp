using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using Abstractions;
using Dapper;
using Model;

namespace DataAccessLayer
{
    /// <summary>
    /// Репозиторий на основе Dapper: SQL-запросы пишутся вручную, а результат запроса Dapper преобразует в объекты
    /// </summary>
    /// <typeparam name="T">Тип сущности (автомобиль)</typeparam>
    public class DapperRepository<T> : IRepository<T> where T : Car
    {
        private readonly string connectionString =
            ConfigurationManager.ConnectionStrings["AisDb"].ConnectionString;

        /// <summary>
        /// Добавляет автомобиль в таблицу Cars и записывает в объект присвоенный базой Id
        /// </summary>
        /// <param name="item">Добавляемый автомобиль</param>
        public void Add(T item)
        {
            string script = "INSERT INTO Cars (Brand, Category, PricePerDay) VALUES('"
                + item.Brand + "', '" + item.Category + "', "
                + item.PricePerDay.ToString(CultureInfo.InvariantCulture) + "); "
                + "SELECT CAST(SCOPE_IDENTITY() AS INT)";

            using (IDbConnection db = new SqlConnection(connectionString))
            {
                item.Id = db.Query<int>(script).First();
            }
        }

        /// <summary>
        /// Удаляет автомобиль из таблицы Cars по Id
        /// </summary>
        /// <param name="id">Id удаляемого автомобиля</param>
        public void Delete(int id)
        {
            string script = "DELETE FROM Cars WHERE Id = " + id;
            UseScript(script);
        }

        /// <summary>
        /// Возвращает все автомобили из таблицы Cars
        /// </summary>
        /// <returns>Список автомобилей, при отсутствии данных - пустой список</returns>
        public List<T> ReadAll()
        {
            using (IDbConnection db = new SqlConnection(connectionString))
            {
                return db.Query<T>("SELECT * FROM Cars ").ToList();
            }
        }

        /// <summary>
        /// Ищет автомобиль по Id
        /// </summary>
        /// <param name="id">Id искомого автомобиля</param>
        /// <returns>Найденный автомобиль или null</returns>
        public T ReadById(int id)
        {
            using (IDbConnection db = new SqlConnection(connectionString))
            {
                return db.Query<T>("SELECT * FROM Cars WHERE Id = " + id).FirstOrDefault();
            }
        }

        /// <summary>
        /// Обновляет марку, класс и цену автомобиля с тем же Id
        /// </summary>
        /// <param name="item">Автомобиль с новыми значениями</param>
        public void Update(T item)
        {
            string script = "UPDATE Cars SET Brand = '" + item.Brand
                + "', Category = '" + item.Category
                + "', PricePerDay = " + item.PricePerDay.ToString(CultureInfo.InvariantCulture)
                + " WHERE Id = " + item.Id;
            UseScript(script);
        }

        /// <summary>
        /// Выполняет SQL-команду, не возвращающую данные (INSERT, UPDATE, DELETE)
        /// </summary>
        /// <param name="script">Текст SQL-команды</param>
        private void UseScript(string script)
        {
            if (!string.IsNullOrEmpty(script))
            {
                using (IDbConnection db = new SqlConnection(connectionString))
                {
                    db.Execute(script);
                }
            }
        }
    }
}