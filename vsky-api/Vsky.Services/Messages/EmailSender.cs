using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using MimeKit;
using MimeKit.Text;
using Vsky.Core.Infrastructure;
using Vsky.Models;

namespace Vsky.Services.Messages
{
    public partial class EmailSender : IEmailSender
    {
        #region Fields

        private readonly IAppFileProvider _fileProvider;
        private readonly ISmtpBuilder _smtpBuilder;

        #endregion

        #region Ctor

        public EmailSender(IAppFileProvider fileProvider, ISmtpBuilder smtpBuilder)
        {
            _fileProvider = fileProvider;
            _smtpBuilder = smtpBuilder;
        }

        #endregion

        #region Utilities

        /// <summary>
        /// Create an file attachment for the specific file path
        /// </summary>
        /// <param name="filePath">Attachment file path</param>
        /// <param name="attachmentFileName">Attachment file name</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains a leaf-node MIME part that contains an attachment.
        /// </returns>
        private async Task<MimePart> CreateMimeAttachmentAsync(string filePath, string attachmentFileName = null)
        {
            if (string.IsNullOrWhiteSpace(filePath))
            {
                throw new ArgumentNullException(nameof(filePath));
            }

            if (string.IsNullOrWhiteSpace(attachmentFileName))
            {
                attachmentFileName = Path.GetFileName(filePath);
            }

            return CreateMimeAttachment(attachmentFileName, await _fileProvider.ReadAllBytesAsync(filePath), _fileProvider.GetCreationTime(filePath),
                _fileProvider.GetLastWriteTime(filePath), _fileProvider.GetLastAccessTime(filePath));
        }

        /// <summary>
        /// Create an file attachment for the binary data
        /// </summary>
        /// <param name="attachmentFileName">Attachment file name</param>
        /// <param name="binaryContent">The array of unsigned bytes from which to create the attachment stream.</param>
        /// <param name="cDate">Creation date and time for the specified file or directory</param>
        /// <param name="mDate">Date and time that the specified file or directory was last written to</param>
        /// <param name="rDate">Date and time that the specified file or directory was last access to.</param>
        /// <returns>A leaf-node MIME part that contains an attachment.</returns>
        private static MimePart CreateMimeAttachment(string attachmentFileName, byte[] binaryContent, DateTime cDate, DateTime mDate, DateTime rDate)
        {
            if (!ContentType.TryParse(MimeTypes.GetMimeType(attachmentFileName), out var mimeContentType))
            {
                mimeContentType = new ContentType("application", "octet-stream");
            }

            return new MimePart(mimeContentType)
            {
                FileName = attachmentFileName,
                Content = new MimeContent(new MemoryStream(binaryContent)),
                ContentDisposition = new ContentDisposition
                {
                    CreationDate = cDate,
                    ModificationDate = mDate,
                    ReadDate = rDate
                },
                ContentTransferEncoding = ContentEncoding.Base64
            };
        }

        #endregion

        #region Methods

