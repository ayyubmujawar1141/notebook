using Microsoft.AspNetCore.Mvc;
using Notebook.Application;
using Microsoft.AspNetCore.Http.HttpResults;
using Notebook.Application.interfaces;
using Notebook.Application.DTOs;
using Notebook.Infrastructure.Repositories;
using Notebook.Application.Services;
using Notebook.Application.Repositories.Users;
using Notebook.Application.Services.Interfaces.Users;
using Notebook.Application.DTOs.Requests.Users;
using Notebook.Domain.Entities;
using Notebook.Application.Convertors.Users;
namespace Notebook.API.Controllers
{
    [ApiController]
    [Route("api/users")]
    public class UsersController : ControllerBase
    {
        private readonly IUserService _userService;
        private readonly IUserRepository _userRepository;

        public UsersController(IUserService userService)
        {
            _userService = userService;
            
        }
        [HttpPost]
        public async Task<IActionResult> CreateUserAsync([FromBody] CreateUserRequestDto request)
        {
            return Ok(await _userService.CreateUserAsync(request));
        }
        [HttpGet]
        public async Task<IActionResult> GetAllAsync()
        {
            var users = await _userService.GetAllAsync();
            return Ok(users);
        }
        [HttpDelete]
        public async Task<IActionResult> DeleteByIdAsync(int id)
        {
            var user = await _userService.DeleteByIdAsync(id);
            return Ok(user);
        }
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateByIdAsync(int id, UpdateUserRequestDto request)
        {
            var result = await _userService.UpdateByIdAsync(id, request);
            if (result == 0)
                return NotFound("user not found");
            return Ok("Updated Successfully");
        }

    }

}
