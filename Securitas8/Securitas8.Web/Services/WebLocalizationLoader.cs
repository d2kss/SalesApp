using Securitas8.Shared.Services;

namespace Securitas8.Web.Services
{
    public class WebLocalizationLoader : ILocalizationLoader
    {
        private readonly HttpClient _http;

        public WebLocalizationLoader(HttpClient http)
        {
            _http = http;
        }

        public async Task<string> LoadJsonAsync(string language)
        {
            return await _http.GetStringAsync(
                $"Localization/{language}.json");
        }
    }
}
