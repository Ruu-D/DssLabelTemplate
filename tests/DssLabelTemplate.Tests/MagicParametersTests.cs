namespace DssLabelTemplate.Tests;

/// <summary>
/// The "Magic parameters" (2.0.1): the cog right of the "?" opens a popup with the settings that are not in the window
/// itself, over the window dimmed in navy. Saving changes only those values in settings.json.
/// </summary>
public class MagicParametersTests
{
    // The settings the popup must show, in the order of Daan's mockup: the settings that are not in the window (SettingsTests
    // checks that list) plus PrinterName (2.1.0), which the window's print dialog also sets.
    private static readonly string[] PopupSettings =
    {
        "NumberOfColumns", "LabelCsvFolder", "SheetRotationInViewer", "ShowLabelRotation", "ShowBoardByDefault", "CncSideInBoardView",
        "RowHeightCSV", "RowHeightCSVFolder", "PrinterName", "PrintLabelWithRotation", "HideWindowsPrintDialog", "LabelDirection", "SheetReferenceCorner",
    };

    /// <summary>A window with fake settings, shown invisibly; with a data folder only when a test needs settings.json.</summary>
    private sealed class Window : IDisposable
    {
        public AppSettings Settings { get; }
        public MainForm Form { get; }

        public Window(AppSettings? settings = null, string? dataFolder = null)
        {
            Settings = settings ?? new AppSettings();
            Form = new MainForm(Settings, saved => { }, fileToOpen: null, dataFolder) { Opacity = 0, ShowInTaskbar = false };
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

        public void Dispose()
        {
            Form.Dispose();
        }
    }

    private static int Left(Control control) => control.PointToScreen(Point.Empty).X;
    private static int Right(Control control) => control.PointToScreen(new Point(control.Width, 0)).X;
    private static int Middle(Control control) => control.PointToScreen(new Point(0, control.Height / 2)).Y;

    [Fact]
    public void TheCog_SitsRightOfTheQuestionMark_TheSameSize_BeforeTheClock()
    {
        Sta.Run(() =>
        {
            using var window = new Window();
            MainForm form = window.Form;

            Assert.Equal(DiscGlyph.Cog, form.MagicParametersButton.Glyph);
            Assert.True(form.MagicParametersButton.Flat);
            Assert.Equal(form.UserGuideButton.Size, form.MagicParametersButton.Size);
            Assert.True(Right(form.UserGuideButton) <= Left(form.MagicParametersButton));
            Assert.True(Right(form.MagicParametersButton) < Left(form.Clock));
            Assert.InRange(Middle(form.MagicParametersButton) - Middle(form.UserGuideButton), -1, 1);
        });
    }

