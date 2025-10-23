using NotesApi.Models;
using Microsoft.Data.SqlClient;
using Dapper;

namespace NotesApi.Repositories
{
	public class CommentRepository : ICommentRepository
	{
		private readonly string _connectionString;

		public CommentRepository(IConfiguration configuration)
		{
			_connectionString = configuration.GetConnectionString("DefaultConnection");
		}

		public async Task<Comment?> GetByIdAsync(int id)
		{
			using var connection = new SqlConnection(_connectionString);
			var sql = @"SELECT Id, Note_Id As NoteId, User_Id As UserId, Text, Created_At As CreatedAt
						FROM Comments WHERE Id = @Id";

			return await connection.QuerySingleOrDefaultAsync<Comment>(sql, new { Id = id });
		}

		public async Task<List<Comment>> GetAllByNoteIdAsync(int noteId)
		{
			using var connection = new SqlConnection(_connectionString);
			var sql = @"SELECT Id, Note_Id As NoteId, User_Id As UserId, Text, Created_At As CreatedAt
						FROM Comments WHERE Note_Id = @NoteId
						ORDER BY Created_At DESC";

			var comments = await connection.QueryAsync<Comment>(sql, new { NoteId = noteId });

			return comments.ToList();
		}

		public async Task<int> CreateAsync(Comment comment)
		{
			using var connection = new SqlConnection(_connectionString);
			var sql = @"INSERT INTO Comments (Note_Id, User_Id, Text, Created_At)
						VALUES (@NoteId, @UserId, @Text, @CreatedAt);
						SELECT CAST(SCOPE_IDENTITY() as int);";

			return await connection.QuerySingleAsync<int>(sql, comment);
		}

		public async Task<bool> DeleteAsync(int id)
		{
			using var connection = new SqlConnection(_connectionString);
			var sql = "DELETE FROM Comments WHERE Id = @Id";

			int rowsAffected = await connection.ExecuteAsync(sql, new { Id = id });

			return rowsAffected > 0;
		}
	}
}