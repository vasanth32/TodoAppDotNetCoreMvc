using NotesApp.Models;

namespace NotesApp.Services
{
    public interface INoteService
    {
        Task<IEnumerable<Note>> GetAllNotesAsync();
        Task<Note?> GetNoteByIdAsync(Guid id);
        Task<Note> CreateNoteAsync(Note note);
        Task<Note?> UpdateNoteAsync(Note note);
        Task<bool> DeleteNoteAsync(Guid id);
    }
}