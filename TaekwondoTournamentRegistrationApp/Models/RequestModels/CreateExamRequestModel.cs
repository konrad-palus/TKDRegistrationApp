using System.ComponentModel.DataAnnotations;
using System.ComponentModel;

namespace TaekwondoTournamentRegistrationApp.Models.RequestModels
{
    public class CreateExamRequestModel
    {
        [Required(ErrorMessage = "Pole Nazwa Egaminu musi być wypełnione")]
        [DisplayName("Nazwa egzaminu")]
        public string ExamName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Pole Adres musi być wypełnione")]
        [DisplayName("Adres odbycia się egzaminu")]
        [StringLength(150, ErrorMessage = "Treść Nazwy egzaminu nie może przekroczyć 150 znaków")]
        public string ExamPlaceAddress { get; set; } = string.Empty;

        [Required(ErrorMessage = "Pole Opis musi być wypełnione")]
        [DisplayName("Opis egzaminu")]
        [StringLength(6500, ErrorMessage = "Treść Opisu egzaminu nie może przekroczyć 6500 znaków")]
        public string Description { get; set; } = string.Empty;

        [Required(ErrorMessage = "Pole Data Rozpoczęcia musi być wypełnione")]
        [DisplayName("Data rozpoczęcia")]
        public DateTime ExamDate { get; set; }

        [Required(ErrorMessage = "Pole Termin Zapisów musi być wypełnione")]
        [DisplayName("Ostateczny termin zapisów")]
        public DateTime RegistrationDeadline { get; set; }

        [DisplayName("Link URL do plakatu")]
        public string PosterUrl { get; set; } = string.Empty;

        [DisplayName("Lokalny plik plakatu zawodów")]
        public string PosterLocalFile { get; set; } = string.Empty;

        public IFormFile PosterFile { get; set; }
    }
}
