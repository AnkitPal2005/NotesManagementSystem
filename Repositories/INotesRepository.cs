using NotesManagementSystem.Models;

namespace NotesManagementSystem.Repositories
{
    public interface INotesRepository
    {
        bool AddNote(Note note);
        //List<Note> GetNotesByUser(string userId);
        List<Note> GetAllNotes(string? userId=null);
        Note GetNoteById(int id);
        bool UpdateNote(Note note);
        bool DeleteNote(int id,string userId,bool isAdmin);
    }
}
