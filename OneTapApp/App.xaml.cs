namespace OneTapApp;

public partial class App : Application
{
	readonly MainPage _mainPage;

	// MainPage is provided by DI
	public App(MainPage mainPage)
	{
		_mainPage = mainPage;
		InitializeComponent();
	}

	protected override Window CreateWindow(IActivationState? activationState)
	{
		return new Window(_mainPage) { Title = "OneTapApp" };
	}
}
