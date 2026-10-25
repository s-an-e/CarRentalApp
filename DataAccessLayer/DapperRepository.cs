using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using Dapper;
using Abstractions;

namespace DataAccessLayer
{
    /// <summary>
    /// Репозиторий на основе Dapper: SQL пишем сами, а Dapper превращает строки результата в объекты
    /// </summary>
    /// <typeparam name="T">Тип сущности, реализующий IDomainObject</typeparam>
    public class DapperRepository<T> : IRepository<T> where T : IDomainObject
    {
        private readonly string _connectionString =
            ConfigurationManager.ConnectionStrings["AisDb"].ConnectionString;

        private readonly string _table = typeof(T).Name + "s";

        private readonly string[] _columns = typeof(T).GetProperties()
            .Select(p => p.Name)
            .Where(name => name != "Id")
            .ToArray();

        /// <summary>
        /// Добавляет сущность и записывает в неё Id, который выдала база данных
        /// </summary>
        /// <param name="item">Добавляемая сущность</param>
        public void Add(T item)
        {
            string names = string.Join(", ", _columns);
            string values = string.Join(", ", _columns.Select(c => "@" + c));
            string sql = $"INSERT INTO {_table} ({names}) VALUES ({values}); " +
                         "SELECT CAST(SCOPE_IDENTITY() AS INT);";

            using (IDbConnection db = new SqlConnection(_connectionString))
            {
                item.Id = db.QuerySingle<int>(sql, item);
            }
        }

        /// <summary>
        /// Удаляет сущность по Id
        /// </summary>
        /// <param name="id">Id удаляемой сущности</param>
        public void Delete(int id)
        {
            using (IDbConnection db = new SqlConnection(_connectionString))
            {
                db.Execute($"DELETE FROM {_table} WHERE Id = @id", new { id });
            }
        }

        /// <summary>
        /// Возвращает все сущности из таблицы
        /// </summary>
        /// <returns>Список сущностей, при отсутствии данных - пустой список</returns>
        public List<T> ReadAll()
        {
            using (IDbConnection db = new SqlConnection(_connectionString))
            {
                return db.Query<T>($"SELECT * FROM {_table}").ToList();
            }
        }

        /// <summary>
        /// Ищет сущность по Id
        /// </summary>
        /// <param name="id">Id искомой сущности</param>
        /// <returns>Найденная сущность или null</returns>
        public T ReadById(int id)
        {
            using (IDbConnection db = new SqlConnection(_connectionString))
            {
                return db.QueryFirstOrDefault<T>(
                    $"SELECT * FROM {_table} WHERE Id = @id", new { id });
            }
        }

        /// <summary>
        /// Обновляет все поля сущности в строке с тем же Id
        /// </summary>
        /// <param name="item">Сущность с новыми значениями</param>
        public void Update(T item)
        {
            string set = string.Join(", ", _columns.Select(c => $"{c} = @{c}"));
            string sql = $"UPDATE {_table} SET {set} WHERE Id = @Id";

            using (IDbConnection db = new SqlConnection(_connectionString))
            {
                db.Execute(sql, item);
            }
        }
    }
}