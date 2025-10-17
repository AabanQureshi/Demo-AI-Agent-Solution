using Demo_AI_Agent.Infrastructure.Services.Interfaces;
using Demo_AI_Agent.Models;
using Microsoft.Extensions.Logging;
using System;
using System.Net;
using System.Net.Mail;
using System.Threading.Tasks;

namespace Demo_AI_Agent.Infrastructure.Services.Implementations
{
    public class SmtpService : ISmtpService
    {
        private readonly MailSettings _settings;
        private readonly ILogger<SmtpService> _logger;

        public SmtpService(MailSettings settings, ILogger<SmtpService> logger)
        {
            _settings = settings;
            _logger = logger;
        }

        public async Task<bool> SendAsync(string to, string subject, string body)
        {
            try
            {
                _logger.LogInformation($"[Info] Configuring SmtpClient: Host={_settings.Host}, Port={_settings.Port}, EnableSsl=true");
                using var client = new SmtpClient(_settings.Host, _settings.Port)
                {
                    Credentials = new NetworkCredential(_settings.Username, _settings.Password),
                    EnableSsl = true,
                    DeliveryMethod = SmtpDeliveryMethod.Network,
                    UseDefaultCredentials = false
                };
                var mail = new MailMessage
                {
                    From = new MailAddress(_settings.From),
                    Subject = subject,
                    Body = body,
                    IsBodyHtml = false
                };
                mail.To.Add(to);
                await client.SendMailAsync(mail);
                _logger.LogInformation($"[Info] Email sent successfully to {to}");
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError($"[Error] Failed to send email to {to}: {ex.Message}, StackTrace: {ex.StackTrace}");
                return false;
            }
        }
    }
}