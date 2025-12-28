using Microsoft.EntityFrameworkCore;
using Notebook.Application.Repositories.Notes;
using Notebook.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.AccessControl;
using System.Text;
using System.Threading.Tasks;

namespace Notebook.Infrastructure.Repositories.Notes
{
    public class NoteRepository : INoteRepository
    {
        private readonly AppDbContext _context;

        public NoteRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(Note note)
        {
            await _context.Notes.AddAsync(note);
            await _context.SaveChangesAsync();
        }

        public async Task<int> DeleteNoteByIdAsync(int id)
        {
            var note = await _context.Notes.FindAsync(id);
            if (note == null)
                return 0;
             _context.Notes.Remove(note);
            return await _context.SaveChangesAsync();
        }

        public async Task<List<Note>> GetByUserIdAsync(int userId)
        {
            return await _context.Notes
                .Where(n => n.UserId == userId)
                .ToListAsync();
        }

        public async Task<int> UpdateAsync(int userid, Note note)
        {
            var existingNote = await _context
                .Notes
                .FirstOrDefaultAsync(n => n.Id == note.Id && n.UserId == userid);
            if (existingNote == null)
                return 0;
            existingNote.Title = note.Title;
            existingNote.Content = note.Content;
            existingNote.Content = note.Content;
            existingNote.UpdatedAt = DateTime.UtcNow;

            return await _context.SaveChangesAsync();
        }
    }
}
