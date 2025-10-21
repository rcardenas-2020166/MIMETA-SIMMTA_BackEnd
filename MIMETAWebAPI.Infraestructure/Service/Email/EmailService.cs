using MailKit.Security;
using Microsoft.Extensions.Configuration;
using MimeKit;
using MailKit.Net.Smtp;
using MIMETAWebAPI.Application.Utils.Interfaces;

namespace MIMETAWebAPI.Infraestructure.Service.Email
{
    public class EmailService : IEmailService
    {
        private readonly IConfiguration _config;

        public EmailService(IConfiguration config)
        {
            _config = config;
        }

        public async Task SendEmailAsync(string to, string subject, string body)
        {
            var smtpHost = _config["Smtp:host"];
            var smtpPort = int.Parse(_config["Smtp:port"]);
            var smtpUser = _config["Smtp:User"];
            var smtpPass = _config["Smtp:Password"];
            var enableSsl = bool.Parse(_config["Smtp:EnableSsl"] ?? "true");

            var message = new MimeMessage();
            message.From.Add(new MailboxAddress("Sistema SIMMTA", smtpUser));
            message.To.Add(new MailboxAddress("", to));
            message.Subject = subject;

            var builder = new BodyBuilder
            {
                HtmlBody = body
            };
            message.Body = builder.ToMessageBody();

            using var client = new SmtpClient();
            client.ServerCertificateValidationCallback = (sender, certificate, chain, sslPolicyErrors) => true;
            await client.ConnectAsync(smtpHost, smtpPort, SecureSocketOptions.SslOnConnect);
            await client.AuthenticateAsync(smtpUser, smtpPass);
            await client.SendAsync(message);
            await client.DisconnectAsync(true);
        }
    }
}
