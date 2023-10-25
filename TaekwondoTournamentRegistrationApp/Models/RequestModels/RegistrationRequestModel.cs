using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace TKDRegistrationApp.Models.RequestModels
{
    public class RegistrationRequestModel
    {
        [Required]
        public int CompetitionId { get; set; }
        [Required]
        public int CategoryId { get; set; }
        [Required]
        [DisplayName("Imię")]
        public string FirstName { get; set; } = string.Empty;
        [Required]
        [DisplayName("Płeć")]
        public string Gender { get; set; } = string.Empty;
        [Required]
        [DisplayName("Nazwisko")]
        public string LastName { get; set; } = string.Empty;
        [Required]
        [DataType(DataType.EmailAddress)]
        public string Email { get; set; } = string.Empty;

        [Required]
        [DisplayName("Waga(kg)")]
        public string Weight { get; set; }
        [Required]
        [DisplayName("Wzrost(cm)")]
        public string Height { get; set; }

        [Required]
        [DisplayName("Wiek")]
        public string Age { get; set; }
        [Required]
        [DisplayName("Nazwa Klubu")]
        public string ClubName { get; set; } = string.Empty;
        [Required]
        [DisplayName("Kategorie")]
        public List<string> Categories { get; set; }
        [Required]
        [DisplayName("Kategoria wiekowa")]
        public string AgeCategory { get; set; }
        [Required]
        public bool RodoAccepted { get; set; }

    }
}
