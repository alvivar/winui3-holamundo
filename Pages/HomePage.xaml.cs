using HolaMundo.Models;
using Microsoft.UI.Windowing;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

namespace HolaMundo.Pages;

public sealed partial class HomePage : Page
{
    private readonly MainWindow _window = MainWindow.Current;
    private readonly AppWindow _appWindow = MainWindow.Current.AppWindow;
    private XamlRoot? _metricsRoot;

    public HomePage()
    {
        InitializeComponent();
        ExploreCards.ItemsSource = ShowcaseSection.Catalog.Where(s => s.PageType != typeof(HomePage)).ToArray();
        foreach (var theme in Enum.GetValues<ElementTheme>())
            ThemeSelector.Items.Add(new ComboBoxItem { Content = theme == ElementTheme.Default ? "System" : theme.ToString(), Tag = theme });
        foreach (var kind in Enum.GetValues<BackdropKind>())
            BackdropSelector.Items.Add(new ComboBoxItem
            {
                Content = MainWindow.BackdropLabel(kind),
                Tag = kind,
                IsEnabled = MainWindow.IsBackdropSupported(kind)
            });
    }

    private void Page_Loaded(object sender, RoutedEventArgs e)
    {
        _metricsRoot = XamlRoot;
        _metricsRoot.Changed += MetricsRoot_Changed;
        _appWindow.Changed += AppWindow_Changed;
        _window.AppearanceChanged += Appearance_Changed;
        UpdateSize();
        UpdateScale(_metricsRoot);
        SyncAppearance();
    }

    private void Page_Unloaded(object sender, RoutedEventArgs e)
    {
        _metricsRoot!.Changed -= MetricsRoot_Changed;
        _metricsRoot = null;
        _appWindow.Changed -= AppWindow_Changed;
        _window.AppearanceChanged -= Appearance_Changed;
    }

    private void MetricsRoot_Changed(XamlRoot sender, XamlRootChangedEventArgs args) => UpdateScale(sender);

    private void UpdateScale(XamlRoot root) => ScaleValue.Text = $"{root.RasterizationScale:P0}";

    private void AppWindow_Changed(AppWindow sender, AppWindowChangedEventArgs args)
    {
        if (args.DidSizeChange) UpdateSize();
    }

    private void UpdateSize()
    {
        var size = _appWindow.Size;
        WindowSize.Text = $"{size.Width} × {size.Height} px";
    }

    private void Appearance_Changed(object? sender, EventArgs e) => SyncAppearance();

    private void SyncAppearance()
    {
        ThemeSelector.SelectedItem = ThemeSelector.Items.Cast<ComboBoxItem>().Single(item => (ElementTheme)item.Tag == _window.Theme);
        BackdropSelector.SelectedItem = BackdropSelector.Items.Cast<ComboBoxItem>().Single(item => (BackdropKind)item.Tag == _window.ActiveBackdrop);
        ThemeValue.Text = _window.EffectiveTheme.ToString();
        BackdropValue.Text = MainWindow.BackdropLabel(_window.ActiveBackdrop);
    }

    private void Theme_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (ThemeSelector.SelectedItem is ComboBoxItem { Tag: ElementTheme theme } && theme != _window.Theme)
            _window.SetTheme(theme);
    }

    private void Backdrop_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (BackdropSelector.SelectedItem is ComboBoxItem { Tag: BackdropKind kind } && kind != _window.ActiveBackdrop)
            _window.SetBackdrop(kind);
    }

    private void Explore_Click(object sender, RoutedEventArgs e) =>
        _window.Navigate((ShowcaseSection)((Button)sender).Tag);
}
