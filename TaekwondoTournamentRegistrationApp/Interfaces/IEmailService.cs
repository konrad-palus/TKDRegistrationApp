namespace TKDRegistrationApp.Interfaces
{
    public interface IEmailService
    {
        Task SendEmailAsync(string emailRecipient, string subject, string htmlMessage, string? attachment);
    }
}
