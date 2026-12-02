namespace MyTaskApp;

public partial class App : Application
{
	public App()
	{
		InitializeComponent();
	}

	protected override Window CreateWindow(IActivationState? activationState)
	{
		var services = activationState?.Context?.Services
			?? Handler?.MauiContext?.Services
			?? throw new InvalidOperationException("Не удалось получить сервисы приложения");
		ServiceHelper.SetProvider(services);
		return new Window(new NavigationPage(new Pages.LoginPage()));
	}
}
