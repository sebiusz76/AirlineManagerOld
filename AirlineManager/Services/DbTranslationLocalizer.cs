using Microsoft.Extensions.Localization;

namespace AirlineManager.Services
{
    public class DbTranslationLocalizer : IStringLocalizer
    {
        private readonly ITranslationService _translator;

        public DbTranslationLocalizer(ITranslationService translator)
        {
            _translator = translator;
        }

        public LocalizedString this[string name]
        {
            get
            {
                var value = _translator.Translate(name);
                return new LocalizedString(name, value ?? name, resourceNotFound: value == null);
            }
        }

        public LocalizedString this[string name, params object[] arguments] => this[name];

        public IEnumerable<LocalizedString> GetAllStrings(bool includeParentCultures) => Enumerable.Empty<LocalizedString>();

    }
}
