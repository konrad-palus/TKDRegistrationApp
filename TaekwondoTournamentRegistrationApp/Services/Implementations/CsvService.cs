using CsvHelper;
using CsvHelper.Configuration;
using System.ComponentModel.DataAnnotations;
using System.Globalization;
using System.Reflection;
using System.Text;
using TaekwondoTournamentRegistrationApp.Models.Entities;
using TaekwondoTournamentRegistrationApp.Services.Interfaces;
using TaekwondoTournamentRegistrationApp.Services.Static;
using TKDRegistrationApp.Models.Entities;

namespace TaekwondoTournamentRegistrationApp.Services.Implementations
{
    public class CsvService : ICsvService
    {
        private string _filePath = "wwwroot\\";

        public string SaveCompetitionRegistrationsToCsvFile(IEnumerable<CompetitionRegistration> registrations, string webrootPath, string competitionName)
        {
            var fullPath = Path.Combine(webrootPath, $"zapisy-{competitionName.Replace(' ', '-')}-{DateTime.Now.Month}-{DateTime.Now.Day}.csv");
            if (File.Exists(fullPath))
            {
                File.Delete(fullPath);
            }

            var sortedRegistrations = registrations
                .OrderBy(r => r.AgeCategory)
                .ThenBy(r => r.CategoryId)
                .ThenBy(r => r.Gender)
                .ThenBy(r => r.WeightCategory)
                .ThenBy(r => r.HeightCategory);

            using var writer = new StreamWriter(fullPath, true, new UTF8Encoding(true));
            using var csv = new CsvWriter(writer, new CsvConfiguration(CultureInfo.InvariantCulture) { Delimiter = ";", Encoding = Encoding.UTF8 });
            csv.WriteRecords(sortedRegistrations.Select(MapRegistrationToCsvRecord));

            return fullPath;
        }

        private CsvCompetitionRegistrationRecord MapRegistrationToCsvRecord(CompetitionRegistration registration)
        {
            return new CsvCompetitionRegistrationRecord
            {
                RodzajZawodow = registration.Competition.CompetitionType,
                Imie = registration.FirstName,
                Nazwisko = registration.LastName,
                Wzrost = registration.Height.ToString(),
                Waga = registration.Weight.ToString(),
                Email = registration.Email,
                NazwaKlubu = registration.ClubName,
                Kategoria = MapCategoryIdToCategoryName(registration.CategoryId, registration.Competition.CompetitionType),
                Wiek = registration.Age.ToString(),
                TypKonkurencji = registration.Competition.CompetitionType == CompetitionType.Taekwondo ? "Mata" : Enum.GetName(typeof(FightType), Convert.ToInt32(registration.FightType)),
                Plec = Enum.GetName(typeof(Gender), Convert.ToInt32(registration.Gender)),
                KategoriaWiekowa = MapHeigthCategoryToName(Convert.ToInt32(registration.AgeCategory), registration.Competition.CompetitionType),
                KategoriaWagowa = registration.Competition.CompetitionType == CompetitionType.Taekwondo ? "Niewymagane" : GetAppropriateWeightCategory(registration.WeightCategory, registration.AgeCategory, registration.Gender, registration.FightType),
                KategoriaWzrostowa = registration.Competition.CompetitionType == CompetitionType.Taekwondo ? MapAgeCategoryToHeightCategory(registration.HeightCategory, registration.AgeCategory, registration.Gender) : "Niewymagane",

            };
        }

        private static string MapCategoryIdToCategoryName(int categoryId, CompetitionType competitionType)
        {
            return competitionType switch
            {
                CompetitionType.Taekwondo => Enum.GetName(typeof(TaekwondoCategories), categoryId),
                CompetitionType.Kickboxing => Enum.GetName(typeof(KickBoxingCategories), categoryId),
                _ => throw new ArgumentException("Błąd w typie zawodów."),
            };
        }

        private static string MapAgeCategoryToHeightCategory(int categoryId, string kindOfCategories, string gender)
        {
            TaekwondoAgeCategories ageCategory = (TaekwondoAgeCategories)Convert.ToInt32(kindOfCategories);
            Gender genderCategory = (Gender)Convert.ToInt32(gender);

            object category = (ageCategory, genderCategory) switch
            {
                (TaekwondoAgeCategories.DzieckoMłodsze, Gender.Kobieta) =>
                    (TaekwondoHeightSmallChildrensAndRegularChildrensCategories)categoryId,
                (TaekwondoAgeCategories.DzieckoMłodsze, Gender.Mężczyzna) =>
                    (TaekwondoHeightSmallChildrensAndRegularChildrensCategories)categoryId,
                (TaekwondoAgeCategories.DzieckoStarsze, Gender.Kobieta) =>
                    (TaekwondoHeightSmallChildrensAndRegularChildrensCategories)categoryId,
                (TaekwondoAgeCategories.DzieckoStarsze, Gender.Mężczyzna) =>
                    (TaekwondoHeightSmallChildrensAndRegularChildrensCategories)categoryId,
                (TaekwondoAgeCategories.KadetMłodszy, Gender.Kobieta) =>
                    (TaekwondoHeightYoungerCadetsWomanCategories)categoryId,
                (TaekwondoAgeCategories.KadetMłodszy, Gender.Mężczyzna) =>
                    (TaekwondoHeightYoungerCadetsMenCategories)categoryId,
               _ => (TaekwondoHeightYoungerCadetsMenCategories)categoryId,
            };

            return GetDisplayName((Enum)category);
        }

