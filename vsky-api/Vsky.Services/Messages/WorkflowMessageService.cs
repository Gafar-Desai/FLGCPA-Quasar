using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Vsky.Data;
using Vsky.Models;

namespace Vsky.Services.Messages
{
    public class WorkflowMessageService : IWorkflowMessageService
    {
        #region Fields

        private readonly ApplicationDbContext _db;
        private readonly IEmailSender _emailSender;
        private readonly IMessageTokenProvider _messageTokenProvider;
        private readonly ITokenizer _tokenizer;
        private readonly string adminEmail = new ConfigurationBuilder().AddJsonFile("appsettings.json").Build().GetSection("AppSettings")["AdminEmail"];
        #endregion

        #region Ctor

        public WorkflowMessageService(ApplicationDbContext db, IEmailSender emailSender, IMessageTokenProvider messageTokenProvider, ITokenizer tokenizer)
        {
            _db = db;
            _emailSender = emailSender;
            _messageTokenProvider = messageTokenProvider;
            _tokenizer = tokenizer;

        }

        #endregion

        #region Utilities

        #endregion

        #region Methods

        public async System.Threading.Tasks.Task SendWelcomeEmail(ApplicationUser user, string password)
        {
            var template = await _db.MessageTemplates.FirstOrDefaultAsync(x => x.Name == MessageTemplateSystemNames.UserWelcomeMessage && x.Active);

            if (template != null)
            {
                // tokens
                var tokens = new List<Token>();

                _messageTokenProvider.AddUserTokens(tokens, user);

                // add password to the token list
                tokens.Add(new Token("User.Password", password));

                // email account
                var emailAccount = await _db.EmailAccounts.FirstOrDefaultAsync(x => x.Id == template.EmailAccountId) ?? await _db.EmailAccounts.FirstOrDefaultAsync();

                // replace subject and body tokens
                var subject = _tokenizer.Replace(template.Subject, tokens, false);
                var body = _tokenizer.Replace(template.Body, tokens, true);

                // send email
                await _emailSender.SendEmailAsync(emailAccount, subject, body, emailAccount.Email, emailAccount.DisplayName, user.Email, null);
            }
        }

        public async System.Threading.Tasks.Task SendResetPasswordEmail(ApplicationUser user, string password)
        {
            var template = await _db.MessageTemplates.FirstOrDefaultAsync(x => x.Name == MessageTemplateSystemNames.UserResetPassword && x.Active);

            if (template != null)
            {
                // tokens
                var tokens = new List<Token>();

                _messageTokenProvider.AddUserTokens(tokens, user);

                // add password to the token list
                tokens.Add(new Token("User.Password", password));

                // email account
                var emailAccount = await _db.EmailAccounts.FirstOrDefaultAsync(x => x.Id == template.EmailAccountId) ?? await _db.EmailAccounts.FirstOrDefaultAsync();

                // replace subject and body tokens
                var subject = _tokenizer.Replace(template.Subject, tokens, false);
                var body = _tokenizer.Replace(template.Body, tokens, true);

                // send email
                await _emailSender.SendEmailAsync(emailAccount, subject, body, emailAccount.Email, emailAccount.DisplayName, user.Email, null);
            }
        }

        public async System.Threading.Tasks.Task SendTwoFactorToken(ApplicationUser user, string code)
        {
            var template = await _db.MessageTemplates.FirstOrDefaultAsync(x => x.Name == MessageTemplateSystemNames.UserTwoFactorToken && x.Active);

            if (template != null)
            {
                // tokens
                var tokens = new List<Token>();

                _messageTokenProvider.AddUserTokens(tokens, user);

                // add code to the token list
                tokens.Add(new Token("User.TwoFactorToken", code));

                // email account
                var emailAccount = await _db.EmailAccounts.FirstOrDefaultAsync(x => x.Id == template.EmailAccountId) ?? await _db.EmailAccounts.FirstOrDefaultAsync();

                // replace subject and body tokens
                var subject = _tokenizer.Replace(template.Subject, tokens, false);
                var body = _tokenizer.Replace(template.Body, tokens, true);

                // send email
                await _emailSender.SendEmailAsync(emailAccount, subject, body, emailAccount.Email, emailAccount.DisplayName, user.Email, null);
            }
        }

