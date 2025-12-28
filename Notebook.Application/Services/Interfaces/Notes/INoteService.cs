using Notebook.Application.DTOs.Requests.Notes;
using Notebook.Application.DTOs.Responses.Notes;
using Notebook.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Notebook.Application.Services.Interfaces.Notes
{
    public interface INoteService
    {
        Task<Note> CreateNoteAsync(CreateNoteRequestDto dto);
        Task<List<NoteResponseDto>> GetMyNotesAsync(int userId);
        Task<int> DeleteNoteByIdAsync(int id);
        Task<bool> UpdateNoteByUserIdAsync(int userId, UpdateNoteRequestDto dto);
    }
}
