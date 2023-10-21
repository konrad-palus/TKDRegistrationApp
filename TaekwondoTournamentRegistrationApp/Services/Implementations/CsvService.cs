using CsvHelper;
using System.Globalization;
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
            using (var csv = new CsvWriter(writer, CultureInfo.InvariantCulture))
            {
                csv.WriteRecords(registrations);
            }
            return _filePath;
        }
    }
}
