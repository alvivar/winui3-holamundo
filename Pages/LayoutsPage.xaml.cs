using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using Windows.Foundation;

namespace HolaMundo.Pages;

public sealed partial class LayoutsPage : Page
{
    private int _tileCount = 5;
    private const int MaxTiles = 12;

    public LayoutsPage()
    {
        InitializeComponent();
        PanelPicker.ItemsSource = new[] { "StackPanel", "Grid", "RelativePanel", "VariableSizedWrapGrid", "Viewbox" };
        foreach (var axis in new[] { Orientation.Horizontal, Orientation.Vertical })
            AxisPicker.Items.Add(new ComboBoxItem { Content = axis.ToString(), Tag = axis });
        AlignmentPicker.ItemsSource = new[] { "Start", "Center", "End" };
        foreach (var stretch in new[] { Stretch.Uniform, Stretch.UniformToFill, Stretch.Fill, Stretch.None })
            StretchPicker.Items.Add(new ComboBoxItem { Content = stretch.ToString(), Tag = stretch });
        foreach (var picker in new[] { PanelPicker, AxisPicker, AlignmentPicker, StretchPicker })
        {
            picker.SelectedIndex = 0;
            picker.SelectionChanged += (_, _) => RefreshPlayground();
        }
        foreach (var slider in new[] { Gap, RowGap, Inset, PreviewWidth })
            slider.ValueChanged += (_, _) => RefreshPlayground();
        RefreshPlayground();

        SplitViewDisplayMode[] modes =
        [
            SplitViewDisplayMode.Inline, SplitViewDisplayMode.CompactInline,
            SplitViewDisplayMode.Overlay, SplitViewDisplayMode.CompactOverlay
        ];
        foreach (var mode in modes)
            SplitMode.Items.Add(new ComboBoxItem { Content = mode.ToString(), Tag = mode });
        SplitMode.SelectedIndex = 0;
        SplitMode.SelectionChanged += (_, _) => SplitDemo.DisplayMode = (SplitViewDisplayMode)((ComboBoxItem)SplitMode.SelectedItem).Tag;
        foreach (var slider in new[] { Radius, Stroke, InnerSpace })
            slider.ValueChanged += (_, _) => RefreshBorder();
        RefreshBorder();
        BuildMap();
    }

    private void AddTile_Click(object sender, RoutedEventArgs e)
    {
        _tileCount++;
        RefreshPlayground();
    }

    private void RemoveTile_Click(object sender, RoutedEventArgs e)
    {
        _tileCount--;
        RefreshPlayground();
    }

    private void RefreshPlayground()
    {
        var mode = (string)PanelPicker.SelectedItem;
        bool stack = mode == "StackPanel", grid = mode == "Grid", wrap = mode == "VariableSizedWrapGrid", viewbox = mode == "Viewbox";
        Show(AxisPicker, stack || wrap);
        Show(AlignmentPicker, stack || grid);
        Show(Gap, stack || grid);
        Gap.Header = grid ? "Column spacing" : "Spacing";
        Show(RowGap, grid);
        Show(Inset, stack || grid);
        Show(StretchPicker, viewbox);
        Show(PreviewWidth, viewbox);
        AddTile.IsEnabled = _tileCount < MaxTiles;
        RemoveTile.IsEnabled = _tileCount > 1;

        var axis = (Orientation)((ComboBoxItem)AxisPicker.SelectedItem).Tag;
        var stretch = (Stretch)((ComboBoxItem)StretchPicker.SelectedItem).Tag;
        var tiles = Enumerable.Range(1, _tileCount).Select(i => Tile(i.ToString())).ToArray();
        Stage.Children.Clear();
        FrameworkElement panel;
        string summary;
        switch (mode)
        {
            case "StackPanel":
                panel = BuildStack(tiles, axis);
                summary = $"{axis}; spacing {Gap.Value}, padding {Inset.Value}, cross-axis alignment: {AlignmentPicker.SelectedItem}.";
                break;
            case "Grid":
                panel = BuildGrid(tiles);
                summary = $"Columns: 84 / Auto / *. Rows: 48 / Auto / remaining *. Gaps {Gap.Value} × {RowGap.Value}, padding {Inset.Value}, horizontal alignment: {AlignmentPicker.SelectedItem}.";
                break;
            case "RelativePanel":
                panel = BuildRelative(tiles);
                summary = "The last tile anchors at bottom right. Other tiles sit right of their neighbor and below the row above.";
                break;
            case "VariableSizedWrapGrid":
                panel = BuildWrap(tiles, axis);
                summary = $"{axis} flow, wrapping after four cells. Larger tiles span two columns or two rows.";
                break;
            default:
                panel = BuildViewbox(tiles, stretch);
                summary = $"{stretch}: a 240 × 112 tile sheet inside a {PreviewWidth.Value} × 128 viewport.";
                break;
        }
        Stage.Children.Add(panel);
        PanelSummary.Text = $"{mode} · {_tileCount} {(_tileCount == 1 ? "tile" : "tiles")} — {summary}";
    }

