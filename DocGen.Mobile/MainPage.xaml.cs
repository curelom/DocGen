namespace DocGen.Mobile;

public partial class MainPage : ContentPage
{
	public MainPage()
	{
		InitializeComponent();
	}

	private async void OnSustainingFormClicked(object sender, EventArgs e)
	{
		await Navigation.PushAsync(new SustainingFormPage());
	}
}
