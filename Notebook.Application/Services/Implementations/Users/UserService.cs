using Notebook.Application.Convertors.Users;
using Notebook.Application.DTOs;
using Notebook.Application.DTOs.Requests.Users;
using Notebook.Application.DTOs.Responses.Users;
using Notebook.Application.interfaces;
using Notebook.Application.Repositories.Users;
using Notebook.Application.Services.Interfaces.Users;
using Notebook.Domain.Entities;
using Org.BouncyCastle.Crypto.Generators;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace Notebook.Application.Services.Implementations.Users
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepository;

        public UserService(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public async Task<string> RegisterAsync(RegisterUserDto dto)
        {
            var existingUser = await _userRepository.GetByEmailAsync(dto.Email);
            if (existingUser != null)
                return "User already exists.";

            var passwordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password);

            var user = new User
            {
                FullName = dto.FullName,
                Email = dto.Email,
                PasswordHash = passwordHash,
                CreatedAt = DateTime.UtcNow
            };
            await _userRepository.AddAsync(user);
            return "User registered successfully";
        }

        public async Task<User> LoginAsync(string email, string password) 
        {
            var user = await _userRepository.GetByEmailAsync(email);
            if (user == null || user.PasswordHash != password)
                return null;
            return user;
        }

        public async Task<IEnumerable<UserResponseDto>> GetAllAsync()
        {
            var users = await _userRepository.GetAllAsync();
            return users.ToList().ConvertAll(user => user.ToDto());
            
        }

        public async Task<UserResponseDto> GetByIdAsync(int Id)
        {
            var user = await _userRepository.GetByIdAsync(Id);
            return user.ToDto();
        }

        public async Task<int> CreateUserAsync(CreateUserRequestDto createUserRequestDto)
        {
            var user = createUserRequestDto.ToEntity();
            await _userRepository.AddAsync(user);
            return user.Id;
        }
        
        public async Task<bool> DeleteByIdAsync(int Id)
        {
           var user = await _userRepository.GetByIdAsync(Id);
            if(user == null)
            {
                throw new Exception("User Not Found");
            }
            await _userRepository.DeleteAsync(user);
            return true;
        }

        public async Task<UserResponseDto> GetByEmailAsync(string email)
        {
            var user = await _userRepository.GetByEmailAsync(email);
            return user.ToDto();
        }

        public async Task<int> UpdateByIdAsync(int id, UpdateUserRequestDto request)
        {
            var user = await _userRepository.GetByIdAsync(id);
            if (user == null)
                return 0;
            user.FullName = request.FullName;
            user.Email = request.Email;
            var result = await _userRepository.UpdateAsync(user);
            return result;
        }
    }

}