    [Fact]
    public void TheCog_OpensTheMagicParameters_WithARowForEverySettingThatIsNotInTheWindow_ShowingTheValuesInUse()
    {
        Sta.Run(() =>
        {
            var settings = new AppSettings
            {
                NumberOfColumns = 3,
                LabelCsvFolder = @"C:\Labels",
                SheetRotationInViewer = 180,
                ShowLabelRotation = true,
                ShowBoardByDefault = true,
                CncSideInBoardView = "Right",
                RowHeightCSV = 150,
                PrintLabelWithRotation = true,
                HideWindowsPrintDialog = true,
                LabelDirection = AppSettings.Clockwise,
                SheetReferenceCorner = "Rechtsboven",
            };
            using var window = new Window(settings);
            MainForm form = window.Form;
            Assert.Null(form.MagicParameters);

            form.MagicParametersButton.PerformClick();
            MagicParametersPopup popup = form.MagicParameters!;

            Assert.Equal(PopupSettings, popup.Rows.Select(row => row.Key));
            Assert.All(popup.Rows, row => Assert.Equal(row.Key, row.KeyTag.Text));
            Assert.Equal(3, popup.Rows.Count(row => row.GroupTitle != null)); // display, printing, machine
            Assert.Equal("Magic parameters", popup.TitleLabel.Text);

            Assert.Equal(3, ((MagicParametersPopup.Choice)popup.NumberOfColumnsBox.SelectedItem!).Value);
            Assert.Equal(@"C:\Labels", popup.CsvFolderBox.Text);
            Assert.Equal(180, ((MagicParametersPopup.Choice)popup.SheetRotationBox.SelectedItem!).Value);
            Assert.True(popup.ShowLabelRotationBox.Checked);
            Assert.True(popup.ShowBoardBox.Checked);
            Assert.Equal("Right", ((MagicParametersPopup.Choice)popup.CncSideBox.SelectedItem!).Value);
            Assert.Equal(150, popup.CsvSizeBox.Value);
            Assert.True(popup.PrintRotationBox.Checked);
            Assert.True(popup.HidePrintDialogBox.Checked);
            Assert.Equal(AppSettings.Clockwise, ((MagicParametersPopup.Choice)popup.LabelDirectionBox.SelectedItem!).Value);
            Assert.Equal("Rechtsboven", ((MagicParametersPopup.Choice)popup.ReferenceCornerBox.SelectedItem!).Value);

            // The true/false settings are check boxes in the right column, where the other fields are.
            int fieldLeft = popup.SheetRotationBox.Left;
            Assert.All(popup.Rows, row => Assert.Equal(fieldLeft, row.Field.Left));
            Assert.All(popup.Rows.Where(row => row.Field is CheckBox), row => Assert.Equal("", row.Field.Text));
        });
    }

    [Fact]
    public void MagicParameters_SwitchTheWindowOff_AndCancelGivesItBack_WithoutChangingAnything()
    {
        Sta.Run(() =>
        {
            using var window = new Window();
            MainForm form = window.Form;
            Control[] parts = form.Controls.Cast<Control>().ToArray();

            form.OpenMagicParameters();
            window.Pump();
            MagicParametersPopup popup = form.MagicParameters!;
            var overlay = (DimOverlay)popup.Parent!;

            Assert.Equal(form.ClientRectangle, overlay.Bounds);
            Assert.Equal(0, form.Controls.GetChildIndex(overlay)); // on top of everything, also the top bar
            Assert.All(parts, part => Assert.False(part.Enabled));
            Assert.Same(popup.SavePill, form.AcceptButton);      // Enter = Save
            Assert.Same(popup.CancelPill, form.CancelButton);    // Esc = Cancel

            popup.ShowBoardBox.Checked = true;
            popup.CancelPill.PerformClick();
            window.Pump();

            Assert.Null(form.MagicParameters);
            Assert.False(window.Settings.ShowBoardByDefault);   // nothing changed
            Assert.All(parts, part => Assert.True(part.Enabled));
            Assert.Null(form.AcceptButton);
            Assert.Null(form.CancelButton);
        });
    }

