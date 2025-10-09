using NotesApi.Models;
using Microsoft.Data.SqlClient;
using Dapper;

namespace NotesApi.Repositories
{
    public class NoteRepository : INoteRepository
    {
        private readonly string _connectionString;

        public NoteRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection")!;
        }

        public async Task<Note?> GetByIdAsync(int id)
        {
            using var connection = new SqlConnection(_connectionString);
            var sql = @"SELECT Id, User_Id AS UserId, Title, Contents, 
                        Created_At AS CreatedAt, Updated_At AS UpdatedAt 
                        FROM Notes WHERE Id = @Id";
            return await connection.QuerySingleOrDefaultAsync<Note>(sql, new { Id = id });
        }

        public async Task<List<Note>> GetAllByUserIdAsync(int userId)
        {
            using var connection = new SqlConnection(_connectionString);
            var sql = @"SELECT Id, User_Id AS UserId, Title, Contents, 
                        Created_At AS CreatedAt, Updated_At AS UpdatedAt 
                        FROM Notes WHERE User_Id = @UserId";

            var notes = await connection.QueryAsync<Note>(sql, new { UserId = userId });

            return notes.ToList();
        }

        public async Task<int> CreateAsync(Note note)
        {
            using var connection = new SqlConnection(_connectionString);
            var sql = "INSERT INTO Notes (User_Id, Title, Contents, Created_At) VALUES (@UserId, @Title, @Contents, @CreatedAt); SELECT CAST(SCOPE_IDENTITY() as INT)";

            return await connection.QuerySingleAsync<int>(sql, new
            {
                UserId = note.UserId,
                Title = note.Title,
                Contents = note.Contents,
                CreatedAt = DateTime.UtcNow,
            });
        }

        public async Task<bool> UpdateAsync(Note note)
        {
            using var connection = new SqlConnection(_connectionString);
            var sql = "UPDATE Notes SET Title=@Title, Contents=@Contents, Updated_At=@UpdatedAt WHERE Id=@Id";

            int rowsAffected = await connection.ExecuteAsync(sql, new
            {
                Id = note.Id,
                Title = note.Title,
                Contents = note.Contents,
                UpdatedAt = DateTime.UtcNow,
            });

            return rowsAffected > 0;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            using var connection = new SqlConnection(_connectionString);
            var sql = "DELETE FROM Notes WHERE Id = @Id";

            int rowsAffected = await connection.ExecuteAsync(sql, new { Id = id });

            return rowsAffected > 0;
        }
    }
}
