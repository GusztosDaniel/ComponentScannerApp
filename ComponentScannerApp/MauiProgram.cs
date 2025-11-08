using CommunityToolkit.Maui;
using ComponentScannerApp.Services;
using ComponentScannerApp.ViewModels;
using ComponentScannerApp.Views;
using Microsoft.Extensions.Logging;

namespace ComponentScannerApp
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .UseMauiCommunityToolkit()
                .UseMauiCommunityToolkitCamera()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                });

            builder.Services.AddTransient<CropSelectorManager>();
            builder.Services.AddTransient<MainPageViewModel>();
            builder.Services.AddTransient<MainView>();
            builder.Services.AddTransient<ComponentScannerPage>();

#if DEBUG
            builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}
