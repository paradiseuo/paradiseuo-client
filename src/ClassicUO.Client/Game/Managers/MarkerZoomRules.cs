#nullable enable

using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using ClassicUO.Utility.Logging;

namespace ClassicUO.Game.Managers;

/// <summary>
/// The lowest world map zoom index at which each bundled marker group is drawn, read from a rules file shipped
/// alongside the bundled markers. Lets the markers repository decide what the zoomed-out map shows without a
/// client change.
/// </summary>
/// <remarks>
/// Each line is <c>&lt;group&gt; &lt;zoomIndex&gt;</c>, where the group is a marker file's name without its
/// extension. The group <c>default</c> covers every group the file does not list. Blank lines and lines starting
/// with <c>#</c> are ignored. Without a readable file, every group shows at every zoom.
/// </remarks>
internal sealed class MarkerZoomRules
{
    #region Private members

    /// <summary>Name of the rules file inside the bundled markers folder.</summary>
    private const string FILE_NAME = "ZoomLevels.txt";

    private const string DEFAULT_GROUP = "default";
    private const char COMMENT_PREFIX = '#';

    private readonly Dictionary<string, int> _minZoomByGroup = new(StringComparer.OrdinalIgnoreCase);
    private int _defaultMinZoom;

    #endregion

    #region Public methods

    /// <summary>
    /// Reads the rules file from <paramref name="folderPath"/>. Malformed lines are logged and skipped.
    /// </summary>
    /// <param name="folderPath">Folder holding the bundled marker files.</param>
    /// <returns>The rules; empty, so that nothing is hidden, when the file is missing or unreadable.</returns>
    public static MarkerZoomRules Load(string folderPath)
    {
        var rules = new MarkerZoomRules();
        string path = Path.Combine(folderPath, FILE_NAME);

        if (!File.Exists(path))
            return rules;

        try
        {
            foreach (string rawLine in File.ReadAllLines(path))
                rules.ParseLine(rawLine.Trim(), path);
        }
        catch (Exception e)
        {
            Log.Error($"Failed to read marker zoom rules {path}: {e}");

            return new MarkerZoomRules();
        }

        return rules;
    }

    /// <summary>
    /// Gets the lowest zoom index at which a marker group is drawn.
    /// </summary>
    /// <param name="groupName">The marker file's name without its extension.</param>
    /// <returns>The group's own rule, else the default rule, else <c>0</c> (every zoom).</returns>
    public int GetMinZoomIndex(string groupName) =>
        _minZoomByGroup.TryGetValue(groupName, out int minZoom) ? minZoom : _defaultMinZoom;

    #endregion

    #region Private methods

    private void ParseLine(string line, string path)
    {
        if (line.Length == 0 || line[0] == COMMENT_PREFIX)
            return;

        // The zoom is the last word, so group names may contain spaces.
        int split = line.LastIndexOf(' ');

        if (split <= 0
            || !int.TryParse(line.AsSpan(split + 1), NumberStyles.Integer, CultureInfo.InvariantCulture, out int minZoom))
        {
            Log.Warn($"Skipping malformed marker zoom rule in {Path.GetFileName(path)}: \"{line}\"");

            return;
        }

        string group = line[..split].Trim();

        if (group.Equals(DEFAULT_GROUP, StringComparison.OrdinalIgnoreCase))
            _defaultMinZoom = minZoom;
        else
            _minZoomByGroup[group] = minZoom;
    }

    #endregion
}
