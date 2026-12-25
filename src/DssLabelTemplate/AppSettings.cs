using System.Text.Json;

namespace DssLabelTemplate;

/// <summary>What the program remembers between two starts (settings.json in C:\DssLabelTemplate, see <see cref="AppDataFolder"/>).</summary>
internal class AppSettings
{
    /// <summary>"nl", "fr" or "en" (see <see cref="Localizer"/>).</summary>
    public string Language { get; set; } = "nl";

    /// <summary>The label-xml or template that was open last; opened again at the next start. Empty = none.</summary>
    public string LastFile { get; set; } = "";

    /// <summary>The label-csv that belonged to the template of <see cref="LastFile"/>. Empty = none (a label-xml).</summary>
    public string LastCsvFile { get; set; } = "";

    /// <summary>The size of the label in mm: length = horizontal (along X), width = vertical (along Y). Not in the label files.</summary>
    public double LabelLength { get; set; } = DefaultLabelSize;
    public double LabelWidth { get; set; } = DefaultLabelSize;

    /// <summary>The label size when nothing else is known (mm): 100 x 100.</summary>
    public const double DefaultLabelSize = 100;

    /// <summary>The smallest and biggest label size the window accepts (mm).</summary>
    public const double MinimumLabelSize = 1;
    public const double MaximumLabelSize = 1000;

    public static bool IsValidLabelSize(double millimetres) => millimetres >= MinimumLabelSize && millimetres <= MaximumLabelSize;

    /// <summary>The printer of the last print (chosen in the print dialog); the dialog starts with it. Empty = Windows' default printer.</summary>
    public string PrinterName { get; set; } = "";

    /// <summary>
    /// The part of the width that the LEFT column (the editor) gets; the preview gets the rest. Set by dragging the vertical
    /// line between them. 0.5 = two equal halves.
    /// </summary>
    public double EditorColumnShare { get; set; } = DefaultEditorColumnShare;

    public const double DefaultEditorColumnShare = 0.5;
    public const double MinimumEditorColumnShare = 0.1;
    public const double MaximumEditorColumnShare = 0.9;

    public static bool IsValidEditorColumnShare(double share) => share >= MinimumEditorColumnShare && share <= MaximumEditorColumnShare;

    /// <summary>
    /// The part of the width of the three panels that the label-csv column of the 3-column view gets (2.1.0, Daan
    /// 2026-12-25): 0.2 by default, so a first start shows 20% / 40% / 40% (the other two share the rest by
    /// <see cref="EditorColumnShare"/>, 0.5). Set by dragging the grey gap after that column.
    /// </summary>
    public double FolderColumnShare { get; set; } = DefaultFolderColumnShare;

    public const double DefaultFolderColumnShare = 0.2;
    public const double MinimumFolderColumnShare = 0.1;
    public const double MaximumFolderColumnShare = 0.6;

    public static bool IsValidFolderColumnShare(double share) => share >= MinimumFolderColumnShare && share <= MaximumFolderColumnShare;

    /// <summary>
    /// How far the sheet map below the label is turned, in degrees counter-clockwise (Daan, 2026-10-26): 0, 90, 180, 270
    /// or -90, -180, -270 (= clockwise). The label PC sits on a console that can be turned, so the operator may look at the
    /// sheet on the machine from another side than along its length. ONLY in settings.json, not in the window. Write the
    /// number without a plus sign ("90", not "+90": that is not valid json and the whole file would give the defaults).
    /// </summary>
    public int SheetRotationInViewer { get; set; }

    public static bool IsValidSheetRotation(int degrees) => degrees % 90 == 0 && degrees >= -270 && degrees <= 270;

    /// <summary>
    /// True: the preview shows the label turned by its ROTATION (from the csv), as it will sit on the sheet; false: upright,
    /// as printed (Daan, 2026-10-26). Only the preview; ONLY in settings.json, not in the window.
    /// </summary>
    public bool ShowLabelRotation { get; set; }

    /// <summary>
    /// True: the print is turned by the label's ROTATION (from the csv), around the middle of the label (Daan, 2026-10-26).
    /// This only works for a SQUARE label (length = width): a turned label of another shape does not fit its paper, so
    /// the window then asks whether to print it upright. ONLY in settings.json, not in the window.
    /// </summary>
    public bool PrintLabelWithRotation { get; set; }

