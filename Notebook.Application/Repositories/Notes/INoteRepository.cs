using Notebook.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Notebook.Application.Repositories.Notes
{
    public interface INoteRepository
    {
        Task AddAsync(Note note);
        Task<List<Note>> GetByUserIdAsync(int userId);
        Task<int> DeleteNoteByIdAsync(int id);
        Task<int> UpdateAsync(int userid, Note note);
        
    }
}
