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

namespace Vsky.Api.Controllers
{
    [Route("Presentation")]
    [ApiController]
    public class PresentationController : ControllerBase
    {
        #region Fields

        private readonly ApplicationDbContext _db;
        private readonly IWebHostEnvironment _env;

        #endregion

        #region Ctor

        public PresentationController(ApplicationDbContext db, IWebHostEnvironment env)
        {
            _db = db;
            _env = env;
        }

        #endregion

        #region Methods

        // GET ALL
        [HttpGet("get")]
        public IActionResult GetAll()
        {
            var list = _db.Presentation.ToList();
            return Ok(list);
        }

        [HttpPost("uploadPresentation")]
        public async Task<IActionResult> UploadPresentation(
            [FromForm] IFormFile file,
            [FromForm] string title,
            [FromForm] string description,
            [FromForm] string presentationLink,
            [FromForm] string videoLink
)
        {
            try
            {
                if (file == null || file.Length == 0)
                    return BadRequest("No file selected.");

                var uploadPath = Path.Combine(_env.WebRootPath, "upload", "presentation");
                if (!Directory.Exists(uploadPath))
                    Directory.CreateDirectory(uploadPath);

                var fileName = Guid.NewGuid() + Path.GetExtension(file.FileName);
                var filePath = Path.Combine(uploadPath, fileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await file.CopyToAsync(stream);
                }

                var fileUrl = $"{Request.Scheme}://{Request.Host}/upload/presentation/{fileName}";

                var model = new Presentation
                {
                    Title = title,
                    Description = description,
                    PresentationLink = presentationLink,
                    VideoLink = videoLink,
                    Image = fileUrl,
                    CreatedAt = DateTime.UtcNow
                };

                _db.Presentation.Add(model);
                await _db.SaveChangesAsync();

                return Ok(model);
            }
            catch (Exception ex)
            {
                return BadRequest($"ERROR: {ex.Message} | INNER: {ex.InnerException?.Message}");
            }
        }


        // UPDATE ALL FIELDS (EXCEPT IMAGE)
        [HttpPut("update/{id}")]
        [Authorize(Roles = "Administrator,SuperAdmin")]
        public async Task<IActionResult> Update(Guid id, [FromBody] Presentation updated)
        {
            var p = _db.Presentation.FirstOrDefault(x => x.Id == id);
            if (p == null)
                return NotFound("Presentation not found.");

            p.Title = updated.Title;
            p.Description = updated.Description;
            p.PresentationLink = updated.PresentationLink;
            p.VideoLink = updated.VideoLink;

            await _db.SaveChangesAsync();

            return Ok(new { message = "Updated successfully", data = p });
        }

        // UPDATE ONLY IMAGE
        [HttpPut("update-image/{id}")]
        [Authorize(Roles = "Administrator,SuperAdmin")]
        public async Task<IActionResult> UpdateImage(Guid id, [FromForm] IFormFile image)
        {
            var p = _db.Presentation.FirstOrDefault(x => x.Id == id);
            if (p == null)
                return NotFound("Presentation not found.");

            if (image == null || image.Length == 0)
                return BadRequest("Image is required.");

            var uploadPath = Path.Combine(_env.WebRootPath, "upload", "presentation");
            if (!Directory.Exists(uploadPath))
                Directory.CreateDirectory(uploadPath);

            // delete old image
            if (!string.IsNullOrEmpty(p.Image))
            {
                var oldFileName = Path.GetFileName(p.Image);
                var oldPath = Path.Combine(uploadPath, oldFileName);

                if (System.IO.File.Exists(oldPath))
                    System.IO.File.Delete(oldPath);
            }

            // upload new image
            var newFile = Guid.NewGuid() + Path.GetExtension(image.FileName);
            var newPath = Path.Combine(uploadPath, newFile);

            using (var stream = new FileStream(newPath, FileMode.Create))
            {
                await image.CopyToAsync(stream);
            }

            p.Image = $"{Request.Scheme}://{Request.Host}/upload/presentation/{newFile}";
            await _db.SaveChangesAsync();

            return Ok(new { message = "Image updated successfully", url = p.Image });
        }

        [HttpDelete("delete/{id}")]
        [Authorize(Roles = "Administrator,SuperAdmin")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var p = await _db.Presentation.FirstOrDefaultAsync(x => x.Id == id);
            if (p == null)
                return NotFound("Presentation not found.");

            // delete image from wwwroot
            if (!string.IsNullOrEmpty(p.Image))
            {
                var uploadPath = Path.Combine(_env.WebRootPath, "upload", "presentation");
                var fileName = Path.GetFileName(new Uri(p.Image).LocalPath);
                var fullPath = Path.Combine(uploadPath, fileName);

                if (System.IO.File.Exists(fullPath))
                    System.IO.File.Delete(fullPath);   // <-- deletes file
            }

            _db.Presentation.Remove(p);
            await _db.SaveChangesAsync();

            return Ok(new { message = "Deleted successfully" });
        }


        #endregion
    }
}
