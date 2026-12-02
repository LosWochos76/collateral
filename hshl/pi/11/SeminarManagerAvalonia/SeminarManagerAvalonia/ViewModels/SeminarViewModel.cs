using System.Collections.ObjectModel;
using System.ComponentModel.DataAnnotations;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SeminarManagerAvalonia.Misc;
using SeminarManagerAvalonia.Models;

namespace SeminarManagerAvalonia.ViewModels;

public partial class SeminarViewModel : ObservableValidator
{
    private NavigationStore navigation;
    private DataRepository repository;
    private Seminar model;

    [ObservableProperty]
    [NotifyDataErrorInfo]
    [Required]
    [MinLength(3)]
    [NotifyCanExecuteChangedFor(nameof(OkCommand))]
    private string name = string.Empty;

    [ObservableProperty]
    [NotifyDataErrorInfo]
    [Required]
    [NotifyPropertyChangedFor(nameof(DozentName))]
    [NotifyCanExecuteChangedFor(nameof(OkCommand))]
    private Person dozent;

    // Ersatz für die MessageBox der WPF-Version
    [ObservableProperty]
    private string fehlermeldung = string.Empty;

    public ObservableCollection<Person> Teilnehmer { get; private set; } = new ObservableCollection<Person>();
    public ObservableCollection<Person> Persons { get; set; } = new ObservableCollection<Person>();
    public PersonMultiSelectViewModel MultiSelect { get; set; }

    public string DozentName
    {
        get
        {
            return Dozent != null ? Dozent.Vorname + " " + Dozent.Nachname : string.Empty;
        }
    }

    public bool HasNoErrors { get { return !HasErrors; } }

    [RelayCommand(CanExecute = nameof(HasNoErrors))]
    public async Task Ok()
    {
        if (MultiSelect.SelectedElements.Contains(Dozent))
        {
            Fehlermeldung = "Der Dozent darf nicht gleichzeitig Teilnehmer sein!";
            return;
        }

        model.Name = Name;
        model.Dozent = Dozent;

        model.Teilnehmer.Clear();
        foreach (var obj in MultiSelect.SelectedElements)
            model.Teilnehmer.Add(obj);

        repository.Seminars.Save(model);
        await navigation.GoBack();
    }

    [RelayCommand]
    public async Task Cancel()
    {
        await navigation.GoBack();
    }

    public SeminarViewModel(NavigationStore navigation, DataRepository repository, Seminar model)
    {
        this.navigation = navigation;
        this.repository = repository;
        this.model = model;

        foreach (var obj in repository.Persons.Elements)
            Persons.Add(obj);

        Name = model.Name;
        Dozent = model.Dozent;

        foreach (var obj in model.Teilnehmer)
            Teilnehmer.Add(obj);

        MultiSelect = new PersonMultiSelectViewModel(repository, Teilnehmer);

        ValidateAllProperties();
    }
}
