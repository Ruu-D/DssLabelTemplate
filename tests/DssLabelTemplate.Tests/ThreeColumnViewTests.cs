using System.Reflection;

namespace DssLabelTemplate.Tests;

/// <summary>
/// The 3-column view (2.1.0, Daan 2026-12-25): with NumberOfColumns = 3 a first column shows the label-csv files of
/// LabelCsvFolder as tiles (one click opens one) and the label-csv line at the top is gone. The folder logic itself:
/// CsvFolderTests.
/// </summary>
public class ThreeColumnViewTests
{
    /// <summary>A window with fake settings, shown invisibly; with a data folder only when a test needs settings.json.</summary>
    private sealed class Window : IDisposable
    {
        public AppSettings Settings { get; }
        public int SaveCount { get; private set; }
        public MainForm Form { get; }

        public Window(AppSettings settings, string? dataFolder = null)
        {
            Settings = settings;
            Form = new MainForm(Settings, saved => SaveCount++, fileToOpen: null, dataFolder) { Opacity = 0, ShowInTaskbar = false };
            Form.Show();
            Pump();
        }

        public void Pump()
        {
            for (int i = 0; i < 5; i++)
            {
                Application.DoEvents();
            }
        }

        public void Dispose() => Form.Dispose();
    }

    private static AppSettings ThreeColumns(string folder) => new() { NumberOfColumns = 3, LabelCsvFolder = folder };

    private static int Left(Control control) => control.PointToScreen(Point.Empty).X;
    private static int Right(Control control) => control.PointToScreen(new Point(control.Width, 0)).X;
    private static int Top(Control control) => control.PointToScreen(Point.Empty).Y;
    private static int Bottom(Control control) => control.PointToScreen(new Point(0, control.Height)).Y;

    /// <summary>A key pressed in a text box (its KeyDown handlers run, as with the real key).</summary>
    private static void PressKey(TextBox box, Keys key)
    {
        MethodInfo onKeyDown = typeof(Control).GetMethod("OnKeyDown", BindingFlags.Instance | BindingFlags.NonPublic)!;
        onKeyDown.Invoke(box, new object[] { new KeyEventArgs(key) });
    }

    /// <summary>A click in the middle of the tile of this file.</summary>
    private static void ClickTile(MainForm form, string path)
    {
        Rectangle tile = form.CsvFolder.Tiles.TileOf(path);
        Assert.False(tile.IsEmpty, "no tile for " + path);
        form.CsvFolder.Tiles.ClickAt(new Point(tile.Left + tile.Width / 2, tile.Top + tile.Height / 2));
    }

    [Fact]
    public void TwoColumns_IsTheStandard_WithTheCsvLineAtTheTop_AndNoFolderColumn()
    {
        Sta.Run(() =>
        {
            using var window = new Window(new AppSettings());
            MainForm form = window.Form;

            Assert.False(form.CsvFolder.Visible);
            Assert.True(form.CsvFileCaption.Visible);
            Assert.True(form.CsvBrowseButton.Visible);
            Assert.Equal(Left(form.Workspace), Left(form.EditorHeader.Parent!)); // the editor panel is the first column
        });
    }

