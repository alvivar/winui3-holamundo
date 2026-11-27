using HolaMundo.Models;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Navigation;

namespace HolaMundo.Pages;

public sealed partial class PlaceholderPage : Page
{
    public PlaceholderPage() => InitializeComponent();

    protected override void OnNavigatedTo(NavigationEventArgs e)
    {
        var section = (ShowcaseSection)e.Parameter;
        Heading.Text = section.Title;
        Description.Text = section.Description;
    }
}
