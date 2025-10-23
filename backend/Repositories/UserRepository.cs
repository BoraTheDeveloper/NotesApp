using NotesApi.Models;
using Microsoft.Data.SqlClient;
using Dapper;

namespace NotesApi.Repositories
{
    public class UserRepository : IUserRepository
    {
        // Connection string to the database
        private readonly string _connectionString; // private

        // Constructor to initialize the connection string
        public UserRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection")!;
        }

        public async Task<User?> GetByIdAsync(int id)
        {
            using var connection = new SqlConnection(_connectionString);
            var sql = "SELECT * FROM Users WHERE Id = @Id";

            return await connection.QuerySingleOrDefaultAsync<User>(sql, new { Id = id });
        }

        public async Task<User?> GetByUsernameAsync(string username)
        {
            using var connection = new SqlConnection(_connectionString);
            var sql = "SELECT * FROM Users WHERE Username = @Username";

            return await connection.QuerySingleOrDefaultAsync<User>(sql, new { Username = username });
        }

        public async Task<int> CreateAsync(User user)
        {
            using var connection = new SqlConnection(_connectionString);
            var sql = "INSERT INTO Users (Username, PasswordHash) VALUES (@Username, @PasswordHash); SELECT CAST(SCOPE_IDENTITY() as INT)";

            return await connection.QuerySingleAsync<int>(sql, user);
        }
    }
}
