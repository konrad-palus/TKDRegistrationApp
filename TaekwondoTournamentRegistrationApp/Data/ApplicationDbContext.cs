using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using TaekwondoTournamentRegistrationApp.Models.Entities;
using TKDRegistrationApp.Models.Entities;

namespace TKDRegistrationApp.Data
{
    public class ApplicationDbContext : IdentityDbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
            Database.EnsureCreated();
        }

        public DbSet<Competition> Competitions { get; set; }
        public DbSet<CompetitionRegistration> Registrations { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<ApplicationSettings> ApplicationSettings { get; set; }
        public DbSet<Exam> Exams { get; set; }
        public DbSet<ExamRegistration> ExaminationRegistrations { get; set; }
        public DbSet<About> About { get; set; }

    }
}