    [Fact]
    public void MagicParameters_Save_WritesOnlyTheirValuesToSettingsJson_AndUsesThemAtOnce()
    {
        Sta.Run(() =>
        {
            using var folder = new TempFolder();
            string path = AppDataFolder.SettingsFile(folder.Path);
            Directory.CreateDirectory(folder.Path);

            // In the file: a language and a label size that the window does not have in use (they must stay).
            var inFile = new AppSettings { Language = "fr", LabelLength = 60, LabelWidth = 60 };
            SettingsStore.Save(path, inFile);

            using var window = new Window(new AppSettings(), folder.Path);
            MainForm form = window.Form;
            form.OpenMagicParameters();
            MagicParametersPopup popup = form.MagicParameters!;

            popup.NumberOfColumnsBox.SelectedIndex = 1;    // 3 columns
            popup.CsvFolderBox.Text = folder.Path;         // a folder that exists: the column reads it
            popup.SheetRotationBox.SelectedIndex = 3;      // 90° clockwise = -90
            popup.ShowLabelRotationBox.Checked = true;
            popup.ShowBoardBox.Checked = true;
            popup.CncSideBox.SelectedIndex = 3;            // Top
            popup.CsvSizeBox.Value = 200;
            popup.CsvFolderSizeBox.Value = 140;
            popup.PrintRotationBox.Checked = true;
            popup.HidePrintDialogBox.Checked = true;
            popup.LabelDirectionBox.SelectedIndex = 1;     // CW
            popup.ReferenceCornerBox.SelectedIndex = 1;    // Linksboven
            popup.SavePill.PerformClick();
            window.Pump();

            Assert.Null(form.MagicParameters);

            // Used at once by the window ...
            Assert.Equal(-90, window.Settings.SheetRotationInViewer);
            Assert.True(form.CsvFolder.Visible);           // the 3-column view at once
            Assert.Equal(folder.Path, form.CsvFolder.Folder);
            Assert.Equal(200, window.Settings.RowHeightCSV);
            Assert.Equal(140, form.CsvFolder.Tiles.SizePercent); // the tiles at once
            Assert.Equal(AppSettings.Clockwise, window.Settings.LabelDirection);
            Assert.Equal(CncSide.Top, form.Board.CncSide);

            // ... and in the file, where the rest stayed as it was.
            AppSettings read = SettingsStore.Load(path);
            Assert.Equal(3, read.NumberOfColumns);
            Assert.Equal(folder.Path, read.LabelCsvFolder);
            Assert.Equal(-90, read.SheetRotationInViewer);
            Assert.True(read.ShowLabelRotation);
            Assert.True(read.ShowBoardByDefault);
            Assert.Equal("Top", read.CncSideInBoardView);
            Assert.Equal(200, read.RowHeightCSV);
            Assert.Equal(140, read.RowHeightCSVFolder);
            Assert.True(read.PrintLabelWithRotation);
            Assert.True(read.HideWindowsPrintDialog);
            Assert.Equal(AppSettings.Clockwise, read.LabelDirection);
            Assert.Equal("Linksboven", read.SheetReferenceCorner);
            Assert.Equal("fr", read.Language);
            Assert.Equal(60, read.LabelLength);
        });
    }

    [Theory]
    [InlineData(AppLanguage.Dutch)]
    [InlineData(AppLanguage.French)]
    [InlineData(AppLanguage.English)]
    public void TheChoices_AreRadioButtons_WhoseTextsAreNotCutOff(AppLanguage language)
    {
        Sta.Run(() =>
        {
            using var scope = new LanguageScope(language);
            using var window = new Window(new AppSettings { SheetRotationInViewer = 90 });
            MainForm form = window.Form;
            form.Size = form.MinimumSize; // the narrowest popup: the texts must wrap, not be cut off
            window.Pump();
            form.OpenMagicParameters();
            window.Pump();
            MagicParametersPopup popup = form.MagicParameters!;

            var radios = popup.Rows.Where(row => row.Field is RadioChoices).Select(row => row.Key).ToArray();
            Assert.Equal(new[] { nameof(AppSettings.NumberOfColumns), nameof(AppSettings.SheetRotationInViewer), nameof(AppSettings.CncSideInBoardView), nameof(AppSettings.LabelDirection), nameof(AppSettings.SheetReferenceCorner) }, radios);
            Assert.Same(popup.NumberOfColumnsBox.Buttons[0], form.ActiveControl); // the first row, on the chosen choice

            foreach (RadioChoices choices in new[] { popup.NumberOfColumnsBox, popup.SheetRotationBox, popup.CncSideBox, popup.LabelDirectionBox, popup.ReferenceCornerBox })
            {
                Assert.Single(choices.Buttons, button => button.Checked);
                foreach (FluentRadioButton button in choices.Buttons)
                {
                    Assert.True(button.Bottom <= choices.ClientSize.Height, $"'{button.Text}' sticks out of its row");
                    Assert.True(button.GetPreferredSize(new Size(button.Width, 0)).Height <= button.Height, $"'{button.Text}' is cut off");
                }
            }

            // A click on another choice is what Save takes.
            Assert.Equal(90, popup.ReadValues().SheetRotationInViewer);
            popup.SheetRotationBox.Buttons[2].PerformClick(); // 180°
            popup.LabelDirectionBox.Buttons[1].PerformClick(); // clockwise
            Assert.Equal(180, popup.ReadValues().SheetRotationInViewer);
            Assert.False(popup.SheetRotationBox.Buttons[1].Checked);
            Assert.Equal(AppSettings.Clockwise, popup.ReadValues().LabelDirection);
            popup.ReferenceCornerBox.Buttons[3].PerformClick(); // Rechtsboven
            Assert.Equal("Rechtsboven", popup.ReadValues().SheetReferenceCorner);
        });
    }

