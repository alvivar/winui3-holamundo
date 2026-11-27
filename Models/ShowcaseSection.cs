using HolaMundo.Pages;

namespace HolaMundo.Models;

public sealed record ShowcaseSection(string Key, Type PageType, string Title, string Description, string Glyph, string Keywords)
{
    public static IReadOnlyList<ShowcaseSection> Catalog { get; } =
    [
        new("home", typeof(HomePage), "Home", "Tune the appearance and explore the showcase.", "\uE80F", "theme backdrop mica acrylic metrics"),
        new("buttons", typeof(ButtonsPage), "Buttons & Actions", "Format a note and try push, split, and selection controls.", "\uE768", "command click toggle split repeat checkbox radio switch format"),
        new("layouts", typeof(LayoutsPage), "Layouts & Panels", "Arrange tiles in five panels and explore structural containers.", "\uE8A9", "grid stack relative wrap viewbox split view expander border scroll zoom spacing padding"),
        new("inputs", typeof(InputsPage), "Inputs & Forms", "Design a workshop card with a live preview.", "\uE70F", "form text password city suggest track number slider rating calendar date time color picker"),
        new("menus", typeof(MenusDialogsPage), "Menus, Dialogs & Feedback", "Review a draft with commands, overlays, and notifications.", "\uE8BD", "menu command bar keyboard accelerator shortcut dialog flyout teaching tip tooltip info badge notification progress ring"),
        new("collections", typeof(CollectionsPage), "Collections & Tabs", "Organize tasks, browse assets, and navigate a tabbed workspace.", "\uE8FD", "list grid filter selection reorder tree folder breadcrumb selector tab pips pager"),
        new("desktop", typeof(DesktopWindowingPage), "Desktop & Windowing", "Change presenters, arrange windows, and open native pickers.", "\uE7F4", "presenter resize center top monitor full screen compact overlay secondary file folder picker")
    ];

    public bool Matches(string query) =>
        Title.Contains(query, StringComparison.CurrentCultureIgnoreCase) ||
        Keywords.Contains(query, StringComparison.CurrentCultureIgnoreCase);
}
