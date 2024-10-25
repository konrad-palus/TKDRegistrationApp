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

public enum FightType
{
    Plansza = 1,
    Ring
}

// EXAMS

public enum UczniowskieMłodzieżowe
{
    [Display(Name = "Brak stopnia")]
    BrakPasa = 1,
    [Display(Name = "10 cup - biały pas")]
    BiałyPas,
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
    [Display(Name = "Brak stopnia")]
    BrakPasa = 1,
    [Display(Name = "10 cup - biały pas")]
    BiałyPas,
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
    [Display(Name = "Seniorzy 19-40 lat")]
    Seniorzy,
    [Display(Name = "Mastersi 41-55 lat")]
    Mastersi,
}

//dzieciaki tylko point
public enum KickBoxingCategories
{
    [Display(Name = "Pointfighting ")]
    Pointfighting = 1,
    [Display(Name = "Light contact")]
    LightContact,
    [Display(Name = "Kick light")]
    KickLight,
    [Display(Name = "Formy przy muzyce")]
    FormyPrzyMuzyce,
}

public enum TaekwondoAgeCategories
{
    [Display(Name = "Dziecko Młodsze 3-6 lat")]
    DzieckoMłodsze = 1,
    [Display(Name = "Dziecko Starsze 7-9 lat")]
    DzieckoStarsze,
    [Display(Name = "Kadet Młodszy 10-12 lat")]
    KadetMłodszy,
    [Display(Name = "Kadet Starszy 13 lat")]
    KadetStarszy
}

public enum TaekwondoCategories
{
    [Display(Name = "Soft")]
    Soft = 1,
    [Display(Name = "Techniki Specjalne")]
    TechnikiSpecjalne,
    [Display(Name = "Techniki Szybkościowe")]
    TechnikiSzybkosciowe,
    [Display(Name = "Pointfighting - TURNIEJ PIERWSZEGO KROKU")]
    PointfightingEntryLevel,
    [Display(Name = "Pointfighting - TURNIEJ DLA DOŚWIADCZONYCH")]
    Pointfighting
}

public enum TaekwondoHeightSmallChildrensAndRegularChildrensCategories
{
    [Display(Name = "-105cm")]
    Under105 = 1,
    [Display(Name = "-110cm")]
    Under110 = 2,
    [Display(Name = "-115cm")]
    Under115 = 3,
    [Display(Name = "-120cm")]
    Under120 = 4,
    [Display(Name = "-125cm")]
    Under125 = 5,
    [Display(Name = "-130cm")]
    Under130 = 6,
    [Display(Name = "-135cm")]
    Under135 = 7,
    [Display(Name = "-140cm")]
    Under140 = 8,
    [Display(Name = "+140cm")]
    Over140 = 9,
}

public enum TaekwondoHeightYoungerCadetsWomanCategories
{
    [Display(Name = "-140cm")]
    Under140 = 1,
    [Display(Name = "-145cm")]
    Under145,
    [Display(Name = "-150cm")]
    Under150,
    [Display(Name = "-155cm")]
    Under155,
    [Display(Name = "+155cm")]
    Over155,
}

public enum TaekwondoHeightYoungerCadetsMenCategories
{
    [Display(Name = "-135cm")]
    Under135 = 1,
    [Display(Name = "-140cm")]
    Under140,
    [Display(Name = "-145cm")]
    Under145,
    [Display(Name = "-150cm")]
    Under150,
    [Display(Name = "-155cm")]
    Under155,
    [Display(Name = "+155cm")]
    Over150,
}

//dzieci młodsze no point
//kadeci młodsi no soft

//kickRing

public enum KickboxingRingJuniorMenWeightCategories
{
    [Display(Name = "-42kg")]
    Under42 = 1,
    [Display(Name = "-45kg")]
    Under45,
    [Display(Name = "-48kg")]
    Under48,
    [Display(Name = "-51kg")]
    Under51,
    [Display(Name = "-54kg")]
    Under54,
    [Display(Name = "-57kg")]
    Under57,
    [Display(Name = "-60kg")]
    Under60,
    [Display(Name = "-63,5kg")]
    Under63_5,
    [Display(Name = "-67kg")]
    Under67,
    [Display(Name = "-71kg")]
    Under71,
    [Display(Name = "-75kg")]
    Under75,
    [Display(Name = "-81kg")]
    Under81,
    [Display(Name = "+81kg")]
    Over81,

}

public enum KickboxingOlderJuniorAndYouthAndSeniorsRingWomanWeightCategories
{
    [Display(Name = "-48kg")]
    Under48,
    [Display(Name = "-52kg")]
    Under52,
    [Display(Name = "-56kg")]
    Under56,
    [Display(Name = "-60kg")]
    Under60,
    [Display(Name = "-65kg")]
    Under65,
    [Display(Name = "-70kg")]
    Under70,
    [Display(Name = "+70kg")]
    Over70,
}
public enum KickboxingRingOlderJuniorAndYouthAndSeniorsMenWeightCategories
{
    [Display(Name = "-51kg")]
    Under42 = 1,
    [Display(Name = "-54kg")]
    Under45,
    [Display(Name = "-57kg")]
    Under48,
    [Display(Name = "-60kg")]
    Under51,
    [Display(Name = "-63.5kg")]
    Under54,
    [Display(Name = "-57kg")]
    Under57,
    [Display(Name = "-60kg")]
    Under60,
    [Display(Name = "-63,5kg")]
    Under63_5,
    [Display(Name = "-67kg")]
    Under67,
    [Display(Name = "-71kg")]
    Under71,
    [Display(Name = "-75kg")]
    Under75,
    [Display(Name = "-81kg")]
    Under81,
    [Display(Name = "-86kg")]
    Under86,
    [Display(Name = "-91kg")]
    Under91,
    [Display(Name = "+91kg")]
    Over91,

}

