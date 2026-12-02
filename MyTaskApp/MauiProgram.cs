using Microsoft.Extensions.Logging;

namespace MyTaskApp;

public static class ServiceHelper
{
    public static IServiceProvider? Services { get; private set; }

    public static void SetProvider(IServiceProvider provider) => Services = provider;

    public static T GetService<T>() where T : class
        => Services?.GetService(typeof(T)) as T
           ?? throw new InvalidOperationException($"Сервис {typeof(T).Name} не зарегистрирован");
}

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

		builder.Services.AddSingleton<Services.ApiService>();

#if DEBUG
		builder.Logging.AddDebug();
#endif

		return builder.Build();
	}
}
