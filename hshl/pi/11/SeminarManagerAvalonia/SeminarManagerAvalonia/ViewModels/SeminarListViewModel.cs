using System.Collections.ObjectModel;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SeminarManagerAvalonia.Misc;
using SeminarManagerAvalonia.Models;

namespace SeminarManagerAvalonia.ViewModels;

public partial class SeminarListViewModel : ViewModelBase, IRefreshable
{
    private NavigationStore navigation;
    private DataRepository repository;
    public ObservableCollection<Seminar> Elements { get; set; } = new();

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsElementSelected))]
    [NotifyCanExecuteChangedFor(nameof(RemoveElementCommand))]
    [NotifyCanExecuteChangedFor(nameof(EditElementCommand))]
    private Seminar selectedElement = null;

    public bool IsElementSelected { get { return SelectedElement != null; } }

    [RelayCommand(CanExecute = nameof(IsElementSelected))]
    public void RemoveElement()
    {
        repository.Seminars.RemoveById(SelectedElement.ID);
        UpdateElements();
    }

    [RelayCommand(CanExecute = nameof(IsElementSelected))]
    public async Task EditElement()
    {
        var viewmodel = new SeminarViewModel(navigation, repository, SelectedElement);
        await navigation.NavigateTo(viewmodel, "Seminar bearbeiten");
    }

    [RelayCommand]
    public async Task NewElement()
    {
        var viewmodel = new SeminarViewModel(navigation, repository, new Seminar(""));
        await navigation.NavigateTo(viewmodel, "Neues Seminar");
    }

    public SeminarListViewModel(NavigationStore navigation, DataRepository repository)
    {
        this.navigation = navigation;
        this.repository = repository;
        UpdateElements();
    }

    public void Refresh()
    {
        UpdateElements();
    }

    private void UpdateElements()
    {
        Elements.Clear();
        foreach (var element in repository.Seminars.Elements)
            Elements.Add(element);
    }
}
