namespace DocGen.Mobile;

public partial class App : Application
{
	public App()
	{
		InitializeComponent();
	}

	protected override Window CreateWindow(IActivationState? activationState)
	{
		// Use a NavigationPage to enable navigation
		return new Window(new NavigationPage(new MainPage())) { Title = "DocGen.Mobile" };
	}
}