    [Fact]
    public void ThePrinter_IsADropDown_WithTheDefaultPrinterFirst_AndKeepsAPrinterThatIsNotInstalled()
    {
        Sta.Run(() =>
        {
            using var window = new Window(new AppSettings { PrinterName = "Old Zebra" });
            window.Form.OpenMagicParameters();
            window.Pump();
            MagicParametersPopup popup = window.Form.MagicParameters!;

            popup.FillPrinters("Old Zebra", new[] { "ZDesigner ZD220-203dpi ZPL", "Microsoft Print to PDF" });
            string[] shown = popup.PrinterBox.Items.Cast<MagicParametersPopup.Choice>().Select(choice => choice.Text).ToArray();
            Assert.Equal(new[] { Strings.DefaultPrinterChoice, "ZDesigner ZD220-203dpi ZPL", "Microsoft Print to PDF", Strings.PrinterNotInstalled("Old Zebra") }, shown);
            Assert.Equal(3, popup.PrinterBox.SelectedIndex);
            Assert.Equal("Old Zebra", popup.ReadValues().PrinterName); // opening and saving does not throw it away

            popup.PrinterBox.SelectedIndex = 0;
            Assert.Equal("", popup.ReadValues().PrinterName); // the default printer = empty

            // Another printer chosen and saved: used by the window at once (Print uses it).
            popup.PrinterBox.SelectedIndex = 1;
            popup.SavePill.PerformClick();
            window.Pump();
            Assert.Null(window.Form.MagicParameters);
            Assert.Equal("ZDesigner ZD220-203dpi ZPL", window.Settings.PrinterName);
        });
    }

    [Fact]
    public void TheNumberOfColumns_ExplainsBothChoices()
    {
        foreach (AppLanguage language in new[] { AppLanguage.Dutch, AppLanguage.French, AppLanguage.English })
        {
            using var scope = new LanguageScope(language);
            string[] lines = Strings.NumberOfColumnsHint.Split('\n');
            Assert.Equal(2, lines.Length);
            Assert.StartsWith("2", lines[0]);
            Assert.StartsWith("3", lines[1]);
        }
    }

    [Fact]
    public void TheLabelCsvFolder_IsOnlyShownWithThreeColumns_AndTheRowsBelowMoveUp()
    {
        Sta.Run(() =>
        {
            using var window = new Window(new AppSettings { LabelCsvFolder = @"C:\Labels" });
            MainForm form = window.Form;
            form.OpenMagicParameters();
            window.Pump();
            MagicParametersPopup popup = form.MagicParameters!;
            ParameterRow folderRow = popup.Rows.Single(row => row.Key == nameof(AppSettings.LabelCsvFolder));
            ParameterRow rotationRow = popup.Rows.Single(row => row.Key == nameof(AppSettings.SheetRotationInViewer));
            ParameterRow columnsRow = popup.Rows.Single(row => row.Key == nameof(AppSettings.NumberOfColumns));

            // 2 columns (the default): no folder row, the rotation right under the number of columns.
            Assert.False(folderRow.Shown);
            Assert.False(folderRow.Field.Visible);
            Assert.False(folderRow.Caption.Visible);
            int rotationTop = rotationRow.Caption.Top;
            Assert.True(rotationTop > columnsRow.Field.Bottom);

            // 3 columns: the folder row appears between them, the rotation moves down.
            popup.NumberOfColumnsBox.Buttons[1].PerformClick();
            window.Pump();
            Assert.True(folderRow.Shown);
            Assert.True(folderRow.Field.Visible);
            Assert.True(folderRow.Caption.Top > columnsRow.Field.Bottom - 1);
            Assert.True(rotationRow.Caption.Top > folderRow.Field.Bottom);

            // Back to 2: hidden again, and the folder typed is still saved.
            popup.NumberOfColumnsBox.Buttons[0].PerformClick();
            window.Pump();
            Assert.False(folderRow.Field.Visible);
            Assert.Equal(rotationTop, rotationRow.Caption.Top);
            Assert.Equal(@"C:\Labels", popup.ReadValues().LabelCsvFolder);
        });
    }

