using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

public enum CompetitionType
{
    Taekwondo = 1,
    Kickboxing,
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

// EXAMS

public enum UczniowskieMłodzieżowe
{
    [Display(Name = "10 cup - biały pas")]
    BiałyPas = 1,
    [Display(Name = "9.1 cup - biały pas z żółtą belką")]
    BiałyPasŻółtaBelka,
    [Display(Name = "9.2 cup - biały pas z dwiema żółtymi belkami")]
    BiałyPasŻółtaBelka2,
    [Display(Name = "9.3 cup - biały pas z trzema żółtymi belkami")]
    BiałyPasŻółtaBelka3,
    [Display(Name = "8 cup - żółty pas")]
    ŻółtyPas,
    [Display(Name = "7.1 cup - żółty pas z zieloną belką")]
    ŻółtyPasZielonaBelka,
    [Display(Name = "7.2 cup - żółty pas dwiema zielonymi belkami")]
    ŻółtyPasZielonaBelka2,
    [Display(Name = "7.3 cup - żółty pas z trzema zielonymi belkami")]
    ŻółtyPasZielonaBelka3,
    [Display(Name = "6 cup - zielony pas")]
    ZielnoyPas,
    [Display(Name = "5.1 cup - zielony pas z niebieską belką")]
    ZielonyPasNiebieskaBelka,
    [Display(Name = "5.2 cup - zielony pas z dwiema niebieskimi belkami")]
    ZielonyPasNiebieskaBelka2,
    [Display(Name = "5.3 cup - zielony pas z trzema niebieskimi belkami")]
    ZielonyPasNiebieskaBelka3,
    [Display(Name = "4 cup - niebieski pas")]
    NiebieskiPas,
    [Display(Name = "3.1 cup - niebieski pas z czerwoną belką")]
    NiebieskiPasCzerwonaBelka,
    [Display(Name = "3.2 cup - niebieski pas dwiema czerwonymi belkami")]
    NiebieskiPasCzerwonaBelka2,
    [Display(Name = "3.3 cup - niebieski pas z trzema czerwonymi belkami")]
    NiebieskiPasCzerwonaBelka3,
    [Display(Name = "2 cup - czerwony pas")]
    CzerwonyPas,
    [Display(Name = "1.1 cup - czerwony pas z czarną belką")]
    CzerwonyPasCzarnaBelka,
    [Display(Name = "1.2 cup - czerwony pas z dwiema czarnymi belkami")]
    CzerwonyPasCzarnaBelka2,
    [Display(Name = "1.3 cup - czerwony pas z trzema czarnymi belkami")]
    CzerwonyPasCzarnaBelka3,
}
public enum UczniowskieSeniorskieOd13RokuŻycia
{
    [Display(Name = "10 cup - biały pas")]
    BiałyPas = 1,
    [Display(Name = "9 cup - biały pas z żółtą belka")]
    BiałyPasŻółtaBelka,
    [Display(Name = "8 cup - żółty pas")]
    ŻółtyPas,
    [Display(Name = "7 cup - żółty pas z zieloną belką")]
    ŻółtyPasZielonaBelka,
    [Display(Name = "6 cup - zielony pas")]
    ZielnoyPas,
    [Display(Name = "5 cup - zielony pas z niebieską belką")]
    ZielonyPasNiebieskaBelka,
    [Display(Name = "4 cup - niebieski pas")]
    NiebieskiPas,
    [Display(Name = "3 cup - niebieski pas z czerwoną belką")]
    NiebieskiPasCzerwonaBelka,
    [Display(Name = "2 cup - czerwony pas")]
    CzewrwonyPas,
    [Display(Name = "1 cup - czerwony pas z czarną belką")]
    CzewrwonyPasCzarnaBelka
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