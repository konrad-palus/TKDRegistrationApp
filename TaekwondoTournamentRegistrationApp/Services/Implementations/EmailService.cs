using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.IdentityModel.Tokens;
using MimeKit;
using TaekwondoTournamentRegistrationApp.Services.Interfaces;

namespace TaekwondoTournamentRegistrationApp.Services.Implementations
{
    public class EmailService : IEmailService, IEmailSender
    {
        private readonly IConfiguration _configuration;
        public EmailService(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public async Task SendEmailAsync(string emailRecipient, string subject, string htmlMessage, string attachmentFilePath)
        {
            var message = new MimeMessage();

            message.From.Add(new MailboxAddress(_configuration["Email:AppName"], _configuration["Email:From"]));
            message.To.Add(MailboxAddress.Parse(emailRecipient));
            message.Subject = subject;
            var builder = new BodyBuilder
            {
                HtmlBody = htmlMessage
            };

            if (!attachmentFilePath.IsNullOrEmpty())
            {
                builder.Attachments.Add(attachmentFilePath).ContentId = $"Lista Zawodników {DateTime.Now.ToShortDateString()}.csv";
            }
            message.Body = builder.ToMessageBody();

            using var smtpClient = new SmtpClient();
            try
            {
                await smtpClient.ConnectAsync(_configuration["Email:SmtpHost"], int.Parse(_configuration["Email:SmtpPort"]!), SecureSocketOptions.StartTls);
                await smtpClient.AuthenticateAsync(_configuration["Email:From"], _configuration["Email:Password"]);
                await smtpClient.SendAsync(message);
                await smtpClient.DisconnectAsync(true, default);
            }
            catch (Exception ex)
            {
                Console.Write(ex.ToString());
            }
        }

        public async Task SendEmailAsync(List<string> emailRecipients, string subject, string htmlMessage)
        {
            var message = new MimeMessage();

            message.From.Add(new MailboxAddress(_configuration["Email:AppName"], _configuration["Email:From"]));
            message.To.AddRange(emailRecipients.ConvertAll(x => MailboxAddress.Parse(x)));
            message.Subject = subject;
            var builder = new BodyBuilder
            {
                HtmlBody = htmlMessage
            };
            message.Body = builder.ToMessageBody();

            using var smtpClient = new SmtpClient();
            try
            {
                await smtpClient.ConnectAsync(_configuration["Email:SmtpHost"], int.Parse(_configuration["Email:SmtpPort"]!), SecureSocketOptions.StartTls);
                await smtpClient.AuthenticateAsync(_configuration["Email:From"], _configuration["Email:Password"]);
                await smtpClient.SendAsync(message);
                await smtpClient.DisconnectAsync(true, default);

            }
            catch (Exception ex)
            {
                Console.Write(ex.ToString());
            }
        }

        public async Task SendEmailAsync(string email, string subject, string htmlMessage)
        {
            var message = new MimeMessage();

            message.From.Add(new MailboxAddress(_configuration["Email:AppName"], _configuration["Email:From"]));
            message.To.Add(MailboxAddress.Parse(email));
            message.Subject = subject;
            var builder = new BodyBuilder
            {
                HtmlBody = htmlMessage
            };
            message.Body = builder.ToMessageBody();

            using var smtpClient = new SmtpClient();
            try
            {
                await smtpClient.ConnectAsync(_configuration["Email:SmtpHost"], int.Parse(_configuration["Email:SmtpPort"]!), SecureSocketOptions.StartTls);
                await smtpClient.AuthenticateAsync(_configuration["Email:From"], _configuration["Email:Password"]);
                await smtpClient.SendAsync(message);
                await smtpClient.DisconnectAsync(true, default);

            }
            catch (Exception ex)
            {
                Console.Write(ex.ToString());
            }
        }
    }
}
