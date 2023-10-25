using TKDRegistrationApp.Models.Entities;

namespace TaekwondoTournamentRegistrationApp.Services.Interfaces
{
    public interface ICsvService
    {
        public string SaveRegistrationsToCsvFile(IEnumerable<Registration> registrations, string competitionName);
    }
}
