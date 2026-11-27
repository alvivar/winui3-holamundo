using HolaMundo.Models;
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

    private readonly List<Window> _secondaryWindows = [];
    public int SecondaryWindowCount => _secondaryWindows.Count;
    public event EventHandler? SecondaryWindowsChanged;

    public MainWindow()
    {
        Current = this;
        InitializeComponent();
        ExtendsContentIntoTitleBar = true;
        SetTitleBar(AppTitleBar);
        AppWindow.Resize(new SizeInt32(1180, 780));
        SetAppIcon(this);
        Closed += (_, _) => CloseSecondaryWindows();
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

    private static SystemBackdrop? CreateBackdrop(BackdropKind kind) => kind switch
    {
        BackdropKind.Mica => new MicaBackdrop(),
        BackdropKind.MicaAlt => new MicaBackdrop { Kind = MicaKind.BaseAlt },
        BackdropKind.DesktopAcrylic => new DesktopAcrylicBackdrop(),
        BackdropKind.Solid => null,
        _ => throw new ArgumentOutOfRangeException(nameof(kind))
    };

    public void SetBackdrop(BackdropKind kind)
    {
        SystemBackdrop = CreateBackdrop(kind);
        SolidBackground.Visibility = kind == BackdropKind.Solid ? Visibility.Visible : Visibility.Collapsed;
        ActiveBackdrop = kind;
        AppearanceChanged?.Invoke(this, EventArgs.Empty);
    }

    private static void SetAppIcon(Window window) =>
        window.AppWindow.SetIcon(Path.Combine(AppContext.BaseDirectory, "Assets", "AppIcon.ico"));

    public void OpenSecondaryWindow()
    {
        var close = new Button { Content = "Close this window" };
        var panel = new StackPanel
        {
            Padding = new Thickness(20), Spacing = 12,
            Children =
            {
                new TextBlock { Text = "Companion window", Style = (Style)Application.Current.Resources["SubtitleTextBlockStyle"] },
                new TextBlock { Text = "This window follows the main window's appearance.", TextWrapping = TextWrapping.Wrap },
                close
            }
        };
        var window = new Window { Title = "HolaMundo — Companion", Content = panel };
        SetAppIcon(window);
        window.AppWindow.Resize(new SizeInt32(560, 360));

        BackdropKind? applied = null;
        void SyncAppearance(object? sender, EventArgs args)
        {
            panel.RequestedTheme = Theme;
            panel.Background = ActiveBackdrop == BackdropKind.Solid ? SolidBackground.Background : null;
            window.AppWindow.TitleBar.PreferredTheme = AppWindow.TitleBar.PreferredTheme;
            if (applied != ActiveBackdrop)
            {
                window.SystemBackdrop = CreateBackdrop(ActiveBackdrop);
                applied = ActiveBackdrop;
            }
        }

        SyncAppearance(null, EventArgs.Empty);
        AppearanceChanged += SyncAppearance;
        close.Click += (_, _) => window.Close();
        window.Closed += (_, _) =>
        {
            AppearanceChanged -= SyncAppearance;
            _secondaryWindows.Remove(window);
            SecondaryWindowsChanged?.Invoke(this, EventArgs.Empty);
        };
        _secondaryWindows.Add(window);
        window.Activate();
        SecondaryWindowsChanged?.Invoke(this, EventArgs.Empty);
    }

    public void CloseSecondaryWindows()
    {
        foreach (var window in _secondaryWindows.ToArray()) window.Close();
    }

    public void Navigate(ShowcaseSection section)
    {
        Navigation.SelectedItem = Navigation.MenuItems.Cast<NavigationViewItem>().Single(item => (ShowcaseSection)item.Tag == section);
        if (Navigation.DisplayMode != NavigationViewDisplayMode.Expanded)
            Navigation.IsPaneOpen = false;
    }

    private void TitleBar_PaneToggleRequested(TitleBar sender, object args) => Navigation.IsPaneOpen = !Navigation.IsPaneOpen;

    private void Navigation_SelectionChanged(NavigationView sender, NavigationViewSelectionChangedEventArgs args)
    {
        if (args.SelectedItem is NavigationViewItem { Tag: ShowcaseSection section })
            PageFrame.Navigate(section.PageType, section);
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
