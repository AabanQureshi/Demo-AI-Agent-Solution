using Demo_AI_Agent.Infrastructure.Services.Interfaces;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using System.ComponentModel;
using System.Text.RegularExpressions;

namespace Demo_AI_Agent.Agents
{
    // Collection of functions that can be exposed to the AI as tools.
    public static class CustomAIFunctionsFactory
    {
        [Description("Sends an email to the specified recipient(s) with the given subject and body.")]
        public static async Task<string> CreateSendEmailFunction(
            [Description("The email addresses of the recipients, comma-separated")] string to,
            [Description("The subject of the email")] string subject,
            [Description("The body of the email")] string body,
            IServiceProvider serviceProvider)
        {
            // Use GetService to avoid throwing if registrations are missing; log and return a friendly message instead.
            var smtpService = serviceProvider.GetService<ISmtpService>();
            var loggerFactory = serviceProvider.GetService<ILoggerFactory>();
            var logger = loggerFactory?.CreateLogger("CustomAIFunctionsFactory");

            if (smtpService == null)
            {
                logger?.LogError("[Error] SmtpService is not registered.");
                return "The SMTP service is not available.";
            }

            if (string.IsNullOrWhiteSpace(to) || string.IsNullOrWhiteSpace(subject) || string.IsNullOrWhiteSpace(body))
            {
                logger?.LogError("[Error] Invalid email parameters: to, subject, or body is empty");
                return "Invalid email parameters. Please provide valid recipient(s), subject, and body.";
            }

            var recipients = to.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
            var results = new List<string>();
            foreach (var recipient in recipients)
            {
                logger?.LogInformation($"[Info] Attempting to send email to {recipient} with subject: {subject}");
                try
                {
                    var success = await smtpService.SendAsync(recipient, subject, body).ConfigureAwait(false);
                    results.Add(success
                        ? $"Email sent to {recipient}, you may check your \"Sent\" tab in your email viewer."
                        : $"Failed to send email to {recipient}. Please try again later.");
                }
                catch (Exception ex)
                {
                    logger?.LogError(ex, $"[Error] Failed to send email to {recipient}");
                    results.Add($"Failed to send email to {recipient}. Error: {ex.Message}");
                }
            }

            return string.Join("\n", results);
        }

        [Description("Use this to Sanitize Content")]
        public static string SanitizeContent(string content)
        {
            if (string.IsNullOrWhiteSpace(content))
                return string.Empty;

            // Remove email addresses
            var emailRegex = new Regex(@"\b[A-Za-z0-9._%+-]+@[A-Za-z0-9.-]+\.[A-Za-z]{2,}\b", RegexOptions.IgnoreCase);
            content = emailRegex.Replace(content, "");

            // Replace sensitive terms with safer alternatives
            var sensitiveTerms = new Dictionary<string, string>
                {
                    { "urgent", "important" },
                    { "hiring", "job opportunity" },
                    { "family", "group" },
                    { "gathering", "event" }
                };
            foreach (var term in sensitiveTerms)
            {
                content = Regex.Replace(content, $"\\b{Regex.Escape(term.Key)}\\b", term.Value, RegexOptions.IgnoreCase);
            }

            // Collapse multiple whitespace characters that may have resulted from removals and trim
            content = Regex.Replace(content, "\\s+", " ").Trim();

            return content;
        }
    }
}