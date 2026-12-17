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
    [Route("Gallery")]
    [ApiController]
    [Produces("application/json")]
    public class GalleryController : ControllerBase
    {
        #region Fields
        private readonly ApplicationDbContext _db;
        private readonly IWebHostEnvironment _env;
        #endregion

        #region Ctor
        public GalleryController(ApplicationDbContext db, IWebHostEnvironment env)
        {
            _db = db;
            _env = env;
        }
        #endregion

        #region Methods

        [HttpGet("getGallery")]
        public IActionResult GetImages()
        {
            var images = _db.GalleryImages.ToList();
            return Ok(images);
        }

        [HttpPost("uploadToGallery")]
        [Authorize(Roles = "Administrator,SuperAdmin")]
        public async Task<IActionResult> Upload([FromForm] IFormFile file, [FromForm] string caption)
        {
            try
            {
                if (file == null || file.Length == 0)
                    return BadRequest("No file selected.");

                var uploadPath = Path.Combine(_env.WebRootPath, "upload", "gallery");
                if (!Directory.Exists(uploadPath))
                    Directory.CreateDirectory(uploadPath);

                var fileName = Guid.NewGuid() + Path.GetExtension(file.FileName);
                var filePath = Path.Combine(uploadPath, fileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await file.CopyToAsync(stream);
                }

                var fileUrl = $"{Request.Scheme}://{Request.Host}/upload/gallery/{fileName}";

                var image = new GalleryImage
                {
                    Id = Guid.NewGuid(),
                    FileName = fileName,
                    ImageUrl = fileUrl,
                    Caption = caption,
                    CreatedAt = DateTime.Now
                };

                _db.GalleryImages.Add(image);
                await _db.SaveChangesAsync();

                return Ok(image);
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }

        [HttpDelete("delete/{id}")]
        [Authorize(Roles = "Administrator,SuperAdmin")]
        public async Task<IActionResult> DeleteImage(Guid id)
        {
            try
            {
                var image = _db.GalleryImages.FirstOrDefault(x => x.Id == id);
                if (image == null)
                    return NotFound(new { message = "Image not found." });

                var filePath = Path.Combine(_env.WebRootPath, "upload", "gallery", image.FileName);

                if (System.IO.File.Exists(filePath))
                {
                    System.IO.File.Delete(filePath);
                }

                _db.GalleryImages.Remove(image);
                await _db.SaveChangesAsync();

                return Ok(new { message = "Image deleted successfully" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }

        [HttpDelete("delete-album/{caption}")]
        [Authorize(Roles = "Administrator,SuperAdmin")]
        public async Task<IActionResult> DeleteAlbum(string caption)
        {
            if (string.IsNullOrEmpty(caption))
                return BadRequest(new { message = "Caption (album name) is required." });

            var images = _db.GalleryImages
                            .Where(g => g.Caption == caption)
                            .ToList();

            if (!images.Any())
                return NotFound(new { message = "Album not found." });

            foreach (var img in images)
            {
                var filePath = Path.Combine(_env.WebRootPath, "upload", "gallery", img.FileName);

                if (System.IO.File.Exists(filePath))
                {
                    System.IO.File.Delete(filePath);
                }
            }

            _db.GalleryImages.RemoveRange(images);
            await _db.SaveChangesAsync();

            return Ok(new { message = "Album deleted successfully" });
        }

        [HttpPut("set-thumbnail")]
        [Authorize(Roles = "Administrator,SuperAdmin")]
        public async Task<IActionResult> SetThumbnail([FromBody] SetThumbnailRequest request)
        {
            if (request == null || request.ImageId == Guid.Empty)
                return BadRequest(new { message = "Invalid request." });

            var image = _db.GalleryImages.FirstOrDefault(x => x.Id == request.ImageId);
            if (image == null)
                return NotFound(new { message = "Image not found." });

            var caption = image.Caption;

            var imagesInCaption = _db.GalleryImages.Where(x => x.Caption == caption).ToList();
            foreach (var img in imagesInCaption)
                img.IsThumbnail = false;

            image.IsThumbnail = true;

            await _db.SaveChangesAsync();

            return Ok(new { message = "Thumbnail updated successfully", imageId = image.Id });
        }

        [HttpGet("album-thumbnails")]
        public async Task<IActionResult> GetAlbumThumbnails()
        {
            var thumbnails = await _db.GalleryImages
                .Where(g => g.IsThumbnail == true)
                .Select(g => new
                {
                    id = g.Id,
                    caption = g.Caption,
                    imageUrl = $"{Request.Scheme}://{Request.Host}/upload/gallery/{g.FileName}"
                })
                .ToListAsync();

            return Ok(thumbnails);
        }

        #endregion
    }
}
