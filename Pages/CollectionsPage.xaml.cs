using System.Collections.ObjectModel;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Automation;

namespace HolaMundo.Pages;

public sealed record LibraryAsset(string Title, string Category, string Glyph)
{
    public override string ToString() => Title;
}

public sealed partial class CollectionsPage : Page
{
    private readonly ObservableCollection<string> _tasks =
        ["Review changes", "Update screenshots", "Run checks", "Write release notes", "Publish package"];

    private static readonly LibraryAsset[] Assets =
    [
        new("App icon", "Art", "\uE91B"), new("Brand palette", "Art", "\uE790"),
        new("Release notes", "Docs", "\uE8A5"), new("Style guide", "Docs", "\uE82D"),
        new("Build script", "Code", "\uE756"), new("Theme tokens", "Code", "\uE943")
    ];

    private static readonly (string Title, string Body)[] Tips =
    [
        ("Prioritize the queue", "Move the most urgent release task to the top of the list."),
        ("Filter the library", "Switch categories to find the art, documentation, or code you need."),
        ("Follow the path", "Choose a breadcrumb to jump back to a parent folder."),
        ("Keep documents handy", "Open a new tab for each document you want to keep in view.")
    ];

    private int _nextDocument = 1;

    public CollectionsPage()
    {
        InitializeComponent();

        ListViewSelectionMode[] modes =
        [
            ListViewSelectionMode.Single, ListViewSelectionMode.Multiple,
            ListViewSelectionMode.Extended, ListViewSelectionMode.None
        ];
        foreach (var mode in modes)
            ModePicker.Items.Add(new ComboBoxItem { Content = mode.ToString(), Tag = mode });
        ModePicker.SelectedIndex = 0;
        ModePicker.SelectionChanged += (_, _) =>
        {
            QueueList.SelectionMode = (ListViewSelectionMode)((ComboBoxItem)ModePicker.SelectedItem).Tag;
            UpdateQueue();
        };
        QueueList.ItemsSource = _tasks;
        QueueList.SelectedIndex = 0;
        UpdateQueue();

        FilterBar.SelectedItem = FilterBar.Items[0];
        FilterBar.SelectionChanged += (_, _) => FilterAssets();
        FilterAssets();

        var artwork = Folder("Artwork", FileNode("Banner.png"), FileNode("AppIcon.ico"));
        var workspace = Folder("Release", artwork, Folder("Guides", FileNode("Overview.md"), FileNode("Checklist.md")));
        Explorer.RootNodes.Add(workspace);
        Explorer.SelectedNode = workspace;

        AddDocument("Overview", "Release overview: prepare assets, run checks, and review the package.");
        AddDocument("Checklist", "Release checklist: confirm the version, notes, and screenshots.");

        TipPager.NumberOfPages = Tips.Length;
        TipPager.SelectedIndexChanged += (_, _) => UpdateTip();
        UpdateTip();
    }

    private void Queue_SelectionChanged(object sender, SelectionChangedEventArgs e) => UpdateQueue();

    private void Queue_DragItemsCompleted(ListViewBase sender, DragItemsCompletedEventArgs args) => UpdateQueue();

    private void UpdateQueue()
    {
        var selected = QueueList.SelectedItems;
        int index = selected.Count == 1 ? _tasks.IndexOf((string)selected[0]) : -1;
        MoveUp.IsEnabled = index > 0;
        MoveDown.IsEnabled = index >= 0 && index < _tasks.Count - 1;
        QueueSummary.Text = selected.Count == 0 ? "No tasks selected." : $"Selected ({selected.Count}): {string.Join(", ", selected)}";
    }

    private void MoveUp_Click(object sender, RoutedEventArgs e) => MoveTask(-1);
    private void MoveDown_Click(object sender, RoutedEventArgs e) => MoveTask(1);

    private void MoveTask(int offset)
    {
        var task = (string)QueueList.SelectedItem;
        int index = _tasks.IndexOf(task);
        _tasks.Move(index, index + offset);
        QueueList.SelectedItem = task;
        UpdateQueue();
    }

    private void FilterAssets()
    {
        string category = FilterBar.SelectedItem.Text;
        var selection = AssetGrid.SelectedItem as LibraryAsset;
        var visible = Assets.Where(a => category == "All" || a.Category == category).ToArray();
        AssetGrid.ItemsSource = visible;
        if (selection != null && visible.Contains(selection)) AssetGrid.SelectedItem = selection;
        UpdateAssetSummary();
    }

    private void AssetGrid_SelectionChanged(object sender, SelectionChangedEventArgs e) => UpdateAssetSummary();

    private void UpdateAssetSummary() => AssetSummary.Text =
        $"{FilterBar.SelectedItem.Text} · {AssetGrid.Items.Count} assets · Selected: {AssetGrid.SelectedItem ?? "none"}";

    private static TreeViewNode FileNode(string name) => new() { Content = name };

    private static TreeViewNode Folder(string name, params TreeViewNode[] children)
    {
        var folder = new TreeViewNode { Content = name, IsExpanded = true };
        foreach (var child in children) folder.Children.Add(child);
        return folder;
    }

    private void Explorer_SelectionChanged(TreeView sender, TreeViewSelectionChangedEventArgs args)
    {
        var path = new Stack<TreeViewNode>();
        for (var node = sender.SelectedNode; node?.Content != null; node = node.Parent)
            path.Push(node);
        PathBar.ItemsSource = path.ToArray();
    }

    private void PathBar_ItemClicked(BreadcrumbBar sender, BreadcrumbBarItemClickedEventArgs args) =>
        Explorer.SelectedNode = (TreeViewNode)args.Item;

    private TabViewItem AddDocument(string title, string summary)
    {
        var tab = new TabViewItem
        {
            Header = title,
            IconSource = new SymbolIconSource { Symbol = Symbol.Document },
            Content = new TextBlock { Text = summary, TextWrapping = TextWrapping.Wrap, Margin = new Thickness(16) }
        };
        AutomationProperties.SetName(tab, title);
        Documents.TabItems.Add(tab);
        EmptyTabs.Visibility = Visibility.Collapsed;
        return tab;
    }

    private void Documents_AddTabButtonClick(TabView sender, object args)
    {
        string title = $"Document {_nextDocument++}";
        Documents.SelectedItem = AddDocument(title, $"{title} is open in this workspace.");
    }

    private void Documents_TabCloseRequested(TabView sender, TabViewTabCloseRequestedEventArgs args)
    {
        sender.TabItems.Remove(args.Tab);
        EmptyTabs.Visibility = sender.TabItems.Count == 0 ? Visibility.Visible : Visibility.Collapsed;
    }

    private void UpdateTip()
    {
        int index = TipPager.SelectedPageIndex;
        var tip = Tips[index];
        PageIndicator.Text = $"PAGE {index + 1} OF {Tips.Length}";
        TipTitle.Text = tip.Title;
        TipBody.Text = tip.Body;
    }
}