    /// <summary>
    /// True: the print button prints the label in the preview at once, WITHOUT the Windows print dialog (Daan, 2026-10-27),
    /// on <see cref="PrinterName"/> (when it is installed) or else Windows' default printer, with the driver's own settings.
    /// The page check and the square-label question still come when needed. ONLY in settings.json, not in the window.
    /// </summary>
    public bool HideWindowsPrintDialog { get; set; }

    /// <summary>
    /// True: every opened file is shown on the board (the left column shows the sheet with all label positions, as after
    /// pressing the board button) instead of the csv table or template text (Daan, 2026-11-08). Only when the labels know
    /// their sheet; the board button still closes it. ONLY in settings.json, not in the window. Default false.
    /// </summary>
    public bool ShowBoardByDefault { get; set; }

    /// <summary>
    /// On which side of the board view a CNC sign is drawn, with an arrow towards the sheet: the direction the panel
    /// follows (2.1.0, Daan 2026-12-25; the machining direction differs from machine to machine). "None" (default, no sign),
    /// "Left", "Right" or "Top": the side of the SCREEN, also when the sheet is turned. Changed in the Magic parameters.
    /// Anything else is "None" on loading.
    /// </summary>
    public string CncSideInBoardView { get; set; } = CncSides.Name(CncSide.None);

    /// <summary>The side of <see cref="CncSideInBoardView"/>. Not written to settings.json (CncSideInBoardView is).</summary>
    [System.Text.Json.Serialization.JsonIgnore]
    public CncSide CncSide => CncSides.Parse(CncSideInBoardView) ?? CncSide.None;

    /// <summary>
    /// How big the rows AND the text of the csv table are, in percent of the standard (Daan, 2026-11-08): 100 = the standard
    /// (the text 4 points bigger than the window's, the rows 14 px higher than the text), 150 = both 1.5 times as big, for
    /// reading at a distance. From 70 to 200 (50 – 300 before the ninth 2.1.0 build); anything else is 100 on loading.
    /// Changed in the Magic parameters (a slider) or in settings.json, not in the window.
    /// </summary>
    public int RowHeightCSV { get; set; } = DefaultCsvRowSize;

    public const int DefaultCsvRowSize = 100;
    public const int MinimumCsvRowSize = 70;  // 50 until the ninth 2.1.0 build (Daan: 70 – 200)
    public const int MaximumCsvRowSize = 200; // 300 until then

    public static bool IsValidCsvRowSize(int percent) => percent >= MinimumCsvRowSize && percent <= MaximumCsvRowSize;

    /// <summary>
    /// How big the tiles of the label-csv column (3-column view) are, in percent of the standard (2.1.0, Daan 2026-12-25):
    /// their text, the page sign and the room around them. The same range as <see cref="RowHeightCSV"/> (70 – 200);
    /// anything else is 100 on loading. Changed in the Magic parameters (shown only with 3 columns).
    /// </summary>
    public int RowHeightCSVFolder { get; set; } = DefaultCsvRowSize;

    /// <summary>
    /// The order of the columns in the csv table, as the operator dragged them (Daan, 2026-10-27): the column names, first
    /// = left. Saved after every drag; used again for every label-csv that is opened. Columns of a csv that are not in the
    /// list keep their file order after the ones that are; names the csv does not have are skipped (and kept for a csv
    /// that has them). Only what the table shows: the csv file itself is never changed. Empty = the order of the file.
    /// </summary>
    public List<string> CsvColumnOrder { get; set; } = new();

    /// <summary>
    /// Which way a positive ROTATION of a label (from the csv) turns it on the sheet: "CCW" (counter-clockwise, default) or
    /// "CW" (clockwise) (Daan, 2026-10-26). Used by ShowLabelRotation and PrintLabelWithRotation; to be checked on the
    /// machine with a label at 90 or 270. ONLY in settings.json, not in the window. Anything else is "CCW" on loading.
    /// </summary>
    public string LabelDirection { get; set; } = CounterClockwise;

