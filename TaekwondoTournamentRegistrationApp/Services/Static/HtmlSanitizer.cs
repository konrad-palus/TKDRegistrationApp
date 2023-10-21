using Ganss.Xss;
using Microsoft.AspNetCore.Html;

namespace TaekwondoTournamentRegistrationApp.Services.Static
{
    public static class HtmlSanitiser
    {
        public static HtmlString SanitiseHtml(string htmlString)
        {
            var sanitizer = new HtmlSanitizer();
            return new HtmlString(sanitizer.Sanitize(htmlString));
        }

    }
}
