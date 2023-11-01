using CsvHelper;
using CsvHelper.Configuration;
using System.Globalization;
using TaekwondoTournamentRegistrationApp.Models.Entities;
using TaekwondoTournamentRegistrationApp.Services.Interfaces;
using TKDRegistrationApp.Models.Entities;

namespace TaekwondoTournamentRegistrationApp.Services.Implementations
{
    public class CsvService : ICsvService
    {
        private string _filePath = "wwwroot\\";

        public string SaveCompetitionRegistrationsToCsvFile(IEnumerable<CompetitionRegistration> registrations, string competitionName)
        {
            _filePath += $"zapisy-{competitionName}-{DateTime.Now.ToString("g")}.csv";
            if (File.Exists(_filePath))
            {
                File.Delete(_filePath );
            }

            var sortedRegistrations = registrations.OrderBy(r => r.AgeCategory)
                .ThenBy(r => r.CategoryId)
                .ThenBy(r => r.Weight)         
                .ThenBy(r => r.Height);

            using var writer = new StreamWriter(_filePath);
            using var csv = new CsvWriter(writer, new CsvConfiguration(CultureInfo.InvariantCulture));
            csv.WriteRecords(sortedRegistrations.Select(MapRegistrationToCsvRecord));

            return _filePath;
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
                Wiek =  registration.Age.ToString(),
                Plec = Enum.GetName(typeof(Gender), Convert.ToInt32(registration.Gender)),
                KategoriaWiekowa = MapCategoryAgeIdToCategoryName(Convert.ToInt32(registration.AgeCategory), registration.Competition.CompetitionType)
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

        private string MapCategoryAgeIdToCategoryName(int categoryId, CompetitionType competitionType)
        {
            return competitionType switch
            {
                CompetitionType.Taekwondo => Enum.GetName(typeof(TaekwondoAgeCategories), categoryId),
                CompetitionType.Kickboxing => Enum.GetName(typeof(KickBoxingAgeCategories), categoryId),
                _ => throw new ArgumentException("Błąd w typie zawodów."),
            };
        }

        public string SaveExamRegistrationsToCsvFile(IEnumerable<ExamRegistration> registrations, string examName)
        {
            throw new NotImplementedException(); //  TODO TR 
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
        }

        private class CsvExamRegistrationRecord
        {
            public string Imie { get; set; }
            public string Nazwisko { get; set; }
            public string Wiek { get; set; }
            public string Plec { get; set; }
            public string Email { get; set; }
            public string NazwaKlubu { get; set; }
            // tutraj jakies okreslenie jaki stopien i na ktory celuje zdawac
        }
    }
}