    public const string CounterClockwise = "CCW";
    public const string Clockwise = "CW";

    /// <summary>True when <see cref="LabelDirection"/> is "CW". Not written to settings.json (LabelDirection is).</summary>
    [System.Text.Json.Serialization.JsonIgnore]
    public bool LabelRotationIsClockwise => string.Equals(LabelDirection, Clockwise, StringComparison.OrdinalIgnoreCase);

    /// <summary>
    /// The corner of the sheet the label X / Y in the csv are measured from (Daan, 2026-10-26): DSSClient's own names
    /// "Linksonder", "Linksboven", "Rechtsonder" or "Rechtsboven" (the English names work too, see <see cref="SheetCorners"/>).
    /// Must be the same corner as DSSClient's "Oriëntatie" and TsDssConverter's zero-point drop-down: TsDssConverter
    /// converts TopSolid's bottom-left positions to that corner, so with another corner here the sheet map would show the
    /// labels mirrored. ONLY in settings.json, not in the window. Anything else is "Linksonder" on loading.
    /// </summary>
    public string SheetReferenceCorner { get; set; } = SheetCorners.Name(SheetCorner.BottomLeft);

    /// <summary>
    /// How many columns the window shows (2.1.0, Daan 2026-12-25): 2 = as before, the label-csv is chosen with the path box
    /// and Browse at the top; 3 = a first column shows the label-csv files of <see cref="LabelCsvFolder"/> as tiles, one
    /// click opens one (the csv line at the top is then gone). Changed in the Magic parameters. Anything else is 2.
    /// </summary>
    public int NumberOfColumns { get; set; } = TwoColumns;

    public const int TwoColumns = 2;
    public const int ThreeColumns = 3;

    /// <summary>True when <see cref="NumberOfColumns"/> is 3. Not written to settings.json (NumberOfColumns is).</summary>
    [System.Text.Json.Serialization.JsonIgnore]
    public bool ShowCsvFolderColumn => NumberOfColumns == ThreeColumns;

    /// <summary>
    /// The folder whose label-csv files the first column shows in the 3-column view (2.1.0): the same folder as
    /// TsDssConverter's label folder, where it writes them. Changed in the Magic parameters or with the folder button of
    /// that column; both save it in settings.json at once (Daan: "Folder should always change permanently").
    /// </summary>
    public string LabelCsvFolder { get; set; } = DefaultLabelCsvFolder;

    public const string DefaultLabelCsvFolder = @"Z:\Duivestein\Label";

    /// <summary>
    /// Where the window was when the program was closed last time (Daan, 2026-10-25), used again at the next start:
    /// the top left corner in screen pixels, the size at 100% (so it fits a monitor with another scaling too), and whether
    /// it was maximised. When maximised, the place and size are those of the normal window (to go back to).
    /// WindowWidth 0 = never saved: the standard size, in the middle of the screen.
    /// </summary>
    public int WindowLeft { get; set; }
    public int WindowTop { get; set; }
    public int WindowWidth { get; set; }
    public int WindowHeight { get; set; }
    public bool WindowMaximized { get; set; }

    /// <summary>
    /// The two file lines folded up with their "v" (Daan, 2026-11-21): a folded line shows only its caption and the file
    /// name, so the panels below get more height. Saved when the user folds or unfolds a line, used again at the start.
    /// </summary>
    public bool XmlFileLineFolded { get; set; }
    public bool CsvFileLineFolded { get; set; }

    /// <summary>A separate copy (the column order too).</summary>
    public AppSettings Clone()
    {
        var copy = (AppSettings)MemberwiseClone();
        copy.CsvColumnOrder = new List<string>(CsvColumnOrder);
        return copy;
    }

