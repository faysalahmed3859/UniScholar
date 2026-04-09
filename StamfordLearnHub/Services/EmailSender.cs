using Microsoft.Extensions.Options;
using StamfordLearnHub.Models;
using System;
using System.Net;
using System.Net.Mail;
using System.Threading.Tasks;
namespace StamfordLearnHub.Services
{
    public interface IEmailSender
    {
        Task SendEmailAsync(string toEmail, string subject, string message);
    }

    public class EmailSender : IEmailSender
    {
        private readonly EmailSettings _emailSettings;

        public EmailSender(IOptions<EmailSettings> emailSettings)
        {
            _emailSettings = emailSettings.Value;
        }

        public async Task SendEmailAsync(string toEmail, string subject, string message)
        {
            if (string.IsNullOrWhiteSpace(toEmail))
                throw new ArgumentException("Email address cannot be empty.", nameof(toEmail));

            if (!IsValidEmail(toEmail))
                throw new ArgumentException("Invalid email address format.", nameof(toEmail));

            if (string.IsNullOrWhiteSpace(_emailSettings.SenderEmail))
                throw new InvalidOperationException("Sender email is not configured.");

            if (!IsValidEmail(_emailSettings.SenderEmail))
                throw new InvalidOperationException("Sender email is invalid.");

            var mail = new MailMessage()
            {
                From = new MailAddress(_emailSettings.SenderEmail, _emailSettings.SenderName),
                Subject = subject,
                Body = message,
                IsBodyHtml = true,
            };

            mail.To.Add(new MailAddress(toEmail));

            using var smtp = new SmtpClient(_emailSettings.SmtpServer, _emailSettings.Port)
            {
                Credentials = new NetworkCredential(_emailSettings.Username, _emailSettings.Password),
                EnableSsl = true,
            };

            await smtp.SendMailAsync(mail);
        }

        private bool IsValidEmail(string email)
        {
            try
            {
                var addr = new MailAddress(email);
                return true;
            }
            catch
            {
                return false;
            }
        }

    }
}