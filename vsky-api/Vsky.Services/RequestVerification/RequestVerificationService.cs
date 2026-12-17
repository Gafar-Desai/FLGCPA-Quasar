using System;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vsky.Data;
using Vsky.Models;

namespace Vsky.Services.Requests
{
    public class RequestVerificationService : IRequestVerificationService
    {
        private readonly ApplicationDbContext _context;

        public RequestVerificationService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<(Guid requestId, string plainOtp)> GenerateOtpAsync(string emailId)
        {
            var otpCode = new Random().Next(100000, 999999).ToString();

            using var sha = SHA256.Create();
            var otpHash = Convert.ToBase64String(
                sha.ComputeHash(Encoding.UTF8.GetBytes(otpCode)));

            var entity = new RequestVerification
            {
                Id = Guid.NewGuid(),
                EmailId = emailId,
                Otp = otpHash,
                CreatedOnUtc = DateTime.UtcNow,
                ExpiryTime = DateTime.UtcNow.AddMinutes(10),
                Status = "Pending"
            };

            _context.Set<RequestVerification>().Add(entity);
            await _context.SaveChangesAsync();

            return (entity.Id, otpCode);
        }

        public async Task<bool> VerifyOtpAsync(Guid requestId, string otp)
        {
            var record = await _context.Set<RequestVerification>()
                .FirstOrDefaultAsync(x => x.Id == requestId);

            if (record == null || record.ExpiryTime < DateTime.UtcNow)
                return false;

            using var sha = SHA256.Create();
            var hash = Convert.ToBase64String(
                sha.ComputeHash(Encoding.UTF8.GetBytes(otp)));

            if (!string.Equals(record.Otp, hash, StringComparison.Ordinal))
                return false;

            record.Status = "Verified";
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
