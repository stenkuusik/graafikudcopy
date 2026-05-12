using System.Net;
using System.Net.Mail;
using Graafikud.Api.Interfaces;

namespace Graafikud.Api.Services
{
    public class SmtpEmailSender : IEmailSender
    {
        private readonly IConfiguration _configuration;
        private readonly ILogger<SmtpEmailSender> _logger;

        public SmtpEmailSender(IConfiguration configuration, ILogger<SmtpEmailSender> logger)
        {
            _configuration = configuration;
            _logger = logger;
        }

        public async Task SendAsync(string toEmail, string subject, string body, bool isHtml = false, CancellationToken cancellationToken = default)
        {
            var host = _configuration["Authentication:Email:SmtpHost"];
            if (string.IsNullOrWhiteSpace(host))
            {
                throw new InvalidOperationException("Authentication:Email:SmtpHost is not configured.");
            }

            var port = int.TryParse(_configuration["Authentication:Email:SmtpPort"], out var parsedPort)
                ? parsedPort
                : 587;
            var useSsl = bool.TryParse(_configuration["Authentication:Email:UseSsl"], out var parsedSsl)
                ? parsedSsl
                : true;

            var username = _configuration["Authentication:Email:Username"];
            var password = _configuration["Authentication:Email:Password"];
            var fromAddress = _configuration["Authentication:Email:FromAddress"] ?? username ?? "noreply@example.com";
            var fromName = _configuration["Authentication:Email:FromName"] ?? "Graafikud";

            using var message = new MailMessage
            {
                From = new MailAddress(fromAddress, fromName),
                Subject = subject,
                Body = body,
                IsBodyHtml = isHtml
            };
            message.To.Add(toEmail);

            using var client = new SmtpClient(host, port)
            {
                EnableSsl = useSsl,
                DeliveryMethod = SmtpDeliveryMethod.Network
            };

            if (!string.IsNullOrWhiteSpace(username))
            {
                client.Credentials = new NetworkCredential(username, password);
            }

            await client.SendMailAsync(message, cancellationToken);
        }
    }
}
