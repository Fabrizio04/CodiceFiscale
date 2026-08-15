using CommunityToolkit.Maui;
using Microsoft.Extensions.Logging;
using CodiceFiscale.Services.Database;
using CodiceFiscale.Services.CodiceFiscale;

namespace CodiceFiscale
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .UseMauiCommunityToolkit()
                .RegisterAppServices()
                .ConfigureFonts(fonts =>
                {
                    //fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    //fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                    fonts.AddFont("OpenSans-Regular.ttf");
                    fonts.AddFont("OpenSans-Semibold.ttf");
                });

#if DEBUG
    		builder.Logging.AddDebug();
#endif

            return builder.Build();
        }

        public static MauiAppBuilder RegisterAppServices(this MauiAppBuilder mauiAppBuilder)
        {
            mauiAppBuilder.Services.AddSingleton<ICodiceFiscaleService, CodiceFiscaleService>();
            mauiAppBuilder.Services.AddSingleton<IDatabaseService, DatabaseService>();
            return mauiAppBuilder;
        }
    }
}
