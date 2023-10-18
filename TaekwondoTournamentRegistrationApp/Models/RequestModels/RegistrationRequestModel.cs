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
        [DisplayName("Nazwisko")]
        public string LastName { get; set; } = string.Empty;
        [Required]
        [DataType(DataType.EmailAddress)]
        public string Email { get; set; } = string.Empty;

        [Required]
        [DisplayName("Waga")]
        public int Weight { get; set; }

        [Required]
        [DisplayName("Wiek")]
        public int Age { get; set; }
        [Required]
        [DisplayName("Nazwa Klubu")]
        public string ClubName { get; set; } = string.Empty;
    }
}
