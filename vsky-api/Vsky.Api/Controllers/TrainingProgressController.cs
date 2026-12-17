using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Vsky.Api.Models;
using Vsky.Data;
using Vsky.Models.Entities;

namespace Vsky.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TrainingProgressController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public TrainingProgressController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetProgress([FromQuery] Guid volunteerId, [FromQuery] Guid videoId)
        {
            var progress = await _context.TrainingProgress
                .FirstOrDefaultAsync(x => x.VolunteerId == volunteerId && x.VideoId == videoId);

            if (progress == null)
            {
                progress = new TrainingProgress
                {
                    Id = Guid.NewGuid(),
                    VolunteerId = volunteerId,
                    VideoId = videoId,
                    LastWatchedTime = 0,
                    Completed = false,
                    LastUpdated = DateTime.UtcNow
                };

                _context.TrainingProgress.Add(progress);
                await _context.SaveChangesAsync();
            }

            return Ok(progress);
        }

        [HttpPost]
        public async Task<IActionResult> SaveProgress([FromBody] SaveProgressModel model)
        {
            if (model == null || model.VolunteerId == Guid.Empty || model.VideoId == Guid.Empty)
                return BadRequest("Invalid data.");

            var progress = await _context.TrainingProgress
                .FirstOrDefaultAsync(x => x.VolunteerId == model.VolunteerId && x.VideoId == model.VideoId);

            if (progress == null)
            {
                progress = new TrainingProgress
                {
                    Id = Guid.NewGuid(),
                    VolunteerId = model.VolunteerId,
                    VideoId = model.VideoId,
                    LastWatchedTime = model.LastWatchedTime,
                    Completed = false,
                    LastUpdated = DateTime.UtcNow
                };

                _context.TrainingProgress.Add(progress);
            }
            else
            {
                if (model.LastWatchedTime > progress.LastWatchedTime)
                {
                    progress.LastWatchedTime = model.LastWatchedTime;
                }

                progress.LastUpdated = DateTime.UtcNow;
            }

            await _context.SaveChangesAsync();

            return Ok(new
            {
                message = "Progress saved successfully",
                progress.LastWatchedTime,
                progress.Completed
            });
        }

        [HttpPost("complete")]
        public async Task<IActionResult> MarkCompleted([FromQuery] Guid volunteerId, [FromQuery] Guid videoId)
        {
            var progress = await _context.TrainingProgress
                .FirstOrDefaultAsync(x => x.VolunteerId == volunteerId && x.VideoId == videoId);

            if (progress == null)
            {
                progress = new TrainingProgress
                {
                    Id = Guid.NewGuid(),
                    VolunteerId = volunteerId,
                    VideoId = videoId,
                    LastWatchedTime = 0,
                    Completed = true,
                    LastUpdated = DateTime.UtcNow
                };

                _context.TrainingProgress.Add(progress);
            }
            else
            {
                progress.Completed = true;
                progress.LastUpdated = DateTime.UtcNow;
            }

            await _context.SaveChangesAsync();

            return Ok(new
            {
                message = "Video marked as completed",
                progress.Completed
            });
        }
    }
}