using System.Threading.Tasks;
using Avalonia.Controls;
using CommunityToolkit.Mvvm.ComponentModel;

namespace SeminarManagerAvalonia.Misc;

// Kapselt eine NavigationPage, damit die ViewModels keine Pages kennen müssen.
public class NavigationStore
{
    private readonly NavigationPage navigationPage;

    public NavigationStore(NavigationPage navigationPage)
    {
        this.navigationPage = navigationPage;
    }

    public ContentPage CreatePage(ObservableObject viewModel, string header)
    {
        var page = new ContentPage { Header = header, Content = viewModel };
        page.NavigatedTo += (sender, e) => (viewModel as IRefreshable)?.Refresh();
        return page;
    }

    public Task NavigateTo(ObservableObject viewModel, string header)
        => navigationPage.PushAsync(CreatePage(viewModel, header));

    public Task GoBack() => navigationPage.PopAsync();

    // Tauscht die erste Seite aus, z.B. nach dem Laden neuer Daten.
    public async Task Reset(ObservableObject viewModel, string header)
    {
        await navigationPage.PopToRootAsync();
        await navigationPage.ReplaceAsync(CreatePage(viewModel, header));
    }
}
