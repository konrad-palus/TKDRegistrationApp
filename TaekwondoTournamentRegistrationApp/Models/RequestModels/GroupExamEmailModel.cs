using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace TaekwondoTournamentRegistrationApp.Models.RequestModels
{
    public class GroupExamEmailModel
    {
        public int ExamId { get; set; }
        public string ExamName { get; set; }
        [Required(ErrorMessage = "Pole Temat musi być wypełnione")]
        [StringLength(120)]
        [DisplayName("Temat wiadomości email")]
        public string Subject { get; set; } = string.Empty;
        [Required(ErrorMessage = "Pole Treść musi być wypełnione")]
        [StringLength(4500, ErrorMessage = "Treść wiadomości Email nie może przekraczać 4500 znaków")]
        [DisplayName("Treść (stopka zostanie dodana automatycznie)")]
        public string Content { get; set; } = string.Empty;
    }
}