    [Theory]
    [InlineData(AppLanguage.Dutch, false)]
    [InlineData(AppLanguage.French, false)]
    [InlineData(AppLanguage.English, false)]
    [InlineData(AppLanguage.Dutch, true)]
    [InlineData(AppLanguage.French, true)]
    [InlineData(AppLanguage.English, true)]
    public void ThreeColumns_PutsTheFolderColumnFirst_HidesTheCsvLine_AndEverythingFits(AppLanguage language, bool smallestWindow)
    {
        Sta.Run(() =>
        {
            using var scope = new LanguageScope(language);
            using var folder = new TempFolder();
            using var window = new Window(ThreeColumns(folder.Path));
            MainForm form = window.Form;
            if (smallestWindow)
            {
                form.Size = form.MinimumSize;
                window.Pump();
            }

            CsvFolderColumn column = form.CsvFolder;
            Control editorPanel = form.EditorHeader.Parent!;
            Assert.True(column.Visible);
            Assert.False(form.CsvFileCaption.Visible);
            Assert.False(form.CsvBrowseButton.Visible);
            Assert.True(form.XmlBrowseButton.Visible); // the template line stays

            // First column, 20% of the panels at the first start (in a small window not under 240), the usual grey gap after it.
            Assert.Equal(Left(form.Workspace), Left(column));
            Assert.True(column.Width >= 240, "column " + column.Width);
            Assert.True(form.FolderDivider.Visible);
            Assert.Equal(14, Left(editorPanel) - Right(column));
            Assert.True(Right(form.Preview) <= Right(form.Workspace), "the preview sticks out of the window");
            Assert.Equal(Top(editorPanel), Top(column));
            Assert.Equal(Bottom(editorPanel), Bottom(column));

            // Inside the column: the title and the count, the folder with its two buttons, the search, the tiles below.
            Assert.True(Right(column.TitleLabel) <= Left(column.CountLabel));
            Assert.True(column.TitleLabel.PreferredWidth <= column.TitleLabel.Width, $"'{column.TitleLabel.Text}' is cut off");
            Assert.True(Right(column.FolderBox) <= Left(column.FolderButton));
            Assert.True(Right(column.FolderButton) <= Left(column.RefreshButton));
            Assert.True(Right(column.RefreshButton) <= Right(column));
            Assert.True(Bottom(column.RefreshButton) <= Top(column.SearchBox));
            Assert.True(Bottom(column.SearchBox) <= Top(column.Tiles));
            Assert.True(Right(column.SearchBox) <= Right(column));
            Assert.Equal(Bottom(column), Bottom(column.Tiles));
        });
    }

    [Fact]
    public void TheFirstStart_Is20_40_40_AndTheLineAfterTheFolderColumnCanBeDragged_KeepingThePreviewWidth()
    {
        Sta.Run(() =>
        {
            using var folder = new TempFolder();
            using var window = new Window(ThreeColumns(folder.Path));
            MainForm form = window.Form;
            form.Width = 1800; // room for 20% / 40% / 40% without any minimum width
            window.Pump();

            Control column = form.CsvFolder;
            Control editor = form.EditorHeader.Parent!;
            Control preview = form.Workspace.GetControlFromPosition(4, 0)!;
            int all = column.Width + editor.Width + preview.Width;
            Assert.InRange(column.Width, all * 0.2 - 2, all * 0.2 + 2);
            Assert.InRange(editor.Width, all * 0.4 - 2, all * 0.4 + 2);
            Assert.InRange(preview.Width, all * 0.4 - 2, all * 0.4 + 2);

            // A drag with the mouse to 30% of the panels: the first column widens, the editor gives the room, the preview
            // stays as it was, the line is where the mouse is, and it is saved when the button is released.
            int previewBefore = preview.Width;
            int saves = window.SaveCount;
            ColumnSplitter divider = form.FolderDivider;
            int target = form.Workspace.Padding.Left + (int)(all * 0.3) + divider.Width / 2;
            MainFormTests.Mouse(divider, "OnMouseDown", 5);
            MainFormTests.Mouse(divider, "OnMouseMove", target - divider.Left);
            MainFormTests.Mouse(divider, "OnMouseUp", target - divider.Left);
            window.Pump();

            Assert.InRange(column.Width, all * 0.3 - 3, all * 0.3 + 3);
            Assert.InRange(preview.Width, previewBefore - 2, previewBefore + 2);
            Assert.InRange(Math.Abs(divider.Left + divider.Width / 2 - target), 0, 3);
            Assert.InRange(window.Settings.FolderColumnShare, 0.28, 0.32);
            Assert.True(window.SaveCount > saves, "saved when the mouse button was released");

            // Dragged far to the right: the editor and the preview keep their minimum width (with a file open, so the
            // editor's tab is shown).
            form.OpenLabelFiles(Samples.File(Samples.Template), Samples.File(Samples.Csv));
            window.Pump();
            form.DragFolderDivider(form.Workspace.Width);
            window.Pump();
            Assert.True(form.XmlViewButton.Visible);
            Assert.True(preview.Width >= 330, "preview " + preview.Width);
            Assert.True(Right(form.XmlViewButton) <= Right(editor), "the tab still fits in the editor panel");

            // A double-click: back to 20%.
            MainFormTests.Mouse(divider, "OnMouseDoubleClick", 5);
            window.Pump();
            Assert.Equal(AppSettings.DefaultFolderColumnShare, window.Settings.FolderColumnShare, 3);
            Assert.InRange(column.Width, all * 0.2 - 2, all * 0.2 + 2);
        });
    }

