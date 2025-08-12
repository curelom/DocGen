using CommunityToolkit.Mvvm.ComponentModel;
using System.Collections.ObjectModel;
using System.Runtime.InteropServices.Marshalling;

namespace DocGen.Shared;

public enum Sex
{
    Male,
    Female
}

public partial class SustainingDocument : ObservableObject
{
    [ObservableProperty]
    private string title = "Release and Sustaining Form";
    partial void OnTitleChanged(string value) { OnPropertyChanged(nameof(SummaryOfReleasesDisplay)); OnPropertyChanged(nameof(SummaryOfSustainingsDisplay)); }

    [ObservableProperty]
    private List<Unit> units = [];
    partial void OnUnitsChanged(List<Unit> value) { OnPropertyChanged(nameof(SummaryOfReleasesDisplay)); OnPropertyChanged(nameof(SummaryOfSustainingsDisplay)); }

    [ObservableProperty]
    private DateOnly date = new(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day);
    partial void OnDateChanged(DateOnly value) { OnPropertyChanged(nameof(SummaryOfReleasesDisplay)); OnPropertyChanged(nameof(SummaryOfSustainingsDisplay)); }

    [ObservableProperty]
    private string summaryOfReleases = "The following {people} {have} been released from {callings} in the {unit} and we would like to give {pronoun} a vote of thanks for {possessive_pronoun} service.";
    partial void OnSummaryOfReleasesChanged(string value) { OnPropertyChanged(nameof(SummaryOfReleasesDisplay)); OnPropertyChanged(nameof(SummaryOfSustainingsDisplay)); }

    public string SummaryOfReleasesDisplay
    {
        get {
            string pronoun = "them";
            string possessivePronoun = "their";
            string people = "";
            string have = "has";
            string unitComboDisplay = "Stake";
            switch (ReleaseUnitCombo)
            {
                case UnitComboEnum.Ward:
                    unitComboDisplay = "Ward";
                    break;
                case UnitComboEnum.StakeOrWard:
                    unitComboDisplay = "Stake or Ward";
                    break;
            }

            if (PeopleReleased.Count > 1)
            {
                people = "people";
                have = "have";
            }
            else if (PeopleReleased.FirstOrDefault()?.Sex == Sex.Male)
            {
                people = "brother";
                pronoun = "him";
                possessivePronoun = "his";
            }
            else
            {
                people = "sister";
                pronoun = "her";
                possessivePronoun = "her";
            }
            string callings = "calling";
            if(PeopleReleased.Count > 1)
                callings = "callings";

            string units = "";
            if (PeopleReleased.Select(x => x.Ward).Distinct().Count() > 1)
                units = "stake or ward";
            else 
                units = PeopleReleased.FirstOrDefault()?.Ward?.Name ?? "unit";

            return SummaryOfReleases.Replace("{people}", people)
                                    .Replace("{callings}", callings)
                                    .Replace("{unit}", unitComboDisplay)
                                    .Replace("{pronoun}", pronoun)
                                    .Replace("{possessive_pronoun}", possessivePronoun)
                                    .Replace("{have}", have); 
        }
    }

