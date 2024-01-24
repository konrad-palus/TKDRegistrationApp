using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TaekwondoTournamentRegistrationApp.Models.Entities
{
    public class ExamRegistration
    {
        public int Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public int Age { get; set; }
        public string ClubName { get; set; }

        [ForeignKey(nameof(Exam))]
        public int ExamId { get; set; }
        public Exam Exam{ get; set; }

        [Required(ErrorMessage = "Pole Obecny Stopień musi być wypełnione.")]
        [DisplayName("Obecny Stopień")]
        public string CurrentBeltLevel { get; set; }

        [Required(ErrorMessage = "Pole Stopień Egzaminu musi być wypełnione.")]
        [DisplayName("Stopień egzaminu")]
        public string TargetedBeltLevel { get; set; }

    }
}
