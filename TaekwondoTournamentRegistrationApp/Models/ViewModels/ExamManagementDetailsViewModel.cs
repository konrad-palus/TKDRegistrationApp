using TaekwondoTournamentRegistrationApp.Models.Entities;

namespace TaekwondoTournamentRegistrationApp.Models.ViewModels
{
    public class ExamManagementDetailsViewModel
    {
        public Exam Exam { get; set; }
        public int NumberOfAllRegistrations { get; set; }
        public int NumberOfClubsRegistered { get; set; }

        public ExamManagementDetailsViewModel(Exam exam)
        {
            Exam = exam;
            NumberOfClubsRegistered = exam.Registrations.GroupBy(x => x.ClubName).Count();
            NumberOfAllRegistrations = exam.Registrations.Count();
        }
    }
}