    [Fact]
    public void TheSizeOfTheLabelCsvTiles_IsASliderRightUnderTheCsvTable_OnlyShownWithThreeColumns()
    {
        Sta.Run(() =>
        {
            using var window = new Window(new AppSettings { RowHeightCSVFolder = 150 });
            MainForm form = window.Form;
            form.OpenMagicParameters();
            window.Pump();
            MagicParametersPopup popup = form.MagicParameters!;
            ParameterRow tilesRow = popup.Rows.Single(row => row.Key == nameof(AppSettings.RowHeightCSVFolder));
            ParameterRow tableRow = popup.Rows.Single(row => row.Key == nameof(AppSettings.RowHeightCSV));
            ParameterRow printerRow = popup.Rows.Single(row => row.Key == nameof(AppSettings.PrinterName));
            Assert.Equal(popup.Rows.IndexOf(tableRow) + 1, popup.Rows.IndexOf(tilesRow)); // right under RowHeightCSV

            // Both sliders: 70 – 200 with 100 in the middle.
            foreach (PercentSlider slider in new[] { popup.CsvSizeBox, popup.CsvFolderSizeBox })
            {
                Assert.Equal(70, slider.Minimum);
                Assert.Equal(200, slider.Maximum);
                Assert.Equal(100, slider.Middle);
            }

            Assert.Equal(150, popup.CsvFolderSizeBox.Value);

            // 2 columns (the default): hidden (Daan), the printer group right under the table's slider.
            Assert.False(tilesRow.Shown);
            Assert.False(tilesRow.Field.Visible);
            int printerTop = printerRow.Caption.Top;

            // 3 columns: shown under the table's slider, the rows below move down.
            popup.NumberOfColumnsBox.Buttons[1].PerformClick();
            window.Pump();
            Assert.True(tilesRow.Field.Visible);
            Assert.True(tilesRow.Caption.Top > tableRow.Field.Bottom - 1);
            Assert.True(printerRow.Caption.Top > printerTop);

            // The value is saved either way.
            popup.CsvFolderSizeBox.Value = 180;
            popup.NumberOfColumnsBox.Buttons[0].PerformClick();
            window.Pump();
            Assert.False(tilesRow.Field.Visible);
            Assert.Equal(printerTop, printerRow.Caption.Top);
            Assert.Equal(180, popup.ReadValues().RowHeightCSVFolder);
        });
    }

