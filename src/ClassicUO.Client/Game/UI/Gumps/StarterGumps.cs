#nullable enable

using ClassicUO.Configuration;
using ClassicUO.Game.Managers;

namespace ClassicUO.Game.UI.Gumps;

/// <summary>
/// Opens the windows a character starts with on its first login: the info bar, one empty action bar, and the journal.
/// They are then saved with the character's window layout, so a player who closes them keeps them closed.
/// </summary>
internal static class StarterGumps
{
    /// <summary>Puts the info bar just below the top bar.</summary>
    private const int INFO_BAR_Y = 30;

    /// <summary>Gap between the bottom of the window and the starter action bar.</summary>
    private const int ACTION_BAR_BOTTOM_MARGIN = 60;

    /// <summary>Wider than a normal new bar, for extra room and so the configure hint in its name fits.</summary>
    private const int ACTION_BAR_COLUMNS = 8;

    /// <summary>Gap between the starter journal and the bottom-left corner of the window.</summary>
    private const int JOURNAL_MARGIN = 10;

    /// <summary>Creates the starter windows that are not already open. Call after the saved gumps are restored.</summary>
    /// <param name="world">The world the windows belong to.</param>
    public static void Create(World world)
    {
        if (ProfileManager.CurrentProfile.ShowInfoBar && UIManager.GetGump<InfoBarGump>() == null)
            UIManager.Add(new InfoBarGump(world) { X = 0, Y = INFO_BAR_Y });

        if (UIManager.GetGump<ActionBarGump>() == null)
        {
            ActionBarGump bar = ActionBarGump.Create(
                world,
                TazLang.Get("actionbar_startername", "Action Bar - Right Click to Configure"),
                ACTION_BAR_COLUMNS
            );
            bar.X = (ScaleHelper.LogicalWindowWidth - bar.Width) / 2;
            bar.Y = ScaleHelper.LogicalWindowHeight - bar.Height - ACTION_BAR_BOTTOM_MARGIN;
            bar.SetInScreen();
        }

        // New players otherwise never see the journal, where most game messages land.
        if (UIManager.GetGump<ResizableJournal>() == null && UIManager.GetGump<JournalGump>() == null)
        {
            var journal = new ResizableJournal(world);
            UIManager.Add(journal);
            journal.X = JOURNAL_MARGIN;
            journal.Y = ScaleHelper.LogicalWindowHeight - journal.Height - JOURNAL_MARGIN;
            journal.SetInScreen();
        }
    }
}
