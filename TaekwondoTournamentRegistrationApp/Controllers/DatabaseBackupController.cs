using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TaekwondoTournamentRegistrationApp.Services.Interfaces;
using TKDRegistrationApp.Data;

namespace TaekwondoTournamentRegistrationApp.Controllers
{
    public class DatabaseBackupController : Controller
    {
        private readonly IEmailService _emailService;
        
        private readonly ICsvService _csvService;
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _webHostEnvironment;

        private string _currentEvent; // do exów na email

        public DatabaseBackupController(IEmailService emailService, ApplicationDbContext applicationDbContext, ICsvService csvService, IWebHostEnvironment webHostEnvironment)
        {
            _emailService = emailService;
            _context = applicationDbContext;
            _csvService = csvService;
            _webHostEnvironment = webHostEnvironment;
        }

        [HttpGet]
        public async Task<IActionResult> Backup()
        {
            try
            {
                foreach (var competition in await _context.Competitions.Include(x => x.Registrations).ToListAsync())
                {
                    _currentEvent = competition.CompetitionName;
                    var allRegistrationsForCompetition = competition.Registrations;
                    var filePath = _csvService.SaveCompetitionRegistrationsToCsvFile(allRegistrationsForCompetition, _webHostEnvironment.WebRootPath, competition.CompetitionName);
                    await _emailService.SendEmailAsync("kontakt@codebluesolutions.pl", $"--BACKUP--Zapisy na turniej {competition.CompetitionName}", "--URUCHIOMIŁEŚ PRODECURĘ BACKUP-- Plik zawierający zapisy jest w załączniku", filePath);
                    System.IO.File.Delete(filePath);
                }
                foreach (var exam in await _context.Exams.Include(x => x.Registrations).ToListAsync())
                {
                    _currentEvent = exam.ExamName;
                    var allRegistrationsForExam = exam.Registrations;
                    var filePath = _csvService.SaveExamRegistrationsToCsvFile(allRegistrationsForExam, _webHostEnvironment.WebRootPath, exam.ExamName);
                    await _emailService.SendEmailAsync("kontakt@codebluesolutions.pl", $"--BACKUP--Zapisy na turniej {exam.ExamName}", "--URUCHOMIŁEŚ PRODECURĘ BACKUP-- Plik zawierający zapisy jest w załączniku", filePath);
                    System.IO.File.Delete(filePath);
                }

                string backupDbFileName = $"Database_Backup_{DateTime.Now.Month}_{DateTime.Now.Day}_{DateTime.Now.Hour}_{DateTime.Now.Minute}.db";
                System.IO.File.Copy("Database.db", backupDbFileName, true);

                await _emailService.SendEmailAsync("kontakt@codebluesolutions.pl", "KSMISTRAL DatabaseBackup", "Backup KSMISTRAL Db in attachment", backupDbFileName);

                System.IO.File.Delete(backupDbFileName);
                return RedirectToAction("Index","Registration");
            }
            catch (Exception ex)
            {
                await _emailService.SendEmailAsync("kontakt@codebluesolutions.pl", $"--BACKUP-KSMISTRAL-EXCEPTION-{_currentEvent}-", $"{ex}", null);
                return RedirectToAction("Index", "About");
            }
        }

        [HttpGet]
        public async Task<IActionResult> Restore()
        {
            try
            {
                var SQLRestoreStrings = new List<string>(){
                    "TU WSTAW SQL Z BACKUPOWEJ BAZY DANYCH",
                    "TU WSTAW SQL Z BACKUPOWEJ BAZY DANYCH",
                    "TU WSTAW SQL Z BACKUPOWEJ BAZY DANYCH",
                };

                foreach (var SQLRestoreString in SQLRestoreStrings)
                {
                    await _context.Database.ExecuteSqlRawAsync(SQLRestoreString);
                }

                return RedirectToAction("Index", "Registration");
            }
            catch (Exception ex)
            {
                await _emailService.SendEmailAsync("kontakt@codebluesolutions.pl", $"--RESTORE-KSMISTRAL-EXCEPTION--", $"{ex}", null);
                return RedirectToAction("Index", "About");
            }
        }

        [HttpGet]
        public async Task<IActionResult> Version()
        {
            var currentDbConnectionString = _context.Database.GetConnectionString();

            await _emailService.SendEmailAsync("kontakt@codebluesolutions.pl", $"--KSMISTRAL DB VERSION CHECK--", $"{currentDbConnectionString}", null);

            return RedirectToAction("Index", "Registration");
        }
    }
}