    [Fact]
    public void TheSizeOfTheCsvTable_IsASlider_With100PercentInTheMiddle_AndStepsOf10()
    {
        Sta.Run(() =>
        {
            using var window = new Window(new AppSettings { RowHeightCSV = 155 }); // between two steps (a hand edit)
            window.Form.OpenMagicParameters();
            window.Pump();
            PercentSlider slider = window.Form.MagicParameters!.CsvSizeBox;

            Assert.Equal(155, slider.Value); // kept as it is until it is moved
            Assert.Equal(155, window.Form.MagicParameters!.ReadValues().RowHeightCSV);

            // 100 % in the middle of the track, 70 % and 200 % at its ends.
            float left = slider.XOf(AppSettings.MinimumCsvRowSize), right = slider.XOf(AppSettings.MaximumCsvRowSize);
            Assert.InRange(slider.XOf(100) - (left + right) / 2, -1, 1);
            Assert.Equal(100, slider.ValueAt((int)Math.Round(slider.XOf(100))));
            Assert.Equal(AppSettings.MinimumCsvRowSize, slider.ValueAt(0));
            Assert.Equal(AppSettings.MaximumCsvRowSize, slider.ValueAt(slider.Width));
            Assert.All(Enumerable.Range(0, slider.Width), x => Assert.Equal(0, slider.ValueAt(x) % 10));
            Assert.True(slider.Right <= window.Form.MagicParameters!.WhitePanel.ClientSize.Width);

            // The arrow keys: steps of 10 (a value between two steps goes to the next step).
            slider.Focus();
            SendKey(slider, Keys.Right);
            Assert.Equal(160, slider.Value);
            SendKey(slider, Keys.Left);
            SendKey(slider, Keys.Left);
            Assert.Equal(140, slider.Value);
            SendKey(slider, Keys.End);
            Assert.Equal(AppSettings.MaximumCsvRowSize, slider.Value);
            SendKey(slider, Keys.Right);
            Assert.Equal(AppSettings.MaximumCsvRowSize, slider.Value); // not past the end
            SendKey(slider, Keys.Home);
            Assert.Equal(AppSettings.MinimumCsvRowSize, slider.Value);
        });

        static void SendKey(PercentSlider slider, Keys key) =>
            typeof(Control).GetMethod("OnKeyDown", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)!
                .Invoke(slider, new object[] { new KeyEventArgs(key) });
    }

    [Theory]
    [InlineData(0, 0)]
    [InlineData(90, 90)]
    [InlineData(180, 180)]
    [InlineData(270, -90)]
    [InlineData(-90, -90)]
    [InlineData(-180, 180)]
    [InlineData(-270, 90)]
    public void ASheetRotationEditedByHand_IsShownAsTheChoiceThatTurnsTheSameWay(int inFile, int shown)
    {
        Assert.Equal(shown, MagicParametersPopup.SameQuarterTurn(inFile));
    }

    [Fact]
    public void ASheetRotationThatIsNotChanged_KeepsTheNumberOfTheFile()
    {
        Sta.Run(() =>
        {
            using var window = new Window(new AppSettings { SheetRotationInViewer = 270 });
            window.Form.OpenMagicParameters();
            MagicParametersPopup popup = window.Form.MagicParameters!;

            Assert.Equal(-90, ((MagicParametersPopup.Choice)popup.SheetRotationBox.SelectedItem!).Value);
            Assert.Equal(270, popup.ReadValues().SheetRotationInViewer); // the same turn: not rewritten as -90
        });
    }

