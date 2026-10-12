using Dapper;
using Model;
using System.Data.SqlClient;

namespace DataAccessLayer
{
    public class DapperRepository<T> : IRepository<T> where T : IDomainObject
    {
        private readonly string _connectionString =
            @"Server=(localdb)\MSSQLLocalDB;Database=AisDb;Trusted_Connection=True;";

        private readonly string _tableName = typeof(T).Name + "s";

        public void Add(T item)
        {
            using var conn = new SqlConnection(_connectionString);
            // Здесь предполагается таблица с колонками Title, Author, Year, Genre
            var sql = $@"INSERT INTO {_tableName} (Title, Author, Year, Genre)
                         VALUES (@Title, @Author, @Year, @Genre)";
            conn.Execute(sql, item);
        }

        public void Delete(int id)
        {
            using var conn = new SqlConnection(_connectionString);
            conn.Execute($"DELETE FROM {_tableName} WHERE Id = @id", new { id });
        }

        public List<T> ReadAll()
        {
            using var conn = new SqlConnection(_connectionString);
            return conn.Query<T>($"SELECT * FROM {_tableName}").ToList();
        }

        public T? ReadById(int id)
        {
            using var conn = new SqlConnection(_connectionString);
            return conn.QueryFirstOrDefault<T>(
                $"SELECT * FROM {_tableName} WHERE Id = @id", new { id });
        }

        public void Update(T item)
        {
            using var conn = new SqlConnection(_connectionString);
            var sql = $@"UPDATE {_tableName}
                         SET Title=@Title, Author=@Author, Year=@Year, Genre=@Genre
                         WHERE Id=@Id";
            conn.Execute(sql, item);
        }
    }
}