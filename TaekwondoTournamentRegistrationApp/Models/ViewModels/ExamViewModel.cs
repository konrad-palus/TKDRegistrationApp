namespace TaekwondoTournamentRegistrationApp.Models.ViewModels
{
    public class ExamViewModel
    {
        public int ExamId { get; set; }
        public string ExamName { get; set; }
        public string ExamAddress { get; set; }
        public DateTime ExamDate { get; set; }
        public DateTime RegistrationDeadline { get; set; }
        public string Description { get; set; }
        public string ExamPosterUrl { get; set; }
        public string ExamLocalPosterFile { get; set; }
    }
}
