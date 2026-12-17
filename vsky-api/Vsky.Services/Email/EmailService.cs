using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using Vsky.Services.Email;

namespace Vsky.Services.Email
{
    public sealed class EmailService : IEmailService
    {
        private readonly IConfiguration _config;
        private readonly string _host;
        private readonly int _port;
        private readonly string _user;
        private readonly string _pass;
        private readonly string _from;
        private readonly bool _ssl;

        public EmailService(IConfiguration config)
        {
            _config = config;
            _host = _config["Smtp:Host"] ?? "";
            _port = int.TryParse(_config["Smtp:Port"], out var p) ? p : 587;
            _user = _config["Smtp:Username"] ?? "";
            _pass = _config["Smtp:Password"] ?? "";
            _from = _config["Smtp:From"] ?? _user;
            _ssl = bool.TryParse(_config["Smtp:EnableSsl"], out var s) && s;
        }

        public Task SendThankYouEmailAsync(string toEmail, string fullName)
        {
            var subject = "Thank you for registering";
            var body = $@"
                <p>Hi {fullName},</p>
                <p>Thanks for registering. Your request has been received.</p>
                <p>— Team</p>";
            return SendAsync(toEmail, subject, body, isHtml: true);
        }

        public Task SendAdminNotificationAsync(string toEmail, string summaryText)
        {
            var subject = "New registration received";
            var body = $"<p>New user details:</p><pre>{System.Net.WebUtility.HtmlEncode(summaryText)}</pre>";
            return SendAsync(toEmail, subject, body, isHtml: true);
        }

        public async Task SendAsync(string toEmail, string subject, string body, bool isHtml = true)
        {
            using var client = new SmtpClient(_host, _port)
            {
                EnableSsl = _ssl,
                UseDefaultCredentials = false,
                Credentials = new NetworkCredential(_user, _pass),
                DeliveryMethod = SmtpDeliveryMethod.Network
            };

            using var msg = new MailMessage
            {
                From = new MailAddress(_from),
                Subject = subject,
                Body = body,
                IsBodyHtml = isHtml
            };
            msg.To.Add(new MailAddress(toEmail));

            await client.SendMailAsync(msg);
        }
    }
}
