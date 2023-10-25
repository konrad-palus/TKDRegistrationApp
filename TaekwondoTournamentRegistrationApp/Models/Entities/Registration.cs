using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TKDRegistrationApp.Models.Entities
{
    public class Registration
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
        public string Age { get; set; } = string.Empty;
        [DisplayName("Płec")]
        public string Gender { get; set; } = string.Empty;
        [Required]
        [DisplayName("Wzrost")]
        public string Height { get; set; } = string.Empty;
        [Required]
        [DisplayName("Waga")]
        public string Weight { get; set; } = string.Empty;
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

    }
}