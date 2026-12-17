using System;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Vsky.Api.Models;
using Vsky.Data;
using Vsky.Models;
using System.Linq;

namespace Vsky.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ClientNotesController : ControllerBase
    {
        private readonly ApplicationDbContext _db;

        public ClientNotesController(ApplicationDbContext db)
        {
            _db = db;
        }

        [HttpPost("AddNote")]
        [Authorize(Roles = "Volunteer,Administrator,SuperAdmin")]
        public async Task<IActionResult> AddNote([FromBody] ClientNoteModel model)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                if (userId == null)
                    return Unauthorized("User not logged in");

                string role = "volunteer";

                if (User.IsInRole("SuperAdmin") || User.IsInRole("Administrator"))
                {
                    role = "admin";
                }

                var note = new ClientNote
                {
                    NoteId = Guid.NewGuid(),
                    ClientId = model.ClientId,
                    CreatedBy = userId,
                    Role = role,
                    NoteText = model.NoteText,
                    CreatedAt = DateTime.UtcNow
                };

                _db.ClientNotes.Add(note);
                await _db.SaveChangesAsync();

                return Ok(new
                {
                    note.NoteId,
                    note.ClientId,
                    note.NoteText,
                    note.Role,
                    CreatedAt = note.CreatedAt.ToString("o")
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    error = "Internal server error",
                    details = ex.Message
                });
            }
        }

        [HttpGet("GetClientNotes/{clientId}")]
        [Authorize(Roles = "Volunteer,Administrator,SuperAdmin")]
        public async Task<IActionResult> GetClientNotes(string clientId)
        {
            try
            {
                var notes = await _db.ClientNotes
                    .Where(x => x.ClientId == clientId)
                    .Include(x => x.User)
                    .OrderBy(x => x.CreatedAt)
                    .ToListAsync();
                var userIds = notes
                    .Select(x => x.CreatedBy)
                    .Where(id => id != null)
                    .Distinct()
                    .ToList();
                var volunteers = await _db.Volunteers
                .Where(v => userIds.Contains(v.UserId))
                .Include(v => v.User) 
                .ToDictionaryAsync(v => v.UserId);
                var response = notes.Select(x => new
                {
                    x.NoteId,
                    x.ClientId,
                    x.NoteText,
                    x.Role,
                    CreatedAt = DateTime.SpecifyKind(x.CreatedAt, DateTimeKind.Utc).ToString("o"),
                    x.UpdatedAt,
                    x.CreatedBy,

                    CreatedByName = volunteers.ContainsKey(x.CreatedBy)
                    ? volunteers[x.CreatedBy].FirstName + " " + volunteers[x.CreatedBy].LastName
                    : x.User != null
                        ? x.User.UserName
                        : "Unknown",

                                ProfilePhotoUrl = volunteers.ContainsKey(x.CreatedBy)
                    ? volunteers[x.CreatedBy].User?.ProfilePhotoUrl
                    : null
                });
                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    error = "Internal server error",
                    details = ex.Message
                });
            }
        }

        [HttpPut("EditNote/{noteId}")]
        [Authorize(Roles = "Volunteer,Administrator,SuperAdmin")]
        public async Task<IActionResult> EditNote(Guid noteId, [FromBody] ClientNoteModel model)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                if (userId == null)
                    return Unauthorized("User not logged in");

                var note = await _db.ClientNotes
                    .FirstOrDefaultAsync(x => x.NoteId == noteId);

                if (note == null)
                    return NotFound("Note not found");

                if (note.CreatedBy != userId &&
                    !User.IsInRole("Administrator") &&
                    !User.IsInRole("SuperAdmin"))
                {
                    return Forbid("You are not allowed to edit this note");
                }

                note.NoteText = model.NoteText;
                note.UpdatedAt = DateTime.UtcNow;

                await _db.SaveChangesAsync();

                return Ok(new
                {
                    note.NoteId,
                    note.NoteText,
                    UpdatedAt = note.UpdatedAt?.ToString("o")
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    error = "Internal server error",
                    details = ex.Message
                });
            }
        }
    }
}