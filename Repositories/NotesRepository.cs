using NotesManagementSystem.Data;
using NotesManagementSystem.Models;
using Dapper;
namespace NotesManagementSystem.Repositories
{
    public class NotesRepository : INotesRepository
    {
        private readonly DapperContext _context;
        public NotesRepository(DapperContext context)
        {
            _context = context;
        }
        public bool AddNote(Note note)
        {
            try
            {
                var query = "INSERT INTO Notes (Description, UserId,CreatedAt) VALUES (@Description, @UserId,@CreatedAt)";
                using (var connection = _context.CreateConnection())
                {
                    var result = connection.Execute(query, note);
                    return result > 0;
                }
            }
            catch
            {
                return false;
            }
        }
        //public List<Note> GetNotesByUser(string userId)
        //{
        //    var query = "SELECT * FROM Notes WHERE UserId=@UserId ORDER BY Id DESC";
        //    using (var connection = _context.CreateConnection())
        //    {
        //        return connection.Query<Note>(query, new { userId = userId }).ToList();
        //    }
        //}
      

        public List<Note> GetAllNotes(string? userId=null)
        {
            var query = @"
        SELECT 
            N.Id,
            N.Description,
            N.CreatedAt,
            U.Email AS UserId
        FROM Notes N
        INNER JOIN AspNetUsers U ON N.UserId = U.Id
        WHERE (@UserId IS NULL OR N.UserId = @UserId)
        ORDER BY N.CreatedAt DESC
    ";

            using (var con = _context.CreateConnection())
            {
                return con.Query<Note>(query, new {UserId=userId}).ToList();
            }
        }
        public Note GetNoteById(int id)
        {
            var query = @"SELECT * FROM Notes WHERE Id=@Id";
            using (var connection = _context.CreateConnection())
            {
                return connection.QueryFirstOrDefault<Note>(query, new { Id = id });
            }
        }
        public bool UpdateNote(Note note)
        {
            try
            {
                var query = @"UPDATE Notes SET Description=@Description WHERE Id=@Id";
                using (var connection = _context.CreateConnection())
                {
                    return connection.Execute(query, note) > 0;
                }
            }
            catch
            {
                return false;
            }
        }
        public bool DeleteNote(int id,string userId,bool isAdmin)
        {
            try
            {
                string query;

                if (isAdmin)
                {
                    query = @"DELETE FROM Notes WHERE Id=@Id";
                }
                else
                {
                    query = @"DELETE FROM Notes WHERE Id=@Id AND UserId=@UserId";
                }

                using (var connection = _context.CreateConnection())
                {
                    return connection.Execute(query, new { Id = id, UserId = userId }) > 0;
                }
            }
            catch
            {
                return false;
            }
        }
        
    }
}
