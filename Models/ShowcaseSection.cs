namespace HolaMundo.Models;

public sealed record ShowcaseSection(string Key, string Title, string Description, string Glyph, string Keywords)
{
    public static IReadOnlyList<ShowcaseSection> Catalog { get; } =
    [
        new("home", "Home", "Tune the appearance and explore the showcase.", "\uE80F", "theme backdrop mica acrylic metrics"),
        new("buttons", "Buttons & Actions", "Format a note and try push, split, and selection controls.", "\uE768", "command click toggle split repeat checkbox radio switch format"),
        new("layouts", "Layouts & Panels", "Arrange tiles in five panels and explore structural containers.", "\uE8A9", "grid stack relative wrap viewbox split view expander border scroll zoom spacing padding"),
        new("inputs", "Inputs & Forms", "Design a workshop card with a live preview.", "\uE70F", "form text password city suggest track number slider rating calendar date time color picker"),
        new("menus", "Menus, Dialogs & Feedback", "Review a draft with commands, overlays, and notifications.", "\uE8BD", "menu command bar keyboard accelerator shortcut dialog flyout teaching tip tooltip info badge notification progress ring"),
        new("collections", "Collections & Tabs", "Organize tasks, browse assets, and navigate a tabbed workspace.", "\uE8FD", "list grid filter selection reorder tree folder breadcrumb selector tab pips pager"),
        new("desktop", "Desktop & Windowing", "Work with native windows and file pickers.", "\uE7F4", "presenter resize full screen compact overlay file folder")
    ];

    public bool Matches(string query) =>
        Title.Contains(query, StringComparison.CurrentCultureIgnoreCase) ||
        Keywords.Contains(query, StringComparison.CurrentCultureIgnoreCase);
}
