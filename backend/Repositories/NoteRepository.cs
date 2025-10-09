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

        public async Task<List<Note>> GetAllByUserIdAsync(
            int userId,
            string? search = null,
            string? sortBy = null,
            string? order = null,
            int? page = null,
            int? pageSize = null)
        {
            using var connection = new SqlConnection(_connectionString);
            // Whitelist of sortable columns to prevent SQL injection
            var orderColumn = sortBy?.ToLower() switch
            {
                "title" => "Title",
                "updatedat" => "Updated_At",
                _ => "Created_At" // default
            };

            var orderDir = (order?.ToLower() == "asc") ? "ASC" : "DESC"; // default DESC

            var baseSql = @"SELECT Id, User_Id AS UserId, Title, Contents,
                                Created_At AS CreatedAt, Updated_At AS UpdatedAt
                            FROM Notes
                            WHERE User_Id = @UserId
                              AND (@Search IS NULL OR Title LIKE '%' + @Search + '%')";

            // Build ORDER BY using whitelisted column and direction
            var orderSql = $" ORDER BY {orderColumn} {orderDir}";

            // Pagination with OFFSET/FETCH (only if both page and pageSize provided)
            string paginationSql = string.Empty;
            int? offset = null;
            if (page.HasValue && pageSize.HasValue && page.Value > 0 && pageSize.Value > 0)
            {
                offset = (page.Value - 1) * pageSize.Value;
                paginationSql = " OFFSET @Offset ROWS FETCH NEXT @PageSize ROWS ONLY";
            }

            var sql = baseSql + orderSql + paginationSql;

            var param = new
            {
                UserId = userId,
                Search = string.IsNullOrWhiteSpace(search) ? null : search,
                Offset = offset,
                PageSize = pageSize
            };

            var notes = await connection.QueryAsync<Note>(sql, param);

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
