using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Notebook.Domain.Entities
{
    public class User : BaseEntity
    {
        
        public string FullName { get; set; }
        public string Email { get; set; }
        public string PasswordHash { get; set; }

        public ICollection<Note> Notes { get; set; } = new List<Note>();

    }

}