    /// <summary>
    /// Takes the settings that are not in the window itself from <paramref name="file"/>: since 2.0.1 they are changed in
    /// the "Magic parameters" popup (the cog at the top right, MagicParameters.cs) or by hand in settings.json. Used when
    /// saving, when the file was edited while the program runs, and when the popup is saved: settings.json wins for these,
    /// the window for all the others. A new such setting must be added here, in <see cref="HasSameHandEditedSettings"/> and
    /// as a row of the popup (tests check that every setting is either here or known as a setting of the window, and that
    /// the popup has a row for each of these).
    /// </summary>
    public void CopyHandEditedSettingsFrom(AppSettings file)
    {
        SheetRotationInViewer = file.SheetRotationInViewer;
        ShowLabelRotation = file.ShowLabelRotation;
        PrintLabelWithRotation = file.PrintLabelWithRotation;
        HideWindowsPrintDialog = file.HideWindowsPrintDialog;
        ShowBoardByDefault = file.ShowBoardByDefault;
        CncSideInBoardView = file.CncSideInBoardView;
        RowHeightCSV = file.RowHeightCSV;
        RowHeightCSVFolder = file.RowHeightCSVFolder;
        LabelDirection = file.LabelDirection;
        SheetReferenceCorner = file.SheetReferenceCorner;
        NumberOfColumns = file.NumberOfColumns;
        LabelCsvFolder = file.LabelCsvFolder;
    }

    /// <summary>True when the settings that are only in settings.json are the same in both.</summary>
    public bool HasSameHandEditedSettings(AppSettings other)
    {
        return SheetRotationInViewer == other.SheetRotationInViewer
            && ShowLabelRotation == other.ShowLabelRotation
            && PrintLabelWithRotation == other.PrintLabelWithRotation
            && HideWindowsPrintDialog == other.HideWindowsPrintDialog
            && ShowBoardByDefault == other.ShowBoardByDefault
            && CncSideInBoardView == other.CncSideInBoardView
            && RowHeightCSV == other.RowHeightCSV
            && RowHeightCSVFolder == other.RowHeightCSVFolder
            && LabelDirection == other.LabelDirection
            && SheetReferenceCorner == other.SheetReferenceCorner
            && NumberOfColumns == other.NumberOfColumns
            && LabelCsvFolder == other.LabelCsvFolder;
    }
}

/// <summary>The four corners of a sheet that the label X / Y can be measured from (<see cref="AppSettings.SheetReferenceCorner"/>).</summary>
public enum SheetCorner
{
    BottomLeft,
    TopLeft,
    BottomRight,
    TopRight,
}

/// <summary>The names of the <see cref="SheetCorner"/>s in settings.json.</summary>
internal static class SheetCorners
{
    // DSSClient's own (Dutch) name first: that is the one written to settings.json. The others are also understood.
    private static readonly (SheetCorner Corner, string[] Names)[] KnownNames =
    {
        (SheetCorner.BottomLeft, new[] { "Linksonder", "BottomLeft", "Bottom-left" }),
        (SheetCorner.TopLeft, new[] { "Linksboven", "TopLeft", "Top-left" }),
        (SheetCorner.BottomRight, new[] { "Rechtsonder", "BottomRight", "Bottom-right" }),
        (SheetCorner.TopRight, new[] { "Rechtsboven", "TopRight", "Top-right" }),
    };

    /// <summary>The corner with this name (any case, spaces around it allowed), or null when the name is unknown.</summary>
    public static SheetCorner? Parse(string? name)
    {
        foreach (var (corner, names) in KnownNames)
        {
            if (names.Any(known => string.Equals(known, name?.Trim(), StringComparison.OrdinalIgnoreCase)))
            {
                return corner;
            }
        }

        return null;
    }

    /// <summary>DSSClient's name of the corner, as written to settings.json.</summary>
    public static string Name(SheetCorner corner) => KnownNames.First(known => known.Corner == corner).Names[0];
}

/// <summary>The side of the board view where the CNC sign is drawn (<see cref="AppSettings.CncSideInBoardView"/>).</summary>
public enum CncSide
{
    None,
    Left,
    Right,
    Top,
}

/// <summary>The names of the <see cref="CncSide"/>s in settings.json: the English enum names, any case.</summary>
internal static class CncSides
{
    /// <summary>The side with this name (any case, spaces around it allowed), or null when the name is unknown.</summary>
    public static CncSide? Parse(string? name)
    {
        foreach (CncSide side in Enum.GetValues<CncSide>())
        {
            if (string.Equals(side.ToString(), name?.Trim(), StringComparison.OrdinalIgnoreCase))
            {
                return side;
            }
        }

        return null;
    }

