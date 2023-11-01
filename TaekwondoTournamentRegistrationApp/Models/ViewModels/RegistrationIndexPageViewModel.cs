using TaekwondoTournamentRegistrationApp.Models.ViewModels;

namespace TKDRegistrationApp.Models.ViewModels
{
    public class RegistrationIndexPageViewModel
    {
        public List<CompetitionViewModel> CompetitionViewModels { get; set; }
        public List<ExamViewModel> ExamViewModels { get; set; }
    }
}
