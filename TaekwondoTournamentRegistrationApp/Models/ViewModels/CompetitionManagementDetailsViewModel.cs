using TKDRegistrationApp.Models.Entities;

namespace TaekwondoTournamentRegistrationApp.Models.ViewModels
{
    public class CompetitionManagementDetailsViewModel
    {
        public Competition Competition { get; set; }
        public int NumberOfAllRegistrations { get; set; }
        public int NumberOfClubsRegistered { get; set; }

        public CompetitionManagementDetailsViewModel(Competition competition)
        {
            Competition = competition;
            NumberOfClubsRegistered = competition.Registrations.GroupBy(x => x.ClubName).Count();
            NumberOfAllRegistrations = competition.Registrations.Count();
        }
    }
}
