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
        [Required(ErrorMessage = "Pole Imię musi być wypełnione.")]
        [DisplayName("Imię")]

        public string FirstName { get; set; } = string.Empty;
        [Required(ErrorMessage = "Pole płeć musi być wypełnione.")]
        [DisplayName("Płeć")]
        public string Gender { get; set; } = string.Empty;

        [Required(ErrorMessage = "Pole Nazwisko musi być wypełnione.")]
        [DisplayName("Nazwisko")]
        public string LastName { get; set; } = string.Empty;
        [Required(ErrorMessage = "Pole Nazwisko musi być wypełnione.")]
        [DataType(DataType.EmailAddress,ErrorMessage = "Nie podano poprawnego adresu email.")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Pole Waga musi być wypełnione.")]
        [DisplayName("Waga(kg)")]
        public int Weight { get; set; }

        [Required(ErrorMessage = "Pole Wzrost musi być wypełnione.")]
        [DisplayName("Wzrost(cm)")]
        public int Height { get; set; }

        [Required(ErrorMessage = "Pole Wiek musi być wypełnione.")]
        [DisplayName("Wiek")]
        public string Age { get; set; }
        [Required(ErrorMessage = "Pole Nazwa Klubu musi być wypełnione.")]
        [DisplayName("Nazwa Klubu")]
        public string ClubName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Musi być wybrana przynajmniej jedna Kategoria.")]
        [DisplayName("Kategorie")]
        public List<string> Categories { get; set; }
        [Required(ErrorMessage = "Kategoria wiekowa musi być wybrana.")]
        [DisplayName("Kategoria wiekowa")]
        public string AgeCategory { get; set; }
        [Required]
        public bool RodoAccepted { get; set; }

    }
}
