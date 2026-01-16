using Bumptech.Glide.Load.Resource.Bitmap;
using HolaMundo.InicioDeSesion.Services;
using Microsoft.Extensions.Logging;

namespace HolaMundo.InicioDeSesion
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
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                });

#if DEBUG
    		builder.Logging.AddDebug();
#endif
            builder.Services.AddSingleton<IncioDeSesionService>();

            return builder.Build();
        }
    }
}
