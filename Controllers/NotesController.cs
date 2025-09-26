using Microsoft.AspNetCore.Mvc;
using NotesApp.Models;
using NotesApp.Services;

namespace NotesApp.Controllers
{
    public class NotesController : Controller
    {
        private readonly INoteService _noteService;

        public NotesController(INoteService noteService)
        {
            _noteService = noteService;
        }

        public async Task<IActionResult> Index()
        {
            var notes = await _noteService.GetAllNotesAsync();
            return View(notes);
        }

        public IActionResult Create()
        {
            return View(new Note());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Note note)
        {
            if (ModelState.IsValid)
            {
                await _noteService.CreateNoteAsync(note);
                return RedirectToAction(nameof(Index));
            }
            return View(note);
        }

        public async Task<IActionResult> Edit(Guid? id)
        {
            if (id == null)
                return NotFound();

            var note = await _noteService.GetNoteByIdAsync(id.Value);
            if (note == null)
                return NotFound();

            return View(note);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Guid id, Note note)
        {
            if (id != note.Id)
                return NotFound();

            if (ModelState.IsValid)
            {
                var updatedNote = await _noteService.UpdateNoteAsync(note);
                if (updatedNote == null)
                    return NotFound();

                return RedirectToAction(nameof(Index));
            }
            return View(note);
        }

        public async Task<IActionResult> Delete(Guid? id)
        {
            if (id == null)
                return NotFound();

            var note = await _noteService.GetNoteByIdAsync(id.Value);
            if (note == null)
                return NotFound();

            return View(note);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(Guid id)
        {
            await _noteService.DeleteNoteAsync(id);
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> QuickEdit(Guid id, string title, string content, Priority priority)
        {
            var note = await _noteService.GetNoteByIdAsync(id);
            if (note == null)
                return NotFound();

            note.Title = title;
            note.Content = content;
            note.Priority = priority;

            await _noteService.UpdateNoteAsync(note);
            return RedirectToAction(nameof(Index));
        }
    }
}