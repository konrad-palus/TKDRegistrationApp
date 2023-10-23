using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace TaekwondoTournamentRegistrationApp.Models.RequestModels
{
    public class SendGroupEmailRequestModel
    {
        public int CompetitionId { get; set; }
        [Required]
        [StringLength(120)]
        [DisplayName("Temat wiadomości email")]
        public string Subject { get; set; } = string.Empty;
        [Required]
        [StringLength(4500)]
        [DisplayName("Treść (stopka zostanie dodana automatycznie)")]
        public string Content { get; set; } = string.Empty;
    }
}
