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
    public class ArticlesController : ControllerBase
    {
        #region Fields

        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _env;

        #endregion

        #region Ctor

        public ArticlesController(ApplicationDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        #endregion

        #region Methods

        // GET: api/articles
        [HttpGet]
        public async Task<IActionResult> GetArticles()
        {
            var list = await _context.Articles
                .OrderByDescending(a => a.CreatedAt)
                .ToListAsync();

            return Ok(list);
        }

        // GET: api/articles/{id}
        [HttpGet("{id}")]
        public async Task<IActionResult> GetArticle(Guid id)
        {
            var article = await _context.Articles.FindAsync(id);
            if (article == null)
                return NotFound();

            return Ok(article);
        }

        // POST: api/articles/upload
        [HttpPost("upload")]
        [Authorize(Roles = "Administrator,SuperAdmin")]
        public async Task<IActionResult> UploadArticle(
            [FromForm] IFormFile image,
            [FromForm] string title,
            [FromForm] string category,
            [FromForm] string description,
            [FromForm] string fullDescription)
        {
            if (image == null || image.Length == 0)
                return BadRequest("No image provided.");

            var uploadPath = Path.Combine(_env.WebRootPath, "upload", "articles");
            if (!Directory.Exists(uploadPath))
                Directory.CreateDirectory(uploadPath);

            var fileName = Guid.NewGuid() + Path.GetExtension(image.FileName);
            var filePath = Path.Combine(uploadPath, fileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await image.CopyToAsync(stream);
            }

            var imageUrl = $"{Request.Scheme}://{Request.Host}/upload/articles/{fileName}";

            var article = new Article
            {
                Id = Guid.NewGuid(),
                Title = title,
                Category = category,
                Description = description,
                FullDescription = fullDescription,
                ImageUrl = imageUrl,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            _context.Articles.Add(article);
            await _context.SaveChangesAsync();

            return Ok(article);
        }

        // PUT: api/articles/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateArticle(Guid id, [FromBody] Article updated)
        {
            var existing = await _context.Articles.FindAsync(id);
            if (existing == null)
                return NotFound();

            existing.Title = updated.Title;
            existing.Category = updated.Category;
            existing.Description = updated.Description;
            existing.FullDescription = updated.FullDescription;
            existing.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return Ok(existing);
        }

        // PUT: api/articles/update-image/{id}}
        [HttpPut("update-image/{id}")]
        public async Task<IActionResult> UpdateArticleImage(Guid id, [FromForm] IFormFile image)
        {
            var article = await _context.Articles.FindAsync(id);
            if (article == null)
                return NotFound("Article not found.");

            if (image == null || image.Length == 0)
                return BadRequest("Image is required.");

            var uploadPath = Path.Combine(_env.WebRootPath, "upload", "articles");
            if (!Directory.Exists(uploadPath))
                Directory.CreateDirectory(uploadPath);

            // Delete old image
            if (!string.IsNullOrEmpty(article.ImageUrl))
            {
                var oldFileName = Path.GetFileName(new Uri(article.ImageUrl).LocalPath);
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

            article.ImageUrl = $"{Request.Scheme}://{Request.Host}/upload/articles/{newFile}";
            article.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return Ok(new { message = "Image updated successfully", url = article.ImageUrl });
        }

        // DELETE: api/articles/{id}
        [HttpDelete("{id}")]
        [Authorize(Roles = "Administrator,SuperAdmin")]
        public async Task<IActionResult> DeleteArticle(Guid id)
        {
            var article = await _context.Articles.FindAsync(id);
            if (article == null)
                return NotFound();

            if (!string.IsNullOrEmpty(article.ImageUrl))
            {
                var uploadPath = Path.Combine(_env.WebRootPath, "upload", "articles");
                var fileName = Path.GetFileName(new Uri(article.ImageUrl).LocalPath);
                var fullPath = Path.Combine(uploadPath, fileName);

                if (System.IO.File.Exists(fullPath))
                    System.IO.File.Delete(fullPath);
            }

            _context.Articles.Remove(article);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Article deleted successfully" });
        }

        #endregion
    }
}
