using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Processing;
using TaekwondoTournamentRegistrationApp.Models.Entities;
using TaekwondoTournamentRegistrationApp.Models.RequestModels;
using TaekwondoTournamentRegistrationApp.Models.ViewModels;
using TaekwondoTournamentRegistrationApp.Services.Implementations;
using TaekwondoTournamentRegistrationApp.Services.Interfaces;
using TaekwondoTournamentRegistrationApp.Services.Static;
using TKDRegistrationApp.Data;
using TKDRegistrationApp.Models.Entities;

namespace TKDRegistrationApp.Controllers
{
    [Authorize]
    public class CompetitionsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IEmailService _emailService;
        private readonly ICsvService _csvService;
        private readonly ApplicationSettings _settings;
        private readonly IWebHostEnvironment _webHostEnvironment;

        public CompetitionsController(ApplicationDbContext context,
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

        // GET: Competitions
        public async Task<IActionResult> Index()
        {
            return _context.Competitions != null ?
                        View(await _context.Competitions.ToListAsync()) :
                        Problem("Entity set 'ApplicationDbContext.Competitions'  is null.");
        }

        // GET: Competitions/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null || _context.Competitions == null)
            {
                return NotFound();
            }

            var competition = await _context.Competitions
                .Include(x => x.Registrations)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (competition == null)
            {
                return NotFound();
            }

            return View(new CompetitionManagementDetailsViewModel(competition));
        }

        // GET: Competitions/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Competitions/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("CompetitionName,CompetitionPlaceAddress,Description,PosterUrl,PosterFile,CompetitionDate,RegistrationDeadline,CompetitionType,Categories")] CreateCompetitionRequestModel competition)
        {
            if (ModelState.IsValid)
            {
                if (competition.PosterFile != null)
                {
                    var filename = Path.GetFileName(competition.PosterFile.FileName);
                    var filePath = Path.Combine(_webHostEnvironment.WebRootPath, "CompetitionPosters", filename);

                    using (var stream = competition.PosterFile.OpenReadStream())
                    {
                        ImageCompressor.CompressAndSaveImage(stream, filePath, Path.GetExtension(filename));
                    }

                    competition.PosterLocalFile = filename;
                }

                _context.Add(new Competition()
                {
                    CompetitionPlaceAddress = competition.CompetitionPlaceAddress,
                    CompetitionDate = competition.CompetitionDate,
                    RegistrationDeadline = competition.RegistrationDeadline,
                    CompetitionName = competition.CompetitionName,
                    Description = competition.Description,
                    PosterUrl = competition.PosterUrl ?? string.Empty,
                    PosterLocalFile = competition.PosterLocalFile ?? string.Empty,
                    CompetitionType = competition.CompetitionType,
                });

                await _context.SaveChangesAsync();
                TempData["Message"] = "Zawody zostały dodane pomyślnie.";
                return RedirectToAction(nameof(Index));
            }
            return View(competition);
        }

        // GET: Competitions/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null || _context.Competitions == null)
            {
                return NotFound();
            }

