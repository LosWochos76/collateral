using System;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SeminarManagerAvalonia.Misc;
using SeminarManagerAvalonia.Models;

namespace SeminarManagerAvalonia.ViewModels;

public partial class PersonListViewModel : ViewModelBase, IRefreshable
{
    private NavigationStore navigation;
    private DataRepository repository;
    public ObservableCollection<Person> Elements { get; set; } = new();

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsElementSelected))]
    [NotifyCanExecuteChangedFor(nameof(RemoveElementCommand))]
    [NotifyCanExecuteChangedFor(nameof(EditElementCommand))]
    private Person selectedElement = null;

    public bool IsElementSelected { get { return SelectedElement != null; } }

    [RelayCommand(CanExecute = nameof(IsElementSelected))]
    public void RemoveElement()
    {
        repository.Persons.RemoveById(SelectedElement.ID);
        UpdateElements();
    }

    [RelayCommand(CanExecute = nameof(IsElementSelected))]
    public async Task EditElement()
    {
        var viewmodel = new PersonViewModel(navigation, repository, SelectedElement);
        await navigation.NavigateTo(viewmodel, "Person bearbeiten");
    }

    [RelayCommand]
    public async Task NewElement()
    {
        var new_person = new Person("", "", DateTime.Now);
        var viewmodel = new PersonViewModel(navigation, repository, new_person);
        await navigation.NavigateTo(viewmodel, "Neue Person");
    }

    public PersonListViewModel(NavigationStore navigation, DataRepository repository)
    {
        this.navigation = navigation;
        this.repository = repository;
        UpdateElements();
    }

    // Wird über NavigatedTo aufgerufen, auch wenn man zur Liste zurückkehrt.
    public void Refresh()
    {
        UpdateElements();
    }

    private void UpdateElements()
    {
        Elements.Clear();
        foreach (var element in repository.Persons.Elements)
            Elements.Add(element);
    }
}