        public async System.Threading.Tasks.Task ContactUsAdminEmail(ContactUs contact, bool IsLive)
        {
            var template = await _db.MessageTemplates.FirstOrDefaultAsync(x => x.Name == MessageTemplateSystemNames.ContactUsAdminEmail && x.Active);

            if (template != null)
            {
                // tokens
                var tokens = new List<Token>();

                // add code to the token list
                tokens.Add(new Token("FSContactUs.FullName", contact.FullName));
                tokens.Add(new Token("FSContactUs.EmailAddress", contact.EmailAddress));
                tokens.Add(new Token("FSContactUs.PhoneNo", contact.PhoneNo));
                tokens.Add(new Token("FSContactUs.ProductOfInterest", contact.ProductOfInterest));
                tokens.Add(new Token("FSContactUs.AdditonalComment", contact.AdditonalComment));
                //tokens.Add(new Token("FSContactUs.FSReferenceByMaster.FullName", 
                //    contact.FSReferenceByMaster != null && !string.IsNullOrEmpty(contact.FSReferenceByMaster.FullName) ? contact.FSReferenceByMaster.FullName : "-----"));

                // email account
                var emailAccount = await _db.EmailAccounts.FirstOrDefaultAsync(x => x.Id == template.EmailAccountId) ?? await _db.EmailAccounts.FirstOrDefaultAsync();

                // replace subject and body tokens
                var subject = _tokenizer.Replace(template.Subject, tokens, false);
                var body = _tokenizer.Replace(template.Body, tokens, true);

                await _emailSender.SendEmailAsync(emailAccount, subject, body, emailAccount.Email, emailAccount.DisplayName, IsLive ? "serviceaccount@falconsolutions.us" : "mohit.tambe@vskysolutions.com", null);
            }
        }


        public async System.Threading.Tasks.Task VolunteerAckEmail(string fullName, string toEmail)
        {
            var template = await _db.MessageTemplates.FirstOrDefaultAsync(x => x.Name == MessageTemplateSystemNames.VolunteerAckEmail && x.Active);

            if (template != null)
            {
                // tokens
                var tokens = new List<Token>();
                tokens.Add(new Token("Volunteer.FullName", fullName));
                // email account
                var emailAccount = await _db.EmailAccounts.FirstOrDefaultAsync(x => x.Id == template.EmailAccountId) ?? await _db.EmailAccounts.FirstOrDefaultAsync();

                // replace subject and body tokens
                var subject = _tokenizer.Replace(template.Subject, tokens, false);
                var body = _tokenizer.Replace(template.Body, tokens, true);

                //await _emailSender.SendEmailAsync(emailAccount, subject, body, emailAccount.Email, emailAccount.DisplayName, "manish.dhuri@vskysolutions.com", null);
                await _emailSender.SendEmailAsync(emailAccount, subject, body, emailAccount.Email, emailAccount.DisplayName, toEmail, null);
            }
        }

        public async System.Threading.Tasks.Task VolunteerAdminEmail(Volunteers model)
        {
            var template = await _db.MessageTemplates.FirstOrDefaultAsync(x => x.Name == MessageTemplateSystemNames.VolunteerAdminEmail && x.Active);

            if (template != null)
            {
                var tokens = new List<Token>();
                tokens.Add(new Token("Volunteer.UserName", model.FirstName +" "+ model.LastName));
                tokens.Add(new Token("Volunteer.Email", model.Email));
                tokens.Add(new Token("Volunteer.Phone", model.Phone));
                tokens.Add(new Token("Volunteer.Address", model.FullAddress));
                // email account
                var emailAccount = await _db.EmailAccounts.FirstOrDefaultAsync(x => x.Id == template.EmailAccountId) ?? await _db.EmailAccounts.FirstOrDefaultAsync();

                // replace subject and body tokens
                var subject = _tokenizer.Replace(template.Subject, tokens, false);
                var body = _tokenizer.Replace(template.Body, tokens, true);

                await _emailSender.SendEmailAsync(emailAccount, subject, body, emailAccount.Email, emailAccount.DisplayName, adminEmail, null);
                //await _emailSender.SendEmailAsync(emailAccount, subject, body, emailAccount.Email, emailAccount.DisplayName, toEmail, null);
            }
        }


