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

        [DisplayName("Link URL do plakatu")]
        public string PosterUrl { get; set; }
        public ICollection<Registration> Registrations { get; set; } = new List<Registration>();
    }
}
