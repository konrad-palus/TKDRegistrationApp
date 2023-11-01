using System.ComponentModel.DataAnnotations;
using System.ComponentModel;
using TKDRegistrationApp.Models.Entities;

namespace TaekwondoTournamentRegistrationApp.Models.Entities
{
    public class Exam
    {
        [Key]
        public int Id { get; set; }
        [Required]
        [DisplayName("Nazwa egzaminu")]
        public string ExamName { get; set; } = string.Empty;

        [Required]
        [DisplayName("Adres odbycia się egzaminu")]
        [StringLength(150)]
        public string ExamPlaceAddress { get; set; }

        [Required]
        [DisplayName("Opis egzaminu")]
        [StringLength(6500)]
        public string Description { get; set; }

        [Required]
        [DisplayName("Data rozpoczęcia")]
        public DateTime ExamDate { get; set; }

        [Required]
        [DisplayName("Ostateczny termin zapisów")]
        public DateTime RegistrationDeadline { get; set; }

        [DisplayName("Link URL do plakatu")]
        public string PosterUrl { get; set; } = string.Empty;
        [DisplayName("Lokalny adres pliku załączonego plakatu")]
        public string PosterLocalFile { get; set; } = string.Empty;
        public ICollection<ExamRegistration> Registrations { get; set; } = new List<ExamRegistration>();
    }
}