        // Service Request
        public async System.Threading.Tasks.Task RequestServiceAckEmail(string fullName, string toEmail)
        {
            var template = await _db.MessageTemplates.FirstOrDefaultAsync(x => x.Name == MessageTemplateSystemNames.RequestServiceAckEmail && x.Active);

            if (template != null)
            {
                // tokens
                var tokens = new List<Token>();
                tokens.Add(new Token("RequestService.FullName", fullName));
                // email account
                var emailAccount = await _db.EmailAccounts.FirstOrDefaultAsync(x => x.Id == template.EmailAccountId) ?? await _db.EmailAccounts.FirstOrDefaultAsync();

                // replace subject and body tokens
                var subject = _tokenizer.Replace(template.Subject, tokens, false);
                var body = _tokenizer.Replace(template.Body, tokens, true);

                //await _emailSender.SendEmailAsync(emailAccount, subject, body, emailAccount.Email, emailAccount.DisplayName, "manish.dhuri@vskysolutions.com", null);
                await _emailSender.SendEmailAsync(emailAccount, subject, body, emailAccount.Email, emailAccount.DisplayName, toEmail, null);
            }
        }

        public async System.Threading.Tasks.Task RequestServiceAdminEmail(ClientIntake model)
        {
            var template = await _db.MessageTemplates.FirstOrDefaultAsync(x => x.Name == MessageTemplateSystemNames.RequestServiceAdminEmail && x.Active);

            if (template != null)
            {
                // tokens
                var tokens = new List<Token>();
                tokens.Add(new Token("RequestService.UserName", model.FirstName + " " + model.LastName));
                tokens.Add(new Token("RequestService.Email", model.EmailAddress));
                tokens.Add(new Token("RequestService.Phone", model.PhoneNumber));
                tokens.Add(new Token("RequestService.Address", model.Address));
                tokens.Add(
                            new Token(
                                "RequestService.DOB",
                                model.DateOfBirth.Value.ToString("yyyy")  
                            )
                        );

                // email account
                var emailAccount = await _db.EmailAccounts.FirstOrDefaultAsync(x => x.Id == template.EmailAccountId) ?? await _db.EmailAccounts.FirstOrDefaultAsync();

                // replace subject and body tokens
                var subject = _tokenizer.Replace(template.Subject, tokens, false);
                var body = _tokenizer.Replace(template.Body, tokens, true);

                await _emailSender.SendEmailAsync(emailAccount, subject, body, emailAccount.Email, emailAccount.DisplayName, adminEmail, null);
                //await _emailSender.SendEmailAsync(emailAccount, subject, body, emailAccount.Email, emailAccount.DisplayName, toEmail, null);
            }
        }


        public async System.Threading.Tasks.Task SendOtpEmail(string toEmail, string otpCode)
        {
            var template = await _db.MessageTemplates.FirstOrDefaultAsync(x => x.Name == "OtpVerificationEmail" && x.Active);

            if (template != null)
            {
                var tokens = new List<Token>();
                tokens.Add(new Token("OTP.Code", otpCode));

                var emailAccount = await _db.EmailAccounts
                    .FirstOrDefaultAsync(x => x.Id == template.EmailAccountId)
                        ?? await _db.EmailAccounts.FirstOrDefaultAsync();

                var subject = _tokenizer.Replace(template.Subject, tokens, false);
                var body = _tokenizer.Replace(template.Body, tokens, true);

                await _emailSender.SendEmailAsync(
                    emailAccount,
                    subject,
                    body,
                    emailAccount.Email,
                    emailAccount.DisplayName,
                    toEmail,
                    null
                );
            }
        }

