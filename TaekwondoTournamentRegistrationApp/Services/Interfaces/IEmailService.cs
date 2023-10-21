namespace TaekwondoTournamentRegistrationApp.Services.Interfaces
{
    public interface IEmailService
    {
        Task SendEmailAsync(string emailRecipient, string subject, string htmlMessage, string attachment);
    }
}
