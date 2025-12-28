using Notebook.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Notebook.Application.DTOs;
using Notebook.Application.interfaces;
using Notebook.Application.DTOs.Responses.Users;
using Notebook.Application.DTOs.Requests.Users;

namespace Notebook.Application.Services.Interfaces.Users
{
    public interface IUserService
    {
        Task<IEnumerable<UserResponseDto>> GetAllAsync();

        Task<UserResponseDto> GetByIdAsync(int Id);

        Task<int> CreateUserAsync(CreateUserRequestDto createUserRequestDto);

        Task<bool> DeleteByIdAsync(int Id);
        Task<UserResponseDto> GetByEmailAsync(string email);
        Task<int> UpdateByIdAsync(int id, UpdateUserRequestDto updateUserRequestDto);
    }
}
