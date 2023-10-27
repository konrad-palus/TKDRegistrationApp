using System.ComponentModel.DataAnnotations;

public enum CompetitionType
{
    Taekwondo = 1,
    Kickboxing
}

public enum Gender
{
    Kobieta = 1,
    Mężczyzna
}

public enum CompetitionMode
{
    Plansza = 1,
    Ring
}

public enum KickBoxingAgeCategories
{
    [Display(Name = "Dzieci 7-9lat")]
    Dzieci = 1,
    [Display(Name = "Kadeci Młodsi 10-12lat")]
    KadeciMlodsi,
    [Display(Name = "Kadeci Starsi 13-15lat")]
    KadetStarszy,
    [Display(Name = "Juniorzy 16-18lat")]
    Juniorzy,
    [Display(Name = "Młodzieżowcy 19-23lat")]
    Mlodziezowcy,
    [Display(Name = "Seniorzy 19-40lat")]
    Seniorzy,
    [Display(Name = "Mastersi 41-55lat")]
    Mastersi,
}

public enum KickBoxingCategories
{
    [Display(Name = "Soft contact")]
    SoftContact = 1,
    Pointfighting,
    [Display(Name = "Light contact")]
    LightContact,
    [Display(Name = "Kick light")]
    KickLight,
    [Display(Name = "Formy przy muzyce")]
    FormyPrzyMuzyce,
}

public enum TaekwondoAgeCategories
{
    [Display(Name = "Dziecko Młodsze")]
    DzieckoMłodsze = 1,
    [Display(Name = "Dziecko Starsze")]
    DzieckoStarsze,
    [Display(Name = "Kadet Młodszy")]
    KadetMłodszy
}

public enum TaekwondoCategories
{
    [Display(Name = "Soft")]
    Soft = 1,
    [Display(Name = "Techniki Specjalne")]
    TechnikiSpecjalne,
    [Display(Name = "Techniki Szybkościowe")]
    TechnikiSzybkosciowe,
    [Display(Name = "Point Fighting")]
    Pointfighting
}