using System.ComponentModel.DataAnnotations;
using System.ComponentModel;

namespace TaekwondoTournamentRegistrationApp.Models.RequestModels
{
    public class ExamRegistrationFirstPageRequestModel
    {
        public int ExamId { get; set; }

        [Required(ErrorMessage = "Pole Imię musi być wypełnione.")]
        [DisplayName("Imię")]
        public string FirstName { get; set; } = string.Empty;
      
        [Required(ErrorMessage = "Pole Nazwisko musi być wypełnione.")]
        [DisplayName("Nazwisko")]
        public string LastName { get; set; } = string.Empty;
        [Required(ErrorMessage = "Pole Email musi być wypełnione.")]
        [DataType(DataType.EmailAddress, ErrorMessage = "Nie podano poprawnego adresu email.")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Pole Nazwa Klubu musi być wypełnione.")]
        [DisplayName("Nazwa Klubu")]
        public string ClubName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Pole Wiek musi być wypełnione.")]
        [Range(1, 100, ErrorMessage = "Wiek musi mieścić się w zakresie między 1 a 100")]
        [DisplayName("Wiek")]
        public int Age { get; set; }

        [Required]
        [Compare(nameof(RodoCheck), ErrorMessage = "Przed rejestracją wymagane jest zaakceptowanie warunków RODO")]
        public bool RodoAccepted { get; set; }

        public bool RodoCheck { get; set; } = true;

        // Presentation Details 

        public string ExamName { get; set; }
        public DateTime ExamDate { get; set; }
        public string ExamPlaceAddress { get; set; }
        public DateTime RegistrationDeadline { get; set; }
        public string PosterUrl { get; set; }
        public string PosterLocalFile { get; set; }
    }
}
