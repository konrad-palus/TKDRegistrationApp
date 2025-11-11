using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace TaekwondoTournamentRegistrationApp.Models.RequestModels
{
    public class ExamRegistrationSecondPageRequestModel : ExamRegistrationFirstPageRequestModel
    {
        public ExamRegistrationSecondPageRequestModel() { }

        public ExamRegistrationSecondPageRequestModel(ExamRegistrationFirstPageRequestModel model)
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
        }

        public SelectList BeltLevelsSelectList { get; set; } = new SelectList(Array.Empty<string>());

        [Required(ErrorMessage = "Pole Obecny Stopień musi być wypełnione.")]
        [DisplayName("Obecny Stopień")]
        public string CurrentBeltLevel { get; set; } = string.Empty;
    }
}
