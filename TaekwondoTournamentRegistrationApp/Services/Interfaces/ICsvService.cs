using TaekwondoTournamentRegistrationApp.Models.Entities;
using TKDRegistrationApp.Models.Entities;

namespace TaekwondoTournamentRegistrationApp.Services.Interfaces
{
    public interface ICsvService
    {
        public string SaveCompetitionRegistrationsToCsvFile(IEnumerable<CompetitionRegistration> registrations, string competitionName);
        public string SaveExamRegistrationsToCsvFile(IEnumerable<ExamRegistration> registrations, string examName);
    }
}
