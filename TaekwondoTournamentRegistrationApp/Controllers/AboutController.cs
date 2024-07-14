using Microsoft.AspNetCore.Mvc;
using TKDRegistrationApp.Data;

namespace TaekwondoTournamentRegistrationApp.Controllers
{
    public class AboutController :  Controller
    {
        private readonly ApplicationDbContext _context;

        public AboutController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Camp()
        {
            return View();
        }

        public IActionResult Contact()
        {
            return View();
        }
    }
}
