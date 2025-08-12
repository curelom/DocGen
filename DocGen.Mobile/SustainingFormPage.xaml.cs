using DocGen.Shared;
using Syncfusion.Maui.Inputs;
using Syncfusion.Maui.Core;
using System.Collections.ObjectModel;
using System.ComponentModel;

namespace DocGen.Mobile;

public static class SexValues
{
    public static List<Sex> All { get; } = Enum.GetValues(typeof(Sex)).Cast<Sex>().ToList();
}

public partial class SustainingFormPage : ContentPage, INotifyPropertyChanged
{
    public SustainingDocument SustainingDocument { get; } = new();
    public List<Unit> Units { get; } = [];

    public SustainingFormPage()
    {
        var allUnit = new Unit { Name = "All", Type = UnitType.Other, UnitCode = "All" };
        var blankUnit = new Unit { Name = "", Type = UnitType.Other, UnitCode = "" };
        Units.Add(blankUnit);
        Units.Add(allUnit);
        Units.Add(new Unit { Name = "Country Lane", Type = UnitType.Ward, UnitCode = "CL" });
        Units.Add(new Unit { Name = "Springbrook", Type = UnitType.Ward, UnitCode = "SB" });
        Units.Add(new Unit { Name = "Pheasant Run", Type = UnitType.Ward, UnitCode = "PR" });
        Units.Add(new Unit { Name = "Roy 1st", Type = UnitType.Ward, UnitCode = "R1" });
        Units.Add(new Unit { Name = "Roy West Park", Type = UnitType.Ward, UnitCode = "RWP" });
        Units.Add(new Unit { Name = "Wheatridge", Type = UnitType.Ward, UnitCode = "WR" });
        SustainingDocument.Units.Add(allUnit);

        if (SustainingDocument.PeopleReleased.Count == 0)
            SustainingDocument.PeopleReleased.Add(new PersonRelease() { Calling = "my calling", Name = "My Name", Sex = Sex.Male, Ward = Units.FirstOrDefault() });
        if (SustainingDocument.PeopleSustained.Count == 0)
            SustainingDocument.PeopleSustained.Add(new PersonSustain(){ Calling = "my calling", Name = "My Name", Sex = Sex.Male, Ward = Units.FirstOrDefault() });

        InitializeComponent();
        ReleasedSexColumn.ItemsSource = SexValues.All.Cast<object>().ToList();
        SustainedSexColumn.ItemsSource = SexValues.All.Cast<object>().ToList();
        BindingContext = SustainingDocument;
    }

    private void OnAddPersonReleased(object sender, EventArgs e)
    {
        SustainingDocument.PeopleReleased.Add(new PersonRelease { Ward = Units.FirstOrDefault() });
    }

    private void OnAddPersonSustained(object sender, EventArgs e)
    {
        SustainingDocument.PeopleSustained.Add(new PersonSustain { Ward = Units.FirstOrDefault() });
    }

    private void OnSubmit(object sender, EventArgs e)
    {
        // TODO: Gather form data and handle submit
    }

    public event PropertyChangedEventHandler PropertyChanged;

    protected virtual void OnPropertyChanged(string propertyName)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
