using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace TKDRegistrationApp.Models.Entities
{
    public class Competition
    {
        [Key]
        public int Id { get; set; }
        [Required]
        [DisplayName("Nazwa zawodów")]
        public string CompetitionName { get; set; } = string.Empty;

        [Required]
        [DisplayName("Typ zawodów")]
        public CompetitionType CompetitionType { get; set; }
        [Required]
        [DisplayName("Adres odbycia się zawodów")]
        [StringLength(150)]
        public string CompetitionPlaceAddress { get; set; }

        [Required]
        [DisplayName("Opis zawodów")]
        [StringLength(6500)]
        public string Description { get; set; }

        [Required]
        [DisplayName("Data rozpoczęcia")]
        public DateTime CompetitionDate { get; set; }

        [Required]
        [DisplayName("Ostateczny Termin zapisów")]
        public DateTime RegistrationDeadline { get; set; }

        [DisplayName("Link URL do plakatu")]
        public string PosterUrl { get; set; } = string.Empty;
        [DisplayName("Lokalny adres pliku załączonego plakatu")]
        public string PosterLocalFile { get; set; } = string.Empty;    
        public ICollection<CompetitionRegistration> Registrations { get; set; } = new List<CompetitionRegistration>();
        public ICollection<Category> Categories { get; set; } = new List<Category>();
    }
}
