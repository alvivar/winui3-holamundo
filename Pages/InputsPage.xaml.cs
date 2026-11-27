using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using Windows.UI;

namespace HolaMundo.Pages;

public sealed partial class InputsPage : Page
{
    private static readonly string[] Cities = ["Amsterdam", "Austin", "Boston", "Chicago", "London", "Madrid", "Portland", "Seattle", "Stockholm", "Toronto"];
    private readonly SolidColorBrush _accent = new();

    public InputsPage()
    {
        InitializeComponent();
        AccentBanner.Background = _accent;
        RestoreDefaults();
        WorkshopTitle.TextChanged += (_, _) => UpdatePreview();
        AccessCode.PasswordChanged += (_, _) => UpdatePreview();
        Track.SelectionChanged += (_, _) => UpdatePreview();
        Fee.ValueChanged += (_, _) => UpdatePreview();
        Duration.ValueChanged += (_, _) => UpdatePreview();
        Difficulty.RegisterPropertyChangedCallback(RatingControl.ValueProperty, (_, _) => UpdatePreview());
        WorkshopDate.DateChanged += (_, _) => UpdatePreview();
        StartTime.SelectedTimeChanged += (_, _) => UpdatePreview();
        BannerPicker.ColorChanged += (_, _) => UpdatePreview();
    }

    private void Body_SizeChanged(object sender, SizeChangedEventArgs e)
    {
        bool wide = e.NewSize.Width >= 600;
        Workspace.RowSpacing = wide ? 0 : 12;
        Workspace.ColumnSpacing = wide ? 12 : 0;
        PreviewColumn.Width = new GridLength(wide ? 0.82 : 0, GridUnitType.Star);
        Grid.SetColumn(PreviewCard, wide ? 1 : 0);
        Grid.SetRow(FormFields, wide ? 0 : 1);
        PositionPreview();
    }

    private void Body_ViewChanged(object sender, ScrollViewerViewChangedEventArgs e) => PositionPreview();
    private void Preview_SizeChanged(object sender, SizeChangedEventArgs e) => PositionPreview();

    private void PositionPreview()
    {
        // Keep the preview in view beside the form. A tall preview scrolls until its bottom is visible.
        double overflow = Math.Max(0, PreviewCard.ActualHeight - BodyScroller.ViewportHeight);
        PreviewOffset.Y = Grid.GetColumn(PreviewCard) == 1 ? Math.Max(0, BodyScroller.VerticalOffset - overflow) : 0;
    }

    private void Reset_Click(object sender, RoutedEventArgs e) => RestoreDefaults();

    private void RestoreDefaults()
    {
        WorkshopTitle.Text = "Designing for the desktop";
        AccessCode.Password = string.Empty;
        City.Text = "Seattle";
        City.ItemsSource = null;
        Track.SelectedIndex = 0;
        Fee.Value = 25;
        Duration.Value = 60;
        Difficulty.Value = -1;
        WorkshopDate.Date = DateTimeOffset.Now.Date.AddDays(7);
        StartTime.SelectedTime = new TimeSpan(10, 0, 0);
        BannerPicker.Color = Color.FromArgb(255, 58, 135, 175);
        UpdatePreview();
    }

    private void City_TextChanged(AutoSuggestBox sender, AutoSuggestBoxTextChangedEventArgs args)
    {
        if (args.Reason == AutoSuggestionBoxTextChangeReason.UserInput)
        {
            string query = sender.Text.Trim();
            sender.ItemsSource = query.Length == 0 ? null :
                Cities.Where(city => city.Contains(query, StringComparison.OrdinalIgnoreCase)).ToArray();
        }
        UpdateLocation();
    }

    private void City_SuggestionChosen(AutoSuggestBox sender, AutoSuggestBoxSuggestionChosenEventArgs args) =>
        sender.Text = (string)args.SelectedItem;

    private void City_QuerySubmitted(AutoSuggestBox sender, AutoSuggestBoxQuerySubmittedEventArgs args)
    {
        sender.Text = args.ChosenSuggestion as string ?? args.QueryText.Trim();
        UpdateLocation();
    }

    private void UpdateLocation() =>
        PreviewLocation.Text = string.IsNullOrWhiteSpace(City.Text) ? "Location to be announced" : City.Text.Trim();

    private void UpdatePreview()
    {
        PreviewTitle.Text = string.IsNullOrWhiteSpace(WorkshopTitle.Text) ? "Untitled workshop" : WorkshopTitle.Text.Trim();
        TrackBadge.Text = (string)Track.SelectedItem;
        UpdateLocation();
        PreviewAccess.Text = AccessCode.Password.Length == 0 ? "Access: Open" : "Access: Code required";
        PreviewFee.Text = double.IsNaN(Fee.Value) ? "Fee to be announced" : $"Registration: USD {Fee.Value:N2}";
        string date = WorkshopDate.Date?.ToString("D") ?? "Date to be announced";
        string time = StartTime.SelectedTime is TimeSpan start ? TimeOnly.FromTimeSpan(start).ToShortTimeString() : "Time to be announced";
        PreviewSchedule.Text = $"{date} · {time} · {Duration.Value:0} minutes";
        Duration.Header = $"Duration: {Duration.Value:0} minutes";
        PreviewRating.Text = Difficulty.Value < 0 ? "Difficulty: Not rated" : $"Difficulty: {Difficulty.Value:0} / 5";
        var color = BannerPicker.Color;
        _accent.Color = color;
        AccentHex.Text = $"Banner: #{color.R:X2}{color.G:X2}{color.B:X2}";
    }
}
