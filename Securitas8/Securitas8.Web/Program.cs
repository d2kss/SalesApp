using Securitas8.Shared.Services;
using Securitas8.Web.Components;
using Securitas8.Web.Services;
using SecuritasApp8.Shared.Services;

namespace Securitas8
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddRazorComponents()
                .AddInteractiveServerComponents();
            builder.Services.AddHttpClient();
            // Add device-specific services used by the Securitas8.Shared project
            builder.Services.AddSingleton<IFormFactor, FormFactor>();
            builder.Services.AddSingleton<OrderService>();
            builder.Services.AddScoped<OrderWorkflowStateService>();
            builder.Services.AddSingleton<LocalizationService>();
            builder.Services.AddSingleton<ILocalizationLoader, WebLocalizationLoader>();
            builder.Services.AddHttpClient<ILocalizationLoader, WebLocalizationLoader>(client =>
            {
                client.BaseAddress = new Uri(builder.Environment.IsDevelopment()
                    ? "https://localhost:7269/"
                    : "https://localhost:7269/");
            });
            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseHttpsRedirection();

            app.UseStaticFiles();
            app.UseAntiforgery();

            app.MapRazorComponents<App>()
                .AddInteractiveServerRenderMode()
                .AddAdditionalAssemblies(typeof(Securitas8.Shared._Imports).Assembly);

            app.Run();
        }
    }
}
