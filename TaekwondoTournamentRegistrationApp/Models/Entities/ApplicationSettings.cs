using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace TaekwondoTournamentRegistrationApp.Models.Entities
{
    public record ApplicationSettings
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [DisplayName("Informuj zawodników o zmianie daty zawodów")]
        public bool SendCompetitionDateChangedEmailNotification { get; set; }

        [Required]
        [DisplayName("Informuj zawodników o zmianie adresu zawodów")]
        public bool SendCompetitionAddressChangedEmailNotification { get; set; }

        [Required]
        [DisplayName("Wyślij kopię listy rejestracji podczas usuwania zawodów")]
        public bool SendBackupRegistrationListUponCompetitionDeletion { get; set; } = true;

        [Required]
        [DisplayName("Informuj zawodników o odwołaniu zawodów przy usunięciu przed przewidzianą datą wydarzenia")]
        public bool SendEventCancellationNotificationUponCompetitionDeletionPriorToEventDate { get; set; }


        [Required]
        [DisplayName("Informuj zawodników o zmianie daty egzaminu")]
        public bool SendExamDateChangedEmailNotification { get; set; }

        [Required]
        [DisplayName("Informuj zawodników o zmianie adresu egzaminu")]
        public bool SendExamAddressChangedEmailNotification { get; set; }

        [Required]
        [DisplayName("Wyślij kopię listy rejestracji podczas usuwania egzaminu")]
        public bool SendBackupExamRegistrationListUponExamDeletion { get; set; } = true;

        [Required]
        [DisplayName("Informuj o odwołaniu egzaminu przy usunięciu przed przewidzianą datą wydarzenia")]
        public bool SendEventCancellationNotificationUponExamDeletionPriorToEventDate { get; set; }
    }
}
