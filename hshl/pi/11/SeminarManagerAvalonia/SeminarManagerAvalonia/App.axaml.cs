using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using SeminarManagerAvalonia.Misc;
using SeminarManagerAvalonia.Models;
using SeminarManagerAvalonia.ViewModels;
using SeminarManagerAvalonia.Views;

namespace SeminarManagerAvalonia;

public partial class App : Application
{
    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
    }

    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            var repository = new DataRepository();
            var main = new MainWindow();

            // Ein NavigationStore je Reiter
            var personen = new NavigationStore(main.PersonenPage);
            var seminare = new NavigationStore(main.SeminarePage);

            var start = new PersonListViewModel(personen, repository);
            main.PersonenPage.Content = personen.CreatePage(start, "Personen");
            main.SeminarePage.Content = seminare.CreatePage(new SeminarListViewModel(seminare, repository), "Seminare");

            main.DataContext = new MainViewModel(personen, seminare, repository);
            desktop.MainWindow = main;
        }

        base.OnFrameworkInitializationCompleted();
    }
}
