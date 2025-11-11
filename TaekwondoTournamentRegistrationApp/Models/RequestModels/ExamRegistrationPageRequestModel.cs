using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace TaekwondoTournamentRegistrationApp.Models.RequestModels
{
    public class ExamRegistrationPageRequestModel : ExamRegistrationSecondPageRequestModel
    {
        public ExamRegistrationPageRequestModel() { }

        public ExamRegistrationPageRequestModel(ExamRegistrationSecondPageRequestModel model)
        {
            FirstName = model.FirstName;
            LastName = model.LastName;
            Email = model.Email;
            ClubName = model.ClubName;
            Age = model.Age;
            ExamId = model.ExamId;
            ExamDate = model.ExamDate;
            ExamName = model.ExamName;
            RegistrationDeadline = model.RegistrationDeadline;
            ExamPlaceAddress = model.ExamPlaceAddress;
            RodoAccepted = model.RodoAccepted;
            PosterUrl = model.PosterUrl;
            PosterLocalFile = model.PosterLocalFile;
            CurrentBeltLevel = model.CurrentBeltLevel;
        }

        [Required(ErrorMessage = "Pole Stopień Egzaminu musi być wypełnione.")]
        [DisplayName("Stopień egzaminu")]
        public string TargetedBeltLevel { get; set; } = string.Empty;
        public List<SelectListItem> TargetedBeltLevelSelectList { get; set; }
    }
}
