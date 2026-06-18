using Microsoft.Extensions.Logging;
using TP4BlazorHybrid.Models;
using TP4BlazorHybrid.Services;
using TP4BlazorHybrid;

namespace TP4BlazorHybrid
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

            builder.Services.AddMauiBlazorWebView();
            // Configura HttpClient con la URL base de JSONPlaceholder.
            builder.Services.AddScoped(sp =>
                new HttpClient
                {
                    BaseAddress = new Uri("https://jsonplaceholder.typicode.com/")
                });

            // Registra PostService para poder usarlo en los componentes Razor.
            builder.Services.AddScoped<PostService>();

#if DEBUG
            builder.Services.AddBlazorWebViewDeveloperTools();
            builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}