    [Theory]
    [InlineData(AppLanguage.Dutch, false)]
    [InlineData(AppLanguage.French, false)]
    [InlineData(AppLanguage.English, false)]
    [InlineData(AppLanguage.Dutch, true)]
    [InlineData(AppLanguage.French, true)]
    [InlineData(AppLanguage.English, true)]
    public void ThePopup_IsAtMostTwoThirdsOfTheWindowHigh_InTheMiddle_AndNothingInItOverlapsOrIsCutOff(AppLanguage language, bool smallestWindow)
    {
        Sta.Run(() =>
        {
            using var scope = new LanguageScope(language);
            using var window = new Window();
            MainForm form = window.Form;
            if (smallestWindow)
            {
                form.Size = form.MinimumSize;
                window.Pump();
            }

            form.OpenMagicParameters();
            window.Pump();
            MagicParametersPopup popup = form.MagicParameters!;
            Control overlay = popup.Parent!;
            overlay.PerformLayout();

            // At most 2/3 of the window's height (Daan), in the middle, inside the window.
            Assert.True(popup.Height <= overlay.Height * 2 / 3 + 1, $"the popup is {popup.Height} px high, the window {overlay.Height}");
            Assert.True(overlay.ClientRectangle.Contains(popup.Bounds));
            Assert.InRange(popup.Left - (overlay.Width - popup.Right), -1, 1);
            Assert.InRange(popup.Top - (overlay.Height - popup.Bottom), -1, 1);

            // The rows: one under the other, the text left of the field, everything inside the white panel's width.
            WhiteRowsPanel panel = popup.WhitePanel;
            int previousBottom = int.MinValue;
            foreach (ParameterRow row in popup.Rows.Where(row => row.Shown))
            {
                if (row.GroupTitle != null)
                {
                    Assert.True(row.GroupTitle.Top >= previousBottom, $"the group above {row.Key} runs into the row above it");
                    Assert.True(row.Caption.Top >= row.GroupTitle.Bottom, row.Key);
                }

                Assert.True(row.Caption.Top >= previousBottom, $"the row {row.Key} runs into the row above it");
                Assert.True(row.Hint.Top >= row.Caption.Bottom, row.Key);
                Assert.True(row.Hint.Right <= row.Field.Left, $"the explanation of {row.Key} runs into its field");
                Assert.True(row.KeyTag.Right <= row.Field.Left, $"the tag of {row.Key} runs into its field");
                Assert.True(row.Caption.GetPreferredSize(new Size(row.Caption.Width, 0)).Height <= row.Caption.Height, $"'{row.Caption.Text}' is cut off");
                Assert.True(row.Hint.GetPreferredSize(new Size(row.Hint.Width, 0)).Height <= row.Hint.Height, $"'{row.Hint.Text}' is cut off");
                Assert.True(row.Field.Right <= panel.ClientSize.Width, $"the field of {row.Key} sticks out of the panel");
                previousBottom = Math.Max(row.Hint.Bottom, row.Field.Bottom);
            }

            // The rows that do not fit scroll inside the white panel.
            Assert.True(panel.AutoScroll);
            Assert.True(panel.AutoScrollMinSize.Height >= previousBottom - panel.AutoScrollPosition.Y);

            // The bottom: where it is saved, then Cancel and Save, inside the popup.
            Assert.True(popup.SavedInLabel.Right < popup.CancelPill.Left);
            Assert.True(popup.CancelPill.Right < popup.SavePill.Left);
            Assert.True(popup.SavePill.Right <= popup.Width);
            Assert.True(popup.SavePill.Bottom <= popup.Height);
            Assert.True(panel.Bottom <= popup.SavePill.Top);
            Assert.True(popup.SavePill.WidthNeeded() <= popup.SavePill.Width);
            Assert.True(popup.CancelPill.WidthNeeded() <= popup.CancelPill.Width);
        });
    }

    [Fact]
    public void TheWindowsShortcuts_DoNothing_WhileTheMagicParametersAreOpen()
    {
        Sta.Run(() =>
        {
            using var window = new Window();
            MainForm form = window.Form;
            form.OpenMagicParameters();
            window.Pump();

            // F11 would make the window full screen; while the popup is open it does nothing.
            FormWindowState before = form.WindowState;
            Rectangle bounds = form.Bounds;
            SendKeysTo(form, Keys.F11);
            window.Pump();
            Assert.Equal(before, form.WindowState);
            Assert.Equal(bounds, form.Bounds);
            Assert.NotNull(form.MagicParameters);
        });
    }

    /// <summary>Lets the window handle a key as if it was pressed (ProcessCmdKey is where its shortcuts are).</summary>
    private static void SendKeysTo(MainForm form, Keys key)
    {
        var message = Message.Create(form.Handle, 0x0100 /* WM_KEYDOWN */, (IntPtr)key, IntPtr.Zero);
        var method = typeof(MainForm).GetMethod("ProcessCmdKey", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)!;
        method.Invoke(form, new object[] { message, key });
    }
}
