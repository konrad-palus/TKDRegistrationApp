using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using TaekwondoTournamentRegistrationApp.Models.ViewModels;
using TaekwondoTournamentRegistrationApp.Services.Interfaces;
using TaekwondoTournamentRegistrationApp.Services.Static;
using TKDRegistrationApp.Data;
using TKDRegistrationApp.Models.Entities;
using TKDRegistrationApp.Models.RequestModels;
using TKDRegistrationApp.Models.ViewModels;

namespace TKDRegistrationApp.Controllers
{
    public class RegistrationController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IEmailService _emailService;

        public RegistrationController(ApplicationDbContext context, IEmailService emailService)
        {
            _context = context;
            _emailService = emailService;
        }

        public ActionResult Index()
        {
            var viewModel = new RegistrationIndexPageViewModel() // TR 30.10.23 Żeby guzik rejestracji był disabled i miał inną treść jeśli termin zapisów już jest przekroczony na indeksie
            {
                CompetitionViewModels = _context.Competitions.ToList().ConvertAll(x => new CompetitionViewModel()
                {
                    CompetitionId = x.Id,
                    CompetitionName = x.CompetitionName,
                    CompetitionAddress = x.CompetitionPlaceAddress,
                    CompetitionDate = x.CompetitionDate,
                    RegistrationDeadline = x.RegistrationDeadline,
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

            var viewModel = new RegistrationRequestModel()
            {
                CompetitionId = competitionId,
                CompetitionName = competition.CompetitionName,
                CompetitionDate = competition.CompetitionDate,
                RegistrationDeadline = competition.RegistrationDeadline,
                CompetitionType = competition.CompetitionType,
                PosterUrl = competition.PosterUrl,
                PosterLocalFile = competition.PosterLocalFile,
            };

            ViewBag.CategoryOptions = categoryOptions;

            return View(viewModel);
        }

        [HttpPost]
        public async Task<IActionResult> RegisterAsync(RegistrationRequestModel requestModel)
        {
            if (ModelState.IsValid && DateTime.Now < requestModel.RegistrationDeadline)
            {
                bool isAlreadyRegistered = _context.Registrations.Any(x => x.FirstName == requestModel.FirstName
                    && x.LastName == requestModel.LastName
                    && x.CompetitionId == requestModel.CompetitionId);

                var competition = await _context.Competitions.FindAsync(requestModel.CompetitionId) ?? throw new Exception("Zawody nie znalezione");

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
                    int ageCategory = int.Parse(requestModel.AgeCategory);
                    var ageCategoryName = competition.CompetitionType == CompetitionType.Taekwondo ? ((TaekwondoAgeCategories)ageCategory).GetDisplayName() : ((KickBoxingAgeCategories)ageCategory).GetDisplayName();
                    var categoryNames = competition.CompetitionType == CompetitionType.Taekwondo ? requestModel.Categories.ConvertAll(x => ((TaekwondoCategories)int.Parse(x)).GetDisplayName()) : requestModel.Categories.ConvertAll(x => ((KickBoxingCategories)int.Parse(x)).GetDisplayName());
                    await _emailService.SendEmailAsync(requestModel.Email, $"Potwierdzenie rejestracji na {competition.CompetitionName}", $"<h3 class=\"mb-2\">Z radością informujemy, że będziemy mieli przyjemność gościć Cię na liście uczestników naszych zawodów,&nbsp;{requestModel.FirstName}!</h3><br><p style=\"font-size:0.9rem;\">Ta wiadomość stanowi potwierdzenie Twojej rejestracji na <strong>{competition.CompetitionName}</strong>.<br>Twoja rejestracja obejmuje Kategorie :<strong><br>{string.Join("<br>", categoryNames)}</strong><br> w Kategorii Wiekowej: <strong>{ageCategoryName}</strong>.<br>Termin zawodów to: <strong>{competition.CompetitionDate.ToShortDateString()}</strong>. <br>Adres zawodów to: <strong>{competition.CompetitionPlaceAddress}</strong>.<br></p><h3 class=\"mt-2\">Do zobaczenia!</h3>{EmailContentProvider.ProvideEmailFooter()}", null);

                    ViewBag.CompetitionId = competition.Id;

                    var genderSpecificSuccessMessageBeginning = int.Parse(requestModel.Gender) == (int)Gender.Kobieta ? $"Zawodniczka {requestModel.FirstName} {requestModel.LastName} została pomyślnie zarejestrowana " : $"Zawodnik {requestModel.FirstName} {requestModel.LastName} został pomyślnie zarejestrowany";
                    return View("Result", new ResultMessageViewModel()
                    {
                        IsPositive = true,
                        Message = $"<p>{genderSpecificSuccessMessageBeginning} na turniej : <br><br> {_context.Competitions.Find(requestModel.CompetitionId)!.CompetitionName}.<br><hr /> </p><p style\"font-size:0.8rem;font-weight:400;\">Wysłaliśmy również powiadomienie email na adres podany podczas rejestracji.</p>"
                    });
                }
                else
                {
                    return View("Result", new ResultMessageViewModel()
                    {
                        IsPositive = false,
                        Message = "Zawodnik jest już zarejestrowany na podane zawody."
                    });
                }
            }
            ViewBag.Message = "Upewnij się, że pola formularza są wypełnione poprawnie.";
            return View(requestModel);
        }

        public IActionResult ViewRodoRegulations()
        {
            return View("RODO", new RODOViewModel());
        }
    }
}