    /// <summary>The name written to settings.json.</summary>
    public static string Name(CncSide side) => side.ToString();
}

/// <summary>What <see cref="SettingsStore.Read"/> found.</summary>
internal class SettingsReadResult
{
    /// <summary>The settings of the file; the defaults when it is missing or could not be read.</summary>
    public AppSettings Settings { get; set; } = new();

    public bool FileExisted { get; set; }

    /// <summary>Not empty when the file exists but could not be used (a mistake in its text, or it could not be opened).</summary>
    public string Error { get; set; } = "";

    /// <summary>True when the file could not be opened (in use, no permission): a moment later it may work.</summary>
    public bool ErrorIsTemporary { get; set; }
}

/// <summary>Reads and writes settings.json. Never throws on reading: a missing or broken file gives the defaults.</summary>
internal static class SettingsStore
{
    private static readonly JsonSerializerOptions Options = new()
    {
        WriteIndented = true,
        ReadCommentHandling = JsonCommentHandling.Skip, // a person may edit the file by hand
        AllowTrailingCommas = true,
    };

    /// <summary>settings.json, or the defaults when it is missing or cannot be read (these settings are only conveniences).</summary>
    public static AppSettings Load(string path)
    {
        return Read(path).Settings;
    }

    /// <summary>
    /// Saves the settings of the window WITHOUT losing what was changed in settings.json meanwhile (in the Magic parameters
    /// popup, or by hand in Notepad): the file is read again first, and the settings that are not in the window are taken
    /// from it (<see cref="AppSettings.CopyHandEditedSettingsFrom"/>). A file with a mistake, or one that cannot be read
    /// right now, is NOT overwritten: then nothing is saved and false is returned (the program saves often, a message
    /// every time would only be in the way). May throw IOException when writing fails.
    /// </summary>
    public static bool SaveKeepingHandEdits(string path, AppSettings fromWindow)
    {
        SettingsReadResult onDisk = Read(path);
        if (onDisk.Error != "")
        {
            return false;
        }

        AppSettings toSave = fromWindow;
        if (onDisk.FileExisted)
        {
            toSave = fromWindow.Clone();
            toSave.CopyHandEditedSettingsFrom(onDisk.Settings);
        }

        Save(path, toSave);
        return true;
    }

    /// <summary>
    /// Saves the values of the "Magic parameters" popup (2.0.1): settings.json is read again first and ONLY the settings
    /// that are not in the window are changed (<see cref="AppSettings.CopyHandEditedSettingsFrom"/>); everything else in
    /// the file stays as it is. No file: the settings in use are written with the popup's values. A file with a mistake
    /// (or one that cannot be read right now) is NOT overwritten: then an IOException with a message for the user is
    /// thrown, like a failed write.
    /// </summary>
    /// <returns>What was written.</returns>
    public static AppSettings SaveHandEditedSettings(string path, AppSettings inUse, AppSettings fromPopup)
    {
        SettingsReadResult onDisk = Read(path);
        if (onDisk.Error != "")
        {
            throw new IOException(Strings.SettingsFileNotOverwritten(path, onDisk.Error));
        }

        AppSettings toSave = onDisk.FileExisted ? onDisk.Settings.Clone() : inUse.Clone();
        toSave.CopyHandEditedSettingsFrom(fromPopup);
        Save(path, toSave);
        return toSave;
    }

