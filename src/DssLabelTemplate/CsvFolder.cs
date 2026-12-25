namespace DssLabelTemplate;

// The logic behind the first column of the 3-column view (2.1.0, Daan 2026-12-25): which label-csv files are in the label
// folder, what each tile shows (the sheet and the number of labels), the groups Today / Yesterday / Older, and the search.
// No window code here, so the tests can check it directly. The column itself is CsvFolderColumn.cs.

/// <summary>What a tile shows of one label-csv file, read once (see <see cref="CsvFolderReader"/>).</summary>
internal class CsvFileSummary
{
    public string Path { get; }
    public string Name => System.IO.Path.GetFileName(Path);

    /// <summary>When the file was written last (local time): the order of the tiles and the time on them.</summary>
    public DateTime LastWrite { get; }

    /// <summary>The value of the SHEET column (of the first label), "" when the file has none.</summary>
    public string Sheet { get; }

    public int LabelCount { get; }

    /// <summary>The values of the ID column (the part IDs): the search finds a file by one of them.</summary>
    public IReadOnlyList<string> Ids { get; }

    /// <summary>False when the file could not be read (in use, gone meanwhile): the tile says so, a click still tries.</summary>
    public bool Readable { get; }

    public CsvFileSummary(string path, DateTime lastWrite, string sheet, int labelCount, IReadOnlyList<string> ids, bool readable)
    {
        Path = path;
        LastWrite = lastWrite;
        Sheet = sheet;
        LabelCount = labelCount;
        Ids = ids;
        Readable = readable;
    }

    /// <summary>What a tile shows of a label-csv: the sheet of its first label, the number of labels and the part IDs.</summary>
    public static CsvFileSummary FromCsv(LabelCsv csv, DateTime lastWrite)
    {
        string sheet = csv.Rows.Count > 0 && csv.Rows[0].TryGetValue("SHEET", out string? value) ? value.Trim() : "";
        var ids = csv.Rows.Select(row => row.TryGetValue("ID", out string? id) ? id.Trim() : "").Where(id => id != "").ToList();
        return new CsvFileSummary(csv.FilePath, lastWrite, sheet, csv.Rows.Count, ids, readable: true);
    }

    /// <summary>
    /// True when the search text is in the file name, the sheet or one of the part IDs (any capitals). An empty search
    /// matches every file. A barcode scanner types the whole code at once, so a scanned part ID finds its file.
    /// </summary>
    public bool Matches(string search)
    {
        string text = search.Trim();
        if (text == "")
        {
            return true;
        }

        return Name.Contains(text, StringComparison.OrdinalIgnoreCase)
            || Sheet.Contains(text, StringComparison.OrdinalIgnoreCase)
            || Ids.Any(id => id.Contains(text, StringComparison.OrdinalIgnoreCase));
    }
}

/// <summary>The groups of the tiles, newest first.</summary>
internal enum CsvFileAge
{
    Today,
    Yesterday,
    Older,
}

/// <summary>What the folder holds now: the files (newest first), or why there is nothing to show.</summary>
internal class CsvFolderContent
{
    public string Folder { get; }
    public IReadOnlyList<CsvFileSummary> Files { get; }

    /// <summary>False when the folder does not exist or cannot be opened (the network drive is not connected).</summary>
    public bool Reachable { get; }

    public CsvFolderContent(string folder, IReadOnlyList<CsvFileSummary> files, bool reachable)
    {
        Folder = folder;
        Files = files;
        Reachable = reachable;
    }

    /// <summary>The group of a file written at <paramref name="written"/>, seen at <paramref name="now"/> (both local time).</summary>
    public static CsvFileAge AgeOf(DateTime written, DateTime now)
    {
        if (written.Date >= now.Date)
        {
            return CsvFileAge.Today; // also a file "from the future" (another PC's clock): it is new
        }

        return written.Date == now.Date.AddDays(-1) ? CsvFileAge.Yesterday : CsvFileAge.Older;
    }
}

/// <summary>
/// Reads the label-csv files of a folder. Every file is read only once: the next time only its date and size are
/// compared (a cache), so a folder with hundreds of old files is looked at again quickly. Runs on a background thread
/// (a network drive can be slow), ONE reading at a time: the cache is not shared between threads.
/// </summary>
internal class CsvFolderReader
{
    private readonly Dictionary<string, (DateTime Time, long Size, CsvFileSummary Summary)> _cache = new(StringComparer.OrdinalIgnoreCase);

    /// <summary>All *.csv files directly in <paramref name="folder"/>, newest first. Never throws.</summary>
    public CsvFolderContent Read(string folder)
    {
        FileInfo[] files;
        try
        {
            var directory = new DirectoryInfo(folder);
            if (folder.Trim() == "" || !directory.Exists)
            {
                return new CsvFolderContent(folder, Array.Empty<CsvFileSummary>(), reachable: false);
            }

            files = directory.GetFiles("*.csv", SearchOption.TopDirectoryOnly);
        }
        catch (Exception error) when (error is IOException || error is UnauthorizedAccessException || error is ArgumentException || error is System.Security.SecurityException)
        {
            return new CsvFolderContent(folder, Array.Empty<CsvFileSummary>(), reachable: false);
        }

        var summaries = new List<CsvFileSummary>();
        var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (FileInfo file in files)
        {
            CsvFileSummary? summary = Summary(file);
            if (summary != null)
            {
                summaries.Add(summary);
                seen.Add(file.FullName);
            }
        }

        // Forget the files that are gone (the folder can change, files are removed by the user).
        foreach (string gone in _cache.Keys.Where(path => !seen.Contains(path)).ToList())
        {
            _cache.Remove(gone);
        }

        summaries.Sort((a, b) =>
        {
            int byTime = b.LastWrite.CompareTo(a.LastWrite); // newest first
            return byTime != 0 ? byTime : string.Compare(a.Name, b.Name, StringComparison.OrdinalIgnoreCase);
        });
        return new CsvFolderContent(folder, summaries, reachable: true);
    }

    /// <summary>The summary of one file, from the cache when it did not change. Null when the file is gone meanwhile.</summary>
    private CsvFileSummary? Summary(FileInfo file)
    {
        DateTime time;
        long size;
        try
        {
            file.Refresh();
            if (!file.Exists)
            {
                return null;
            }

            time = file.LastWriteTime;
            size = file.Length;
        }
        catch (Exception error) when (error is IOException || error is UnauthorizedAccessException)
        {
            return null;
        }

        if (_cache.TryGetValue(file.FullName, out var known) && known.Time == time && known.Size == size)
        {
            return known.Summary;
        }

        CsvFileSummary summary;
        try
        {
            summary = CsvFileSummary.FromCsv(LabelCsv.Read(file.FullName), time);
        }
        catch (Exception error) when (error is IOException || error is UnauthorizedAccessException || error is ArgumentException || error is NotSupportedException)
        {
            // In use (TsDssConverter is writing it) or unreadable: shown as such, and read again at the next look.
            return new CsvFileSummary(file.FullName, time, "", 0, Array.Empty<string>(), readable: false);
        }

        _cache[file.FullName] = (time, size, summary);
        return summary;
    }
}
