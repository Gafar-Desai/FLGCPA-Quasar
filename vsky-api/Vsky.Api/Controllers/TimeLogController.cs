using System;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Vsky.Data;
using Vsky.Models;
using Vsky.Api.Models;

namespace Vsky.Api.Controllers
{
    [Route("TimeLog")]
    public class TimeLogController : BaseController
    {
        private readonly ApplicationDbContext _db;

        public TimeLogController(ApplicationDbContext db)
        {
            _db = db;
        }

        [HttpPost("ClockIn")]
        [Authorize(Roles = "Volunteer")]
        public async Task<IActionResult> ClockIn([FromBody] ClockInModel model)
        {
            try
            {
                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

                var volunteer = await _db.Volunteers
                    .FirstOrDefaultAsync(v => v.UserId == userId);

                if (volunteer == null)
                    return NotFound("Volunteer not found.");

                var existingSession = await _db.TimeLog
                    .FirstOrDefaultAsync(x =>
                        x.VolunteerId == volunteer.Id &&
                        x.ClockOutTime == null);

                if (existingSession != null)
                    return BadRequest("You are already clocked in.");

                var log = new TimeLog
                {
                    Id = Guid.NewGuid(),
                    VolunteerId = volunteer.Id,
                    ClientId = model.ClientId,
                    ClockInTime = DateTime.UtcNow
                };

                _db.TimeLog.Add(log);
                await _db.SaveChangesAsync();

                return Ok(new
                {
                    message = "Clocked in successfully",
                    logId = log.Id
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

        [HttpPost("ClockOut")]
        [Authorize(Roles = "Volunteer")]
        public async Task<IActionResult> ClockOut()
        {
            try
            {
                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

                var volunteer = await _db.Volunteers
                    .FirstOrDefaultAsync(v => v.UserId == userId);

                if (volunteer == null)
                    return NotFound("Volunteer not found.");

                var session = await _db.TimeLog
                    .FirstOrDefaultAsync(x =>
                        x.VolunteerId == volunteer.Id &&
                        x.ClockOutTime == null);

                if (session == null)
                    return BadRequest("No active clock-in session found.");

                session.ClockOutTime = DateTime.UtcNow;

                session.DurationMinutes =
                    (int)(session.ClockOutTime.Value - session.ClockInTime).TotalMinutes;

                await _db.SaveChangesAsync();

                return Ok(new
                {
                    message = "Clocked out successfully",
                    durationMinutes = session.DurationMinutes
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

        [HttpGet("GetLoggedHours")]
        [Authorize(Roles = "Volunteer")]
        public async Task<IActionResult> GetLoggedHours()
        {
            try
            {
                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

                var volunteer = await _db.Volunteers
                    .FirstOrDefaultAsync(v => v.UserId == userId);

                if (volunteer == null)
                    return NotFound("Volunteer not found.");

                // Example: fetch timezone from user profile
                // If not stored, default to UTC
                var userTimeZoneId = "UTC";
                var userTimeZone = TimeZoneInfo.FindSystemTimeZoneById(userTimeZoneId);

                // Current local time for the user
                var nowLocal = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, userTimeZone);

                // Day boundaries
                var startLocalDay = nowLocal.Date;
                var endLocalDay = startLocalDay.AddDays(1);

                // Week boundaries (Monday start)
                var startLocalWeek = startLocalDay.AddDays(-((int)startLocalDay.DayOfWeek == 0 ? 6 : (int)startLocalDay.DayOfWeek - 1));
                var endLocalWeek = startLocalWeek.AddDays(7);

                // Month boundaries
                var startLocalMonth = new DateTime(nowLocal.Year, nowLocal.Month, 1);
                var endLocalMonth = startLocalMonth.AddMonths(1);

                // Convert all boundaries back to UTC
                var startUtcDay = TimeZoneInfo.ConvertTimeToUtc(startLocalDay, userTimeZone);
                var endUtcDay = TimeZoneInfo.ConvertTimeToUtc(endLocalDay, userTimeZone);

                var startUtcWeek = TimeZoneInfo.ConvertTimeToUtc(startLocalWeek, userTimeZone);
                var endUtcWeek = TimeZoneInfo.ConvertTimeToUtc(endLocalWeek, userTimeZone);

                var startUtcMonth = TimeZoneInfo.ConvertTimeToUtc(startLocalMonth, userTimeZone);
                var endUtcMonth = TimeZoneInfo.ConvertTimeToUtc(endLocalMonth, userTimeZone);

                var todayMinutes = await _db.TimeLog
                    .Where(x =>
                        x.VolunteerId == volunteer.Id &&
                        x.ClockInTime >= startUtcDay &&
                        x.ClockInTime < endUtcDay)
                    .SumAsync(x => (int?)x.DurationMinutes) ?? 0;

                var weekMinutes = await _db.TimeLog
                    .Where(x =>
                        x.VolunteerId == volunteer.Id &&
                        x.ClockInTime >= startUtcWeek &&
                        x.ClockInTime < endUtcWeek)
                    .SumAsync(x => (int?)x.DurationMinutes) ?? 0;

                var monthMinutes = await _db.TimeLog
                    .Where(x =>
                        x.VolunteerId == volunteer.Id &&
                        x.ClockInTime >= startUtcMonth &&
                        x.ClockInTime < endUtcMonth)
                    .SumAsync(x => (int?)x.DurationMinutes) ?? 0;

                return Ok(new
                {
                    todayHours = todayMinutes,
                    weekHours = weekMinutes,
                    monthHours = monthMinutes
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

        [HttpGet("GetCurrentSession")]
        [Authorize(Roles = "Volunteer")]
        public async Task<IActionResult> GetCurrentSession()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var volunteer = await _db.Volunteers
                .FirstOrDefaultAsync(v => v.UserId == userId);

            if (volunteer == null)
                return NotFound();

            var session = await _db.TimeLog
                .Where(x => x.VolunteerId == volunteer.Id && x.ClockOutTime == null)
                .OrderByDescending(x => x.ClockInTime)
                .FirstOrDefaultAsync();

            if (session == null)
                return Ok(null);

            return Ok(new
            {
                session.Id,
                session.ClientId,
                session.ClockInTime
            });
        }
    }
}