    [Fact]
    public void SwitchingFromTwoToThreeColumns_GivesTheDragLineItsGreyGap_AndItCanBeDragged()
    {
        // Daan's bug (eighth build): started in the 2-column view, then switched to 3, the line after the first column was
        // 0 wide: no grey gap, and nothing to drag.
        Sta.Run(() =>
        {
            using var folder = new TempFolder();
            using var window = new Window(new AppSettings());
            MainForm form = window.Form;
            form.Width = 1800;
            window.Pump();

            Assert.True(form.UseHandEditedSettings(ThreeColumns(folder.Path)));
            window.Pump();

            Control column = form.CsvFolder;
            Control editor = form.EditorHeader.Parent!;
            Assert.True(form.FolderDivider.Visible);
            Assert.Equal(14, form.FolderDivider.Width);
            Assert.Equal(14, Left(editor) - Right(column));
            Assert.Equal(Left(form.FolderDivider), Right(column));
            Assert.Equal(form.Workspace.ClientSize.Height - form.Workspace.Padding.Vertical, form.FolderDivider.Height);

            int all = ThreePanelsWidth(form);
            Assert.InRange(column.Width, all * 0.2 - 2, all * 0.2 + 2);
            form.DragFolderDivider(form.Workspace.Padding.Left + (int)(all * 0.3) + 7);
            window.Pump();
            Assert.InRange(column.Width, all * 0.3 - 3, all * 0.3 + 3);
            Assert.Equal(14, Left(editor) - Right(column));

            // And back to 2 columns: no first column, no line.
            AppSettings two = ThreeColumns(folder.Path);
            two.NumberOfColumns = 2;
            Assert.True(form.UseHandEditedSettings(two));
            window.Pump();
            Assert.False(form.FolderDivider.Visible);
            Assert.Equal(Left(form.Workspace), Left(editor));
        });
    }

    private static int ThreePanelsWidth(MainForm form) =>
        form.CsvFolder.Width + form.EditorHeader.Parent!.Width + form.Workspace.GetControlFromPosition(4, 0)!.Width;

    [Fact]
    public void RowHeightCSVFolder_MakesTheTilesAndTheirTextBigger_AlsoWhenChangedWhileRunning()
    {
        Sta.Run(() =>
        {
            using var folder = new TempFolder();
            CsvFolderTests.WriteCsv(folder.File("JOB-A_001.csv"), "MELA_BLANC_18#01", "3575");
            using var window = new Window(ThreeColumns(folder.Path));
            MainForm form = window.Form;
            form.CsvFolder.ReadFolderNow();
            window.Pump();
            CsvTileList tiles = form.CsvFolder.Tiles;
            int tile = tiles.Items.IndexOf(tiles.Files().Single());
            int normalHeight = tiles.GetItemHeight(tile);
            float normalPoints = tiles.TileFont.SizeInPoints;
            Assert.Equal(100, tiles.SizePercent);

            AppSettings bigger = ThreeColumns(folder.Path);
            bigger.RowHeightCSVFolder = 150;
            Assert.True(form.UseHandEditedSettings(bigger));
            window.Pump();

            Assert.Equal(150, tiles.SizePercent);
            Assert.InRange(tiles.TileFont.SizeInPoints / normalPoints, 1.45, 1.55);
            Assert.InRange((double)tiles.GetItemHeight(tile) / normalHeight, 1.35, 1.65);
            Assert.True(tiles.GetItemHeight(tile) >= 3 * tiles.TileFont.Height, "the three lines fit in the tile");
        });
    }