    private ObservableCollection<PersonRelease> peopleReleased = [];
    public ObservableCollection<PersonRelease> PeopleReleased
    {
        get => peopleReleased;
        set
        {
            if (peopleReleased != value)
            {
                if (peopleReleased != null)
                {
                    peopleReleased.CollectionChanged -= PeopleReleased_CollectionChanged;
                    foreach (var p in peopleReleased) p.PropertyChanged -= PersonRelease_PropertyChanged;
                }
                peopleReleased = value;
                if (peopleReleased != null)
                {
                    peopleReleased.CollectionChanged += PeopleReleased_CollectionChanged;
                    foreach (var p in peopleReleased) p.PropertyChanged += PersonRelease_PropertyChanged;
                }
                OnPropertyChanged();
                OnPropertyChanged(nameof(SummaryOfReleasesDisplay));
                OnPropertyChanged(nameof(SummaryOfSustainingsDisplay));
            }
        }
    }
    private void PeopleReleased_CollectionChanged(object? sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
    {
        if (e.NewItems != null)
            foreach (PersonRelease p in e.NewItems)
                p.PropertyChanged += PersonRelease_PropertyChanged;
        if (e.OldItems != null)
            foreach (PersonRelease p in e.OldItems)
                p.PropertyChanged -= PersonRelease_PropertyChanged;
        OnPropertyChanged(nameof(SummaryOfReleasesDisplay));
        OnPropertyChanged(nameof(SummaryOfSustainingsDisplay));
    }
    private void PersonRelease_PropertyChanged(object? sender, System.ComponentModel.PropertyChangedEventArgs e)
    {
        OnPropertyChanged(nameof(SummaryOfReleasesDisplay));
        OnPropertyChanged(nameof(SummaryOfSustainingsDisplay));
    }

    [ObservableProperty]
    private string releaseInstructions = "Those who wish to express their appreciation may manifest it by the uplifted hand";

    [ObservableProperty]
    private string summaryOfSustainings = "The following {people} {have} been called in the {unit} and we propose that {pronoun} be sustained.\r\n (Ask the person or persons to stand as their name(s) are read).\r\n";
    partial void OnSummaryOfSustainingsChanged(string value) { OnPropertyChanged(nameof(SummaryOfSustainingsDisplay)); OnPropertyChanged(nameof(SummaryOfReleasesDisplay)); }

    public string SummaryOfSustainingsDisplay
    {
        get
        {
            string pronoun = "them";
            string people = "";
            string have = "has";

            string unitComboDisplay = "Stake";
            switch (SustainingUnitCombo)
            {
                case UnitComboEnum.Ward:
                    unitComboDisplay = "Ward";
                    break;
                case UnitComboEnum.StakeOrWard:
                    unitComboDisplay = "Stake or Ward";
                    break;
            }

            if (PeopleSustained.Count > 1)
            {
                people = "people";
                have = "have";
            }
            else if (PeopleSustained.FirstOrDefault()?.Sex == Sex.Male)
            {
                people = "brother";
                pronoun = "him";
            }
            else
            {
                people = "sister";
                pronoun = "her";
            }
            string callings = "calling";
            if (PeopleSustained.Count > 1)
                callings = "callings";

            string units = "";
            if (PeopleSustained.Select(x => x.Ward).Distinct().Count() > 1)
                units = "stake or ward";
            else
                units = PeopleSustained.FirstOrDefault()?.Ward?.Name ?? "unit";

            return SummaryOfSustainings.Replace("{people}", people)
                                    .Replace("{callings}", callings)
                                    .Replace("{unit}", unitComboDisplay)
                                    .Replace("{pronoun}", pronoun)
                                    .Replace("{have}", have);
        }
    }

    private ObservableCollection<PersonSustain> peopleSustained = new();
    public ObservableCollection<PersonSustain> PeopleSustained
    {
        get => peopleSustained;
        set
        {
            if (peopleSustained != value)
            {
                if (peopleSustained != null)
                {
                    peopleSustained.CollectionChanged -= PeopleSustained_CollectionChanged;
                    foreach (var p in peopleSustained) p.PropertyChanged -= PersonSustain_PropertyChanged;
                }
                peopleSustained = value;
                if (peopleSustained != null)
                {
                    peopleSustained.CollectionChanged += PeopleSustained_CollectionChanged;
                    foreach (var p in peopleSustained) p.PropertyChanged += PersonSustain_PropertyChanged;
                }
                OnPropertyChanged();
                OnPropertyChanged(nameof(SummaryOfSustainingsDisplay));
                OnPropertyChanged(nameof(SummaryOfReleasesDisplay));
            }
        }
    }
    private void PeopleSustained_CollectionChanged(object? sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
    {
        if (e.NewItems != null)
            foreach (PersonSustain p in e.NewItems)
                p.PropertyChanged += PersonSustain_PropertyChanged;
        if (e.OldItems != null)
            foreach (PersonSustain p in e.OldItems)
                p.PropertyChanged -= PersonSustain_PropertyChanged;
        OnPropertyChanged(nameof(SummaryOfSustainingsDisplay));
        OnPropertyChanged(nameof(SummaryOfReleasesDisplay));
    }
    private void PersonSustain_PropertyChanged(object? sender, System.ComponentModel.PropertyChangedEventArgs e)
    {
        OnPropertyChanged(nameof(SummaryOfSustainingsDisplay));
        OnPropertyChanged(nameof(SummaryOfReleasesDisplay));
    }

    [ObservableProperty]
    private string sustainInstructions = "Those in favor may manifest by the uplifted hand.  [Pause briefly for the sustaining vote]\r\nThose opposed, if any, may manifest it. [Pause briefly to allow for a dissenting vote, if any]\r\n";

    [ObservableProperty]
    private UnitComboEnum releaseUnitCombo = UnitComboEnum.Stake;
    partial void OnReleaseUnitComboChanged(UnitComboEnum value) { OnPropertyChanged(nameof(SummaryOfReleasesDisplay)); OnPropertyChanged(nameof(SummaryOfSustainingsDisplay)); }

    [ObservableProperty]
    private UnitComboEnum sustainingUnitCombo = UnitComboEnum.Stake;
    partial void OnSustainingUnitComboChanged(UnitComboEnum value) { OnPropertyChanged(nameof(SummaryOfReleasesDisplay)); OnPropertyChanged(nameof(SummaryOfSustainingsDisplay)); }


    public SustainingDocument()
    {
        PeopleReleased.CollectionChanged += PeopleReleased_CollectionChanged;
        foreach (var p in PeopleReleased) p.PropertyChanged += PersonRelease_PropertyChanged;
        PeopleSustained.CollectionChanged += PeopleSustained_CollectionChanged;
        foreach (var p in PeopleSustained) p.PropertyChanged += PersonSustain_PropertyChanged;
    }
}

public class Unit
{
    public int Id { get; set; }
    public UnitType Type { get; set; }
    public string? UnitCode { get; set; }
    public string Name { get; set; } = string.Empty;
}

public partial class Person : ObservableObject
{
    [ObservableProperty]
    private string name = string.Empty;
    [ObservableProperty]
    private Sex sex;
    [ObservableProperty]
    private string calling = string.Empty;
    [ObservableProperty]
    private Unit? ward;
}

public enum UnitComboEnum
{
    Ward = 0,
    Stake = 1,
    StakeOrWard = 2
}

public enum UnitType {
    Branch,
    Ward,
    Stake,
    Area,
    Other
}
public partial class PersonRelease : Person
{
    // Additional fields for release if needed
}

public partial class PersonSustain : Person
{
    // Additional fields for sustain if needed
}
