using TKDRegistrationApp.Models.Entities;

namespace TKDRegistrationApp.Interfaces
{
    public interface ICsvService
    {
        public string SaveRegistrationsToCsvFile(IEnumerable<Registration> registrations);
    }
}
