using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Vsky.Api.Models;
using Vsky.Data;
using Vsky.Models;

namespace Vsky.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class VideosController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public VideosController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/videos
        [HttpGet]
        public async Task<ActionResult<IEnumerable<VideoModel>>> GetAll()
        {
            var videos = await _context.Videos
                .OrderByDescending(x => x.CreatedAt)
                .Select(x => new VideoModel
                {
                    Id = x.Id,
                    VideoTitle = x.VideoTitle,
                    VideoUrl = x.VideoUrl,
                    CreatedAt = x.CreatedAt,
                    UpdatedAt = x.UpdatedAt
                })
                .ToListAsync();

            return Ok(videos);
        }

        // GET: api/videos/{id}
        [HttpGet("{id:guid}")]
        public async Task<ActionResult<VideoModel>> GetById(Guid id)
        {
            var video = await _context.Videos
                .Where(x => x.Id == id)
                .Select(x => new VideoModel
                {
                    Id = x.Id,
                    VideoTitle = x.VideoTitle,
                    VideoUrl = x.VideoUrl,
                    CreatedAt = x.CreatedAt,
                    UpdatedAt = x.UpdatedAt
                })
                .FirstOrDefaultAsync();

            if (video == null)
                return NotFound(new { message = "Video not found." });

            return Ok(video);
        }

        // POST: api/videos
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] VideoUpsertModel model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var entity = new Video
            {
                Id = Guid.NewGuid(),
                VideoTitle = model.VideoTitle?.Trim(),
                VideoUrl = model.VideoUrl?.Trim(),
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            _context.Videos.Add(entity);
            await _context.SaveChangesAsync();

            var result = new VideoModel
            {
                Id = entity.Id,
                VideoTitle = entity.VideoTitle,
                VideoUrl = entity.VideoUrl,
                CreatedAt = entity.CreatedAt,
                UpdatedAt = entity.UpdatedAt
            };

            return Ok(new
            {
                message = "Video created successfully!",
                data = result
            });
        }

        // PUT: api/videos/{id}
        [HttpPut("{id:guid}")]
        public async Task<IActionResult> Update(Guid id, [FromBody] VideoUpsertModel model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var entity = await _context.Videos.FirstOrDefaultAsync(x => x.Id == id);
            if (entity == null)
                return NotFound(new { message = "Video not found." });

            entity.VideoTitle = model.VideoTitle?.Trim();
            entity.VideoUrl = model.VideoUrl?.Trim();
            entity.UpdatedAt = DateTime.UtcNow;

            _context.Videos.Update(entity);
            await _context.SaveChangesAsync();

            var result = new VideoModel
            {
                Id = entity.Id,
                VideoTitle = entity.VideoTitle,
                VideoUrl = entity.VideoUrl,
                CreatedAt = entity.CreatedAt,
                UpdatedAt = entity.UpdatedAt
            };

            return Ok(new
            {
                message = "Video updated successfully!",
                data = result
            });
        }

        // DELETE: api/videos/{id}
        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var entity = await _context.Videos.FirstOrDefaultAsync(x => x.Id == id);
            if (entity == null)
                return NotFound(new { message = "Video not found." });

            _context.Videos.Remove(entity);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Video deleted successfully!" });
        }
    }
}
