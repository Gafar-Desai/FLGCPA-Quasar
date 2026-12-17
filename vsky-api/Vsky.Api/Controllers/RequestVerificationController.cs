using System;
using System.Linq;
using System.Security.Cryptography;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Vsky.Data;
using Vsky.Models;
using Vsky.Services.Messages;

namespace Vsky.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RequestVerificationController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly IWorkflowMessageService _messageService;

        public RequestVerificationController(ApplicationDbContext context, IWorkflowMessageService messageService)
        {
            _context = context;
            _messageService = messageService;
        }

        #region Helper methods

        private static string GenerateOtp()
        {
            using (var rng = RandomNumberGenerator.Create())
            {
                byte[] bytes = new byte[2];
                rng.GetBytes(bytes);
                int value = BitConverter.ToUInt16(bytes, 0) % 10000;
                return value.ToString("D4");
            }
        }

        private async System.Threading.Tasks.Task CleanupExpiredOtps()
        {
            var expiredRecords = await _context.RequestVerifications
                .Where(x => x.ExpiryTime < DateTime.UtcNow)
                .ToListAsync();

            if (expiredRecords.Any())
            {
                _context.RequestVerifications.RemoveRange(expiredRecords);
                await _context.SaveChangesAsync();
            }
        }

        private static string NormalizeEmail(string email)
        {
            return email?.Trim().ToLower();
        }

        #endregion

        #region DTOs

        public class VerifyOtpModel
        {
            public Guid RequestId { get; set; }
            public string Otp { get; set; }
        }

        #endregion

        #region Endpoints

        [HttpPost("generate")]
        [AllowAnonymous]
        public async Task<IActionResult> GenerateOtpEndpoint([FromForm] string emailId)
        {
            if (string.IsNullOrWhiteSpace(emailId))
                return BadRequest("EmailId is required.");

            await CleanupExpiredOtps(); // Auto cleanup before generating

            var normalizedEmail = NormalizeEmail(emailId);
            if (string.IsNullOrEmpty(normalizedEmail))
                return BadRequest("Invalid EmailId.");

            var otpCode = GenerateOtp();

            var entity = new RequestVerification
            {
                Id = Guid.NewGuid(),
                EmailId = normalizedEmail,
                Otp = otpCode,
                CreatedOnUtc = DateTime.UtcNow,
                ExpiryTime = DateTime.UtcNow.AddMinutes(15),
                Status = "Pending"
            };

            _context.RequestVerifications.Add(entity);
            await _context.SaveChangesAsync();

            // Send email to original emailId (keep original casing for user)
            await _messageService.SendOtpEmail(emailId, otpCode);

            return Ok(new
            {
                Message = "OTP generated and sent via email.",
                RequestId = entity.Id
            });
        }

        [HttpPost("verify")]
        [AllowAnonymous]
        public async Task<IActionResult> VerifyOtpEndpoint([FromBody] VerifyOtpModel model)
        {
            if (model == null || model.RequestId == Guid.Empty || string.IsNullOrWhiteSpace(model.Otp))
                return BadRequest("RequestId and Otp are required.");

            await CleanupExpiredOtps(); // Auto cleanup before verifying

            var record = await _context.RequestVerifications
                .FirstOrDefaultAsync(x => x.Id == model.RequestId);

            if (record == null)
                return BadRequest("Invalid RequestId.");

            if (record.ExpiryTime < DateTime.UtcNow)
            {
                _context.RequestVerifications.Remove(record);
                await _context.SaveChangesAsync();
                return BadRequest("OTP expired.");
            }

            if (!string.Equals(record.Otp, model.Otp, StringComparison.Ordinal))
                return BadRequest("Invalid OTP.");

            // OTP verified, remove the record
            _context.RequestVerifications.Remove(record);
            await _context.SaveChangesAsync();

            return Ok(new { Message = "OTP verified successfully." });
        }

        [HttpPost("resend")]
        [AllowAnonymous]
        public async Task<IActionResult> ResendOtp([FromForm] string emailId)
        {
            if (string.IsNullOrWhiteSpace(emailId))
                return BadRequest("EmailId is required.");

            await CleanupExpiredOtps(); // Auto cleanup before resending

            var normalizedEmail = NormalizeEmail(emailId);
            if (string.IsNullOrEmpty(normalizedEmail))
                return BadRequest("Invalid EmailId.");

            // Delete ALL previous records for this email (any status)
            var existingRecords = await _context.RequestVerifications
                .Where(x => x.EmailId == normalizedEmail)
                .ToListAsync();

            if (existingRecords.Any())
            {
                _context.RequestVerifications.RemoveRange(existingRecords);
                await _context.SaveChangesAsync();
            }

            // Create a brand new record with new RequestId + OTP
            var otpCode = GenerateOtp();

            var entity = new RequestVerification
            {
                Id = Guid.NewGuid(),
                EmailId = normalizedEmail,
                Otp = otpCode,
                CreatedOnUtc = DateTime.UtcNow,
                ExpiryTime = DateTime.UtcNow.AddMinutes(10),
                Status = "Pending"
            };

            _context.RequestVerifications.Add(entity);
            await _context.SaveChangesAsync();

            // Send to original emailId (keep user-facing casing)
            await _messageService.SendOtpEmail(emailId, otpCode);

            return Ok(new
            {
                Message = "OTP resent via email.",
                RequestId = entity.Id // New RequestId
            });
        }

        #endregion
    }
}
