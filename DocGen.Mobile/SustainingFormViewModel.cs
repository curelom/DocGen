using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using DocGen.Shared;
using System.Collections.ObjectModel;

namespace DocGen.Mobile;

public partial class SustainingFormViewModel : ObservableObject
{
    [ObservableProperty]
    private SustainingDocument sustainingDocument = new();

    [ObservableProperty]
    private ObservableCollection<Unit> units = [];

    public List<Sex> SexValues { get; } = [.. Enum.GetValues<Sex>().Cast<Sex>()];

    public SustainingFormViewModel()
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
        // Ensure ReleaseUnitCombo is initialized if needed
        // Example: SustainingDocument.ReleaseUnitCombo = UnitComboEnum.Stake;
    }

    [RelayCommand]
    private void AddPersonReleased()
    {
        SustainingDocument.PeopleReleased.Add(new PersonRelease { Ward = Units.FirstOrDefault() });
    }

    [RelayCommand]
    private void AddPersonSustained()
    {
        SustainingDocument.PeopleSustained.Add(new PersonSustain { Ward = Units.FirstOrDefault() });
    }

    [RelayCommand]
    private void Submit()
    {
        // TODO: Gather form data and handle submit
    }
}
