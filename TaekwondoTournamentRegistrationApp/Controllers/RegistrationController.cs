using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using TaekwondoTournamentRegistrationApp.Models.Entities;
using TaekwondoTournamentRegistrationApp.Models.RequestModels;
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
            var viewModel = new RegistrationIndexPageViewModel()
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
                }),
                ExamViewModels = _context.Exams.ToList().ConvertAll(x => new ExamViewModel()
                {
                    ExamAddress = x.ExamPlaceAddress,
                    ExamDate = x.ExamDate,
                    ExamName = x.ExamName,
                    Description = x.Description,
                    ExamId = x.Id,
                    ExamLocalPosterFile = x.PosterLocalFile,
                    ExamPosterUrl = x.PosterUrl,
                    RegistrationDeadline = x.RegistrationDeadline,
                })
            };
            return View(viewModel);
        }

        // EXAMS

        [HttpGet]
        public IActionResult ExamRegister(int id)
        {
            var exam = _context.Exams.Find(id) 
                ?? throw new Exception("Egzamin nie znaleziony");

            return View("ExamRegisterFirstPage", new ExamRegistrationFirstPageRequestModel()
            {
                ExamId = id,
                ExamName = exam.ExamName,
                ExamDate = exam.ExamDate,
                ExamPlaceAddress = exam.ExamPlaceAddress,
                RegistrationDeadline = exam.RegistrationDeadline,
                PosterLocalFile = exam.PosterLocalFile,
                PosterUrl = exam.PosterUrl,
            });
        }

        [HttpPost]
        public IActionResult ExamRegisterFirstPage(ExamRegistrationFirstPageRequestModel model)
        {
            if (ModelState.IsValid)
            {
                var secondPageViewModel = new ExamRegistrationRequestModel(model);

                if (model.Age >= 13)
                {
                    var resultList = (int[])Enum.GetValues(typeof(UczniowskieSeniorskieOd13RokuŻycia));
                    var selectListValues = resultList.ToList().ConvertAll(x => ((UczniowskieSeniorskieOd13RokuŻycia)x).GetDisplayName());
                    secondPageViewModel.BeltLevelsSelectList = new SelectList(selectListValues,null);
                }
                else
                {
                    var resultList = (int[])Enum.GetValues(typeof(UczniowskieMłodzieżowe));
                    var selectListValues = resultList.ToList().ConvertAll(x => ((UczniowskieMłodzieżowe)x).GetDisplayName());
                    secondPageViewModel.BeltLevelsSelectList = new SelectList(selectListValues, null);
                }
                
                return View("ExamRegisterSecondPage", secondPageViewModel);
            }
            ViewBag.Message = "Upewnij się, że wszystkie pola formularza są wypełnione poprawnie.";
            return View(model);
        }

        [HttpPost]
        public IActionResult ExamRegister(ExamRegistrationRequestModel model)
        {
            if (ModelState.IsValid)
            {
                ViewBag.ExamId = model.ExamId;
                if (!_context.ExaminationRegistrations.Where(x => x.ExamId == model.ExamId)
                    .Any(x => x.FirstName == model.FirstName
                    && x.LastName == model.LastName
                    && x.ClubName == model.ClubName
                    && x.TargetedBeltLevel == model.TargetedBeltLevel))
                {
                    _context.ExaminationRegistrations.Add(new ExamRegistration
                    {
                        ClubName = model.ClubName,
                        ExamId = model.ExamId,
                        Email = model.Email,
                        Age = model.Age,
                        FirstName = model.FirstName,
                        LastName = model.LastName,
                        TargetedBeltLevel = model.TargetedBeltLevel,
                        CurrentBeltLevel = model.CurrentBeltLevel,
                    });
                    _context.SaveChanges();

                    _emailService.SendEmailAsync(model.Email, "Potwierdzenie rejestracji na egzamin", $"<h3 style=\"margin-bottom:2rem;\">Z radością informujemy, że będziemy mieli przyjemność gościć Cię na liście uczestników naszego egzaminu,&nbsp;{model.FirstName}!</h3><br><p style=\"font-size:0.9rem;\">Ta wiadomość stanowi potwierdzenie Twojej rejestracji na <strong>{model.ExamName}</strong>.<br>Twoja rejestracja obejmuje stopień egzaminu: <br><strong>{model.TargetedBeltLevel}</strong><br><br>Termin egzaminu to: <strong>{model.ExamDate.ToString("g")}</strong>. <br>Adres egzaminu to: <strong>{model.ExamPlaceAddress}</strong>.<br></p><h3 class=\"mt-2\">Do zobaczenia!</h3>{EmailContentProvider.ProvideEmailFooter()}", null);
                    return View("Result", new ResultMessageViewModel()
                    {
                        IsPositive = true,
                        Message = $"<p>{model.FirstName} {model.LastName} zapisał/a się pomyślnie na egzamin : <br><br> {model.ExamName}<br> <br> Wysłaliśmy również powiadomienie email na adres podany podczas rejestracji.</p>"
                    });
                }
                else
                {
                    return View("Result", new ResultMessageViewModel()
                    {
                        IsPositive = false,
                        Message = $"<p>{model.FirstName} {model.LastName} jest już zapisany/a na <br><br> {model.ExamName}<br> na stopień {model.TargetedBeltLevel} <br> Rejestracja została pominięta.</p>"
                    });
                }
            }
            ViewBag.Message = "Upewnij się, że wszystkie pola formularza są wypełnione poprawnie.";
            return View("ExamRegisterSecondPage", model);
        }

        // COMPETITIONS

        public IActionResult Register(int competitionId)
       {
            var competition = _context.Competitions
                                       .Include(c => c.Categories)
                                       .FirstOrDefault(c => c.Id == competitionId)
                                       ?? throw new Exception("Zawody nie znalezione");

            var categoryOptions = new SelectList(competition.Categories, "Id", "FullName");

            var viewModel = new RegistrationFirstPageRequestModel()
            {
                CompetitionId = competitionId,
                CompetitionName = competition.CompetitionName,
                CompetitionDate = competition.CompetitionDate,
                RegistrationDeadline = competition.RegistrationDeadline,
                CompetitionType = competition.CompetitionType,
                PosterUrl = competition.PosterUrl,
                PosterLocalFile = competition.PosterLocalFile,
            };

            return View("RegisterFirstPage", viewModel);
        }


        [HttpPost]
        public async Task<IActionResult> RegisterFirstPage(RegistrationFirstPageRequestModel registrationFirstPageRequestModel)
        {
            if (ModelState.IsValid && DateTime.Now < registrationFirstPageRequestModel.RegistrationDeadline)
            {
                var competition = await _context.Competitions.FindAsync(registrationFirstPageRequestModel.CompetitionId) ?? throw new Exception("Zawody nie znalezione");

                var viewModel = new RegistrationRequestModel()
                {
                    CompetitionName = competition.CompetitionName,
                    CompetitionDate = competition.CompetitionDate,
                    RegistrationDeadline = competition.RegistrationDeadline,
                    CompetitionType = competition.CompetitionType,
                    PosterUrl = competition.PosterUrl,
                    PosterLocalFile = competition.PosterLocalFile,
                    ClubName = registrationFirstPageRequestModel.ClubName,
                    CompetitionId = registrationFirstPageRequestModel.CompetitionId,
                    Email = registrationFirstPageRequestModel.Email,
                    FirstName = registrationFirstPageRequestModel.FirstName,
                    LastName = registrationFirstPageRequestModel.LastName,
                    Weight = registrationFirstPageRequestModel.Weight,
                    Height = registrationFirstPageRequestModel.Height,
                    AgeCategory = registrationFirstPageRequestModel.AgeCategory,
                    Age = registrationFirstPageRequestModel.Age,
                    Gender = registrationFirstPageRequestModel.Gender,
                    RodoAccepted = registrationFirstPageRequestModel.RodoAccepted,
                    FightType = registrationFirstPageRequestModel.FightType,
                };

                return View("RegisterSecondPage", viewModel);

            }
            else
            {
                ViewBag.Message = "Upewnij się, że pola formularza są wypełnione poprawnie.";
                return View(registrationFirstPageRequestModel);
            }
        }

        [HttpPost]
        public async Task<IActionResult> RegisterSecondPage(RegistrationRequestModel registrationSecondPageRequestModel)
        {
            if (ModelState.IsValid && DateTime.Now < registrationSecondPageRequestModel.RegistrationDeadline)
            {
                var competition = await _context.Competitions.FindAsync(registrationSecondPageRequestModel.CompetitionId) ?? throw new Exception("Zawody nie znalezione");

                var viewModel = new RegistrationRequestModel()
                {
                    CompetitionName = competition.CompetitionName,
                    CompetitionDate = competition.CompetitionDate,
                    RegistrationDeadline = competition.RegistrationDeadline,
                    CompetitionType = competition.CompetitionType,
                    PosterUrl = competition.PosterUrl,
                    PosterLocalFile = competition.PosterLocalFile,
                    FirstName = registrationSecondPageRequestModel.FirstName,
                    LastName = registrationSecondPageRequestModel.LastName,
                    Gender = registrationSecondPageRequestModel.Gender,
                    FightType = registrationSecondPageRequestModel.FightType,
                    Email = registrationSecondPageRequestModel.Email,
                    ClubName = registrationSecondPageRequestModel.ClubName,
                    Age = registrationSecondPageRequestModel.Age,
                    Weight = registrationSecondPageRequestModel.Weight,
                    Height = registrationSecondPageRequestModel.Height,
                    AgeCategory = registrationSecondPageRequestModel.AgeCategory,
                    CompetitionId = registrationSecondPageRequestModel.CompetitionId,
                    RodoAccepted = registrationSecondPageRequestModel.RodoAccepted,
                    Categories = registrationSecondPageRequestModel.Categories,
                    WeightCategory = registrationSecondPageRequestModel.WeightCategory,
                    HeightCategory = registrationSecondPageRequestModel.HeightCategory,
                };

                return await RegisterAsync(viewModel);

            }
            else
            {
                ViewBag.Message = "Upewnij się, że pola formularza są wypełnione poprawnie.";
                return View(registrationSecondPageRequestModel);
            }
        }

        private async Task<IActionResult> RegisterAsync(RegistrationRequestModel requestModel)
        {
            if (ModelState.IsValid && DateTime.Now < requestModel.RegistrationDeadline)
            {
                var competition = await _context.Competitions.FindAsync(requestModel.CompetitionId) ?? throw new Exception("Zawody nie znalezione");

                var successfulRegistrationCategoryIds = new List<int>();

                var failedRegistrationCategoryIds = new List<int>();

                foreach (var category in requestModel.Categories)
                {
                    int categoryId;

                    if (int.TryParse(category, out categoryId))
                    {
                        bool isAlreadyRegistered = _context.Registrations
                            .Where(x => x.CompetitionId == requestModel.CompetitionId)
                            .Any(x => x.FirstName == requestModel.FirstName
                            && x.LastName == requestModel.LastName
                            && x.ClubName == requestModel.ClubName
                            && x.CategoryId == categoryId);

                        if (!isAlreadyRegistered)
                        {
                            _context.Registrations.Add(new CompetitionRegistration()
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
                                FightType = requestModel.FightType,
                                Gender = requestModel.Gender,
                                RodoAccepted = requestModel.RodoAccepted,
                                HeightCategory = requestModel.HeightCategory,
                                WeightCategory = requestModel.WeightCategory,
                            });

                            successfulRegistrationCategoryIds.Add(categoryId);
                        }
                        else
                        {
                            failedRegistrationCategoryIds.Add(categoryId);
                        }
                    }
                }

                _context.SaveChanges();
                int ageCategory = int.Parse(requestModel.AgeCategory);
                var ageCategoryName = competition.CompetitionType == CompetitionType.Taekwondo ? ((TaekwondoAgeCategories)ageCategory).GetDisplayName() : ((KickBoxingAgeCategories)ageCategory).GetDisplayName();
                var successfulRegistrationCategoryNames = competition.CompetitionType == CompetitionType.Taekwondo ? successfulRegistrationCategoryIds.ConvertAll(x => ((TaekwondoCategories)x).GetDisplayName()) : successfulRegistrationCategoryIds.ConvertAll(x => ((KickBoxingCategories)x).GetDisplayName());
                var failedRegistrationCategoryNames = competition.CompetitionType == CompetitionType.Taekwondo ? failedRegistrationCategoryIds.ConvertAll(x => ((TaekwondoCategories)x).GetDisplayName()) : failedRegistrationCategoryIds.ConvertAll(x => ((KickBoxingCategories)x).GetDisplayName());

                await _emailService.SendEmailAsync(requestModel.Email, $"Potwierdzenie rejestracji na {competition.CompetitionName}", $"<h3 class=\"mb-2\">Z radością informujemy, że będziemy mieli przyjemność gościć Cię na liście uczestników naszych zawodów,&nbsp;{requestModel.FirstName}!</h3><br><p style=\"font-size:0.9rem;\">Ta wiadomość stanowi potwierdzenie Twojej rejestracji na <strong>{competition.CompetitionName}</strong>.<br>Twoja rejestracja obejmuje Kategorie :<strong><br>{string.Join("<br>", successfulRegistrationCategoryNames)}</strong><br> w Kategorii Wiekowej: <strong>{ageCategoryName}</strong>.<br>Termin zawodów to: <strong>{competition.CompetitionDate.ToShortDateString()}</strong>. <br>Adres zawodów to: <strong>{competition.CompetitionPlaceAddress}</strong>.<br></p><h3 class=\"mt-2\">Do zobaczenia!</h3>{EmailContentProvider.ProvideEmailFooter()}", null);

                ViewBag.CompetitionId = competition.Id;

                var genderSpecificSuccessMessageBeginning = int.Parse(requestModel.Gender) == (int)Gender.Kobieta ? $"Zawodniczka {requestModel.FirstName} {requestModel.LastName} została pomyślnie zarejestrowana " : $"Zawodnik {requestModel.FirstName} {requestModel.LastName} został pomyślnie zarejestrowany";
                if (successfulRegistrationCategoryNames.Any() && !failedRegistrationCategoryIds.Any())
                {
                    return View("Result", new ResultMessageViewModel()
                    {
                        IsPositive = true,
                        Message = $"<p>{genderSpecificSuccessMessageBeginning} na turniej : <br><br> {_context.Competitions.Find(requestModel.CompetitionId)!.CompetitionName}.<br><hr /> </p><p style\"font-size:0.8rem;font-weight:400;\">Rejestracja w kategoriach:<br> <strong><br>{string.Join("<br>", successfulRegistrationCategoryNames)}</strong><br> została przeprowadzona pomyślnie.<br> <br> Wysłaliśmy również powiadomienie email na adres podany podczas rejestracji.</p>"
                    });
                }
                if (successfulRegistrationCategoryNames.Any() && failedRegistrationCategoryNames.Any())
                {
                    return View("Result", new ResultMessageViewModel()
                    {
                        IsPositive = true,
                        Message = $"<p>{genderSpecificSuccessMessageBeginning}  na turniej : <br><br> {_context.Competitions.Find(requestModel.CompetitionId)!.CompetitionName}.<br><hr /> </p><p style\"font-size:0.8rem;font-weight:400;\">Rejestracja w kategoriach:<br> <strong><br>{string.Join("<br>", successfulRegistrationCategoryNames)}</strong><br><br> została przeprowadzona pomyślnie. <br>Rejestracja została pominięta w kategoriach  :<br><strong><br>{string.Join("<br>", failedRegistrationCategoryNames)}</strong><br> <br> ponieważ {requestModel.FirstName} {requestModel.LastName} ma już zgłoszenia w tych kategoriach.<br> <br>Wysłaliśmy również powiadomienie email na adres podany podczas rejestracji.</p>"
                    });
                }
                if (!successfulRegistrationCategoryNames.Any() && failedRegistrationCategoryNames.Any())
                {
                    return View("Result", new ResultMessageViewModel()
                    {
                        IsPositive = false,
                        Message = $"<p>Błąd podczas zapisów na turniej : <br><br> {_context.Competitions.Find(requestModel.CompetitionId)!.CompetitionName}.<br><hr /> </p><p style\"font-size:0.8rem;font-weight:400;\"><br>Rejestracja została pominięta w kategoriach :<br><strong><br>{string.Join("<br>", failedRegistrationCategoryNames)}</strong><br> <br> ponieważ {requestModel.FirstName} {requestModel.LastName} ma już zgłoszenia w tych kategoriach.<br>"
                    });
                }
                else
                {
                    ViewBag.Message = "Upewnij się, że pola formularza są wypełnione poprawnie.";
                    return View("RegisterSecondPage", requestModel);
                }
            }
            else
            {
                ViewBag.Message = "Upewnij się, że pola formularza są wypełnione poprawnie.";
                return View("RegisterSecondPage", requestModel);
            }
        }

        public IActionResult ViewRodoRegulations()
        {
            return View("RODO", new RODOViewModel());
        }
    }
}