            var competition = await _context.Competitions.FindAsync(id);
            if (competition == null)
            {
                return NotFound();
            }
            var viewModel = new CreateCompetitionRequestModel()
            {
                CompetitionPlaceAddress = competition.CompetitionPlaceAddress,
                CompetitionDate = competition.CompetitionDate,
                RegistrationDeadline = competition.RegistrationDeadline,
                CompetitionName = competition.CompetitionName,
                Description = competition.Description,
                PosterUrl = competition.PosterUrl,
                PosterLocalFile= competition.PosterLocalFile,
            };
            return View(viewModel);
        }

        // POST: Competitions/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("CompetitionName,CompetitionPlaceAddress,Description,PosterUrl,PosterFile,PosterLocalFile,CompetitionDate,RegistrationDeadline")] CreateCompetitionRequestModel model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    var dbCompetition = await _context.Competitions.FindAsync(id) ?? throw new Exception("Zawody nie odnalezione");
                    if (model.PosterFile != null)
                    {
                        var oldLocalFilePath = Path.Combine(_webHostEnvironment.WebRootPath, "CompetitionPosters", dbCompetition.PosterLocalFile ?? "X.jpg");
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
                   
                    if (_settings.SendCompetitionDateChangedEmailNotification
                        && dbCompetition.CompetitionDate != model.CompetitionDate)
                    {
                        var recipients = _context.Registrations.Where(x => x.CompetitionId == id).Select(x => x.Email).ToHashSet();
                        foreach (var registeredParticipant in recipients)
                        {
                            await _emailService.SendEmailAsync(registeredParticipant, $"Zmiana terminu zawodów {model.CompetitionName}", $"<p style=\"font-size:1rem;\">Uprzejmie informujemy, że data odbycia się turnieju <strong>{model.CompetitionName}</strong> uległa zmianie. Aktualny termin to : <strong>{model.CompetitionDate.ToShortDateString()}</strong>.<br> Aby dowiedzieć się więcej skontaktuj się z nami poprzez email lub telefon.</br></p>{EmailContentProvider.ProvideEmailFooter()}", null);
                        }
                    }
                    if (_settings.SendCompetitionAddressChangedEmailNotification
                        && dbCompetition.CompetitionPlaceAddress != model.CompetitionPlaceAddress)
                    {
                        foreach (var registeredParticipant in _context.Registrations.Where(x => x.CompetitionId == id).Select(x => x.Email).ToHashSet())
                        {
                            await _emailService.SendEmailAsync(registeredParticipant, $"Zmiana miejsca odbycia zawodów {model.CompetitionName}", $"<p style=\"font-size:1rem;\">Uprzejmie informujemy, że miejsce odbycia się turnieju <strong>{model.CompetitionName}</strong> uległo zmianie.<br> Aktualny adres to : <strong>{model.CompetitionPlaceAddress}</strong>.<br> Aby dowiedzieć się więcej skontaktuj się z nami poprzez email lub telefon.</br></p>{EmailContentProvider.ProvideEmailFooter()}", null);
                        }
                    }

                    dbCompetition.PosterUrl = model.PosterUrl ?? string.Empty;
                    dbCompetition.CompetitionPlaceAddress = model.CompetitionPlaceAddress;
                    dbCompetition.CompetitionDate = model.CompetitionDate;
                    dbCompetition.RegistrationDeadline = model.RegistrationDeadline;
                    dbCompetition.Description = model.Description;
                    dbCompetition.CompetitionName = model.CompetitionName;
                    dbCompetition.PosterLocalFile = model.PosterLocalFile;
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

            var competition = await _context.Competitions
                .FirstOrDefaultAsync(m => m.Id == id);
            if (competition == null)
            {
                return NotFound();
            }

            return View(competition);
        }

        // POST: Competitions/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            if (_context.Competitions == null)
            {
                return Problem("Entity set 'ApplicationDbContext.Competitions'  is null.");
            }
            var competition = await _context.Competitions.FindAsync(id);
            if (competition != null)
            {
                var oldLocalFilePath = Path.Combine(_webHostEnvironment.WebRootPath, "CompetitionPosters", competition.PosterLocalFile ?? "x.jpg");
                if (System.IO.File.Exists(oldLocalFilePath))
                {
                    System.IO.File.Delete(oldLocalFilePath);
                }

                if (_settings.SendBackupRegistrationListUponCompetitionDeletion)
                {
                    var allRegistrationsForCompetition = _context.Registrations 
                    .Where(x => x.CompetitionId == id)
                    .ToList();
                    var filePath = _csvService.SaveCompetitionRegistrationsToCsvFile(allRegistrationsForCompetition, _webHostEnvironment.WebRootPath, competition.CompetitionName);
                    await _emailService.SendEmailAsync(_context.Users.First()!.Email, $"Kopia zapasowa wykonana podczas usunięcia zawodów - Zapisy na turniej {competition.CompetitionName}", $"Podczas usuwania zawodów dostaniesz kopię zapasową ostatniej aktualnej wersji listy zapisanych zawodników. Aby zmienić to ustawienie udaj się do panelu Ustawienia na swoim koncie Administratora.Plik zawierający zapisy jest w załączniku", filePath);

                    System.IO.File.Delete(filePath);
                }

                if (_settings.SendEventCancellationNotificationUponCompetitionDeletionPriorToEventDate
                    && DateTime.UtcNow < competition.CompetitionDate)
                {
                    foreach (var registeredParticipant in _context.Registrations.Where(x => x.CompetitionId == id).Select(x => x.Email).ToHashSet())
                    {
                        await _emailService.SendEmailAsync(registeredParticipant, $"Informacja o odwołaniu zawodów {competition.CompetitionName}", $"<p style=\"font-size:1rem;\">Z przykrością informujemy, że wydarzenie <strong>{competition.CompetitionName}</strong> zostaje odwołane.<br> Aby dowiedzieć się więcej skontaktuj się z nami poprzez email lub telefon.<br></p>{EmailContentProvider.ProvideEmailFooter()}", null);
                    }
                }
                _context.Competitions.Remove(competition);
            }
            TempData["Message"] = "Zawody usunięte pomyślnie.";
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> SendCurrentCompetitionDataToEmail(int competitionId)
        {
            var competition = _context.Competitions.Find(competitionId)
                ?? throw new Exception("Zawody nie znalezione");
            
            var allRegistrationsForCompetition = _context.Registrations 
                .Where(x => x.CompetitionId == competitionId)
                .ToList();
            var filePath = _csvService.SaveCompetitionRegistrationsToCsvFile(allRegistrationsForCompetition, _webHostEnvironment.WebRootPath, competition.CompetitionName);
            await _emailService.SendEmailAsync(_context.Users.First()!.Email, $"Zapisy na turniej {competition.CompetitionName}", "Plik zawierający zapisy jest w załączniku", filePath);
            System.IO.File.Delete(filePath);
            TempData["Message"] = "Email z listą rejestracji został wysłany pomyślnie. Sprawdź skrzynkę mailową Konta Administratora.";
            return RedirectToAction(nameof(Details), new { id = competitionId } );
        }

        public IActionResult SendGroupEmail(int id)
        {
            var competition = _context.Competitions.Find(id)
                ?? throw new Exception("Zawody nie znalezione");

            var viewModel = new SendGroupCompetitionEmailRequestModel { CompetitionId = id, EventName = competition.CompetitionName };
            return View("GroupEmail", viewModel);
        }

        [HttpPost]
        public async Task<IActionResult> SendGroupEmail(SendGroupCompetitionEmailRequestModel model)
        {
            if (!ModelState.IsValid)
            {
                return View("GroupEmail", model);
            }
            var competition = _context.Competitions
                .Include(x => x.Registrations)
                .FirstOrDefault(x => x.Id == model.CompetitionId)
                ?? throw new Exception("Zawody nie znalezione");

            var emailRecipients = competition.Registrations.Select(x => x.Email).ToHashSet();
            emailRecipients.Add(_context.Users.First()!.Email);
            foreach (var emailRecipient in emailRecipients)
            {
                await _emailService.SendEmailAsync(emailRecipient, model.Subject, $"<p style=\"font-size:1rem;\">{model.Content}</p>" + EmailContentProvider.ProvideEmailFooter(), null);
            }
            TempData["Message"] = "Wiadomość wysłana poprawnie! Wysłaliśmy jej kopię również na Twoją skrzynkę pocztową.";
            return RedirectToAction("Details", new { id = model.CompetitionId });
        }

        private bool CompetitionExists(int id)
        {
            return (_context.Competitions?.Any(e => e.Id == id)).GetValueOrDefault();
        }
    }
}
