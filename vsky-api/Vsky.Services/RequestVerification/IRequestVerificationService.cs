using System;
using System.Threading.Tasks;
using Vsky.Models;

namespace Vsky.Services.Requests
{
    public interface IRequestVerificationService
    {
        Task<(Guid requestId, string plainOtp)> GenerateOtpAsync(string emailId);
        Task<bool> VerifyOtpAsync(Guid requestId, string otp);
    }
}
