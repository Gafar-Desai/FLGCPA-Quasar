using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Vsky.Data;
using Vsky.Models;

namespace Vsky.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EventsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _env;

        public EventsController(ApplicationDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        // GET: api/events
        [HttpGet]
        public async Task<IActionResult> GetEvents()
        {
            var eventsList = await _context.Events
                .OrderByDescending(e => e.Created_At)
                .ToListAsync();

            return Ok(eventsList);
        }

        // GET: api/events/{id}
        [HttpGet("{id}")]
        public async Task<IActionResult> GetEvent(Guid id)
        {
            var ev = await _context.Events.FindAsync(id);
            if (ev == null)
                return NotFound();

            return Ok(ev);
        }

        // POST: api/events/upload
        [HttpPost("upload")]
        [Authorize(Roles = "Administrator,SuperAdmin")]
        public async Task<IActionResult> UploadEvent(
            [FromForm] IFormFile image,
            [FromForm] string title,
            [FromForm] string subtitle,
            [FromForm] string event_Date,
            [FromForm] string time,
            [FromForm] string location)
        {
            if (image == null || image.Length == 0)
                return BadRequest("No image provided.");

            var uploadPath = Path.Combine(_env.WebRootPath, "upload", "events");
            if (!Directory.Exists(uploadPath))
                Directory.CreateDirectory(uploadPath);

            var fileName = Guid.NewGuid() + Path.GetExtension(image.FileName);
            var filePath = Path.Combine(uploadPath, fileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await image.CopyToAsync(stream);
            }

            var imageUrl = $"{Request.Scheme}://{Request.Host}/upload/events/{fileName}";

            var ev = new Event
            {
                Id = Guid.NewGuid(),
                Title = title,
                Subtitle = subtitle,
                Image_Url = imageUrl,
                Event_Date = DateTime.Parse(event_Date),
                Time = time,
                Location = location,
                Created_At = DateTime.UtcNow,
                Updated_At = DateTime.UtcNow
            };

            _context.Events.Add(ev);
            await _context.SaveChangesAsync();

            return Ok(ev);
        }

        // PUT: api/events/{id}
        [HttpPut("{id}")]
        [Authorize(Roles = "Administrator,SuperAdmin")]
        public async Task<IActionResult> UpdateEvent(Guid id, [FromBody] Event updated)
        {
            var existing = await _context.Events.FindAsync(id);
            if (existing == null)
                return NotFound();

            existing.Title = updated.Title;
            existing.Subtitle = updated.Subtitle;
            existing.Event_Date = updated.Event_Date;
            existing.Time = updated.Time;
            existing.Location = updated.Location;
            existing.Updated_At = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return Ok(existing);
        }

        // PUT: api/events/update-image/{id}
        [HttpPut("update-image/{id}")]
        [Authorize(Roles = "Administrator,SuperAdmin")]
        public async Task<IActionResult> UpdateEventImage(Guid id, [FromForm] IFormFile image)
        {
            var ev = await _context.Events.FindAsync(id);
            if (ev == null)
                return NotFound("Event not found.");

            if (image == null || image.Length == 0)
                return BadRequest("Image is required.");

            var uploadPath = Path.Combine(_env.WebRootPath, "upload", "events");
            if (!Directory.Exists(uploadPath))
                Directory.CreateDirectory(uploadPath);

            // Delete old image
            if (!string.IsNullOrEmpty(ev.Image_Url))
            {
                var oldFileName = Path.GetFileName(new Uri(ev.Image_Url).LocalPath);
                var oldPath = Path.Combine(uploadPath, oldFileName);
                if (System.IO.File.Exists(oldPath))
                    System.IO.File.Delete(oldPath);
            }

            // Upload new image
            var newFile = Guid.NewGuid() + Path.GetExtension(image.FileName);
            var newPath = Path.Combine(uploadPath, newFile);

            using (var stream = new FileStream(newPath, FileMode.Create))
            {
                await image.CopyToAsync(stream);
            }

            ev.Image_Url = $"{Request.Scheme}://{Request.Host}/upload/events/{newFile}";
            ev.Updated_At = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return Ok(new { message = "Image updated successfully", url = ev.Image_Url });
        }

        // DELETE: api/events/{id}
        [HttpDelete("{id}")]
        [Authorize(Roles = "Administrator,SuperAdmin")]
        public async Task<IActionResult> DeleteEvent(Guid id)
        {
            var ev = await _context.Events.FindAsync(id);
            if (ev == null)
                return NotFound();

            // Delete image from wwwroot
            if (!string.IsNullOrEmpty(ev.Image_Url))
            {
                var uploadPath = Path.Combine(_env.WebRootPath, "upload", "events");
                var fileName = Path.GetFileName(new Uri(ev.Image_Url).LocalPath);
                var fullPath = Path.Combine(uploadPath, fileName);

                if (System.IO.File.Exists(fullPath))
                    System.IO.File.Delete(fullPath);
            }

            _context.Events.Remove(ev);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Event deleted successfully" });
        }
    }
}
