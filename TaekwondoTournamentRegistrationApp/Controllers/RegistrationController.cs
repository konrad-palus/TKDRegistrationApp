using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using TaekwondoTournamentRegistrationApp.Models.ViewModels;
using TKDRegistrationApp.Data;
using TKDRegistrationApp.Models.Entities;
using TKDRegistrationApp.Models.RequestModels;
using TKDRegistrationApp.Models.ViewModels;

namespace TKDRegistrationApp.Controllers
{
    public class RegistrationController : Controller
    {
        private readonly ApplicationDbContext _context;

        public RegistrationController(ApplicationDbContext context)
        {
            _context = context;
        }

        public ActionResult Index()
        {
            var viewModel = new RegistrationIndexPageViewModel() 
            {
                CompetitionViewModels = _context.Competitions.ToList().ConvertAll(x => new CompetitionViewModel()
                {
                    CompetitionId = x.Id,
                    CompetitionName = x.CompetitionName,
                    CompetitionAddress = x.CompetitionPlaceAddress,
                    CompetitionDate = x.CompetitionDate,
                    Description = x.Description,
                    CompetitionPosterUrl = x.PosterUrl,
                    CompetitionLocalPosterFile = x.PosterLocalFile,
                    CompetitionType = x.CompetitionType,
                })
            };

            return View(viewModel);
        }

        public IActionResult Register([FromQuery] int competitionId)
        {
            var competition = _context.Competitions
                                       .Include(c => c.Categories)
                                       .FirstOrDefault(c => c.Id == competitionId)
                                       ?? throw new Exception("Zawody nie znalezione");

            var categoryOptions = new SelectList(competition.Categories, "Id", "FullName");

            var viewModel = new RegistrationViewModel()
            {
                CompetitionId = competitionId,
                CompetitionName = competition.CompetitionName,
                CompetitionDate = competition.CompetitionDate,
                CompetitionType = competition.CompetitionType,
            };

            ViewBag.CategoryOptions = categoryOptions;

            return View(viewModel);
        }

        [HttpPost]
        public IActionResult Register(RegistrationRequestModel requestModel)
        {
            if (!requestModel.RodoAccepted)
            {
                ModelState.AddModelError("RodoAccepted", "Przed rejestracją wymagane jest zaakceptowanie warunków RODO");
            }

            if (ModelState.IsValid)
            {
                bool isAlreadyRegistered = _context.Registrations.Any(x => x.FirstName == requestModel.FirstName
                    && x.LastName == requestModel.LastName
                    && x.CompetitionId == requestModel.CompetitionId);

                if (!isAlreadyRegistered)
                {
                    foreach (var category in requestModel.Categories)
                    {
                        int categoryId;
                        if (int.TryParse(category, out categoryId))
                        {
                            _context.Registrations.Add(new Registration()
                            {
                                CategoryId = categoryId,
                                ClubName = requestModel.ClubName,
                                CompetitionId = requestModel.CompetitionId,
                                Email = requestModel.Email,
                                FirstName = requestModel.FirstName,
                                LastName = requestModel.LastName,
                                Weight = requestModel.Weight,
                                Height = requestModel.Height,
                                AgeCategory = requestModel.AgeCategory,
                                Age = requestModel.Age,
                                Gender = requestModel.Gender,
                                RodoAccepted = requestModel.RodoAccepted,
                            });
                        }
                    }
                    _context.SaveChanges();
                    return View("Result", new ResultMessageViewModel()
                    {
                        IsPositive = true,
                        Message = $"Zawodnik {requestModel.FirstName} {requestModel.LastName} został pomyślnie zarejestrowany na turniej {_context.Competitions.Find(requestModel.CompetitionId)!.CompetitionName}. Wysłaliśmy również powiadomienie email na adres podany podczas rejestracji."
                    });
                }
                else
                {
                    return View("Result", new ResultMessageViewModel()
                    {
                        IsPositive = false,
                        Message = "Zawodnik jest już zarejestrowany na podane zawody w danej kategorii."
                    });
                }
            }
            return View("Result", new ResultMessageViewModel());
        }

        public IActionResult ViewRodoRegulations() 
        {
            return View("RODO", new RODOViewModel());
        }
    }
}
