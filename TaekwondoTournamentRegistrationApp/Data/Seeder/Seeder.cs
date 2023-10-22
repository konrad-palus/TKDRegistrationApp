using TaekwondoTournamentRegistrationApp.Models.Entities;
using TKDRegistrationApp.Models.Entities;

namespace TKDRegistrationApp.Data.Seeder
{
    public static class Seeder
    {
        public static void Seed(ApplicationDbContext context)
        {
            context.Database.EnsureCreated();
            context.SaveChanges();
            if (!context.Categories.Any())
            {
                context.Categories.AddRange(new List<Category>()
                {
                    new Category()
                    {
                        From = 9,
                        To = 13,
                        Name = "Dzieci"
                    },
                    new Category()
                    {
                        From = 10,
                        To = 14,
                        Name = "Wczesna Młodzież"
                    },
                    new Category()
                    {
                        From = 15,
                        To = 18,
                        Name = "Młodzież"
                    },
                    new Category()
                    {
                        From = 19,
                        To = 45,
                        Name = "Seniorzy"
                    },
                });
                
            }

            if (!context.ApplicationSettings.Any())
            {
                context.ApplicationSettings.Add(new ApplicationSettings());
            }
            context.SaveChanges();
        }
    }
}
