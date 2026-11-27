using HolaMundo.Models;
using Microsoft.UI.Text;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Windows.UI.Text;

namespace HolaMundo.Pages;

public sealed partial class ButtonsPage : Page
{
    private int _actionCount;
    private int _counter;
    private string _template = "Meeting note";
    private string _note = "A fresh page for your ideas.";
    private string _marker = "• ";
    private bool _syncingOptions;

    public ButtonsPage() => InitializeComponent();

    private void Record(string action)
    {
        LatestAction.Text = action;
        ActionCount.Text = $"Actions: {++_actionCount}";
    }

    private void Reset_Click(object sender, RoutedEventArgs e)
    {
        _actionCount = 0;
        ActionCount.Text = "Actions: 0";
        LatestAction.Text = "Action history reset.";
    }

    private void Ping_Click(object sender, RoutedEventArgs e) => Record("Ping received.");
    private void Confirm_Click(object sender, RoutedEventArgs e) => Record("Action confirmed.");

    private void Home_Click(object sender, RoutedEventArgs e)
    {
        Record("Opening Home.");
        MainWindow.Current.Navigate(ShowcaseSection.Catalog.Single(s => s.Key == "home"));
    }

    private void Repeat_Click(object sender, RoutedEventArgs e)
    {
        _counter += (RepeatButton)sender == Decrease ? -1 : 1;
        CounterValue.Text = _counter.ToString();
        Record($"Counter adjusted to {_counter}.");
    }

    private void Format_Click(object sender, RoutedEventArgs e)
    {
        Preview.FontWeight = Bold.IsChecked == true ? FontWeights.Bold : FontWeights.Normal;
        Preview.FontStyle = Italic.IsChecked == true ? FontStyle.Italic : FontStyle.Normal;
        var toggle = (ToggleButton)sender;
        Record($"{toggle.Content} {(toggle.IsChecked == true ? "enabled" : "disabled")}.");
    }

    private void Export_Opened(object sender, object e) => Record("Choosing an export format.");
    private void Export_Click(object sender, RoutedEventArgs e) => Record($"Simulated export as {((MenuFlyoutItem)sender).Text}.");

    private void Templates_Opened(object sender, object e) => Record("Choosing a note template.");

    private void Template_Click(object sender, RoutedEventArgs e)
    {
        _template = ((MenuFlyoutItem)sender).Text;
        TemplateButton.Content = $"Apply {_template.ToLowerInvariant()}";
        Record($"{_template} selected. Use Apply to update the preview.");
    }

    private void ApplyTemplate_Click(SplitButton sender, SplitButtonClickEventArgs args)
    {
        _note = _template == "Meeting note" ? "Meeting note: agree on next steps." : "Release note: describe what changed.";
        UpdatePreviewText();
        Record($"{_template} applied.");
    }

    private void Markers_Opened(object sender, object e) => Record("Choosing a list marker.");

    private void Marker_Click(object sender, RoutedEventArgs e)
    {
        var item = (MenuFlyoutItem)sender;
        ListMarker.Content = item.Text;
        _marker = (string)item.Tag;
        UpdatePreviewText();
        Record($"{item.Text} selected.");
    }

    private void ListMarker_Changed(ToggleSplitButton sender, ToggleSplitButtonIsCheckedChangedEventArgs args)
    {
        UpdatePreviewText();
        Record($"{sender.Content} {(sender.IsChecked ? "enabled" : "disabled")}.");
    }

    private void UpdatePreviewText() => Preview.Text = ListMarker.IsChecked ? _marker + _note : _note;

    private void Parent_Changed(object sender, RoutedEventArgs e)
    {
        if (_syncingOptions) return;
        _syncingOptions = true;
        var options = Options.Children.Cast<CheckBox>();
        // A mixed selection selects all on activation; a full selection clears all.
        bool select = options.Any(option => option.IsChecked != true);
        foreach (var option in options) option.IsChecked = select;
        SelectAll.IsChecked = select;
        _syncingOptions = false;
        Record(select ? "Selected all attachments." : "Cleared all attachments.");
    }

    private void Option_Changed(object sender, RoutedEventArgs e)
    {
        if (_syncingOptions) return;
        _syncingOptions = true;
        int selected = Options.Children.Cast<CheckBox>().Count(option => option.IsChecked == true);
        SelectAll.IsChecked = selected == 0 ? false : selected == Options.Children.Count ? true : null;
        _syncingOptions = false;
        var option = (CheckBox)sender;
        Record($"{option.Content} {(option.IsChecked == true ? "selected" : "cleared")} ({selected} of {Options.Children.Count}).");
    }

    private void Cadence_Changed(object sender, SelectionChangedEventArgs e) => Record($"Reminder cadence: {Cadence.SelectedItem}.");
    private void Sound_Toggled(object sender, RoutedEventArgs e) => Record(((ToggleSwitch)sender).IsOn ? "Reminder sounds enabled." : "Reminder sounds muted.");
    private void Notices_Toggled(object sender, RoutedEventArgs e) => Record(((ToggleSwitch)sender).IsOn ? "Desktop notices shown." : "Desktop notices hidden.");
}
