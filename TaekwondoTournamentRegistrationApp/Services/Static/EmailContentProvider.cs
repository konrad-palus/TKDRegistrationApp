namespace TaekwondoTournamentRegistrationApp.Services.Static
{
    public static class EmailContentProvider
    {
        public static string ProvideEmailFooter() 
        {
          return @"
             <div style=""font-family: Arial, sans-serif; color: #333; padding: 10px; margin-top: 1rem;"">
             <p style=""margin-bottom: 10px;"">Pozdrawiam serdecznie,</p>
             <strong style=""font-size: 18px; display: block; margin-bottom: 5px;"">Krzysztof Wiśniewski</strong>
             <span style=""display: block; font-weight: bold; font-size: 16px; margin-bottom: 8px;"">Prezes Klubu Sportowego Mistral</span>
             <span style=""display: block; margin-bottom: 8px;"">Tel: 513 383 352</span>
             <a href=""http://www.ksmistral.pl/"" style=""color: #007BFF; text-decoration: none; display: block; margin-bottom: 5px;"">www.ksmistral.pl</a>
             <a href=""http://www.mistralcamp.pl/"" style=""color: #007BFF; text-decoration: none; display: block;"">www.mistralcamp.pl</a>
             </div>";
        }
    }
}
