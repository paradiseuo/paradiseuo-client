#nullable enable

using System;
using System.Collections.Generic;
using System.IO;
using ClassicUO.Utility.Logging;

namespace ClassicUO.Game.Managers;

/// <summary>
/// Map marker files and icons shipped with each client release. They live in their own folder, separate from
/// anything the player adds, so files a newer release no longer ships can be deleted safely.
/// </summary>
internal static class BundledMarkers
{
    /// <summary>Lists every bundled file, relative to <see cref="FolderPath"/>. Written by the release workflow.</summary>
    private const string MANIFEST_FILE = "manifest.txt";

    /// <summary>Folder holding the bundled .map files.</summary>
    public static string FolderPath { get; } = Path.Combine(CUOEnviroment.ExecutablePath, "Data", "Client", "ParadiseMarkers");

    /// <summary>Folder holding the bundled marker icons.</summary>
    public static string IconsPath { get; } = Path.Combine(FolderPath, "MapIcons");

    /// <summary>
    /// Deletes files in <see cref="FolderPath"/> that the current release's manifest does not list. Client updates
    /// overwrite files but never delete them, so renamed or removed markers would otherwise linger. Does nothing
    /// when there is no manifest, so a build without bundled markers never deletes anything.
    /// </summary>
    public static void RemoveStaleFiles()
    {
        string manifestPath = Path.Combine(FolderPath, MANIFEST_FILE);

        if (!File.Exists(manifestPath))
            return;

        try
        {
            var keep = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { MANIFEST_FILE };

            foreach (string line in File.ReadAllLines(manifestPath))
            {
                string entry = line.Trim();

                if (entry.Length > 0)
                    keep.Add(NormalizeSeparators(entry));
            }

            foreach (string file in Directory.GetFiles(FolderPath, "*", SearchOption.AllDirectories))
            {
                string relative = NormalizeSeparators(Path.GetRelativePath(FolderPath, file));

                if (!keep.Contains(relative))
                    File.Delete(file);
            }
        }
        catch (Exception ex)
        {
            Log.Warn($"Could not remove stale bundled map markers: {ex.Message}");
        }
    }

    private static string NormalizeSeparators(string path) => path.Replace('\\', '/');
}
