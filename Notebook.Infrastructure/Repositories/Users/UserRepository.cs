using Notebook.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Notebook.Application.Repositories.Users;
namespace Notebook.Infrastructure.Repositories.Users
{
    internal class UserRepository : IUserRepository
    {
        private readonly AppDbContext _context;
        public UserRepository(AppDbContext context)
        {
            _context = context;
        }
        public async Task<User> GetByEmailAsync(string email)
        {
            return await _context.Users.FirstOrDefaultAsync(u => u.Email == email);
        }
        public async Task AddAsync(User user)
        {
             await _context.Users.AddAsync(user);
            user.CreatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();

        }

        public async Task<IEnumerable<User>> GetAllAsync()
        {
            return await _context.Users.ToListAsync();
        }

        public async Task<User> GetByIdAsync(int id)
        {
            return await _context.Users.FindAsync(id);
        }

        public async Task DeleteAsync(User user)
        {
            _context.Users.Remove(user);
            await _context.SaveChangesAsync();
        }
        public async Task<int> UpdateAsync(User user)
        {
            _context.Users.Update(user);
            user.UpdatedAt = DateTime.UtcNow;
            return await _context.SaveChangesAsync();
        }
    }
        
}
