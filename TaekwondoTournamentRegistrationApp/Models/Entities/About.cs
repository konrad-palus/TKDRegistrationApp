using System.ComponentModel.DataAnnotations;

namespace TaekwondoTournamentRegistrationApp.Models.Entities;

public class About
{
    [Key]
    public int Id { get; set; }
    public string PrimaryTitle { get; set; }

    public string SecondaryTitle { get; set; }

    public string Description { get; set; }

    public bool HasImportantNews { get; set; }

    public string ImportantNews { get; set; }
}