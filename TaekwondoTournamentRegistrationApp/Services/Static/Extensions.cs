using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using System.ComponentModel.DataAnnotations;
using System.Reflection;

namespace TaekwondoTournamentRegistrationApp.Services.Static
{
    public class Extensions
    {
    }
    public static class EnumExtensions
    {
        public static string GetDisplayName(this Enum enumValue)
        {
            return enumValue.GetType()
                            .GetMember(enumValue.ToString())
                            .First()
                            .GetCustomAttribute<DisplayAttribute>()
                            .GetName();
        }
    }

    public static class HtmlHelperExtensions
    {
        public static string IsSelected(this IHtmlHelper html, string controller = null, string action = null, string cssClass = "activeNavButton")
        {
            var currentController = (string)html.ViewContext.RouteData.Values["controller"];
            var currentAction = (string)html.ViewContext.RouteData.Values["action"];

            if (string.IsNullOrEmpty(controller)) controller = currentController;
            if (string.IsNullOrEmpty(action)) action = currentAction;

            return controller == currentController && action == currentAction ? $"nav-link lightHoverBtn KhandFont activeNavButton" : "nav-link lightHoverBtn KhandFont";
        }
    }
}
