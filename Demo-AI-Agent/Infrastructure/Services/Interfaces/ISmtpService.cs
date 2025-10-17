namespace Demo_AI_Agent.Infrastructure.Services.Interfaces
{
    public interface ISmtpService
    {
        Task<bool> SendAsync(string to, string subject, string body);
    }
}