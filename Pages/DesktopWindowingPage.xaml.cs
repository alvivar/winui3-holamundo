using Microsoft.UI.Windowing;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.Windows.Storage.Pickers;
using Windows.Graphics;

namespace HolaMundo.Pages;

public sealed partial class DesktopWindowingPage : Page
{
    private readonly MainWindow _window = MainWindow.Current;
    private readonly AppWindow _appWindow = MainWindow.Current.AppWindow;

    public DesktopWindowingPage() => InitializeComponent();

    private void Page_Loaded(object sender, RoutedEventArgs e)
    {
        _appWindow.Changed += AppWindow_Changed;
        _window.SecondaryWindowsChanged += SecondaryWindows_Changed;
        UpdateMetrics();
        UpdateWindowCount();
    }

    private void Page_Unloaded(object sender, RoutedEventArgs e)
    {
        _appWindow.Changed -= AppWindow_Changed;
        _window.SecondaryWindowsChanged -= SecondaryWindows_Changed;
    }

    private void AppWindow_Changed(AppWindow sender, AppWindowChangedEventArgs args)
    {
        if (args.DidPresenterChange || args.DidSizeChange || args.DidPositionChange) UpdateMetrics();
    }

    private RectInt32 ScreenWorkArea() =>
        DisplayArea.GetFromWindowId(_appWindow.Id, DisplayAreaFallback.Nearest).WorkArea;

    private void UpdateMetrics()
    {
        var size = _appWindow.Size;
        var point = _appWindow.Position;
        var area = ScreenWorkArea();
        PresenterMetric.Text = $"Presenter: {_appWindow.Presenter.Kind}";
        BoundsMetric.Text = $"Window: {size.Width} × {size.Height} px at ({point.X}, {point.Y})";
        WorkAreaMetric.Text = $"Monitor work area: {area.Width} × {area.Height} px at ({area.X}, {area.Y})";
        var overlapped = _appWindow.Presenter as OverlappedPresenter;
        ReturnButton.Visibility = overlapped == null ? Visibility.Visible : Visibility.Collapsed;
        OverlappedButton.IsEnabled = overlapped == null;
        CompactButton.IsEnabled = _appWindow.Presenter.Kind != AppWindowPresenterKind.CompactOverlay;
        FullScreenButton.IsEnabled = _appWindow.Presenter.Kind != AppWindowPresenterKind.FullScreen;
        TopSwitch.IsEnabled = overlapped != null;
        foreach (var control in SizingControls.Children.OfType<Control>()) control.IsEnabled = overlapped != null;
        TopSwitch.IsOn = overlapped?.IsAlwaysOnTop ?? false;
    }

    private void CompactOverlay_Click(object sender, RoutedEventArgs e) => _appWindow.SetPresenter(AppWindowPresenterKind.CompactOverlay);
    private void FullScreen_Click(object sender, RoutedEventArgs e) => _appWindow.SetPresenter(AppWindowPresenterKind.FullScreen);
    private void Overlapped_Click(object sender, RoutedEventArgs e) => _appWindow.SetPresenter(AppWindowPresenterKind.Default);

    private void TopSwitch_Toggled(object sender, RoutedEventArgs e)
    {
        if (_appWindow.Presenter is OverlappedPresenter presenter && presenter.IsAlwaysOnTop != TopSwitch.IsOn)
            presenter.IsAlwaysOnTop = TopSwitch.IsOn;
    }

    private void CompactSize_Click(object sender, RoutedEventArgs e) => ResizeWindow(900, 640);
    private void DefaultSize_Click(object sender, RoutedEventArgs e) => ResizeWindow(1180, 780);
    private void WideSize_Click(object sender, RoutedEventArgs e) => ResizeWindow(1360, 840);

    private void RestoreForSizing()
    {
        var presenter = (OverlappedPresenter)_appWindow.Presenter;
        if (presenter.State != OverlappedPresenterState.Restored) presenter.Restore();
    }

    private void ResizeWindow(int width, int height)
    {
        RestoreForSizing();
        var area = ScreenWorkArea();
        width = Math.Min(width, area.Width);
        height = Math.Min(height, area.Height);
        int x = Math.Clamp(_appWindow.Position.X, area.X, area.X + area.Width - width);
        int y = Math.Clamp(_appWindow.Position.Y, area.Y, area.Y + area.Height - height);
        _appWindow.MoveAndResize(new RectInt32(x, y, width, height));
    }

    private void Center_Click(object sender, RoutedEventArgs e)
    {
        RestoreForSizing();
        var area = ScreenWorkArea();
        var size = _appWindow.Size;
        _appWindow.Move(new PointInt32(area.X + (area.Width - size.Width) / 2, area.Y + (area.Height - size.Height) / 2));
    }

    private void OpenWindow_Click(object sender, RoutedEventArgs e) => _window.OpenSecondaryWindow();
    private void CloseAll_Click(object sender, RoutedEventArgs e) => _window.CloseSecondaryWindows();

    private void SecondaryWindows_Changed(object? sender, EventArgs e) => UpdateWindowCount();

    private void UpdateWindowCount()
    {
        WindowCount.Text = $"Open secondary windows: {_window.SecondaryWindowCount}";
        CloseAll.IsEnabled = _window.SecondaryWindowCount > 0;
    }

    private async void PickFile_Click(object sender, RoutedEventArgs e)
    {
        SetPickersEnabled(false);
        try
        {
            var picker = new FileOpenPicker(_appWindow.Id) { Title = "Choose a showcase file" };
            picker.FileTypeFilter.Add("*");
            var file = await picker.PickSingleFileAsync();
            if (file == null) PickerResult.Text = "Selection cancelled.";
            else
            {
                var info = new FileInfo(file.Path);
                PickerResult.Text = $"{info.Name}\n{info.FullName}\n{info.Length:N0} bytes";
            }
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            PickerResult.Text = $"Could not read the file details: {ex.Message}";
        }
        finally { SetPickersEnabled(true); }
    }

    private async void PickFolder_Click(object sender, RoutedEventArgs e)
    {
        SetPickersEnabled(false);
        try
        {
            var picker = new FolderPicker(_appWindow.Id) { Title = "Choose a showcase folder" };
            var folder = await picker.PickSingleFolderAsync();
            PickerResult.Text = folder?.Path ?? "Selection cancelled.";
        }
        finally { SetPickersEnabled(true); }
    }

    private void SetPickersEnabled(bool enabled) => PickFile.IsEnabled = PickFolder.IsEnabled = enabled;
}