        private static string GetDisplayName(Enum enumValue)
        {
            return enumValue.GetType()
                            .GetMember(enumValue.ToString())
                            .First()
                            .GetCustomAttribute<DisplayAttribute>()
                            ?.GetName();
        }

        private static string GetAppropriateWeightCategory(int categoryId, string kindOfCategories, string gender, string fightType)
        {
            KickBoxingAgeCategories ageCategory = (KickBoxingAgeCategories)Convert.ToInt32(kindOfCategories);
            Gender genderCategory = (Gender)Convert.ToInt32(gender);
            FightType fightTypeCategory = (FightType)Convert.ToInt32(fightType);

            object category = (ageCategory, genderCategory, fightTypeCategory) switch
            {
                (KickBoxingAgeCategories.Dzieci, Gender.Kobieta, FightType.Plansza) =>
                    (KickBoxingMatChildrenWeightCategories)categoryId,

                (KickBoxingAgeCategories.Dzieci, Gender.Mężczyzna, FightType.Plansza) =>
                    (KickBoxingMatChildrenWeightCategories)categoryId,

                (KickBoxingAgeCategories.KadeciMlodsi, Gender.Kobieta, FightType.Plansza) =>
                    (KickboxingMatYoungerCadetsWomansAndOlderCadetsWomansWeightCategories)categoryId,

                (KickBoxingAgeCategories.KadeciMlodsi, Gender.Mężczyzna, FightType.Plansza) =>
                    (KickboxingMatYoungerCadetsMensAndOlderCadetsMensWeightCategories)categoryId,

                (KickBoxingAgeCategories.KadetStarszy, Gender.Kobieta, FightType.Plansza) =>
                    (KickboxingMatYoungerCadetsWomansAndOlderCadetsWomansWeightCategories)categoryId,

                (KickBoxingAgeCategories.KadetStarszy, Gender.Mężczyzna, FightType.Plansza) =>
                    (KickboxingMatYoungerCadetsMensAndOlderCadetsMensWeightCategories)categoryId,

                (KickBoxingAgeCategories.Juniorzy, Gender.Kobieta, FightType.Plansza) =>
                    (KickBoxingMatJuniorsWomenAndYouthWomenAndSeniorsWomenWeightCategories)categoryId,

                (KickBoxingAgeCategories.Seniorzy, Gender.Kobieta, FightType.Plansza) =>
                    (KickBoxingMatJuniorsWomenAndYouthWomenAndSeniorsWomenWeightCategories)categoryId,

                (KickBoxingAgeCategories.Mastersi, Gender.Kobieta, FightType.Plansza) =>
                    (KickBoxingMatVeteransWomanWeightCategories)categoryId,

                (KickBoxingAgeCategories.Juniorzy, Gender.Mężczyzna, FightType.Plansza) =>
                    (KickBoxingMatJuniorsMensAndYouthMensAndSeniorsMensWeightCategories)categoryId,

                (KickBoxingAgeCategories.Seniorzy, Gender.Mężczyzna, FightType.Plansza) =>
                    (KickBoxingMatJuniorsMensAndYouthMensAndSeniorsMensWeightCategories)categoryId,

                (KickBoxingAgeCategories.Mastersi, Gender.Mężczyzna, FightType.Plansza) =>
                    (KickBoxingMatVeteransWeightCategories)categoryId,

                (KickBoxingAgeCategories.Juniorzy, Gender.Mężczyzna, FightType.Ring) =>
                    (KickboxingRingJuniorMenWeightCategories)categoryId,

                (KickBoxingAgeCategories.Juniorzy, Gender.Kobieta, FightType.Ring) =>
                    (KickboxingJuniorRingWomanWeightCategories)categoryId,

                (KickBoxingAgeCategories.Seniorzy, Gender.Mężczyzna, FightType.Ring) =>
                    (KickboxingRingOlderJuniorAndYouthAndSeniorsMenWeightCategories)categoryId,

                (KickBoxingAgeCategories.Mastersi, Gender.Mężczyzna, FightType.Ring) =>
                    (KickboxingRingOlderJuniorAndYouthAndSeniorsMenWeightCategories)categoryId,

                (KickBoxingAgeCategories.Seniorzy, Gender.Kobieta, FightType.Ring) =>
                    (KickboxingOlderJuniorAndYouthAndSeniorsRingWomanWeightCategories)categoryId,

                (KickBoxingAgeCategories.Mastersi, Gender.Kobieta, FightType.Ring) =>
                    (KickboxingRingOlderJuniorAndYouthAndSeniorsMenWeightCategories)categoryId,

                _ => (KickboxingRingOlderJuniorAndYouthAndSeniorsMenWeightCategories)categoryId,
            };

            return GetDisplayName((Enum)category);
        }