    [Fact]
    public void TheFolderDivider_IsOnlyThereInTheThreeColumnView()
    {
        Sta.Run(() =>
        {
            using var window = new Window(new AppSettings());
            Assert.False(window.Form.FolderDivider.Visible);
            int before = window.Form.EditorHeader.Parent!.Width;
            window.Form.DragFolderDivider(500); // nothing happens in the 2-column view
            window.Pump();
            Assert.Equal(before, window.Form.EditorHeader.Parent!.Width);
        });
    }

    [Fact]
    public void TheTiles_AreNewestFirst_InGroups_AndOneClickOpensTheFile()
    {
        Sta.Run(() =>
        {
            using var folder = new TempFolder();
            DateTime now = DateTime.Now;
            string older = CsvFolderTests.WriteCsv(folder.File("JOB-A_001.csv"), "MELA_BLANC_18#01", "3575");
            string earlier = CsvFolderTests.WriteCsv(folder.File("JOB-B_001.csv"), "MELA_BLANC_18#01", "4544", "4545");
            string newest = CsvFolderTests.WriteCsv(folder.File("JOB-B_002.csv"), "MELA_BLANC_18#02", "7001");
            File.SetLastWriteTime(older, now.AddDays(-10));
            File.SetLastWriteTime(earlier, now.AddSeconds(-20));
            File.SetLastWriteTime(newest, now.AddSeconds(-10));

            using var window = new Window(ThreeColumns(folder.Path));
            MainForm form = window.Form;
            form.CsvFolder.ReadFolderNow();
            CsvTileList tiles = form.CsvFolder.Tiles;

            Assert.Equal(new[] { newest, earlier, older }, tiles.Files().Select(file => file.Path));
            Assert.Equal(new[] { CsvFileAge.Today, CsvFileAge.Older }, tiles.Groups());
            Assert.Equal(Strings.FileCount(3), form.CsvFolder.CountLabel.Text);
            Assert.Null(tiles.OpenPath);

            ClickTile(form, earlier);
            window.Pump();

            Assert.Equal(earlier, form.CurrentCsvFile);
            Assert.Equal(earlier, tiles.OpenPath); // its tile is the chosen one
            Assert.True(form.ShowingCsv);          // the table, as after Browse
        });
    }

    [Fact]
    public void TheSearch_FindsAFileByAPartId_EnterOpensTheOneThatIsLeft_AndEscEmptiesIt()
    {
        Sta.Run(() =>
        {
            using var folder = new TempFolder();
            CsvFolderTests.WriteCsv(folder.File("JOB-A_001.csv"), "MELA_BLANC_18#01", "3575");
            string wanted = CsvFolderTests.WriteCsv(folder.File("JOB-B_001.csv"), "MELA_BLANC_18#02", "7001", "7002");

            using var window = new Window(ThreeColumns(folder.Path));
            MainForm form = window.Form;
            form.CsvFolder.ReadFolderNow();
            TextBox search = form.CsvFolder.SearchBox;

            search.Text = "7002"; // as a barcode scanner types it
            Assert.Equal(new[] { wanted }, form.CsvFolder.Tiles.Files().Select(file => file.Path));
            PressKey(search, Keys.Enter);
            window.Pump();
            Assert.Equal(wanted, form.CurrentCsvFile);

            search.Text = "nothing like this";
            Assert.Empty(form.CsvFolder.Tiles.Files());
            Assert.Equal(Strings.CsvFolderNothingFound("nothing like this"), form.CsvFolder.Tiles.Message);

            PressKey(search, Keys.Escape);
            Assert.Equal("", search.Text);
            Assert.Equal(2, form.CsvFolder.Tiles.Files().Count());
        });
    }

    [Fact]
    public void NextToALabelXml_TheTilesDoNothing()
    {
        Sta.Run(() =>
        {
            using var folder = new TempFolder();
            string csv = CsvFolderTests.WriteCsv(folder.File("JOB_001.csv"), "S#01", "1");
            using var window = new Window(ThreeColumns(folder.Path));
            MainForm form = window.Form;
            form.CsvFolder.ReadFolderNow();
            form.OpenLabelFiles(Samples.File(Samples.LabelXml), null);
            window.Pump();

            Assert.False(form.CsvFolder.FilesUsable);
            ClickTile(form, csv);
            Assert.Null(form.CurrentCsvFile);
        });
    }

