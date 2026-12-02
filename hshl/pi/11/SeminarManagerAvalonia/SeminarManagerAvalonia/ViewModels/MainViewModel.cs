using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using CommunityToolkit.Mvvm.Input;
using SeminarManagerAvalonia.Misc;
using SeminarManagerAvalonia.Models;

namespace SeminarManagerAvalonia.ViewModels;

// DataContext der DrawerPage: stellt die Befehle des Seitenmenüs bereit.
public partial class MainViewModel : ViewModelBase
{
    private NavigationStore personen;
    private NavigationStore seminare;
    private DataRepository repository;

    public MainViewModel(NavigationStore personen, NavigationStore seminare, DataRepository repository)
    {
        this.personen = personen;
        this.seminare = seminare;
        this.repository = repository;
    }

    [RelayCommand]
    public void Save()
    {
        JsonSerializer.SaveToFile(repository, "daten.json");
    }

    [RelayCommand]
    public async Task Load()
    {
        var result = JsonSerializer.LoadFromFile("daten.json");
        if (result == null)
            return;

        repository = result;
        await personen.Reset(new PersonListViewModel(personen, repository), "Personen");
        await seminare.Reset(new SeminarListViewModel(seminare, repository), "Seminare");
    }

    [RelayCommand]
    public void ExitApplication()
    {
        if (Application.Current?.ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
            desktop.Shutdown();
    }
}
