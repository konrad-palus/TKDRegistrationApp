namespace TKDRegistrationApp.Models.Entities
{
    public class Category
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public int From { get; set; }
        public int To { get; set; }
        public string FullName => $"{Name},{From}KG - {To}KG";
    }
}