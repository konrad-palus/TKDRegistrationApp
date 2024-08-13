using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TaekwondoTournamentRegistrationApp.Models.Entities;
using TaekwondoTournamentRegistrationApp.Models.RequestModels;
using TaekwondoTournamentRegistrationApp.Models.ViewModels;
using TaekwondoTournamentRegistrationApp.Services.Interfaces;
using TaekwondoTournamentRegistrationApp.Services.Static;
using TKDRegistrationApp.Data;
using System.IO;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Formats;
using SixLabors.ImageSharp.Processing;
using SixLabors.ImageSharp.PixelFormats;
using TaekwondoTournamentRegistrationApp.Services.Implementations;

namespace TaekwondoTournamentRegistrationApp.Controllers
{
    [Authorize]
    public class ExamsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IEmailService _emailService;
        private readonly ICsvService _csvService;
        private readonly ApplicationSettings _settings;
        private readonly IWebHostEnvironment _webHostEnvironment;

        public ExamsController(ApplicationDbContext context,
            ICsvService csvService,
            IEmailService emailService,
            IWebHostEnvironment webHostEnvironment)
        {
            _context = context;
            _csvService = csvService;
            _emailService = emailService;
            _settings = _context.ApplicationSettings.Single();
            _webHostEnvironment = webHostEnvironment;
        }

        // GET: Exams
        public async Task<IActionResult> Index()
        {
            return _context.Exams != null ?
                        View(await _context.Exams.ToListAsync()) :
                        Problem("Entity set 'ApplicationDbContext.Exams'  is null.");
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null || _context.Competitions == null)
            {
                return NotFound();
            }

            var exam = await _context.Exams
                .Include(x => x.Registrations)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (exam == null)
            {
                return NotFound();
            }

