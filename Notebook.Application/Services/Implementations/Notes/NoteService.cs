using Notebook.Application.DTOs.Requests.Notes;
using Notebook.Application.DTOs.Responses.Notes;
using Notebook.Application.Repositories.Notes;
using Notebook.Application.Services.Interfaces.Notes;
using Notebook.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace Notebook.Application.Services.Implementations.Notes
{
    public class NoteService : INoteService
    {
        public readonly INoteRepository _noteRepository;
        public NoteService(INoteRepository noteRepository)
        {
            _noteRepository = noteRepository;
        }
        public async Task<Note> CreateNoteAsync(CreateNoteRequestDto dto)
        {
            var note = new Note
            {
                Title = dto.Title,
                Content = dto.Content,
                UserId = dto.UserId,
            };
            await _noteRepository.AddAsync(note);
            return note;
        }

        public async Task<List<NoteResponseDto>> GetMyNotesAsync(int userId)
        {
            var notes = await _noteRepository.GetByUserIdAsync(userId);
            return notes.Select(n => new NoteResponseDto
            {
                Id = n.Id,
                Title = n.Title,
                Content = n.Content
            }).ToList();
        }

        public async Task<int> DeleteNoteByIdAsync(int id)
        {
            return await _noteRepository.DeleteNoteByIdAsync(id);
        }

        public async Task<bool> UpdateNoteByUserIdAsync(int userId, UpdateNoteRequestDto dto)
        {
            var note = new Note
            {
                Id = dto.Id,
                Title = dto.Title,
                Content = dto.Content
            };
            var result = await _noteRepository.UpdateAsync(userId, note);
            return result > 0;
        }
    }
}
