using HolaMundo.Models;
using HolaMundo.Pages;
using Microsoft.UI;
using Microsoft.UI.Composition.SystemBackdrops;
using Microsoft.UI.Windowing;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using Windows.Graphics;

namespace HolaMundo;

public enum BackdropKind { Mica, MicaAlt, DesktopAcrylic, Solid }

public sealed partial class MainWindow : Window
{
    public static new MainWindow Current { get; private set; } = null!;
    public ElementTheme Theme => Root.RequestedTheme;
    public ElementTheme EffectiveTheme => Root.ActualTheme;
    public BackdropKind ActiveBackdrop { get; private set; }
    public event EventHandler? AppearanceChanged;

    public MainWindow()
    {
        Current = this;
        InitializeComponent();
        ExtendsContentIntoTitleBar = true;
        SetTitleBar(AppTitleBar);
        AppWindow.Resize(new SizeInt32(1180, 780));
        AppWindow.SetIcon(Path.Combine(AppContext.BaseDirectory, "Assets", "AppIcon.ico"));
        Root.ActualThemeChanged += (_, _) => UpdateCaptionTheme();
        UpdateCaptionTheme();
        SetBackdrop(IsBackdropSupported(BackdropKind.Mica) ? BackdropKind.Mica :
            IsBackdropSupported(BackdropKind.DesktopAcrylic) ? BackdropKind.DesktopAcrylic : BackdropKind.Solid);

        foreach (var section in ShowcaseSection.Catalog)
        {
            Navigation.MenuItems.Add(new NavigationViewItem
            {
                Content = section.Title,
                Icon = new FontIcon { Glyph = section.Glyph },
                Tag = section
            });
        }
        Navigation.SelectedItem = Navigation.MenuItems[0];
    }

    public void SetTheme(ElementTheme theme)
    {
        Root.RequestedTheme = theme;
        AppearanceChanged?.Invoke(this, EventArgs.Empty);
    }

    private void UpdateCaptionTheme()
    {
        var titleBar = AppWindow.TitleBar;
        titleBar.PreferredTheme = EffectiveTheme == ElementTheme.Dark ? TitleBarTheme.Dark : TitleBarTheme.Light;
        titleBar.ButtonBackgroundColor = Colors.Transparent;
        titleBar.ButtonInactiveBackgroundColor = Colors.Transparent;
        AppearanceChanged?.Invoke(this, EventArgs.Empty);
    }

    public static bool IsBackdropSupported(BackdropKind kind) => kind switch
    {
        BackdropKind.Mica or BackdropKind.MicaAlt => MicaController.IsSupported(),
        BackdropKind.DesktopAcrylic => DesktopAcrylicController.IsSupported(),
        BackdropKind.Solid => true,
        _ => throw new ArgumentOutOfRangeException(nameof(kind))
    };

    public static string BackdropLabel(BackdropKind kind) => kind switch
    {
        BackdropKind.MicaAlt => "Mica Alt",
        BackdropKind.DesktopAcrylic => "Desktop Acrylic",
        _ => kind.ToString()
    };

    public void SetBackdrop(BackdropKind kind)
    {
        SystemBackdrop = kind switch
        {
            BackdropKind.Mica => new MicaBackdrop(),
            BackdropKind.MicaAlt => new MicaBackdrop { Kind = MicaKind.BaseAlt },
            BackdropKind.DesktopAcrylic => new DesktopAcrylicBackdrop(),
            BackdropKind.Solid => null,
            _ => throw new ArgumentOutOfRangeException(nameof(kind))
        };
        SolidBackground.Visibility = kind == BackdropKind.Solid ? Visibility.Visible : Visibility.Collapsed;
        ActiveBackdrop = kind;
        AppearanceChanged?.Invoke(this, EventArgs.Empty);
    }

    public void Navigate(ShowcaseSection section)
    {
        Navigation.SelectedItem = Navigation.MenuItems.Cast<NavigationViewItem>().Single(item => (ShowcaseSection)item.Tag == section);
        if (Navigation.DisplayMode != NavigationViewDisplayMode.Expanded)
            Navigation.IsPaneOpen = false;
    }

    private void Navigation_SelectionChanged(NavigationView sender, NavigationViewSelectionChangedEventArgs args)
    {
        if (args.SelectedItem is NavigationViewItem { Tag: ShowcaseSection section })
        {
            var page = section.Key switch
            {
                "home" => typeof(HomePage),
                "buttons" => typeof(ButtonsPage),
                "layouts" => typeof(LayoutsPage),
                "inputs" => typeof(InputsPage),
                "menus" => typeof(MenusDialogsPage),
                "collections" => typeof(CollectionsPage),
                _ => typeof(PlaceholderPage)
            };
            PageFrame.Navigate(page, section);
        }
    }

    private void Search_TextChanged(AutoSuggestBox sender, AutoSuggestBoxTextChangedEventArgs args)
    {
        if (args.Reason != AutoSuggestionBoxTextChangeReason.UserInput) return;
        var query = sender.Text.Trim();
        sender.ItemsSource = query.Length == 0 ? null : ShowcaseSection.Catalog.Where(s => s.Matches(query)).ToList();
    }

    private void Search_QuerySubmitted(AutoSuggestBox sender, AutoSuggestBoxQuerySubmittedEventArgs args)
    {
        var query = args.QueryText.Trim();
        if (query.Length == 0) return;
        var section = args.ChosenSuggestion as ShowcaseSection ?? ShowcaseSection.Catalog.FirstOrDefault(s => s.Matches(query));
        if (section != null)
        {
            Navigate(section);
            sender.Text = string.Empty;
        }
    }
}
