namespace AirlineManager.Services
{
    public interface ITranslationService
    {
        string Translate(string key);
        void SetLanguage(string code);

    }
}
