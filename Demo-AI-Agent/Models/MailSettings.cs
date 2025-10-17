namespace Demo_AI_Agent.Models
{
    public class MailSettings
    {
        public string Host { get; set; } = "smtp.gmail.com";
        public int Port { get; set; } = 587;
        public string Username { get; set; } = "no-reply";
        public string Password { get; set; } = "lveceqdkmrxjgcrz";
        public bool UseSsl { get; set; } = false;
        public string From { get; set; } = "team.stride.management@gmail.com";
    }
}

