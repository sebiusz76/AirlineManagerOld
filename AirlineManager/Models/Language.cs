namespace AirlineManager.Models
{
    public class Language
    {
        public int Id { get; set; }        
        public string Code { get; set; } // np. "en", "pl"
        public string Name { get; set; } // np. "English", "Polski"
        public bool IsDefault { get; set; }

    }
}
