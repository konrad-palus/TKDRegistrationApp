using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TaekwondoTournamentRegistrationApp.Services.Interfaces;
using TKDRegistrationApp.Data;
using TKDRegistrationApp.Models.Entities;

namespace TKDRegistrationApp.Controllers
{
    public class CompetitionsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IEmailService _emailService;
        private readonly ICsvService _csvService;

        public CompetitionsController(ApplicationDbContext context, ICsvService csvService, IEmailService emailService)
        {
            _context = context;
            _csvService = csvService;
            _emailService = emailService;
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
                .FirstOrDefaultAsync(m => m.Id == id);
            if (competition == null)
            {
                return NotFound();
            }

            return View(competition);
        }

        // GET: Competitions/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Competitions/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,CompetitionName,CompetitionPlaceAddress,Description,PosterUrl,CompetitionDate", "CompetitionType")] Competition competition)
        {
            if (ModelState.IsValid)
            {
                _context.Add(competition);
                await _context.SaveChangesAsync();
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
            return View(competition);
        }

        // POST: Competitions/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,CompetitionName,CompetitionPlaceAddress,Description,PosterUrl,CompetitionDate,CompetitionType,Categories")] Competition competition)
        {
            if (id != competition.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(competition);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!CompetitionExists(competition.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            return View(competition);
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
                _context.Competitions.Remove(competition);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SendCurrentCompetitionDataToEmail(int competitionId)
        {
            var competition = _context.Competitions.Find(competitionId)
                ?? throw new Exception("Zawody nie znalezione");
            
            var allRegistrationsForCompetition = _context.Registrations
                .Where(x => x.CompetitionId == competitionId)
                .ToList();

            var filePath = _csvService.SaveRegistrationsToCsvFile(allRegistrationsForCompetition);

            await _emailService.SendEmailAsync(_context.Users.First()!.Email, $"Zapisy na turniej {competition.CompetitionName}", "Plik zawierający zapisy jest w załączniku", filePath);
            return RedirectToAction(nameof(Details), new { id = competitionId } );
        }

        private bool CompetitionExists(int id)
        {
            return (_context.Competitions?.Any(e => e.Id == id)).GetValueOrDefault();
        }
    }
}
