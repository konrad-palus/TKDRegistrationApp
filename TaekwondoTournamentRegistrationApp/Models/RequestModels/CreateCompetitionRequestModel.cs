using System.ComponentModel.DataAnnotations;
using System.ComponentModel;

namespace TaekwondoTournamentRegistrationApp.Models.RequestModels
{
    public class CreateCompetitionRequestModel
    {
        [Required(ErrorMessage ="Pole Nazwa Zawodów musi być wypełnione")]
        [DisplayName("Nazwa zawodów")]
        public string CompetitionName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Pole Adres musi być wypełnione")]
        [DisplayName("Adres odbycia się zawodów")]
        [StringLength(150, ErrorMessage = "Treść Nazwy zawodów nie może przekroczyć 150 znaków")]
        public string CompetitionPlaceAddress { get; set; } = string.Empty;

        [Required(ErrorMessage = "Pole Opis musi być wypełnione")]
        [DisplayName("Opis zawodów")]
        [StringLength(6500, ErrorMessage = "Treść Opisu zawodów nie może przekroczyć 6500 znaków")]
        public string Description { get; set; } = string.Empty;

        [Required(ErrorMessage = "Pole Data Rozpoczęcia musi być wypełnione")]
        [DisplayName("Data rozpoczęcia")]
        public DateTime CompetitionDate { get; set; }

        [Required(ErrorMessage = "Pole Termin Zapisów musi być wypełnione")]
        [DisplayName("Ostateczny termin zapisów")]
        public DateTime RegistrationDeadline { get; set; }

        [Required]
        [DisplayName("Rodzaj zawodów")]
        public CompetitionType CompetitionType { get; set; }

        [DisplayName("Link URL do plakatu")]
        public string PosterUrl { get; set; } = string.Empty;

        [DisplayName("Lokalny plik plakatu zawodów")]
        public string PosterLocalFile { get; set; } = string.Empty;

        public IFormFile PosterFile { get; set; }
    }
}
