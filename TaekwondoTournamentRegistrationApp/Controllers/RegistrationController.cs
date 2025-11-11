using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using TaekwondoTournamentRegistrationApp.Models.Captcha;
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
        [ValidateAntiForgeryToken]
        public IActionResult ExamRegisterFirstPage(ExamRegistrationFirstPageRequestModel model)
        {
            if (ModelState.IsValid)
            {
                var secondPageViewModel = new ExamRegistrationSecondPageRequestModel(model);

                if (model.Age >= 13)
                {
                    var selectListValues = Enum.GetValues<UczniowskieSeniorskieOd13RokuŻycia>().ToList().ConvertAll(x => x.GetDisplayName());
                    secondPageViewModel.BeltLevelsSelectList = new SelectList(selectListValues, null);
                }
                else
                {
                    var selectListValues = Enum.GetValues<UczniowskieMłodzieżowe>().ToList().ConvertAll(x => x.GetDisplayName());
                    secondPageViewModel.BeltLevelsSelectList = new SelectList(selectListValues, null);
                }

                return View("ExamRegisterSecondPage", secondPageViewModel);
            }
            ViewBag.Message = "Upewnij się, że wszystkie pola formularza są wypełnione poprawnie.";
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult ExamRegisterSecondPage(ExamRegistrationSecondPageRequestModel model)
        {
            if (!ModelState.IsValid)
            {
                if (model.Age >= 13)
                {
                    var selectListValues = Enum.GetValues<UczniowskieSeniorskieOd13RokuŻycia>()
                        .ToList().ConvertAll(x => x.GetDisplayName());
                    model.BeltLevelsSelectList = new SelectList(selectListValues);
                }
                else
                {
                    var selectListValues = Enum.GetValues<UczniowskieMłodzieżowe>()
                        .ToList().ConvertAll(x => x.GetDisplayName());
                    model.BeltLevelsSelectList = new SelectList(selectListValues);
                }

                ViewBag.Message = "Upewnij się, że wszystkie pola formularza są wypełnione poprawnie.";
                return View("ExamRegisterSecondPage", model);
            }

            var thirdPageModel = new ExamRegistrationPageRequestModel(model);

            if (model.Age >= 13)
            {
                var allValues = Enum.GetValues(typeof(UczniowskieSeniorskieOd13RokuŻycia)).Cast<UczniowskieSeniorskieOd13RokuŻycia>().ToList();
                var current = allValues.FirstOrDefault(x => x.GetDisplayName() == model.CurrentBeltLevel);

                int currentIndex = allValues.IndexOf(current);
                var next = (currentIndex + 1 < allValues.Count) ? allValues[currentIndex + 1] : current;

                thirdPageModel.TargetedBeltLevelSelectList = allValues.Select(x => new SelectListItem
                {
                    Text = x.GetDisplayName(),
                    Value = x.ToString(),
                    Disabled = x != next,
                    Selected = x == next
                }).ToList();

                thirdPageModel.TargetedBeltLevel = next.GetDisplayName();
            }
            else
            {
                var allValues = Enum.GetValues(typeof(UczniowskieMłodzieżowe)).Cast<UczniowskieMłodzieżowe>().ToList();
                var current = allValues.FirstOrDefault(x => x.GetDisplayName() == model.CurrentBeltLevel);

                int currentIndex = allValues.IndexOf(current);
                var next = (currentIndex + 1 < allValues.Count) ? allValues[currentIndex + 1] : current;

                thirdPageModel.TargetedBeltLevelSelectList = allValues.Select(x => new SelectListItem
                {
                    Text = x.GetDisplayName(),
                    Value = x.ToString(),
                    Disabled = x != next,
                    Selected = x == next
                }).ToList();

                thirdPageModel.TargetedBeltLevel = next.GetDisplayName();
            }

            return View("ExamRegisterThirdPage", thirdPageModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult ExamRegister(ExamRegistrationPageRequestModel model)
        {

            var recaptchaResponse = Request.Form["Recaptcha"];

            bool isCaptchaValid = VerifyRecaptchaAsync(recaptchaResponse).GetAwaiter().GetResult();

            if (!isCaptchaValid)
            {
                ViewBag.Message = "Wykryto podejrzaną aktywność, proszę spróbuj ponownie później.";
                return View("ExamRegisterThirdPage", model);
            }

            ValidateExamBeltChoice(model);

            if (ModelState.IsValid && model.RegistrationDeadline > DateTime.Now.AddHours(1))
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

                    _emailService.SendEmailAsync(model.Email, "Potwierdzenie rejestracji na egzamin", $"<h3 style=\"margin-bottom:2rem;\">Z radością informujemy, że będziemy mieli " +
                        $"przyjemność gościć Cię na liście uczestników naszego egzaminu,&nbsp;{model.FirstName}!</h3><br><p style=\"font-size:0.9rem;\">Ta wiadomość stanowi potwierdzenie" +
                        $" Twojej rejestracji na <strong>{model.ExamName}</strong>.<br>Twoja rejestracja obejmuje stopień egzaminu: <br><strong>Obecny stopień: {model.CurrentBeltLevel}<br>Stopień" +
                        $" egzaminowany {model.TargetedBeltLevel}</strong><br><br>Termin egzaminu to: <strong>{model.ExamDate:dd.M.yyyy hh:mm}</strong> (sprawdź dokładny dzień i godzinę na stronie\r\nklubowej). <br>Adres egzaminu to: <stro" +
                        $"ng>{model.ExamPlaceAddress}</strong>.<br></p><h3 class=\"mt-2\">Do zobaczenia!</h3>{EmailContentProvider.ProvideEmailFooter()}", null);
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
            else
            {
                if (model.Age >= 13)
                {
                    var match = Enum.GetValues(typeof(UczniowskieSeniorskieOd13RokuŻycia))
                        .Cast<UczniowskieSeniorskieOd13RokuŻycia>()
                        .FirstOrDefault(x => x.GetDisplayName() == model.TargetedBeltLevel);

                    model.TargetedBeltLevel = match.GetDisplayName();
                }
                else
                {
                    var match = Enum.GetValues(typeof(UczniowskieMłodzieżowe))
                        .Cast<UczniowskieMłodzieżowe>()
                        .FirstOrDefault(x => x.GetDisplayName() == model.TargetedBeltLevel);

                    model.TargetedBeltLevel = match.GetDisplayName();
                }

                ViewBag.Message = "Upewnij się, że wszystkie pola formularza są wypełnione poprawnie.";
                return View("ExamRegisterSecondPage", model);
            }
        }

        // COMPETITIONS

        public IActionResult Register(int competitionId)
        {
            var competition = _context.Competitions
                                       .Include(c => c.Categories)
                                       .FirstOrDefault(c => c.Id == competitionId)
                                       ?? throw new Exception("Zawody nie znalezione");

            var categoryOptions = new SelectList(competition.Categories, "Id", "FullName");

            var registrationFirstPageRequestModel = new RegistrationFirstPageRequestModel()
            {
                CompetitionId = competitionId,
                CompetitionName = competition.CompetitionName,
                CompetitionDate = competition.CompetitionDate,
                RegistrationDeadline = competition.RegistrationDeadline,
                CompetitionType = competition.CompetitionType,
                PosterUrl = competition.PosterUrl,
                PosterLocalFile = competition.PosterLocalFile,
            };
            registrationFirstPageRequestModel.ClubNameSelectList = new SelectList(Enum.GetValues<EnumClubName>().ToList().ConvertAll(x => x.GetDisplayName()));

            return View("RegisterFirstPage", registrationFirstPageRequestModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult RegisterFirstPage(RegistrationFirstPageRequestModel firstPageRequest)
        {
            if (!ModelState.IsValid || DateTime.Now > firstPageRequest.RegistrationDeadline)
            {
                ViewBag.Message = "Upewnij się, że pola formularza są wypełnione poprawnie.";
                firstPageRequest.ClubNameSelectList = new SelectList(Enum.GetValues<EnumClubName>().ToList().ConvertAll(x => x.GetDisplayName()));
                return View(firstPageRequest);
            }

            var requestModel = new RegistrationRequestModel(firstPageRequest);

            FillHeightWeightSelectLists(firstPageRequest, requestModel);

            return View("RegisterSecondPage", requestModel);
        }

        private static void FillHeightWeightSelectLists(RegistrationFirstPageRequestModel firstPageRequest, RegistrationRequestModel requestModel)
        {
            // wzrost
            if (firstPageRequest.CompetitionType == CompetitionType.Taekwondo)
            {
                switch (int.Parse(firstPageRequest.AgeCategory))
                {
                    case (int)TaekwondoAgeCategories.DzieckoMłodsze:
                    case (int)TaekwondoAgeCategories.DzieckoStarsze:
                        requestModel.HeightCategoriesSelectList = new SelectList(Enum.GetValues<TaekwondoHeightSmallChildrensAndRegularChildrensCategories>().ToList().ConvertAll(x => x.GetDisplayName()));
                        break;
                    case (int)TaekwondoAgeCategories.KadetMłodszy:
                    case (int)TaekwondoAgeCategories.KadetStarszy:
                        if (Convert.ToInt32(firstPageRequest.Gender) == (int)Gender.Mężczyzna)
                        {
                            requestModel.HeightCategoriesSelectList = new SelectList(Enum.GetValues<TaekwondoHeightYoungerCadetsMenCategories>().ToList().ConvertAll(x => x.GetDisplayName()));
                        }
                        else
                        {
                            requestModel.HeightCategoriesSelectList = new SelectList(Enum.GetValues<TaekwondoHeightYoungerCadetsWomanCategories>().ToList().ConvertAll(x => x.GetDisplayName()));
                        }
                        break;
                }
            }
            // waga
            if (firstPageRequest.CompetitionType == CompetitionType.Kickboxing)
            {
                if (Convert.ToInt32(firstPageRequest.FightType) == (int)FightType.Ring)
                {
                    if (Convert.ToInt32(firstPageRequest.Gender) == (int)Gender.Kobieta)
                    {
                        requestModel.WeightCategoriesSelectList = Convert.ToInt32(firstPageRequest.AgeCategory) switch
                        {
                            (int)KickBoxingAgeCategories.Juniorzy => new SelectList(Enum.GetValues<KickboxingJuniorRingWomanWeightCategories>().ToList().ConvertAll(x => x.GetDisplayName())),
                            _ => new SelectList(Enum.GetValues<KickboxingOlderJuniorAndYouthAndSeniorsRingWomanWeightCategories>().ToList().ConvertAll(x => x.GetDisplayName())),
                        };
                    }
                    else
                    {
                        requestModel.WeightCategoriesSelectList = Convert.ToInt32(firstPageRequest.AgeCategory) switch
                        {
                            (int)KickBoxingAgeCategories.Juniorzy => new SelectList(Enum.GetValues<KickboxingRingJuniorMenWeightCategories>().ToList().ConvertAll(x => x.GetDisplayName())),
                            _ => new SelectList(Enum.GetValues<KickboxingRingOlderJuniorAndYouthAndSeniorsMenWeightCategories>().ToList().ConvertAll(x => x.GetDisplayName())),
                        };
                    }
                }
                else
                {
                    if (Convert.ToInt32(firstPageRequest.Gender) == (int)Gender.Kobieta)
                    {
                        requestModel.WeightCategoriesSelectList = Convert.ToInt32(firstPageRequest.AgeCategory) switch
                        {
                            (int)KickBoxingAgeCategories.Dzieci => new SelectList(Enum.GetValues<KickBoxingMatChildrenWeightCategories>().ToList().ConvertAll(x => x.GetDisplayName())),
                            (int)KickBoxingAgeCategories.KadeciMlodsi or (int)KickBoxingAgeCategories.KadetStarszy => new SelectList(Enum.GetValues<KickboxingMatYoungerCadetsWomansAndOlderCadetsWomansWeightCategories>().ToList().ConvertAll(x => x.GetDisplayName())),
                            (int)KickBoxingAgeCategories.Juniorzy or (int)KickBoxingAgeCategories.Seniorzy => new SelectList(Enum.GetValues<KickBoxingMatJuniorsWomenAndYouthWomenAndSeniorsWomenWeightCategories>().ToList().ConvertAll(x => x.GetDisplayName())),
                            _ => new SelectList(Enum.GetValues<KickBoxingMatVeteransWomanWeightCategories>().ToList().ConvertAll(x => x.GetDisplayName())),
                        };
                    }
                    else
                    {
                        requestModel.WeightCategoriesSelectList = Convert.ToInt32(firstPageRequest.AgeCategory) switch
                        {
                            (int)KickBoxingAgeCategories.Dzieci => new SelectList(Enum.GetValues<KickBoxingMatChildrenWeightCategories>().ToList().ConvertAll(x => x.GetDisplayName())),
                            (int)KickBoxingAgeCategories.KadeciMlodsi or (int)KickBoxingAgeCategories.KadetStarszy => new SelectList(Enum.GetValues<KickboxingMatYoungerCadetsMensAndOlderCadetsMensWeightCategories>().ToList().ConvertAll(x => x.GetDisplayName())),
                            (int)KickBoxingAgeCategories.Juniorzy or (int)KickBoxingAgeCategories.Seniorzy => new SelectList(Enum.GetValues<KickBoxingMatJuniorsMensAndYouthMensAndSeniorsMensWeightCategories>().ToList().ConvertAll(x => x.GetDisplayName())),
                            _ => new SelectList(Enum.GetValues<KickBoxingMatVeteransWeightCategories>().ToList().ConvertAll(x => x.GetDisplayName())),
                        };
                    }
                }
            }
        }

        private async Task<bool> VerifyRecaptchaAsync(string recaptchaResponse)
        {
            using var httpClient = new HttpClient();

            var httpResponse = await httpClient.GetAsync($"https://www.google.com/recaptcha/api/siteverify?secret=6LcL_00qAAAAAI5VBm-A5b2MFHn0J7eMSiL0VJUE&response={recaptchaResponse}");

            if (httpResponse.IsSuccessStatusCode)
            {
                return Newtonsoft.Json.JsonConvert.DeserializeObject<GoogleReCaptchaResponse>(await httpResponse.Content.ReadAsStringAsync()).Success;
            }

            return false;
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RegisterSecondPage(RegistrationRequestModel requestModel)
        {
            var recaptchaResponse = Request.Form["Recaptcha"];

            bool isCaptchaValid = await VerifyRecaptchaAsync(recaptchaResponse);

            if (!isCaptchaValid)
            {
                ModelState.AddModelError("", "Wykryto podejrzaną aktywność, proszę spróbuj ponownie później");
                FillHeightWeightSelectLists(requestModel, requestModel);
                return View(requestModel);
            }

            if (ModelState.IsValid && DateTime.Now < requestModel.RegistrationDeadline)
            {
                return await RegisterAsync(requestModel);
            }
            else
            {
                ViewBag.Message = "Upewnij się, że pola formularza są wypełnione poprawnie.";
                FillHeightWeightSelectLists(requestModel, requestModel);
                return View(requestModel);
            }
        }

        private async Task<IActionResult> RegisterAsync(RegistrationRequestModel requestModel)
        {
            if (ModelState.IsValid && DateTime.Now.AddHours(1) < requestModel.RegistrationDeadline)
            {
                var competition = await _context.Competitions.FindAsync(requestModel.CompetitionId) ?? throw new Exception("Zawody nie znalezione");

                var successfulRegistrationCategoryIds = new List<int>();

                var failedRegistrationCategoryIds = new List<int>();

                foreach (var category in requestModel.Categories)
                {
                    if (int.TryParse(category, out int categoryId))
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

                await _emailService.SendEmailAsync(requestModel.Email, $"Potwierdzenie rejestracji na {competition.CompetitionName}",
                    $"<h3 class=\"mb-2\">Potwierdzenie uczestnictwa</h3><br>" +
                    $"<p style=\"font-size:0.9rem;\">Ta wiadomość stanowi potwierdzenie rejestracji na wydarzenie: <strong>{competition.CompetitionName}</strong>.<br>" +
                    $"Dla :<strong><br>{requestModel.FirstName} {requestModel.LastName}</strong><br/>" +
                    $"Twoja rejestracja obejmuje Kategorie :<strong><br>{string.Join("<br>", successfulRegistrationCategoryNames)}</strong>" +
                    $"<br> w Kategorii Wiekowej: <strong>{ageCategoryName}</strong>.<br>" +
                    $"Termin zawodów to: <strong>{competition.CompetitionDate:dd.M.yyyy hh:mm}</strong>. <br>" +
                    $"Adres zawodów to: <strong>{competition.CompetitionPlaceAddress}</strong>.<br></p>" +
                    $"<h3 class=\"mt-2\">Do zobaczenia!</h3>{EmailContentProvider.ProvideEmailFooter()}", null);

                ViewBag.CompetitionId = competition.Id;

                var genderSpecificSuccessMessageBeginning = int.Parse(requestModel.Gender) == (int)Gender.Kobieta ? $"Zawodniczka {requestModel.FirstName}" +
                    $" {requestModel.LastName} została pomyślnie" +
                    $" zarejestrowana " : $"Zawodnik {requestModel.FirstName} {requestModel.LastName} został pomyślnie zarejestrowany";

                if (successfulRegistrationCategoryNames.Any() && !failedRegistrationCategoryIds.Any())
                {
                    return View("Result", new ResultMessageViewModel()
                    {
                        IsPositive = true,
                        Message = $"<p class=\"KhandFont\">{genderSpecificSuccessMessageBeginning} Na turniej: <br><br> {_context.Competitions.Find(requestModel.CompetitionId)!.CompetitionName}" +
                        $".<br><hr /> </p><p class=\"KhandFont\" style\"font-size:0.8rem;font-weight:400;\">rejestracja w kategoriach:<br>" +
                        $" <strong><br>{string.Join("<br>", successfulRegistrationCategoryNames)}</strong><br> została przeprowadzona pomyślnie.<br> <br>" +
                        $" Wysłaliśmy również powiadomienie email na adres podany podczas rejestracji.</p>"
                    });
                }
                if (successfulRegistrationCategoryNames.Any() && failedRegistrationCategoryNames.Any())
                {
                    return View("Result", new ResultMessageViewModel()
                    {
                        IsPositive = true,
                        Message = $"<p class=\"KhandFont\">{genderSpecificSuccessMessageBeginning}  Na turniej: <br><br> {_context.Competitions.Find(requestModel.CompetitionId)!.CompetitionName}." +
                        $"<br><hr /> </p><p class=\"KhandFont\" style\"font-size:0.8rem;font-weight:400;\">rejestracja w kategoriach:<br> <strong><br>" +
                        $"{string.Join("<br>", successfulRegistrationCategoryNames)}</strong><br><br> została przeprowadzona pomyślnie." +
                        $" <br>rejestracja została pominięta w kategoriach:<br><strong>" +
                        $"<br>{string.Join("<br>", failedRegistrationCategoryNames)}</strong><br> <br> ponieważ {requestModel.FirstName}" +
                        $" {requestModel.LastName} ma już zgłoszenia w tych kategoriach.<br> <br>Wysłaliśmy również" +
                        $" powiadomienie email na adres podany podczas rejestracji.</p>"
                    });
                }
                if (!successfulRegistrationCategoryNames.Any() && failedRegistrationCategoryNames.Any())
                {
                    return View("Result", new ResultMessageViewModel()
                    {
                        IsPositive = false,
                        Message = $"<p style\"margin: 3rem 0\" class\"KhandFont MistralBlack\">Błąd podczas zapisów na turniej: <br><br> {_context.Competitions.Find(requestModel.CompetitionId)!.CompetitionName}." +
                        $"<br><hr /> </p><p class=\"KhandFont MistralBlack\" style\"font-size:0.8rem;font-weight:400;\"><br>Rejestracja została pominięta w kategoriach :<br><strong><br>" +
                        $"{string.Join("<br>", failedRegistrationCategoryNames)}</strong><br> <br> ponieważ {requestModel.FirstName} {requestModel.LastName} posiada już zgłoszenia w tych kategoriach.<br>"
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

        private void ValidateExamBeltChoice(ExamRegistrationPageRequestModel model)
        {
            const string noLevel = "Brak stopnia";

            if(model.TargetedBeltLevel == noLevel)
            {
                ModelState.AddModelError(nameof(model.TargetedBeltLevel), "Stopień egzaminu musi być wybrany.");
            }
        }
    }
}
