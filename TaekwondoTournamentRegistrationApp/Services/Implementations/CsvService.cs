using CsvHelper;
using CsvHelper.Configuration;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using TaekwondoTournamentRegistrationApp.Services.Interfaces;
using TKDRegistrationApp.Models.Entities;

namespace TaekwondoTournamentRegistrationApp.Services.Implementations
{
    public class CsvService : ICsvService
    {
        private const string _filePath = "wwwroot\\zapisy.csv";

        public string SaveRegistrationsToCsvFile(IEnumerable<Registration> registrations)
        {
            if (File.Exists(_filePath))
            {
                File.Delete(_filePath);
            }

            using (var writer = new StreamWriter(_filePath))
            using (var csv = new CsvWriter(writer, new CsvConfiguration(CultureInfo.InvariantCulture)))
            {
                csv.WriteRecords(registrations.Select(MapRegistrationToCsvRecord));
            }

            return _filePath;
        }

        private CsvRecord MapRegistrationToCsvRecord(Registration registration)
        {
            return new CsvRecord
            {
                RodzajZawodow = registration.Competition.CompetitionType,
                Imie = registration.FirstName,
                Nazwisko = registration.LastName,
                Wzrost = registration.Height,
                Waga = registration.Weight,
                Email = registration.Email,
                NazwaKlubu = registration.ClubName,
                Kategoria = MapCategoryIdToCategoryName(registration.CategoryId, registration.Competition.CompetitionType),
                CompetitionId = registration.CompetitionId,
                Wiek =  registration.Age,
                Plec = Enum.GetName(typeof(Gender), Convert.ToInt32(registration.Gender)),
                KategoriaWiekowa = MapCategoryAgeIdToCategoryName(Convert.ToInt32(registration.AgeCategory), registration.Competition.CompetitionType)


            };
        }

        private string MapCategoryIdToCategoryName(int categoryId, CompetitionType competitionType)
        {
            switch (competitionType)
            {
                case CompetitionType.Taekwondo:
                    return Enum.GetName(typeof(TaekwondoCategories), categoryId);
                case CompetitionType.Kickboxing:
                    return Enum.GetName(typeof(KickBoxingCategories), categoryId);
                default:
                    throw new ArgumentException("Bład w typie zawodów.");
            }
        }

        private string MapCategoryAgeIdToCategoryName(int categoryId, CompetitionType competitionType)
        {
            switch (competitionType)
            {
                case CompetitionType.Taekwondo:
                    return Enum.GetName(typeof(TaekwondoAgeCategories), categoryId);
                case CompetitionType.Kickboxing:
                    return Enum.GetName(typeof(KickBoxingAgeCategories), categoryId);
                default:
                    throw new ArgumentException("Bład w typie zawodów.");
            }
        }

        private class CsvRecord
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
            public int CompetitionId { get; set; }
        }
    }
}