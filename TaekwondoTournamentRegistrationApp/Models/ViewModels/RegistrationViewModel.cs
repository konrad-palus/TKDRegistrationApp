using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace TKDRegistrationApp.Models.ViewModels
{
    public class RegistrationViewModel
    {
        public string CompetitionName { get; set; } = string.Empty;
        public CompetitionType CompetitionType { get; set; }
        public DateTime CompetitionDate { get; set; }
        public int CompetitionId { get; set; }
        [Required]
        [DisplayName("Imię")]
        public string FirstName { get; set; } = string.Empty;
        [Required]
        [DisplayName("Nazwisko")]
        public string LastName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;

        [Required]
        [DisplayName("Waga(kg)")]
        public int Weight { get; set; }
        [Required]
        [DisplayName("Wzrost(cm)")]
        public int Height { get; set; }

        [Required]
        [DisplayName("Wiek")]
        public int Age { get; set; }
        [Required]
        [DisplayName("Nazwa Klubu")]
        public string ClubName { get; set; } = string.Empty;
        [DisplayName("Kategoria Wiekowa")]
        public string AgeCategory { get; set; } = string.Empty;
        [Required]
        [DisplayName("Płeć")]
        public string Gender { get; set; } = string.Empty;
        [DisplayName("Kategorie")]

        public List<int> Categories { get; set; } = new List<int>();
        public bool RodoAccepted { get; set; }

    }
}