        private string MapHeigthCategoryToName(int categoryId, CompetitionType competitionType)
        {
            return competitionType switch
            {
                CompetitionType.Taekwondo => Enum.GetName(typeof(TaekwondoAgeCategories), categoryId),
                CompetitionType.Kickboxing => Enum.GetName(typeof(KickBoxingAgeCategories), categoryId),
                _ => throw new ArgumentException("Błąd w typie zawodów."),
            };
        }

        public string SaveExamRegistrationsToCsvFile(IEnumerable<ExamRegistration> registrations, string webrootPath, string examName)
        {
            var fullPath = Path.Combine(webrootPath, $"zapisy-{examName.Replace(' ', '-')}-{DateTime.Now.Month}-{DateTime.Now.Day}.csv");

            var examRegistrationsCsvRows = registrations
                .OrderBy(x => x.Age)
                .ThenBy(x => GetOrderOfBeltLevel(x.TargetedBeltLevel))
                .ToList()
                .ConvertAll(x => new CsvExamRegistrationRecord(x));

            using var writer = new StreamWriter(fullPath, true, new UTF8Encoding(true));
            using var csv = new CsvWriter(writer, new CsvConfiguration(CultureInfo.InvariantCulture) { Delimiter = ";", Encoding = Encoding.UTF8 });
            csv.WriteRecords(examRegistrationsCsvRows);

            return fullPath;
        }

        private int GetOrderOfBeltLevel(string beltLevel)
        {
            var under13EnumDisplayNames = Enum.GetValues<UczniowskieMłodzieżowe>().ToList().ConvertAll(x => x.GetDisplayName());
            var over13EnumDisplayNames = Enum.GetValues<UczniowskieSeniorskieOd13RokuŻycia>().ToList().ConvertAll(x => x.GetDisplayName());

            var under13CupOrderDictionary = new Dictionary<string, int>();
            var over13CupOrderDictionary = new Dictionary<string, int>();

            for (int i = 0; i < under13EnumDisplayNames.Count; i++)
            {
                under13CupOrderDictionary.Add(under13EnumDisplayNames[i], i);
            }
            for (int i = 0; i < over13CupOrderDictionary.Count; i++)
            {
                over13CupOrderDictionary.Add(over13EnumDisplayNames[i], i);
            }
            if (under13CupOrderDictionary.ContainsKey(beltLevel))
            {
                return under13CupOrderDictionary[beltLevel];
            }
            else if (over13CupOrderDictionary.ContainsKey(beltLevel))
            {
                return over13CupOrderDictionary[beltLevel];
            }
            else
            {
                throw new Exception("Belt level not found");
            }
        }

        private class CsvCompetitionRegistrationRecord
        {
            public CompetitionType RodzajZawodow { get; set; }
            public string Imie { get; set; }
            public string Nazwisko { get; set; }
            public string Wiek { get; set; }
            public string Plec { get; set; }
            public string Waga { get; set; }
            public string Wzrost { get; set; }
            public string Email { get; set; }
            public string NazwaKlubu { get; set; }
            public string Kategoria { get; set; }
            public string KategoriaWiekowa { get; set; }
            public string KategoriaWagowa { get; set; }
            public string KategoriaWzrostowa { get; set; }
            public string TypKonkurencji { get; set; }
        }

        private class CsvExamRegistrationRecord
        {
            public string Imię { get; set; }
            public string Nazwisko { get; set; }
            public string Email { get; set; }
            public string Wiek { get; set; }
            public string NazwaKlubu { get; set; }
            public string ObecnyStopień { get; set; }
            public string StopieńEgzaminu { get; set; }

            public CsvExamRegistrationRecord(ExamRegistration registration)
            {
                Imię = registration.FirstName;
                Nazwisko = registration.LastName;
                Email = registration.Email;
                Wiek = registration.Age.ToString();
                NazwaKlubu = registration.ClubName;
                ObecnyStopień = registration.CurrentBeltLevel;
                StopieńEgzaminu = registration.TargetedBeltLevel;
            }
        }
    }
}