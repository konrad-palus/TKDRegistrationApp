using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using TaekwondoTournamentRegistrationApp.Models.RequestModels;

namespace TKDRegistrationApp.Models.RequestModels
{
    public class RegistrationRequestModel : RegistrationFirstPageRequestModel
    {
        [Required(ErrorMessage = "Musi być wybrana przynajmniej jedna Kategoria.")]
        [DisplayName("Kategorie")]
        [MinLength(1, ErrorMessage = "Musi być wybrana przynajmniej jedna Kategoria.")]
        public List<string> Categories { get; set; } = new List<string>();

        [DisplayName("Kategoria wagowa")]
        public int WeightCategory { get; set; }
        [DisplayName("Kategoria wzrostowa")]
        public int HeightCategory { get; set; }
    }
}
