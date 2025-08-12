using DocGen.Shared;

namespace DocGen.Mobile;

public partial class SustainingFormPage : ContentPage
{
    public SustainingFormPage()
    {
        InitializeComponent();
        BindingContext = new SustainingFormViewModel();
    }
}
