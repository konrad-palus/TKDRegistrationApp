using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using TaekwondoTournamentRegistrationApp.Models.RequestModels;

namespace TKDRegistrationApp.Models.RequestModels
{
    public class RegistrationRequestModel : RegistrationFirstPageRequestModel
    {
        [Required(ErrorMessage = "Musi być wybrana przynajmniej jedna Kategoria.")]
        [DisplayName("Kategorie")]
        [MinLength(1, ErrorMessage = "Musi być wybrana przynajmniej jedna Kategoria.")]
        public List<string> Categories { get; set; } = new List<string>();

        [DisplayName("Kategoria wagowa")]
        public string WeightCategory { get; set; } = "Niewymagane";
        [DisplayName("Kategoria wzrostowa")]
        public string HeightCategory { get; set; } = "Niewymagane";

        public SelectList HeightCategoriesSelectList { get; set; }

        public SelectList WeightCategoriesSelectList { get; set; }

        public RegistrationRequestModel() { }
      
        public RegistrationRequestModel(RegistrationFirstPageRequestModel registrationFirstPageRequestModel)
        {
            CompetitionName = registrationFirstPageRequestModel.CompetitionName;
            CompetitionDate = registrationFirstPageRequestModel.CompetitionDate;
            RegistrationDeadline = registrationFirstPageRequestModel.RegistrationDeadline;
            CompetitionType = registrationFirstPageRequestModel.CompetitionType;
            PosterUrl = registrationFirstPageRequestModel.PosterUrl;
            PosterLocalFile = registrationFirstPageRequestModel.PosterLocalFile;
            ClubName = registrationFirstPageRequestModel.ClubName;
            CompetitionId = registrationFirstPageRequestModel.CompetitionId;
            Email = registrationFirstPageRequestModel.Email;
            FirstName = registrationFirstPageRequestModel.FirstName;
            LastName = registrationFirstPageRequestModel.LastName;
            Weight = registrationFirstPageRequestModel.Weight;
            Height = registrationFirstPageRequestModel.Height;
            AgeCategory = registrationFirstPageRequestModel.AgeCategory;
            Age = registrationFirstPageRequestModel.Age;
            Gender = registrationFirstPageRequestModel.Gender;
            RodoAccepted = registrationFirstPageRequestModel.RodoAccepted;
            FightType = registrationFirstPageRequestModel.FightType;
        }
    }
}
