using System;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Vsky.Api.Models;
using Vsky.Data;
using Vsky.Services.Messages;

namespace Vsky.Api.Controllers
{

    [Route("Task")]
    public class TasksController : BaseController
    {
        #region Fields

        private readonly ApplicationDbContext _db;
        private readonly IMapper _mapper;
        private readonly IWorkflowMessageService _workflowMessageService;

        #endregion

        #region Ctor

        public TasksController(
                ApplicationDbContext db,
                IMapper mapper,
                IWorkflowMessageService workflowMessageService
            )
        {
            _db = db;
            _mapper = mapper;
            _workflowMessageService = workflowMessageService;
        }


        #endregion

        #region Methods

        [HttpGet("GetAssignedClients")]
        [Authorize(Roles = "Volunteer")]
        public async Task<IActionResult> GetAssignedClients()
        {
            try
            {
                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                if (userId == null)
                    return Unauthorized("User is not logged in.");

                var volunteer = await _db.Volunteers
                    .FirstOrDefaultAsync(v => v.UserId == userId);

                if (volunteer == null)
                    return NotFound("Volunteer not found for this user.");

                var tasks = await _db.Tasks
                    .Where(x => x.VolunteerId == volunteer.Id)
                    .Include(x => x.Client)
                    .ToListAsync();

                var response = tasks.Select(x => new
                {
                    TaskId = x.Id,
                    ClientId = x.ClientId,
                    ClientName = x.Client.FirstName + " " + x.Client.LastName,
                    x.Client.EmailAddress,
                    x.AssignmentDetails,
                    x.Client.PhoneNumber,
                    x.Client.DateOfBirth,
                    x.Client.Gender,
                    x.Client.Address,
                    x.Client.City,
                    x.Client.ZipCode,
                    x.Client.ServiceStatus,
                    x.Client.ServiceRequired,
                    x.Client.OtherService,
                    x.Client.PrimaryLanguage,
                    x.Client.NeedsTranslationSupport,
                    x.Client.PreferredContactMethods,
                    x.Status,
                    x.Note,
                    x.DueDate,
                    CompletedDate = x.CompletedDate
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

        [HttpPost("AssignClient")]
        [Authorize(Roles = "Administrator,SuperAdmin")]
        public async Task<IActionResult> AssignClient([FromBody] AssignClientModel model)
        {
            try
            {
                if (model == null)
                    return BadRequest("Invalid request.");


                var volunteer = await _db.Volunteers
                    .FirstOrDefaultAsync(v => v.Id == model.VolunteerId);

                if (volunteer == null)
                    return NotFound("Volunteer not found.");

                var client = await _db.ClientIntakes
                    .FirstOrDefaultAsync(c => c.Id == model.ClientId);

                if (client == null)
                    return NotFound("Client not found.");

                var task = new Vsky.Models.Task
                {
                    Id = Guid.NewGuid(),
                    VolunteerId = model.VolunteerId,
                    ClientId = model.ClientId,
                    AssignmentDetails = model.AssignmentDetails,

                    Status = "pending",
                    CreatedOnUtc = DateTime.UtcNow
                };

                _db.Tasks.Add(task);
                await _db.SaveChangesAsync();

                await _workflowMessageService.SendVolunteerClientAssignedEmail(
                    $"{volunteer.FirstName} {volunteer.LastName}",
                    volunteer.Email
                );

                return Ok(new
                {
                    message = "Client assigned successfully.",
                    taskId = task.Id
                });

            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    error = "Internal server error",
                    details = ex.InnerException?.Message ?? ex.Message
                });
            }
        }

        [HttpPut("UpdateStatus/{taskId}")]
        [Authorize(Roles = "Administrator,SuperAdmin,Volunteer")]
        public async Task<IActionResult> UpdateStatus(Guid taskId, [FromBody] UpdateTaskStatusModel model)
        {
            if (model == null)
                return BadRequest("Invalid request.");

            var task = await _db.Tasks.FindAsync(taskId);
            if (task == null) return NotFound();

            if (User.IsInRole("Volunteer"))
            {
                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                var volunteer = await _db.Volunteers.FirstOrDefaultAsync(v => v.UserId == userId);

                if (volunteer == null || task.VolunteerId != volunteer.Id)
                    return Unauthorized("You can only update your assigned tasks.");
            }

            task.Status = model.Status;

            if (model.Status.ToLower() == "completed")
                task.CompletedDate = DateTime.UtcNow;

            await _db.SaveChangesAsync();

            return Ok(new { message = "Status updated", taskId = task.Id });
        }

        [HttpPut("UpdateNote/{taskId}")]
        [Authorize(Roles = "Volunteer,Admin,SuperAdmin")]
        public async Task<IActionResult> UpdateNote(Guid taskId, [FromBody] UpdateNoteModel model)
        {
            if (model == null)
                return BadRequest("Invalid request.");

            var task = await _db.Tasks.FindAsync(taskId);
            if (task == null) return NotFound();

            if (User.IsInRole("Volunteer"))
            {
                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                var volunteer = await _db.Volunteers.FirstOrDefaultAsync(v => v.UserId == userId);

                if (volunteer == null || task.VolunteerId != volunteer.Id)
                    return Unauthorized("You can only update your assigned tasks.");
            }

            task.Note = model.Note;

            await _db.SaveChangesAsync();

            return Ok(new { message = "Note updated", taskId = task.Id });
        }

        [HttpGet("GetNote/{taskId}")]
        [Authorize(Roles = "Volunteer,Administrator,SuperAdmin")]
        public async Task<IActionResult> GetNote(Guid taskId)
        {
            var task = await _db.Tasks.FindAsync(taskId);
            if (task == null)
                return NotFound("Task not found.");

            if (User.IsInRole("Volunteer"))
            {
                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                var volunteer = await _db.Volunteers
                    .FirstOrDefaultAsync(v => v.UserId == userId);

                if (volunteer == null || task.VolunteerId != volunteer.Id)
                    return Unauthorized("You can only view your assigned tasks.");
            }

            return Ok(new
            {
                taskId = task.Id,
                note = task.Note
            });
        }

        [HttpGet("GetAllVolunteerNotes/{taskId}")]
        [Authorize(Roles = "Volunteer,Administrator,SuperAdmin")]
        public async Task<IActionResult> GetAllVolunteerNotes(Guid taskId)
        {
            var task = await _db.Tasks
                .Include(t => t.Volunteer)
                .FirstOrDefaultAsync(t => t.Id == taskId);

            if (task == null)
                return NotFound("Task not found.");


            if (User.IsInRole("Volunteer"))
            {
                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                var volunteer = await _db.Volunteers
                    .FirstOrDefaultAsync(v => v.UserId == userId);

                if (volunteer == null || task.VolunteerId != volunteer.Id)
                    return Unauthorized("You can only view your assigned tasks.");
            }

            var notes = await _db.Tasks
                .Where(t => t.ClientId == task.ClientId)
                .Include(t => t.Volunteer)
                .Select(t => new
                {
                    VolunteerId = t.VolunteerId,
                    VolunteerName = t.Volunteer.FirstName + " " + t.Volunteer.LastName,
                    Note = t.Note
                })
                .ToListAsync();

            return Ok(new
            {
                clientId = task.ClientId,
                volunteerNotes = notes
            });
        }


        [HttpPut("UpdateAdminNote/{taskId}")]
        [Authorize(Roles = "Administrator,SuperAdmin")]
        public async Task<IActionResult> UpdateAdminNote(
        Guid taskId,
        [FromBody] UpdateAdminNoteModel model)
        {
            if (model == null)
                return BadRequest("Invalid request.");

            var task = await _db.Tasks
                .Include(t => t.Client)
                .FirstOrDefaultAsync(t => t.Id == taskId);

            if (task == null)
                return NotFound("Task not found.");

            task.Client.AdminNote = model.AdminNote;

            await _db.SaveChangesAsync();

            return Ok(new
            {
                message = "Admin note updated",
                taskId = task.Id,
                clientId = task.ClientId
            });
        }


        [HttpGet("GetAdminNote/{taskId}")]
        [Authorize(Roles = "Volunteer,Administrator,SuperAdmin")]
        public async Task<IActionResult> GetAdminNote(Guid taskId)
        {
            var task = await _db.Tasks
                .Include(t => t.Client)
                .FirstOrDefaultAsync(t => t.Id == taskId);

            if (task == null)
                return NotFound("Task not found.");

            if (User.IsInRole("Volunteer"))
            {
                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                var volunteer = await _db.Volunteers
                    .FirstOrDefaultAsync(v => v.UserId == userId);

                if (volunteer == null || task.VolunteerId != volunteer.Id)
                    return Unauthorized("You can only view your assigned tasks.");
            }

            return Ok(new
            {
                taskId = task.Id,
                clientId = task.ClientId,
                adminNote = task.Client.AdminNote
            });
        }

        [HttpGet("GetAllTasks")]
        [Authorize(Roles = "Administrator,SuperAdmin")]
        public async Task<IActionResult> GetAllTasks()
        {
            try
            {
                var tasks = await _db.Tasks
                    .Include(t => t.Client)   
                    .Include(t => t.Volunteer) 
                    .OrderByDescending(t => t.CreatedOnUtc)
                    .ToListAsync();

                var response = tasks.Select(t => new
                {
                    TaskId = t.Id,

                    ClientId = t.ClientId,
                    ClientName = t.Client.FirstName + " " + t.Client.LastName,
                    t.Client.EmailAddress,
                    t.Client.PhoneNumber,

                    VolunteerId = t.VolunteerId,
                    VolunteerName = t.Volunteer.FirstName + " " + t.Volunteer.LastName,

                    t.Status,
                    t.DueDate,
                    t.CreatedOnUtc,
                    t.AssignmentDetails,
                    t.CompletedDate,

                    VolunteerNote = t.Note,
                    AdminNote = t.AdminNote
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

        [HttpGet("VolunteerDashboardStats")]
        [Authorize(Roles = "Volunteer")]
        public async Task<IActionResult> VolunteerDashboardStats()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var volunteer = await _db.Volunteers
                .FirstOrDefaultAsync(v => v.UserId == userId);

            if (volunteer == null)
                return NotFound("Volunteer not found.");

            var tasks = await _db.Tasks
                .Where(t => t.VolunteerId == volunteer.Id)
                .ToListAsync();

            var assignedClients = tasks.Count();

            var openTasks = tasks.Count(t => t.Status != "completed");

            return Ok(new
            {
                assignedClients,
                openTasks
            });
        }
        #endregion

        [HttpGet("GetAssignedVolunteers/{clientId}")]
        [Authorize(Roles = "Administrator,SuperAdmin,Volunteer")]
        public async Task<IActionResult> GetAssignedVolunteers(string clientId)
        {
            try
            {
                var volunteers = await _db.Tasks
                    .Where(t => t.ClientId == clientId)
                    // 1. Join what you need explicitly
                    .Select(t => new
                    {
                        t.Volunteer.Id,
                        t.Volunteer.FirstName,
                        t.Volunteer.LastName,
                        // Use the null-conditional check to prevent crashes if User is missing
                        ProfilePhotoUrl = t.Volunteer.User != null ? t.Volunteer.User.ProfilePhotoUrl : null
                    })
                    // 2. Use Distinct to handle the "multiple tasks for one volunteer" issue
                    .Distinct()
                    .ToListAsync();

                return Ok(volunteers);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    error = "Internal server error",
                    details = ex.InnerException?.Message ?? ex.Message
                });
            }
        }

        [HttpGet("GetClientDetails/{clientId}")]
        [Authorize(Roles = "Administrator,SuperAdmin")]
        public async Task<IActionResult> GetClientDetails(string clientId)
        {
            var client = await _db.ClientIntakes
                .FirstOrDefaultAsync(c => c.Id == clientId);

            if (client == null)
                return NotFound("Client not found.");

            var tasks = await _db.Tasks
                .Where(t => t.ClientId == clientId)
                .Include(t => t.Volunteer)
                .ToListAsync();

            var response = new
            {
                Client = new
                {
                    client.Id,
                    Name = client.FirstName + " " + client.LastName,
                    client.EmailAddress,
                    client.PhoneNumber,
                    client.Address,
                    client.City,
                    client.ZipCode,
                    client.ServiceStatus,
                    client.ServiceRequired,
                    client.PrimaryLanguage,
                    client.Gender,
                    client.DateOfBirth,
                    client.PreferredContactMethods
                },

                Tasks = tasks.Select(t => new
                {
                    t.Id,
                    t.Status,
                    t.AssignmentDetails,
                    t.CreatedOnUtc,
                    t.DueDate,
                    t.CompletedDate,
                    Volunteer = new
                    {
                        t.VolunteerId,
                        Name = t.Volunteer.FirstName + " " + t.Volunteer.LastName
                    },
                    VolunteerNote = t.Note,
                    AdminNote = t.AdminNote
                })
            };

            return Ok(response);
        }
    }
}
