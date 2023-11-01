using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace TKDRegistrationApp.Models.RequestModels
{
    public class RegistrationRequestModel
    {

        [Required]
        public int CategoryId { get; set; }
        [Required(ErrorMessage = "Pole Imię musi być wypełnione.")]
        [DisplayName("Imię")]

        public string FirstName { get; set; } = string.Empty;
        [Required(ErrorMessage = "Pole płeć musi być wypełnione.")]
        [DisplayName("Płeć")]
        public string Gender { get; set; } = string.Empty;

        [Required(ErrorMessage = "Pole Nazwisko musi być wypełnione.")]
        [DisplayName("Nazwisko")]
        public string LastName { get; set; } = string.Empty;
        [Required(ErrorMessage = "Pole Email musi być wypełnione.")]
        [DataType(DataType.EmailAddress,ErrorMessage = "Nie podano poprawnego adresu email.")]
        public string Email { get; set; } = string.Empty;

        
        [Required(ErrorMessage = "Pole Waga musi być wypełnione.")]
        [Range(10, 200, ErrorMessage = "Waga musi mieścić się w zakresie między 10kg a 200kg")]
        [DisplayName("Waga(kg)")]
        public int Weight { get; set; }

        [Required(ErrorMessage = "Pole Wzrost musi być wypełnione.")]
        [Range(50, 250, ErrorMessage = "Wzrost musi mieścić się w zakresie między 50cm a 250cm")]
        [DisplayName("Wzrost(cm)")]
        public int Height { get; set; }

        [Required(ErrorMessage = "Pole Wiek musi być wypełnione.")]
        [DisplayName("Wiek")]
        [Range(1, 100, ErrorMessage = "Wiek musi mieścić się w zakresie między 1 a 100")]
        public int Age { get; set; }
        [Required(ErrorMessage = "Pole Nazwa Klubu musi być wypełnione.")]
        [DisplayName("Nazwa Klubu")]
        public string ClubName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Musi być wybrana przynajmniej jedna Kategoria.")]
        [DisplayName("Kategorie")]
        [MinLength(1, ErrorMessage = "Musi być wybrana przynajmniej jedna Kategoria.")]
        public List<string> Categories { get; set; } = new List<string>();
        [Required(ErrorMessage = "Kategoria wiekowa musi być wybrana.")]
        [DisplayName("Kategoria wiekowa")]
        public string AgeCategory { get; set; }
        [Required]
        [Compare(nameof(RodoCheck), ErrorMessage = "Przed rejestracją wymagane jest zaakceptowanie warunków RODO")]
        public bool RodoAccepted { get; set; }
        public bool RodoCheck { get; } = true;

        // presentation details
        public string CompetitionName { get; set; } = string.Empty;
        public CompetitionType CompetitionType { get; set; }
        public DateTime CompetitionDate { get; set; }

        public DateTime RegistrationDeadline { get; set; }
        public int CompetitionId { get; set; }

        public string PosterUrl { get; set; }
        public string PosterLocalFile { get; set; }
        [DisplayName("Cup ")]
        public int Level { get; set; }
    }
}
