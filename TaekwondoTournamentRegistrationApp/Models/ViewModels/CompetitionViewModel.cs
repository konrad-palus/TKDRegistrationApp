namespace TKDRegistrationApp.Models.ViewModels
{
    public class CompetitionViewModel
    {
        public int CompetitionId { get; set; }
        public string CompetitionName { get; set; }
        public string CompetitionAddress { get; set; }
        public DateTime CompetitionDate { get; set; }
        public DateTime RegistrationDeadline { get; set; }
        public string Description { get; set; }
        public string CompetitionPosterUrl { get; set; }
        public string CompetitionLocalPosterFile { get; set; }
        public CompetitionType CompetitionType { get; set; }
    }
}