    private static void Show(UIElement control, bool visible) => control.Visibility = visible ? Visibility.Visible : Visibility.Collapsed;

    private Border Tile(string label) => new()
    {
        Style = (Style)Resources["TileStyle"],
        Child = new TextBlock { Text = label, HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center }
    };

    private HorizontalAlignment ItemAlignment => AlignmentPicker.SelectedIndex switch
    {
        0 => HorizontalAlignment.Left,
        1 => HorizontalAlignment.Center,
        _ => HorizontalAlignment.Right
    };

    private StackPanel BuildStack(Border[] tiles, Orientation axis)
    {
        var panel = new StackPanel { Orientation = axis, Padding = new Thickness(Inset.Value), Spacing = Gap.Value };
        foreach (var tile in tiles)
        {
            if (axis == Orientation.Vertical) tile.HorizontalAlignment = ItemAlignment;
            else tile.VerticalAlignment = AlignmentPicker.SelectedIndex switch
            {
                0 => VerticalAlignment.Top,
                1 => VerticalAlignment.Center,
                _ => VerticalAlignment.Bottom
            };
            panel.Children.Add(tile);
        }
        return panel;
    }

    private Grid BuildGrid(Border[] tiles)
    {
        int rows = Math.Max(3, (tiles.Length + 2) / 3);
        var grid = new Grid
        {
            MinWidth = 320, MinHeight = 2 * Inset.Value + rows * 44 + (rows - 1) * RowGap.Value,
            Padding = new Thickness(Inset.Value), ColumnSpacing = Gap.Value, RowSpacing = RowGap.Value
        };
        grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(84) });
        grid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        grid.ColumnDefinitions.Add(new ColumnDefinition());
        grid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(48) });
        grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        while (grid.RowDefinitions.Count < rows) grid.RowDefinitions.Add(new RowDefinition());
        for (int i = 0; i < tiles.Length; i++)
        {
            Grid.SetColumn(tiles[i], i % 3);
            Grid.SetRow(tiles[i], i / 3);
            tiles[i].HorizontalAlignment = ItemAlignment;
            grid.Children.Add(tiles[i]);
        }
        return grid;
    }

    private static RelativePanel BuildRelative(Border[] tiles)
    {
        var panel = new RelativePanel();
        for (int i = 0; i < tiles.Length; i++)
        {
            var tile = tiles[i];
            tile.Margin = new Thickness(4);
            if (i == tiles.Length - 1)
            {
                RelativePanel.SetAlignRightWithPanel(tile, true);
                RelativePanel.SetAlignBottomWithPanel(tile, true);
            }
            else
            {
                if (i % 4 != 0) RelativePanel.SetRightOf(tile, tiles[i - 1]);
                if (i >= 4) RelativePanel.SetBelow(tile, tiles[i - 4]);
            }
            panel.Children.Add(tile);
        }
        return panel;
    }

    private static VariableSizedWrapGrid BuildWrap(Border[] tiles, Orientation axis)
    {
        var panel = new VariableSizedWrapGrid { Orientation = axis, ItemWidth = 56, ItemHeight = 40, MaximumRowsOrColumns = 4 };
        for (int i = 0; i < tiles.Length; i++)
        {
            var tile = tiles[i];
            tile.Margin = new Thickness(2);
            if (i % 3 == 0) VariableSizedWrapGrid.SetColumnSpan(tile, 2);
            if (i % 3 == 1) VariableSizedWrapGrid.SetRowSpan(tile, 2);
            panel.Children.Add(tile);
        }
        return panel;
    }

    private Border BuildViewbox(Border[] tiles, Stretch stretch)
    {
        var sheet = new Grid { Width = 240, Height = 112 };
        for (int i = 0; i < 4; i++) sheet.ColumnDefinitions.Add(new ColumnDefinition());
        for (int i = 0; i < 3; i++) sheet.RowDefinitions.Add(new RowDefinition());
        for (int i = 0; i < tiles.Length; i++)
        {
            Grid.SetColumn(tiles[i], i % 4);
            Grid.SetRow(tiles[i], i / 4);
            tiles[i].Margin = new Thickness(2);
            sheet.Children.Add(tiles[i]);
        }
        var viewport = new Grid
        {
            Width = PreviewWidth.Value, Height = 128,
            Clip = new RectangleGeometry { Rect = new Rect(0, 0, PreviewWidth.Value, 128) }
        };
        viewport.Children.Add(new Viewbox { Stretch = stretch, Child = sheet });
        return new Border
        {
            Style = (Style)Application.Current.Resources["ShowcaseCardStyle"],
            Padding = new Thickness(0), CornerRadius = new CornerRadius(0),
            HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center,
            Child = viewport
        };
    }

    private void TogglePane_Click(object sender, RoutedEventArgs e) => SplitDemo.IsPaneOpen = !SplitDemo.IsPaneOpen;
    private void Details_Expanding(Expander sender, ExpanderExpandingEventArgs args) => ExpandState.Text = "IsExpanded: True";
    private void Details_Collapsed(Expander sender, ExpanderCollapsedEventArgs args) => ExpandState.Text = "IsExpanded: False";

    private void RefreshBorder()
    {
        SampleSurface.CornerRadius = new CornerRadius(Radius.Value);
        SampleSurface.BorderThickness = new Thickness(Stroke.Value);
        SampleSurface.Padding = new Thickness(InnerSpace.Value);
        BorderSummary.Text = $"Radius {Radius.Value}  ·  Stroke {Stroke.Value}  ·  Padding {InnerSpace.Value}";
    }

    private void BuildMap()
    {
        for (int col = 0; col < 10; col++) Map.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(120) });
        for (int row = 0; row < 6; row++)
        {
            Map.RowDefinitions.Add(new RowDefinition { Height = new GridLength(72) });
            for (int col = 0; col < Map.ColumnDefinitions.Count; col++)
            {
                var cell = Tile($"{(char)('A' + row)}{col + 1}");
                Grid.SetRow(cell, row);
                Grid.SetColumn(cell, col);
                Map.Children.Add(cell);
            }
        }
    }

    private void ZoomOut_Click(object sender, RoutedEventArgs e) => Zoom(MapView.ZoomFactor - 0.25f);
    private void ZoomReset_Click(object sender, RoutedEventArgs e) => Zoom(1);
    private void ZoomIn_Click(object sender, RoutedEventArgs e) => Zoom(MapView.ZoomFactor + 0.25f);
    private void Zoom(float factor) =>
        MapView.ZoomTo(Math.Clamp(factor, (float)MapView.MinZoomFactor, (float)MapView.MaxZoomFactor), null);

    private void MapView_ViewChanged(ScrollView sender, object args)
    {
        ZoomLevel.Text = $"Zoom: {sender.ZoomFactor:P0}";
        ZoomOut.IsEnabled = sender.ZoomFactor > sender.MinZoomFactor;
        ZoomIn.IsEnabled = sender.ZoomFactor < sender.MaxZoomFactor;
    }
}
