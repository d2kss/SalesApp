using Securitas8.Shared.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace Securitas8.Services
{
    public class MauiLocalizationLoader : ILocalizationLoader
    {
        public async Task<string> LoadJsonAsync(string language)
        {
            using var stream = await FileSystem.OpenAppPackageFileAsync(
                $"Localization/{language}.json");

            using var reader = new StreamReader(stream);
            return await reader.ReadToEndAsync();
        }
    }
}
