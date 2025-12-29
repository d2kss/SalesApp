using Microsoft.Extensions.Logging;
using Securitas8.Services;
using Securitas8.Shared.Services;
using SecuritasApp8.Shared.Services;

namespace Securitas8
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                });
            builder.Services.AddSingleton<HttpClient>();
            // Add device-specific services used by the Securitas8.Shared project
            builder.Services.AddSingleton<IFormFactor, FormFactor>();
            builder.Services.AddSingleton<OrderService>();
            builder.Services.AddScoped<OrderWorkflowStateService>();
            builder.Services.AddSingleton<LocalizationService>();
            builder.Services.AddSingleton<ILocalizationLoader, MauiLocalizationLoader>();
           
            builder.Services.AddMauiBlazorWebView();

#if DEBUG
            builder.Services.AddBlazorWebViewDeveloperTools();
            builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}