        public async System.Threading.Tasks.Task SendVolunteerCredentialsAsync(string toEmail, string username, string password)
        {
            var template = await _db.MessageTemplates
                .FirstOrDefaultAsync(x => x.Name == "VolunteerCredentialsEmail" && x.Active);

            if (template != null)
            {
                var tokens = new List<Token>();

                tokens.Add(new Token("Volunteer.UserName", username));
                tokens.Add(new Token("Volunteer.Password", password));

                var emailAccount =
                    await _db.EmailAccounts.FirstOrDefaultAsync(x => x.Id == template.EmailAccountId)
                    ?? await _db.EmailAccounts.FirstOrDefaultAsync();

                var subject = _tokenizer.Replace(template.Subject, tokens, false);
                var body = _tokenizer.Replace(template.Body, tokens, true);

                await _emailSender.SendEmailAsync(
                    emailAccount,
                    subject,
                    body,
                    emailAccount.Email,
                    emailAccount.DisplayName,
                    toEmail,
                    null
                );
            }
            return;
        }

        public async System.Threading.Tasks.Task SendVolunteerNotApprovedEmail(string fullName, string toEmail)
        {
            var template = await _db.MessageTemplates
                .FirstOrDefaultAsync(x => x.Name == "VolunteerNotApprovedEmail" && x.Active);

            if (template != null)
            {
                var tokens = new List<Token>();
                tokens.Add(new Token("Volunteer.FullName", fullName));

                var emailAccount =
                    await _db.EmailAccounts.FirstOrDefaultAsync(x => x.Id == template.EmailAccountId)
                    ?? await _db.EmailAccounts.FirstOrDefaultAsync();

                var subject = _tokenizer.Replace(template.Subject, tokens, false);
                var body = _tokenizer.Replace(template.Body, tokens, true);

                await _emailSender.SendEmailAsync(
                    emailAccount,
                    subject,
                    body,
                    emailAccount.Email,
                    emailAccount.DisplayName,
                    toEmail,
                    null
                );
            }

            return;
        }

        public async System.Threading.Tasks.Task SendVolunteerTerminatedEmail(string fullName, string toEmail)
        {
            var template = await _db.MessageTemplates
                .FirstOrDefaultAsync(x => x.Name == "VolunteerTerminatedEmail" && x.Active);

            if (template != null)
            {
                // tokens
                var tokens = new List<Token>();

                tokens.Add(new Token("Volunteer.FullName", fullName));

                // email account
                var emailAccount = await _db.EmailAccounts
                    .FirstOrDefaultAsync(x => x.Id == template.EmailAccountId)
                        ?? await _db.EmailAccounts.FirstOrDefaultAsync();

                // replace subject and body tokens
                var subject = _tokenizer.Replace(template.Subject, tokens, false);
                var body = _tokenizer.Replace(template.Body, tokens, true);

                // send email
                await _emailSender.SendEmailAsync(
                    emailAccount,
                    subject,
                    body,
                    emailAccount.Email,
                    emailAccount.DisplayName,
                    toEmail,
                    null
                );
            }

            return;
        }

        public async System.Threading.Tasks.Task SendVolunteerClientAssignedEmail(string fullName, string toEmail)
        {
            var template = await _db.MessageTemplates
                .FirstOrDefaultAsync(x => x.Name == "VolunteerClientAssignedEmail" && x.Active);

            if (template != null)
            {
                // tokens
                var tokens = new List<Token>();

                tokens.Add(new Token("Volunteer.FullName", fullName));

                // email account
                var emailAccount = await _db.EmailAccounts
                    .FirstOrDefaultAsync(x => x.Id == template.EmailAccountId)
                        ?? await _db.EmailAccounts.FirstOrDefaultAsync();

                // replace subject and body tokens
                var subject = _tokenizer.Replace(template.Subject, tokens, false);
                var body = _tokenizer.Replace(template.Body, tokens, true);

                // send email
                await _emailSender.SendEmailAsync(
                    emailAccount,
                    subject,
                    body,
                    emailAccount.Email,
                    emailAccount.DisplayName,
                    toEmail,
                    null
                );
            }

            return;
        }


        #endregion
    }
}