            return View(new ExamManagementDetailsViewModel(exam));
        }

        // GET: Exam/Create
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("ExamName,ExamPlaceAddress,Description,PosterUrl,PosterFile,ExamDate,RegistrationDeadline")] CreateExamRequestModel examRequestModel)
        {
            if (ModelState.IsValid)
            {
                if (examRequestModel.PosterFile != null)
                {
                    var filename = Path.GetFileName(examRequestModel.PosterFile.FileName);
                    var filePath = Path.Combine(_webHostEnvironment.WebRootPath, "CompetitionPosters", filename);

                    using (var inputStream = examRequestModel.PosterFile.OpenReadStream())
                    {
                        ImageCompressor.CompressAndSaveImage(inputStream, filePath, Path.GetExtension(filename));
                    }

                    examRequestModel.PosterLocalFile = filename;
                }

                _context.Add(new Exam()
                {
                    ExamPlaceAddress = examRequestModel.ExamPlaceAddress,
                    ExamDate = examRequestModel.ExamDate,
                    RegistrationDeadline = examRequestModel.RegistrationDeadline,
                    ExamName = examRequestModel.ExamName,
                    Description = examRequestModel.Description,
                    PosterUrl = examRequestModel.PosterUrl ?? string.Empty,
                    PosterLocalFile = examRequestModel.PosterLocalFile ?? string.Empty,
                });

                TempData["Message"] = "Egzamin został dodany pomyślnie.";
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(examRequestModel);
        }

        // GET: Competitions/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null || _context.Exams == null)
            {
                return NotFound();
            }

            var exam = await _context.Exams.FindAsync(id);
            if (exam == null)
            {
                return NotFound();
            }
            var viewModel = new CreateExamRequestModel()
            {
                ExamPlaceAddress = exam.ExamPlaceAddress,
                ExamDate = exam.ExamDate,
                RegistrationDeadline = exam.RegistrationDeadline,
                ExamName = exam.ExamName,
                Description = exam.Description,
                PosterUrl = exam.PosterUrl,
                PosterLocalFile = exam.PosterLocalFile,
            };
            return View(viewModel);
        }

        // POST: Competitions/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("ExamName,ExamPlaceAddress,Description,PosterUrl,PosterFile,PosterLocalFile,ExamDate,RegistrationDeadline")] CreateExamRequestModel model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    var dbExam = await _context.Exams.FindAsync(id) ?? throw new Exception("Egzamin nie odnaleziony");
                    if (model.PosterFile != null)
                    {
                        var oldLocalFilePath = Path.Combine(_webHostEnvironment.WebRootPath, "CompetitionPosters", dbExam.PosterLocalFile ?? "x.jpg");
                        if (System.IO.File.Exists(oldLocalFilePath))
                        {
                            System.IO.File.Delete(oldLocalFilePath);
                        }
                        var filename = Path.GetFileName(model.PosterFile.FileName);
                        var filePath = Path.Combine(_webHostEnvironment.WebRootPath, "CompetitionPosters", filename);
                        using var stream = new FileStream(filePath, FileMode.Create);
                        await model.PosterFile.CopyToAsync(stream);
                        model.PosterLocalFile = filename;
                        model.PosterUrl = string.Empty;
                    }

                    if (_settings.SendExamDateChangedEmailNotification
                        && dbExam.ExamDate != model.ExamDate)
                    {
                        var recipients = _context.Registrations.Where(x => x.CompetitionId == id).Select(x => x.Email).ToHashSet();
                        foreach (var registeredParticipant in recipients)
                        {
                            await _emailService.SendEmailAsync(registeredParticipant, $"Zmiana terminu egzaminu {model.ExamName}", $"<p style=\"font-size:1rem;\">Uprzejmie informujemy, że data odbycia się egzaminu <strong>{model.ExamName}</strong> uległa zmianie. Aktualny termin to : <strong>{model.ExamDate:g}</strong>.<br> Aby dowiedzieć się więcej skontaktuj się z nami poprzez email lub telefon.</br></p>{EmailContentProvider.ProvideEmailFooter()}", null);
                        }
                    }
                    if (_settings.SendExamAddressChangedEmailNotification
                        && dbExam.ExamPlaceAddress != model.ExamPlaceAddress)
                    {
                        foreach (var registeredParticipant in _context.Registrations.Where(x => x.CompetitionId == id).Select(x => x.Email).ToHashSet())
                        {
                            await _emailService.SendEmailAsync(registeredParticipant, $"Zmiana adresu egzaminu {model.ExamName}", $"<p style=\"font-size:1rem;\">Uprzejmie informujemy, że miejsce odbycia się egzaminu <strong>{model.ExamName}</strong> uległo zmianie.<br> Aktualny adres to : <strong>{model.ExamPlaceAddress}</strong>.<br> Aby dowiedzieć się więcej skontaktuj się z nami poprzez email lub telefon.</br></p>{EmailContentProvider.ProvideEmailFooter()}", null);
                        }
                    }

                    dbExam.PosterUrl = model.PosterUrl ?? string.Empty;
                    dbExam.ExamPlaceAddress = model.ExamPlaceAddress;
                    dbExam.ExamDate = model.ExamDate;
                    dbExam.RegistrationDeadline = model.RegistrationDeadline;
                    dbExam.Description = model.Description;
                    dbExam.ExamName = model.ExamName;
                    dbExam.PosterLocalFile = model.PosterLocalFile;
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    throw;
                }
                return RedirectToAction(nameof(Index));
            }
            return View(model);
        }

        // GET: Competitions/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null || _context.Competitions == null)
            {
                return NotFound();
            }

            var exam = await _context.Exams
                .FirstOrDefaultAsync(m => m.Id == id);
            if (exam == null)
            {
                return NotFound();
            }

            return View(exam);
        }

        // POST: Competitions/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            if (_context.Exams == null)
            {
                return Problem("Entity set 'ApplicationDbContext.Exams'  is null.");
            }
            var exam = await _context.Exams.FindAsync(id);
            if (exam != null)
            {
                var oldLocalFilePath = Path.Combine(_webHostEnvironment.WebRootPath, "CompetitionPosters", exam.PosterLocalFile ?? "x.jpg");
                if (System.IO.File.Exists(oldLocalFilePath))
                {
                    System.IO.File.Delete(oldLocalFilePath);
                }

                if (_settings.SendBackupExamRegistrationListUponExamDeletion)
                {
                    var allRegistrations = _context.ExaminationRegistrations
                    .Where(x => x.ExamId == id)
                    .ToList();
                    var filePath = _csvService.SaveExamRegistrationsToCsvFile(allRegistrations, _webHostEnvironment.WebRootPath, exam.ExamName);
                    await _emailService.SendEmailAsync(_context.Users.First()!.Email, $"Kopia zapasowa wykonana podczas usunięcia egzaminu - Zapisy na egzamin {exam.ExamName}", $"Podczas usuwania egzaminu dostaniesz kopię zapasową ostatniej aktualnej wersji listy uczestników. Aby zmienić to ustawienie udaj się do panelu Ustawienia na swoim koncie Administratora.Plik zawierający zapisy jest w załączniku", filePath);

                    System.IO.File.Delete(filePath);
                }

                if (_settings.SendEventCancellationNotificationUponExamDeletionPriorToEventDate
                    && DateTime.UtcNow < exam.ExamDate)
                {
                    foreach (var registeredParticipant in _context.Registrations.Where(x => x.CompetitionId == id).Select(x => x.Email).ToHashSet())
                    {
                        await _emailService.SendEmailAsync(registeredParticipant, $"Informacja o odwołaniu egzaminu {exam.ExamName}", $"<p style=\"font-size:1rem;\">Z przykrością informujemy, że wydarzenie <strong>{exam.ExamName}</strong> zostaje odwołane.<br> Aby dowiedzieć się więcej skontaktuj się z nami poprzez email lub telefon.<br></p>{EmailContentProvider.ProvideEmailFooter()}", null);
                    }
                }
                _context.Exams.Remove(exam);
            }
            TempData["Message"] = "Egzamin usunięty pomyślnie.";
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SendCurrentExamDataToEmail(int id)
        {
            var exam = _context.Exams.Find(id)
                ?? throw new Exception("Egzamin nie znaleziony");

            var allRegistrationsForCompetition = _context.ExaminationRegistrations
                .Where(x => x.ExamId == id)
                .ToList();

            var filePath = _csvService.SaveExamRegistrationsToCsvFile(allRegistrationsForCompetition,_webHostEnvironment.WebRootPath , exam.ExamName);
            await _emailService.SendEmailAsync(_context.Users.First()!.Email, $"Zapisy na egzamin {exam.ExamName}", "Plik zawierający zapisy jest w załączniku", filePath);
            System.IO.File.Delete(filePath);
            TempData["Message"] = "Email z listą rejestracji został wysłany pomyślnie. Sprawdź skrzynkę mailową Konta Administratora.";
            return RedirectToAction(nameof(Details), new { id = id });
        }

        public IActionResult SendGroupEmail(int id)
        {
            var exam = _context.Exams.Find(id)
                ?? throw new Exception("Egzamin nie znaleziony");

            var viewModel = new GroupExamEmailModel { ExamId = id, ExamName = exam.ExamName };
            return View("GroupEmail", viewModel);
        }

        [HttpPost]
        public async Task<IActionResult> SendGroupEmail(GroupExamEmailModel model)
        {
            if (!ModelState.IsValid)
            {
                return View("GroupEmail", model);
            }
            var exam = _context.Exams
                .Include(x => x.Registrations)
                .FirstOrDefault(x => x.Id == model.ExamId)
                ?? throw new Exception("Egzamin nie znaleziony");

            var emailRecipients = exam.Registrations.Select(x => x.Email).ToHashSet();
            emailRecipients.Add(_context.Users.First()!.Email);
            foreach (var emailRecipient in emailRecipients)
            {
                await _emailService.SendEmailAsync(emailRecipient, model.Subject, $"<p style=\"font-size:1rem;\">{model.Content}</p>" + EmailContentProvider.ProvideEmailFooter(), null);
            }
            TempData["Message"] = "Wiadomość wysłana poprawnie! Wysłaliśmy jej kopię również na Twoją skrzynkę pocztową.";
            return RedirectToAction("Details", new { id = model.ExamId });
        }
    }
}
