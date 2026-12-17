using System.Collections.Generic;
using System.Threading.Tasks;
using Vsky.Models;

namespace Vsky.Services.Messages
{
    public interface IWorkflowMessageService
    {
        System.Threading.Tasks.Task SendWelcomeEmail(ApplicationUser user, string password);

        System.Threading.Tasks.Task SendResetPasswordEmail(ApplicationUser user, string password);

        System.Threading.Tasks.Task SendTwoFactorToken(ApplicationUser user, string code);

        System.Threading.Tasks.Task ContactUsAdminEmail(ContactUs contact, bool IsLive);


        // Volunteer Form
        System.Threading.Tasks.Task VolunteerAckEmail(string fullName, string toEmail);
        System.Threading.Tasks.Task VolunteerAdminEmail(Volunteers model);

        // Service Request
        System.Threading.Tasks.Task RequestServiceAckEmail(string fullName, string toEmail);
        System.Threading.Tasks.Task RequestServiceAdminEmail(ClientIntake model);

        //for sending otp email
        System.Threading.Tasks.Task SendOtpEmail(string toEmail, string otpCode);

        System.Threading.Tasks.Task SendVolunteerCredentialsAsync(string toEmail, string username, string password);
        System.Threading.Tasks.Task SendVolunteerNotApprovedEmail(string fullName, string email);
        System.Threading.Tasks.Task SendVolunteerTerminatedEmail(string fullName, string email);
        System.Threading.Tasks.Task SendVolunteerClientAssignedEmail(string fullName, string email);
    }
}