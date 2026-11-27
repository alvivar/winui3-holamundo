using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

namespace HolaMundo.Pages;

public sealed partial class MenusDialogsPage : Page
{
    private string _checkpoint;

    public MenusDialogsPage()
    {
        InitializeComponent();
        _checkpoint = DraftNote.Text;

        SeverityPicker.SelectedValuePath = nameof(ComboBoxItem.Tag);
        foreach (var severity in Enum.GetValues<InfoBarSeverity>())
            SeverityPicker.Items.Add(new ComboBoxItem { Content = severity.ToString(), Tag = severity });
        SeverityPicker.SelectedValue = InfoBarSeverity.Informational;
        SeverityPicker.SelectionChanged += (_, _) => UpdateNotice();

        ProgressMode.ItemsSource = new[] { "Determinate", "Indeterminate", "Paused", "Error" };
        ProgressMode.SelectionChanged += (_, _) => UpdateProgress();
        ProgressAmount.ValueChanged += (_, _) => UpdateProgress();
        ProgressMode.SelectedIndex = 0;
    }

    private void New_Click(object sender, RoutedEventArgs e)
    {
        DraftNote.Text = "No review note yet.";
        PinDraft.IsChecked = false;
        DraftHeading.Text = "Review draft";
        Status.Text = "Started a new draft.";
    }

    private void SaveCheckpoint()
    {
        _checkpoint = DraftNote.Text;
        Status.Text = "Saved a checkpoint of the review note.";
    }

    private void Save_Click(object sender, RoutedEventArgs e) => SaveCheckpoint();

    private void Restore_Click(object sender, RoutedEventArgs e)
    {
        DraftNote.Text = _checkpoint;
        Status.Text = "Restored the last note checkpoint.";
    }

    private void Template_Click(object sender, RoutedEventArgs e)
    {
        string template = ((MenuFlyoutItem)sender).Text;
        DraftNote.Text = template == "Meeting notes" ? "Meeting notes: capture the next steps." : "Release notes: list the changes.";
        Status.Text = $"Applied the {template.ToLowerInvariant()} template.";
    }

    private void Guidance_Click(object sender, RoutedEventArgs e)
    {
        bool show = ((ToggleMenuFlyoutItem)sender).IsChecked;
        Guidance.Visibility = show ? Visibility.Visible : Visibility.Collapsed;
        Status.Text = show ? "Showing command guidance." : "Hid command guidance.";
    }

    private void Pin_Click(object sender, RoutedEventArgs e)
    {
        bool pinned = PinDraft.IsChecked == true;
        DraftHeading.Text = pinned ? "Pinned review draft" : "Review draft";
        Status.Text = pinned ? "Pinned this draft." : "Unpinned this draft.";
    }

    private void Stamp_Click(object sender, RoutedEventArgs e)
    {
        DraftNote.Text = $"Reviewed at {DateTime.Now:t}.";
        Status.Text = "Stamped the draft with the current time.";
    }

    private void ClearNote_Click(object sender, RoutedEventArgs e)
    {
        DraftNote.Text = "No review note yet.";
        Status.Text = "Cleared the review note.";
    }

    private async void Review_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new ContentDialog
        {
            Title = "Review this draft?",
            Content = DraftNote.Text,
            PrimaryButtonText = "Approve",
            SecondaryButtonText = "Request changes",
            CloseButtonText = "Cancel",
            DefaultButton = ContentDialogButton.Primary,
            XamlRoot = XamlRoot,
            RequestedTheme = ActualTheme
        };
        var result = await dialog.ShowAsync();
        Status.Text = result switch
        {
            ContentDialogResult.Primary => "Review approved (Primary).",
            ContentDialogResult.Secondary => "Changes requested (Secondary).",
            _ => "Review canceled (None)."
        };
    }

    private void ApplyNote_Click(object sender, RoutedEventArgs e)
    {
        string note = NoteEditor.Text.Trim();
        DraftNote.Text = note.Length == 0 ? "No review note yet." : note;
        NoteFlyout.Hide();
        Status.Text = "Applied the quick review note.";
    }

    private void Tip_Click(object sender, RoutedEventArgs e) => ReviewTip.IsOpen = true;

    private void TipSave_Click(TeachingTip sender, object args)
    {
        SaveCheckpoint();
        sender.IsOpen = false;
    }

    private void UpdateNotice()
    {
        Notice.Severity = (InfoBarSeverity)SeverityPicker.SelectedValue;
        Notice.Message = Notice.Severity switch
        {
            InfoBarSeverity.Success => "The draft passed review.",
            InfoBarSeverity.Warning => "The review is due soon.",
            InfoBarSeverity.Error => "A required review is missing.",
            _ => "The draft is ready for review."
        };
        Notice.IsOpen = true;
        Status.Text = $"Notification severity: {Notice.Severity}.";
    }

    private void Acknowledge_Click(object sender, RoutedEventArgs e)
    {
        Notice.IsOpen = false;
        Status.Text = "Acknowledged the review notification.";
    }

    private void Reopen_Click(object sender, RoutedEventArgs e)
    {
        Notice.IsOpen = true;
        Status.Text = "Reopened the review notification.";
    }

    private void AddBadge_Click(object sender, RoutedEventArgs e) => SetUnread(UnreadBadge.Value + 1);
    private void SubtractBadge_Click(object sender, RoutedEventArgs e) => SetUnread(UnreadBadge.Value - 1);
    private void ClearBadge_Click(object sender, RoutedEventArgs e) => SetUnread(0);

    private void SetUnread(int count)
    {
        UnreadBadge.Value = count;
        UnreadBadge.Visibility = count == 0 ? Visibility.Collapsed : Visibility.Visible;
        SubtractBadge.IsEnabled = count > 0;
        Status.Text = $"Unread reviews: {count}.";
    }

    private void UpdateProgress()
    {
        string mode = (string)ProgressMode.SelectedItem;
        bool indeterminate = mode == "Indeterminate";
        ProgressAmount.IsEnabled = mode == "Determinate";
        ProgressWheel.IsIndeterminate = ProgressLine.IsIndeterminate = indeterminate;
        ProgressLine.ShowPaused = mode == "Paused";
        ProgressLine.ShowError = mode == "Error";
        ProgressWheel.Value = ProgressLine.Value = ProgressAmount.Value;
        VisualStateManager.GoToState(this, mode switch
        {
            "Paused" => "PausedProgress",
            "Error" => "ErrorProgress",
            _ => "NormalProgress"
        }, false);
        ProgressLabel.Text = indeterminate ? "In progress…" : $"{mode}: {ProgressAmount.Value:0}%";
    }
}
