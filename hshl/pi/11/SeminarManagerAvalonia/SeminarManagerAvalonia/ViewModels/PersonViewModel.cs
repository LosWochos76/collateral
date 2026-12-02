using System;
using System.ComponentModel.DataAnnotations;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SeminarManagerAvalonia.Misc;
using SeminarManagerAvalonia.Models;

namespace SeminarManagerAvalonia.ViewModels;

public partial class PersonViewModel : ObservableValidator
{
    private NavigationStore navigation;
    private DataRepository repository;
    private Person model;

    [ObservableProperty]
    [NotifyDataErrorInfo]
    [Required]
    [MinLength(3)]
    [NotifyCanExecuteChangedFor(nameof(OkCommand))]
    [NotifyPropertyChangedFor(nameof(FullName))]
    private string vorname = string.Empty;

    [ObservableProperty]
    [NotifyDataErrorInfo]
    [Required(AllowEmptyStrings = false)]
    [MinLength(3)]
    [NotifyCanExecuteChangedFor(nameof(OkCommand))]
    [NotifyPropertyChangedFor(nameof(FullName))]
    private string nachname = string.Empty;

    // CalendarDatePicker arbeitet mit DateTime?
    [ObservableProperty]
    [NotifyDataErrorInfo]
    [Required]
    [NotifyCanExecuteChangedFor(nameof(OkCommand))]
    private DateTime? geburtstag = DateTime.Now.Date;

    public string FullName { get { return Vorname + " " + Nachname; } }
    public bool HasNoErrors { get { return !HasErrors; } }

    [RelayCommand(CanExecute = nameof(HasNoErrors))]
    public async Task Ok()
    {
        model.Vorname = Vorname;
        model.Nachname = Nachname;
        model.Geburtstag = Geburtstag ?? DateTime.MinValue;

        repository.Persons.Save(model);
        await navigation.GoBack();
    }

    [RelayCommand]
    public async Task Cancel()
    {
        await navigation.GoBack();
    }

    public PersonViewModel(NavigationStore navigation, DataRepository repository, Person model)
    {
        this.navigation = navigation;
        this.repository = repository;
        this.model = model;

        Vorname = model.Vorname;
        Nachname = model.Nachname;
        Geburtstag = model.Geburtstag;
        ValidateAllProperties();
    }
}
