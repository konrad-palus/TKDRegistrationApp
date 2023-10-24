using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TaekwondoTournamentRegistrationApp.Models.Entities;
using TKDRegistrationApp.Data;

namespace TaekwondoTournamentRegistrationApp.Controllers
{
    [Authorize]
    public class SettingsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public SettingsController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var settings = await _context.ApplicationSettings.FirstOrDefaultAsync();
            return View(settings);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(ApplicationSettings settings)
        {
            _context.Update(settings);
            await _context.SaveChangesAsync();
            TempData["Message"] = "Ustawienia zapisane pomyślnie.";
            return View("Index", settings);
        }
    }
}
