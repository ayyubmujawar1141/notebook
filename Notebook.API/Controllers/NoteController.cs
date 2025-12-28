using Microsoft.AspNetCore.Mvc;
using Notebook.Application.DTOs.Requests.Notes;
using Notebook.Application.Services.Interfaces.Notes;

namespace Notebook.API.Controllers
{
    [ApiController]
    [Route("api/notes")]
    public class NotesController : ControllerBase
    {
        private readonly INoteService _noteService;

        public NotesController(INoteService noteService)
        {
            _noteService = noteService;
        }
        [HttpPost]
        public async Task<IActionResult> CreateNote([FromBody] CreateNoteRequestDto dto)
        {
            if (dto == null)
                return BadRequest("Request body is null");

            var result = await _noteService.CreateNoteAsync(dto);
            return Ok(result);
        }
        [HttpGet("my-notes")]
        public async Task<IActionResult> GetMyNotes([FromQuery] int userId)
        {
            var notes = await _noteService.GetMyNotesAsync(userId);
            return Ok(notes);
        }
        [HttpDelete]
        public async Task<IActionResult> DeleteNoteById(int noteId)
        {
            await _noteService.DeleteNoteByIdAsync(noteId);
            return Ok();
        }
        [HttpPut("{userId}")]
        public async Task<IActionResult> UpdateNoteByUserId(int userId, [FromBody] UpdateNoteRequestDto dto)
        {
            var userExists = await _noteService
                .UpdateNoteByUserIdAsync(userId, dto);
            if (!userExists)
                return NotFound("User not found.");
            return Ok("Note updated successfully.");
        }

    }
}
