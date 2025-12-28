using Notebook.Application.DTOs.Requests.Users;
using Notebook.Application.DTOs.Responses.Users;
using Notebook.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace Notebook.Application.Convertors.Users
{
    public static class UserConvertor
    {
        public static UserResponseDto ToDto(this User user)
        {
            return new UserResponseDto()
            {
                Id = user.Id,
                FullName = user.FullName,
                Email = user.Email,
                CreatedAt = user.CreatedAt,
                UpdatedAt = user.UpdatedAt
            };
        }
        public static User ToEntity(this CreateUserRequestDto createUserRequestDto)
        {
            return new User()
            {
                FullName = createUserRequestDto.FullName,
                Email = createUserRequestDto.Email,
                PasswordHash = createUserRequestDto.PasswordHash
            };
        }
    }
}
