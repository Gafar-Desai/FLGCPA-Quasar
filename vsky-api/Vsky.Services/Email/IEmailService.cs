using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Vsky.Services.Email
{
    internal interface IEmailService
    {
        Task SendThankYouEmailAsync(string toEmail, string fullName);
        Task SendAdminNotificationAsync(string toEmail, string summaryText);
        Task SendAsync(string toEmail, string subject, string body, bool isHtml = true);
    }
}
