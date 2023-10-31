using System.ComponentModel.DataAnnotations;

public enum CompetitionType
{
    Taekwondo = 1,
    Kickboxing,
    Egzamin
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
    [Display(Name = "Dzieci 7-9 lat")]
    Dzieci = 1,
    [Display(Name = "Kadeci Młodsi 10-12 lat")]
    KadeciMlodsi,
    [Display(Name = "Kadeci Starsi 13-15 lat")]
    KadetStarszy,
    [Display(Name = "Juniorzy 16-18 lat")]
    Juniorzy,
    [Display(Name = "Młodzieżowcy 19-23 lat")]
    Mlodziezowcy,
    [Display(Name = "Seniorzy 19-40 lat")]
    Seniorzy,
    [Display(Name = "Mastersi 41-55 lat")]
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
    [Display(Name = "Dziecko Młodsze 6-8 lat")]
    DzieckoMłodsze = 1,
    [Display(Name = "Dziecko Starsze 9-11 lat")]
    DzieckoStarsze,
    [Display(Name = "Kadet Młodszy 12-14 lat")]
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