    [Fact]
    public void AFolderThatCannotBeReached_IsSaid_InsteadOfTiles()
    {
        Sta.Run(() =>
        {
            using var folder = new TempFolder();
            string gone = folder.File("not here");
            using var window = new Window(ThreeColumns(gone));
            MainForm form = window.Form;
            form.CsvFolder.ReadFolderNow();

            Assert.Empty(form.CsvFolder.Tiles.Files());
            Assert.Equal(Strings.CsvFolderNotReachable(gone), form.CsvFolder.Tiles.Message);
            Assert.Equal("", form.CsvFolder.CountLabel.Text);
        });
    }

    [Fact]
    public void AnotherFolder_TypedInTheColumn_IsSavedInSettingsJsonAtOnce_AndTheRestOfTheFileStays()
    {
        Sta.Run(() =>
        {
            using var data = new TempFolder();
            using var first = new TempFolder();
            using var second = new TempFolder();
            string csv = CsvFolderTests.WriteCsv(second.File("OTHER_001.csv"), "S#01", "1");
            string path = AppDataFolder.SettingsFile(data.Path);
            SettingsStore.Save(path, new AppSettings { Language = "fr", LabelLength = 60, NumberOfColumns = 3, LabelCsvFolder = first.Path });

            using var window = new Window(ThreeColumns(first.Path), data.Path);
            MainForm form = window.Form;
            TextBox box = form.CsvFolder.FolderBox;
            box.Text = "\"" + second.Path + "\""; // with the quotes of Explorer's "Copy as path"
            PressKey(box, Keys.Enter);
            form.CsvFolder.ReadFolderNow();

            Assert.Equal(second.Path, window.Settings.LabelCsvFolder);
            Assert.Equal(second.Path, form.CsvFolder.Folder);
            Assert.Equal(new[] { csv }, form.CsvFolder.Tiles.Files().Select(file => file.Path));

            AppSettings read = SettingsStore.Load(path);
            Assert.Equal(second.Path, read.LabelCsvFolder);
            Assert.Equal("fr", read.Language);   // the window's own settings in the file stay as they are
            Assert.Equal(60, read.LabelLength);
        });
    }

    [Fact]
    public void Tab_GoesFromTheTemplate_ToTheSearch_ToTheLabelSize()
    {
        Sta.Run(() =>
        {
            using var folder = new TempFolder();
            using var window = new Window(ThreeColumns(folder.Path));
            MainForm form = window.Form;

            var stops = new List<Control>();
            for (Control? control = form.GetNextControl(form, true); control != null; control = form.GetNextControl(control, true))
            {
                if (control.TabStop && control.CanSelect)
                {
                    stops.Add(control);
                }
            }

            Assert.Equal(new Control[] { form.XmlFileBox, form.CsvFolder.SearchBox, form.LabelLengthBox, form.LabelWidthBox }, stops);
        });
    }

    [Fact]
    public void SwitchingToTwoColumns_WhileRunning_BringsTheCsvLineBack_AndKeepsTheOpenCsv()
    {
        Sta.Run(() =>
        {
            using var folder = new TempFolder();
            string csv = CsvFolderTests.WriteCsv(folder.File("JOB_001.csv"), "S#01", "1");
            using var window = new Window(ThreeColumns(folder.Path));
            MainForm form = window.Form;
            form.OpenCsvFile(csv);

            AppSettings file = window.Settings.Clone();
            file.NumberOfColumns = 2;
            Assert.True(form.UseHandEditedSettings(file)); // settings.json edited, or the Magic parameters saved
            window.Pump();

            Assert.False(form.CsvFolder.Visible);
            Assert.True(form.CsvFileCaption.Visible);
            Assert.Equal(csv, form.CsvFileBox.Text);
            Assert.Equal(csv, form.CurrentCsvFile);
            Assert.Equal(Left(form.Workspace), Left(form.EditorHeader.Parent!));
        });
    }
}
