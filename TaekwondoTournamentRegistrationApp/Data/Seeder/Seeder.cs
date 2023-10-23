using TaekwondoTournamentRegistrationApp.Models.Entities;
using TKDRegistrationApp.Models.Entities;
using System.Linq;
using System.Collections.Generic;

namespace TKDRegistrationApp.Data.Seeder
{
    public static class Seeder
    {
        public static void Seed(ApplicationDbContext context)
        {
            context.Database.EnsureCreated();

            if (!context.Categories.Any())
            {
                context.Categories.AddRange(new List<Category>()
                {
                    new Category() { Id = 1, From = 7, To = 9, Name = "Dzieci" },
                    new Category() { Id = 2, From = 10, To = 12, Name = "Kadeci Młodsi" },
                    new Category() { Id = 3, From = 13, To = 15, Name = "Kadet Starszy" },
                    new Category() { Id = 4, From = 16, To = 18, Name = "Juniorzy" },
                    new Category() { Id = 5, From = 19, To = 23, Name = "Młodzieżowcy" },
                    new Category() { Id = 6, From = 19, To = 40, Name = "Seniorzy" },
                    new Category() { Id = 7, From = 41, To = 55, Name = "Mastersi" },

                    new Category() { Id = 8, From = 6, To = 8, Name = "Dziecko Młodsze" },
                    new Category() { Id = 9, From = 9, To = 11, Name = "Dziecko Starsze" },
                    new Category() { Id = 10, From = 12, To = 14, Name = "Kadet Młodszy" }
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
