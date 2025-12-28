using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Notebook.Application.DTOs.Requests.Notes
{
    public class CreateNoteRequestDto
    {
        public int UserId { get; set; }
        public string Title { get; set; }
        public string Content { get; set; }

    }
}
