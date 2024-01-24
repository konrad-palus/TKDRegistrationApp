using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using TaekwondoTournamentRegistrationApp.Models.Entities;

namespace TKDRegistrationApp.Models.Entities
{
    public class CompetitionRegistration
    {
        [Key]
        public int Id { get; set; }
        [Required]
        [DisplayName("Imię")]
        public string FirstName { get; set; } = string.Empty;
        [Required]
        [DisplayName("Nazwisko")]
        public string LastName { get; set; } = string.Empty;
        [DisplayName("Wiek")]
        public int Age { get; set; }
        [DisplayName("Płec")]
        public string Gender { get; set; } = string.Empty;
        [DisplayName("Konkurencja")]

        public string FightType { get; set; } = string.Empty;
        [Required]
        [DisplayName("Wzrost")]
        public int Height { get; set; }
        [Required]
        [DisplayName("Waga")]
        public int Weight { get; set; }
        public string Email { get; set; } = string.Empty;
        [Required]
        [DisplayName("Nazwa Klubu")]
        public string ClubName { get; set; } = string.Empty;
        [Required]
        [DisplayName("Kategoria wiekowa")]
        public string AgeCategory { get; set; }
        [ForeignKey(nameof(Category))]
        public int CategoryId { get; set; }
        [ForeignKey(nameof(Competition))]
        public int CompetitionId { get; set; }
        public Competition Competition { get; set; }
        public bool RodoAccepted { get; set; } = false;
        [DisplayName("Kategoria wagowa")]
        public string WeightCategory { get; set; } = "Niewymagane";
        [DisplayName("Kategoria wzrostowa")]
        public string HeightCategory { get; set; } = "Niewymagane";

 
    }
}