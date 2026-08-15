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

                    //NOTA: per il caricamento di eventuali custom fonts con AOT, non usare un alias e negli stili (es. Styles.xaml) usare il nome visualizzato (nome tipo carattere) come valore per il FontFamily
                    //Per Windows AOT è consigliabile installare direttamente i font, così facendo non serve caricarli nell'app, in alternativa verranno usati quelli predefiniti installati nel sistema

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
