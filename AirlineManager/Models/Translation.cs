namespace AirlineManager.Models
{
    public class Translation
    {
        public int Id { get; set; }
        public string Key { get; set; } // np. "Dashboard_Title"
        public string Value { get; set; }
        public int LanguageId { get; set; }
        public Language Language { get; set; }

    }
}
