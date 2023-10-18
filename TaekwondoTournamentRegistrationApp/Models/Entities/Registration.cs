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
        [Required]
        public string Email { get; set; } = string.Empty;
        [Required]
        [DisplayName("Nazwa Klubu")]
        public string ClubName { get; set; } = string.Empty;
        [ForeignKey(nameof(Category))]
        public int CategoryId { get; set; }
        public Category Category { get; set; }

        [ForeignKey(nameof(Competition))]
        public int CompetitionId { get; set; }
        public Competition Competition { get; set; }
    }
}