using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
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
                    CompetitionLocalPosterFile = x.PosterLocalFile
                })
            };

            return View(viewModel);
        }

        public IActionResult Register([FromQuery]int competitionId)
        {
            var competition = _context.Competitions.Find(competitionId) ?? throw new Exception("Zawody nie znalezione");

            var viewModel = new RegistrationViewModel()
            {
                CompetitionId = competitionId,
                Categories = new SelectList(_context.Categories, "Id", "FullName", "1"),
                CompetitionName = competition.CompetitionName,
                CompetitionDate = competition.CompetitionDate,
            };
            return View(viewModel);
        }

        [HttpPost]
        public IActionResult Register(RegistrationRequestModel requestModel)
        {
            if(ModelState.IsValid)
            {
                if(!_context.Registrations.Any(x => x.FirstName == requestModel.FirstName 
                && x.LastName == requestModel.LastName
                && x.CompetitionId == requestModel.CompetitionId))
                {
                    _context.Registrations.Add(new Registration()
                    {
                        CategoryId = requestModel.CategoryId,
                        ClubName = requestModel.ClubName,
                        CompetitionId = requestModel.CompetitionId,
                        Email = requestModel.Email,
                        FirstName = requestModel.FirstName,
                        LastName = requestModel.LastName,
                    });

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
            return View("");
        }
    }
}
