using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace TaekwondoTournamentRegistrationApp.Models.Entities
{
    public record ApplicationSettings
    {
        [Key]
        public int Id { get; set; }
        [Required]
        [DisplayName("Wysyłka maila potwierdzającego zapisanie się na zawody")]
        public bool SendCompetitionSuccessfulRegisterEmailConfirmation { get; set; } = true;

        [Required]
        [DisplayName("Wysyłka maila informującego zawodników o zmianie daty zawodów")]
        public bool SendCompetitionDateChangedEmailNotification { get; set; } = true;

        [Required]
        [DisplayName("Wysyłka maila informującego zawodników o zmianie adresu odbycia się zawodów")]
        public bool SendCompetitionAddressChangedEmailNotification { get; set; } = true;

        [Required]
        [DisplayName("Wysyłka maila zawierającego kopię zapasową listy zawodników w podczas usuwania zawodów")]
        public bool SendBackupRegistrationListUponCompetitionDeletion { get; set; } = true;

        [Required]
        [DisplayName("Wysyłka maila informującego o odwołaniu zawodów w przypadku usunięcia zawodów przed ich datą")]
        public bool SendEventCancellationNotificationUponCompetitionDeletionPriorToEventDate { get; set; } = true;
    }
}
