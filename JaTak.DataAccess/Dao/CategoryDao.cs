using JaTak.DataAccess.Connections;
using JaTak.DataAccess.Dao.Interfaces;
using JaTak.DataAccess.Models;
using Microsoft.Data.SqlClient;

// Forfatter: Andreas Larsen, Benyamin Mannan, Magnus Mortensen, Said Hamidi.
// Dato: 08-12-2026

namespace JaTak.DataAccess.Dao
{
    /// <summary>
    /// Handles database operations related to categories.
    /// Retrieves data from the JaTakCategories table.
    /// </summary>
    public class CategoryDao : ICategoryDao
    {
        private readonly SqlConnectionFactory _connectionFactory;

        public CategoryDao(SqlConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }

        /// <summary>
        /// Retrieves all categories ordered by name.
        /// </summary>
        public async Task<List<Category>> GetAllCategoriesAsync()
        {
            List<Category> categories = new List<Category>();

            using SqlConnection connection = _connectionFactory.CreateConnection();

            await connection.OpenAsync();

            string query = """
                SELECT CategoryId, CategoryName
                FROM JaTakCategories
                ORDER BY CategoryName 
                """;

            using SqlCommand command = new SqlCommand(query, connection);

            using SqlDataReader reader = await command.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                categories.Add(new Category
                {
                    CategoryId = reader.GetInt32(reader.GetOrdinal("CategoryId")),
                    CategoryName = reader["CategoryName"].ToString()!
                });
            }

            return categories;
        }
    }
}