        /// <summary>
        /// Sends an email
        /// </summary>
        /// <param name="emailAccount">Email account to use</param>
        /// <param name="subject">Subject</param>
        /// <param name="body">Body</param>
        /// <param name="fromAddress">From address</param>
        /// <param name="fromName">From display name</param>
        /// <param name="toAddress">To address</param>
        /// <param name="toName">To display name</param>
        /// <param name="replyTo">ReplyTo address</param>
        /// <param name="replyToName">ReplyTo display name</param>
        /// <param name="bcc">BCC addresses list</param>
        /// <param name="cc">CC addresses list</param>
        /// <param name="attachmentFilePath">Attachment file path</param>
        /// <param name="attachmentFileName">Attachment file name. If specified, then this file name will be sent to a recipient. Otherwise, "AttachmentFilePath" name will be used.</param>
        /// <param name="attachedDownloadId">Attachment download ID (another attachment)</param>
        /// <param name="headers">Headers</param>
        /// <returns>A task that represents the asynchronous operation</returns>
        public virtual async System.Threading.Tasks.Task SendEmailAsync(EmailAccount emailAccount, string subject, string body,
            string fromAddress, string fromName, string toAddress, string toName,
            string replyTo = null, string replyToName = null,
            IEnumerable<string> bcc = null, IEnumerable<string> cc = null,
            string attachmentFilePath = null, string attachmentFileName = null,
            IDictionary<string, string> headers = null)
        {
            var message = new MimeMessage();

            message.From.Add(new MailboxAddress(fromName, fromAddress));
            message.To.Add(new MailboxAddress(toName, toAddress));

            if (!string.IsNullOrEmpty(replyTo))
            {
                message.ReplyTo.Add(new MailboxAddress(replyToName, replyTo));
            }

            // bcc
            if (bcc != null)
            {
                foreach (var address in bcc.Where(bccValue => !string.IsNullOrWhiteSpace(bccValue)))
                {
                    message.Bcc.Add(new MailboxAddress("", address.Trim()));
                }
            }

            // cc
            if (cc != null)
            {
                foreach (var address in cc.Where(ccValue => !string.IsNullOrWhiteSpace(ccValue)))
                {
                    message.Cc.Add(new MailboxAddress("", address.Trim()));
                }
            }

            // content
            message.Subject = subject;

            // headers
            if (headers != null)
            {
                foreach (var header in headers)
                {
                    message.Headers.Add(header.Key, header.Value);
                }
            }

            string URL = new ConfigurationBuilder().AddJsonFile("appsettings.json").Build().GetSection("AppSettings")["WEB_Domain"];
            string LogoURL = new ConfigurationBuilder().AddJsonFile("appsettings.json").Build().GetSection("AppSettings")["Logo"];
            string Title = new ConfigurationBuilder().AddJsonFile("appsettings.json").Build().GetSection("AppSettings")["SiteName"];
            string WebsiteMail = new ConfigurationBuilder().AddJsonFile("appsettings.json").Build().GetSection("AppSettings")["AppEmail"];
            string PhoneNo = new ConfigurationBuilder().AddJsonFile("appsettings.json").Build().GetSection("AppSettings")["AppPhone"];
            string FullAddress = new ConfigurationBuilder().AddJsonFile("appsettings.json").Build().GetSection("AppSettings")["AppAddress"];
            
            var currentYear = DateTime.Now.Year;
            // Body
            var Header = "<div style='text-align:center;padding:20px;background-color:#c05831;'><img src='" + LogoURL + "' style='max-height: 100px; background-color: white; width: auto; padding: 5px; border-radius: 5px;' /></div>";
            var Body = "<div style='text-align: center;'><p style='color:black;text-align: left; padding: 30px; margin: 0 auto; font-size: 17px;'>" + body + " <br /></p></div>";
            var Footer = "<div style='text-align:center;background-color:#c05831;padding:20px;'>" +
                "<h3 style='margin: 0px; color: white; font-size: 25px;'>" + Title + "</h3>" +
                "<div style='padding: 10px 0;'>" +
                    "<div style='display: inline-block; width: 49%; font-size: 15px;'>" +
                        "<a href='mailto:" + WebsiteMail + "' style='color: #fff; text-decoration: none;'>" + WebsiteMail + "</a>" +
                    "</div>" +
                    "<div style='display: inline-block; width: 49%; font-size: 15px;'>" +
                        "<a href='tel:" + PhoneNo + "' style='color: #fff; text-decoration: none;'>" + PhoneNo + "</a>" +
                    "</div>" +
                "</div>" +
                "<div style='padding: 0 10px 10px;'><p style='margin: 0px; color: white; font-size: 15px;'>" + FullAddress + "</p></div>" +
                "<div style='padding-top: 10px;color: white; font-size: 13px; text-align: center; border-top: 2px solid #fff;'>Copyright ©"+ currentYear + " " + Title + ". Application Designed and Developed by <a href='https://vskysolutions.com' target='_blank' style='color: #fff; font-size: 15px; font-weight: bold; text-decoration: underline;'>VSky Solutions.</a></div>" +
            "</div>";

            var FullEmail = "<div style='margin: 30px 50px; border: 5px solid #191923; border-radius: 10px;'>" + Header + Body + Footer + "</div>";

            var ButtonStyle = "text-decoration: none; background-color: #fff; border: 1px solid #063c59; font-size: 15px; padding: 4px 15px; border-radius: 5px; box-shadow: inset 0px 0px 0px 0px #eee; transition: 0.2s all ease-in-out; display: inline-block; cursor: pointer; color: #c05831; font-weight: 600; margin-top: 10px;";
            FullEmail = FullEmail.Replace("{CustomThemeButton}", ButtonStyle);

            var multipart = new Multipart("mixed")
            {
                new TextPart(TextFormat.Html) { Text = FullEmail }
            };

            // create the file attachment for this e-mail message
            if (!string.IsNullOrEmpty(attachmentFilePath) && _fileProvider.FileExists(attachmentFilePath))
            {
                multipart.Add(await CreateMimeAttachmentAsync(attachmentFilePath, attachmentFileName));
            }

            message.Body = multipart;

            // send email
            using (var smtpClient = await _smtpBuilder.BuildAsync(emailAccount))
            {
                await smtpClient.SendAsync(message);

                await smtpClient.DisconnectAsync(true);
            }
        }

        #endregion
    }
}