/*public enum StrangeThingsSomeonePick TODO jak będzie problem z kategoriami przekminić ifologie/enuma/wyłączenie niektórych kombinacji
{
    [Display(Name = "Błędna kategoria!")]
    StrangeChoice = 1,
}*/

public enum KickboxingJuniorRingWomanWeightCategories
{
    [Display(Name = "-36kg")]
    Under36 = 1,
    [Display(Name = "-40kg")]
    Under40,
    [Display(Name = "-44kg")]
    Under44,
    [Display(Name = "-48kg")]
    Under48,
    [Display(Name = "-52kg")]
    Under52,
    [Display(Name = "-56kg")]
    Under56,
    [Display(Name = "-60kg")]
    Under60,
    [Display(Name = "+60kg")]
    Over60,
}


//kick MATA XD KTO TO WYMYŚLIŁ

public enum KickBoxingMatChildrenWeightCategories
{
    [Display(Name = "-18kg")]
    Under18 = 1,
    [Display(Name = "-21kg")]
    Under21,
    [Display(Name = "-24kg")]
    Under24,
    [Display(Name = "-27kg")]
    Under27,
    [Display(Name = "-30kg")]
    Under30,
    [Display(Name = "-33kg")]
    Under33,
    [Display(Name = "-36kg")]
    Under36,
    [Display(Name = "+36kg")]
    Over36,
}

public enum KickBoxingMatYoungerCadetsPointfightingWeightCategories
{
    [Display(Name = "-28kg")]
    Under28 = 1,
    [Display(Name = "-32kg")]
    Under32,
    [Display(Name = "-37kg")]
    Under37,
    [Display(Name = "-42kg")]
    Under42,
    [Display(Name = "-47kg")]
    Under47,
    [Display(Name = "+47kg")]
    Over47,
}

public enum KickboxingMatYoungerCadetsMensAndOlderCadetsMensWeightCategories
{
    [Display(Name = "-32kg")]
    Under32 = 1,
    [Display(Name = "-37kg")]
    Under37,
    [Display(Name = "-42kg")]
    Under42,
    [Display(Name = "-47kg")]
    Under47,
    [Display(Name = "-52kg")]
    Under52,
    [Display(Name = "-57kg")]
    Under57,
    [Display(Name = "-63kg")]
    Under63,
    [Display(Name = "-69kg")]
    Under69,
    [Display(Name = "+69kg")]
    Over69,
}

public enum KickboxingMatYoungerCadetsWomansAndOlderCadetsWomansWeightCategories
{
    [Display(Name = "-32kg")]
    Under32 = 1,
    [Display(Name = "-37kg")]
    Under37,
    [Display(Name = "-42kg")]
    Under42,
    [Display(Name = "-46kg")]
    Under46,
    [Display(Name = "-50kg")]
    Under50,
    [Display(Name = "-55kg")]
    Under55,
    [Display(Name = "-60kg")]
    Under60,
    [Display(Name = "-65kg")]
    Under65,
    [Display(Name = "+65kg")]
    Over65,
}
public enum KickBoxingMatJuniorsMensAndYouthMensAndSeniorsMensWeightCategories
{
    [Display(Name = "-57kg")]
    Under57 = 1,
    [Display(Name = "-63kg")]
    Under63,
    [Display(Name = "-69kg")]
    Under69,
    [Display(Name = "-74kg")]
    Under74,
    [Display(Name = "-79kg")]
    Under79,
    [Display(Name = "-84kg")]
    Under84,
    [Display(Name = "-89kg")]
    Under89,
    [Display(Name = "-94kg")]
    Under94,
    [Display(Name = "+94kg")]
    Over94,
}
public enum KickBoxingMatJuniorsWomenAndYouthWomenAndSeniorsWomenWeightCategories
{
    [Display(Name = "-50kg")]
    Under50 = 1,
    [Display(Name = "-55kg")]
    Under55,
    [Display(Name = "-60kg")]
    Under60,
    [Display(Name = "-65kg")]
    Under65,
    [Display(Name = "-70kg")]
    Under70,
    [Display(Name = "+70kg")]
    Over70,
}

public enum KickBoxingMatVeteransWeightCategories
{
    [Display(Name = "-63kg")]
    Under63 = 1,
    [Display(Name = "-74kg")]
    Under74,
    [Display(Name = "-84kg")]
    Under84,
    [Display(Name = "-94kg")]
    Under94,
    [Display(Name = "+94kg")]
    Over94,
}

public enum KickBoxingMatVeteransWomanWeightCategories
{
    [Display(Name = "-55kg")]
    Under55 = 1,
    [Display(Name = "-65kg")]
    Under65,
    [Display(Name = "+65kg")]
    Over65,
}


public enum EnumClubName
{
    [Display(Name = "KS Mistral")]
    KSMISTRAL = 1,
    [Display(Name = "Jurajska Akademia Sportu")]
    Jurajska,
    [Display(Name = "ASW Wataha")]
    Wataha,
    [Display(Name = "KSW Gorilla")]
    Gorilla,
    [Display(Name = "LKSW DAN")]
    LKSWDAN,
    [Display(Name = "Azja Pabianice")]
    AzjaPabianice,
    [Display(Name = "Halla-San")]
    HallaSan,
    [Display(Name = "CSiR Agatsu")]
    CSiRAgatsu,
    [Display(Name = "SW Prime")]
    SWPrime,
}