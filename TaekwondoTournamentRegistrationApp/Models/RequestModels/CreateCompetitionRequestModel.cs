using System.ComponentModel.DataAnnotations;
using System.ComponentModel;

namespace TaekwondoTournamentRegistrationApp.Models.RequestModels
{
    public class CreateCompetitionRequestModel
    {
        [Required]
        [DisplayName("Nazwa zawodów")]
        public string CompetitionName { get; set; } = string.Empty;

        [Required]
        [DisplayName("Adres odbycia się zawodów")]
        [StringLength(150)]
        public string CompetitionPlaceAddress { get; set; } = string.Empty;

        [Required]
        [DisplayName("Opis zawodów")]
        [StringLength(2500)]
        public string Description { get; set; } = string.Empty;

        [Required]
        [DisplayName("Data rozpoczęcia")]
        public DateTime CompetitionDate { get; set; }

        [Required]
        [DisplayName("Rodzaj zawodów")]
        public CompetitionType CompetitionType { get; set; }

        [DisplayName("Link URL do plakatu")]
        public string PosterUrl { get; set; } = string.Empty;

        [DisplayName("Lokalny adres pliku załączonego plakatu")]
        public string PosterLocalFile { get; set; } = string.Empty;

        public IFormFile PosterFile { get; set; }
    }
}