    /// <summary>Reads settings.json and says whether that worked. Never throws.</summary>
    public static SettingsReadResult Read(string path)
    {
        var result = new SettingsReadResult();
        try
        {
            if (!File.Exists(path))
            {
                return result;
            }

            result.FileExisted = true;
            string json;
            using (var stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
            using (var reader = new StreamReader(stream))
            {
                json = reader.ReadToEnd();
            }

            AppSettings settings = JsonSerializer.Deserialize<AppSettings>(json, Options) ?? new AppSettings();

            // "null" in the file: back to the default
            settings.Language ??= "nl";
            settings.LastFile ??= "";
            settings.LastCsvFile ??= "";
            settings.PrinterName ??= "";
            settings.CsvColumnOrder = (settings.CsvColumnOrder ?? new()).Where(name => !string.IsNullOrWhiteSpace(name)).ToList();

            // A window size edited by hand into something impossible: forget the place (standard size, in the middle).
            if (settings.WindowWidth <= 0 || settings.WindowHeight <= 0)
            {
                settings.WindowWidth = 0;
                settings.WindowHeight = 0;
            }

            // A column share edited by hand into something impossible: back to two equal halves.
            if (!AppSettings.IsValidEditorColumnShare(settings.EditorColumnShare))
            {
                settings.EditorColumnShare = AppSettings.DefaultEditorColumnShare;
            }

            // The same for the label-csv column of the 3-column view: back to 20%.
            if (!AppSettings.IsValidFolderColumnShare(settings.FolderColumnShare))
            {
                settings.FolderColumnShare = AppSettings.DefaultFolderColumnShare;
            }

            // A csv row size edited by hand into something impossible (e.g. 5 or 1000 percent): back to the standard.
            if (!AppSettings.IsValidCsvRowSize(settings.RowHeightCSV))
            {
                settings.RowHeightCSV = AppSettings.DefaultCsvRowSize;
            }

            // The same for the tiles of the label-csv column.
            if (!AppSettings.IsValidCsvRowSize(settings.RowHeightCSVFolder))
            {
                settings.RowHeightCSVFolder = AppSettings.DefaultCsvRowSize;
            }

            // A sheet rotation edited by hand into something that is not a quarter turn (e.g. 45): the sheet straight again.
            if (!AppSettings.IsValidSheetRotation(settings.SheetRotationInViewer))
            {
                settings.SheetRotationInViewer = 0;
            }

            // The label direction edited by hand: "cw" is written back as "CW"; anything else is counter-clockwise.
            settings.LabelDirection = settings.LabelRotationIsClockwise ? AppSettings.Clockwise : AppSettings.CounterClockwise;

            // A corner name edited by hand: written back with DSSClient's name; one that is unknown: the bottom left corner.
            settings.SheetReferenceCorner = SheetCorners.Name(SheetCorners.Parse(settings.SheetReferenceCorner) ?? SheetCorner.BottomLeft);

            // The CNC side edited by hand: "left" is written back as "Left"; one that is unknown (or null): no CNC sign.
            settings.CncSideInBoardView = CncSides.Name(settings.CncSide);

            // The number of columns edited by hand into something else than 3 (e.g. 4): the two columns of before.
            if (settings.NumberOfColumns != AppSettings.ThreeColumns)
            {
                settings.NumberOfColumns = AppSettings.TwoColumns;
            }

            // The label-csv folder: "null" or nothing at all is the standard folder; spaces around it are left out.
            settings.LabelCsvFolder = string.IsNullOrWhiteSpace(settings.LabelCsvFolder) ? AppSettings.DefaultLabelCsvFolder : settings.LabelCsvFolder.Trim();

            // A size edited by hand into something impossible: back to 100 mm.
            if (!AppSettings.IsValidLabelSize(settings.LabelLength))
            {
                settings.LabelLength = AppSettings.DefaultLabelSize;
            }

            if (!AppSettings.IsValidLabelSize(settings.LabelWidth))
            {
                settings.LabelWidth = AppSettings.DefaultLabelSize;
            }

            result.Settings = settings;
            return result;
        }
        catch (Exception error) when (error is JsonException || error is IOException || error is UnauthorizedAccessException)
        {
            // These settings are only conveniences: start with the defaults (the file itself is left alone).
            result.Settings = new AppSettings();
            result.Error = error.Message;
            result.ErrorIsTemporary = error is IOException || error is UnauthorizedAccessException;
            return result;
        }
    }

    /// <summary>Saves as settings.json.tmp first, then renames: a crash never leaves half a file. May throw IOException.</summary>
    public static void Save(string path, AppSettings settings)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        string temporary = path + ".tmp";
        File.WriteAllText(temporary, JsonSerializer.Serialize(settings, Options));
        File.Move(temporary, path, overwrite: true);
    }
}
