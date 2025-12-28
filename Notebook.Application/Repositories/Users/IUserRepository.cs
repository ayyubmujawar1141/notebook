using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Notebook.Domain;
using Notebook.Domain.Entities;
namespace Notebook.Application.Repositories.Users
{
    public interface IUserRepository
    {
        Task<User> GetByEmailAsync(string email);
        Task<IEnumerable<User>> GetAllAsync();
        Task<User> GetByIdAsync(int id);
        Task AddAsync(User user);
        Task DeleteAsync(User user);
        Task<int> UpdateAsync(User user);
    }
}
