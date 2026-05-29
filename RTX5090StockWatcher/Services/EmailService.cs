using MailKit.Net.Smtp;
using MimeKit;
using RTX5090StockWatcher.Models;

namespace RTX5090StockWatcher.Services
{
    public class EmailService
    {
        private readonly EmailOptions _options;

        public EmailService(EmailOptions options)
        {
            _options = options;
        }

        public async Task SendAsync(string subject, string body)
        {
            var message = new MimeMessage();

            message.From.Add(MailboxAddress.Parse(_options.SenderEmail));

            message.To.Add(MailboxAddress.Parse(_options.ReceiverEmail));

            message.Subject = subject;

            message.Body = new TextPart("plain")
            {
                Text = body
            };

            using var smtp = new SmtpClient();

            var appPassword = Environment.GetEnvironmentVariable("GMAIL_APP_PASSWORD") ?? throw new InvalidOperationException("GMAIL_APP_PASSWORD not configured");

            await smtp.ConnectAsync("smtp.gmail.com", 587, MailKit.Security.SecureSocketOptions.StartTls);

            await smtp.AuthenticateAsync(_options.SenderEmail, appPassword);

            await smtp.SendAsync(message);

            await smtp.DisconnectAsync(true);
        }
    }
}
