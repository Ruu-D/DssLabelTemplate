namespace DssLabelTemplate.Tests;

/// <summary>
/// The logic of the label-csv column (2.1.0): reading the folder (newest first, a cache), what a tile shows, the groups
/// Today / Yesterday / Older and the search. The window itself: ThreeColumnViewTests.
/// </summary>
public class CsvFolderTests
{
    /// <summary>A small label-csv like TsDssConverter writes (tab-separated), with this sheet and these part IDs.</summary>
    internal static string WriteCsv(string path, string sheet, params string[] ids)
    {
        var lines = new List<string> { "MATERIAL\tX\tY\tID\tSHEET" };
        lines.AddRange(ids.Select(id => $"Melamine_18\t100\t200\t{id}\t{sheet}"));
        File.WriteAllText(path, string.Join("\r\n", lines) + "\r\n");
        return path;
    }

    [Fact]
    public void ReadingAFolder_GivesItsCsvFiles_NewestFirst_WithSheetLabelsAndIds()
    {
        using var folder = new TempFolder();
        string old = WriteCsv(folder.File("JOB-A_001.csv"), "MELA_BLANC_18#01", "3575", "4544");
        string newest = WriteCsv(folder.File("JOB-B_001.csv"), "MELA_BLANC_18#02", "7001");
        File.WriteAllText(folder.File("notes.txt"), "not a csv");
        File.SetLastWriteTime(old, new DateTime(2026, 12, 1, 9, 0, 0));
        File.SetLastWriteTime(newest, new DateTime(2026, 12, 24, 15, 30, 0));

        CsvFolderContent content = new CsvFolderReader().Read(folder.Path);

        Assert.True(content.Reachable);
        Assert.Equal(new[] { "JOB-B_001.csv", "JOB-A_001.csv" }, content.Files.Select(file => file.Name));
        CsvFileSummary a = content.Files[1];
        Assert.Equal("MELA_BLANC_18#01", a.Sheet);
        Assert.Equal(2, a.LabelCount);
        Assert.Equal(new[] { "3575", "4544" }, a.Ids);
        Assert.True(a.Readable);
        Assert.Equal(new DateTime(2026, 12, 1, 9, 0, 0), a.LastWrite);
    }

    [Fact]
    public void AFolderThatDoesNotExist_IsNotReachable_AndNothingIsThrown()
    {
        using var folder = new TempFolder();

        CsvFolderContent content = new CsvFolderReader().Read(folder.File("gone"));

        Assert.False(content.Reachable);
        Assert.Empty(content.Files);
        Assert.False(new CsvFolderReader().Read("").Reachable);
    }

    [Fact]
    public void AFileIsReadOnce_AndAgainOnlyWhenItChanged()
    {
        using var folder = new TempFolder();
        string path = WriteCsv(folder.File("JOB_001.csv"), "S#01", "1");
        var reader = new CsvFolderReader();

        CsvFileSummary first = reader.Read(folder.Path).Files.Single();
        Assert.Same(first, reader.Read(folder.Path).Files.Single()); // unchanged: from the cache

        WriteCsv(path, "S#01", "1", "2", "3");
        File.SetLastWriteTime(path, DateTime.Now.AddMinutes(1));
        CsvFileSummary changed = reader.Read(folder.Path).Files.Single();
        Assert.Equal(3, changed.LabelCount);
    }

    [Fact]
    public void AFileInUse_IsShownAsUnreadable_AndReadAgainLater()
    {
        using var folder = new TempFolder();
        string path = WriteCsv(folder.File("JOB_001.csv"), "S#01", "1");
        var reader = new CsvFolderReader();

        using (new FileStream(path, FileMode.Open, FileAccess.ReadWrite, FileShare.None)) // TsDssConverter writing it
        {
            CsvFileSummary locked = reader.Read(folder.Path).Files.Single();
            Assert.False(locked.Readable);
        }

        Assert.True(reader.Read(folder.Path).Files.Single().Readable);
    }

    [Theory]
    [InlineData("", true)]
    [InlineData("job-a", true)]          // the file name, any capitals
    [InlineData("blanc_18#01", true)]    // the sheet
    [InlineData("4544", true)]           // a part ID (a barcode scanner)
    [InlineData("  3575  ", true)]       // spaces around it
    [InlineData("9999", false)]
    public void TheSearch_FindsAFileByItsName_ItsSheet_OrAPartId(string search, bool found)
    {
        var file = new CsvFileSummary(@"Z:\Duivestein\Label\JOB-A_001.csv", DateTime.Now, "MELA_BLANC_18#01", 2, new[] { "3575", "4544" }, readable: true);

        Assert.Equal(found, file.Matches(search));
    }

    [Fact]
    public void TheGroups_AreTodayYesterdayAndOlder_ByCalendarDay()
    {
        var now = new DateTime(2026, 12, 25, 8, 0, 0);

        Assert.Equal(CsvFileAge.Today, CsvFolderContent.AgeOf(new DateTime(2026, 12, 25, 0, 1, 0), now));
        Assert.Equal(CsvFileAge.Today, CsvFolderContent.AgeOf(new DateTime(2026, 12, 25, 17, 0, 0), now)); // another PC's clock
        Assert.Equal(CsvFileAge.Yesterday, CsvFolderContent.AgeOf(new DateTime(2026, 12, 24, 23, 59, 0), now));
        Assert.Equal(CsvFileAge.Older, CsvFolderContent.AgeOf(new DateTime(2026, 12, 23, 23, 59, 0), now));
    }

    [Fact]
    public void TheDefaults_AreTwoColumns_AndTsDssConvertersLabelFolder()
    {
        var settings = new AppSettings();

        Assert.Equal(2, settings.NumberOfColumns);
        Assert.False(settings.ShowCsvFolderColumn);
        Assert.Equal(@"Z:\Duivestein\Label", settings.LabelCsvFolder);
    }

    [Theory]
    [InlineData("3", 3)]
    [InlineData("2", 2)]
    [InlineData("4", 2)]
    [InlineData("0", 2)]
    public void ANumberOfColumnsEditedByHand_ThatIsNot3_IsTwoColumns(string inFile, int expected)
    {
        using var folder = new TempFolder();
        string path = folder.File("settings.json");
        File.WriteAllText(path, "{ \"NumberOfColumns\": " + inFile + " }");

        Assert.Equal(expected, SettingsStore.Load(path).NumberOfColumns);
    }

    [Theory]
    [InlineData("null", @"Z:\Duivestein\Label")]
    [InlineData("\"  \"", @"Z:\Duivestein\Label")]
    [InlineData("\" D:\\\\Labels \"", @"D:\Labels")]
    public void AnEmptyLabelCsvFolder_IsTheStandardFolder(string inFile, string expected)
    {
        using var folder = new TempFolder();
        string path = folder.File("settings.json");
        File.WriteAllText(path, "{ \"LabelCsvFolder\": " + inFile + " }");

        Assert.Equal(expected, SettingsStore.Load(path).LabelCsvFolder);
    }
}
