using System.Drawing.Drawing2D;
using System.Globalization;

namespace DssLabelTemplate;

/// <summary>
/// The first column of the 3-column view (2.1.0, Daan 2026-12-25, his mockup "DssLabelTemplate 3 columns"): the label-csv
/// files of the label folder as tiles, newest first, so the operator opens one with ONE click instead of Browse.
///   header    "Label CSV" and "12 files" at the right, a thin line below
///   folder    the folder (Enter = use what was typed), a grey folder button (choose another), a grey refresh button;
///             another folder is saved in settings.json at once (the window does that, <see cref="FolderChosen"/>)
///   search    filters the tiles on file name, sheet or part ID (a barcode scanner can type in it; Enter with one tile
///             left opens it, Esc empties it)
///   tiles     <see cref="CsvTileList"/>, grouped Today / Yesterday / Older
/// The folder is read on a background thread (a network drive can be slow) when it is shown, every 10 seconds while it is
/// shown, and with the refresh button. Laid out by hand in pixels (OnLayout), not by a TableLayoutPanel.
/// </summary>
internal class CsvFolderColumn : Control
{
    // Sizes at 100% (the mockup).
    private const int HeaderHeight = 56;
    private const int SideLeft = 20;        // the title
    private const int Side = 14;            // the fields and buttons
    private const int RowGap = 8;
    private const int ButtonSize = 44;      // as high as the Browse buttons and the path boxes (touch)
    private const int SearchHeight = 40;
    private const int RescanMilliseconds = 10_000;

    internal readonly Label TitleLabel = new();
    internal readonly Label CountLabel = new();
    internal readonly TextBox FolderBox = new();
    internal readonly RoundedButton FolderButton = new();
    internal readonly RoundedButton RefreshButton = new();
    internal readonly TextBox SearchBox = new();
    internal readonly CsvTileList Tiles = new();

    private readonly TextBoxFrame _folderFrame;
    private readonly SearchBoxFrame _searchFrame;
    private readonly ToolTip _toolTip;
    private readonly System.Windows.Forms.Timer _rescanTimer = new() { Interval = RescanMilliseconds };
    private readonly CsvFolderReader _reader = new();
    private Font? _titleFont;
    private string _folder = "";
    private CsvFolderContent? _content;
    private bool _reading;
    private bool _readAgain;

    /// <summary>A tile was clicked (or Enter in the search box with one tile left): open this label-csv.</summary>
    internal event Action<string>? FileChosen;

    /// <summary>Another folder was chosen (folder button, or Enter in the folder box): the window saves it and sets <see cref="Folder"/>.</summary>
    internal event Action<string>? FolderChosen;

    /// <param name="toolTip">The window's tooltips. The font is the window's (taken over when the column is added to it).</param>
    public CsvFolderColumn(ToolTip toolTip)
    {
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        SuspendLayout(); // no layout before all parts exist (OnLayout uses them)
        BackColor = Theme.White;
        ForeColor = Theme.Text;
        _toolTip = toolTip;

        TitleLabel.ForeColor = Theme.Text;
        TitleLabel.AutoEllipsis = true;
        TitleLabel.TextAlign = ContentAlignment.MiddleLeft;
        CountLabel.ForeColor = Theme.TextSoft;
        CountLabel.TextAlign = ContentAlignment.MiddleRight;
        foreach (Label label in new[] { TitleLabel, CountLabel })
        {
            label.AutoSize = false;
            label.BackColor = Theme.White;
            Controls.Add(label);
        }

        // The folder: a grey field like the path boxes; Enter uses what was typed, leaving it without Enter puts the folder
        // in use back.
        FolderBox.ForeColor = Theme.Text;
        _folderFrame = new TextBoxFrame(FolderBox);
        Theme.StyleField(_folderFrame, Theme.Field);
        FolderBox.BackColor = Theme.Field;
        FolderBox.KeyDown += (sender, e) =>
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true; // no "ding"
                string typed = FolderBox.Text.Trim().Trim('"');
                if (typed != "" && !string.Equals(typed, _folder, StringComparison.OrdinalIgnoreCase))
                {
                    FolderChosen?.Invoke(typed);
                }
                else
                {
                    FolderBox.Text = _folder;
                }
            }
        };
        FolderBox.Leave += (sender, e) => FolderBox.Text = _folder;
        Controls.Add(_folderFrame);

        FolderButton.Image = AppIcons.Folder(Theme.ButtonNavy);
        FolderButton.Click += (sender, e) => ChooseFolder();
        RefreshButton.Image = AppIcons.Refresh(Theme.ButtonNavy);
        RefreshButton.Click += (sender, e) => ReadFolder();
        foreach (RoundedButton button in new[] { FolderButton, RefreshButton })
        {
            Theme.StyleGreyButton(button);
            button.IconHeight = 20;
            Controls.Add(button);
        }

        // The search: filters at every key; Enter opens the one tile that is left (a barcode scanner ends with Enter).
        SearchBox.ForeColor = Theme.Text;
        _searchFrame = new SearchBoxFrame(SearchBox);
        Theme.StyleField(_searchFrame, Theme.Field);
        SearchBox.BackColor = Theme.Field; // after the frame, which makes it white
        SearchBox.TextChanged += (sender, e) => ShowTiles();
        SearchBox.KeyDown += (sender, e) =>
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                List<CsvFileSummary> found = Tiles.Files().ToList();
                if (found.Count == 1 && Tiles.Usable)
                {
                    FileChosen?.Invoke(found[0].Path);
                }
            }
            else if (e.KeyCode == Keys.Escape)
            {
                e.SuppressKeyPress = true;
                SearchBox.Text = "";
            }
        };
        Controls.Add(_searchFrame);

        Tiles.FileClicked += path => FileChosen?.Invoke(path);
        Controls.Add(Tiles);

        _rescanTimer.Tick += (sender, e) => ReadFolder();
        ApplyTexts();
        ResumeLayout(performLayout: false);
    }

    /// <summary>The folder that is shown. Setting another one reads it at once (when the column is shown).</summary>
    [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
    internal string Folder
    {
        get => _folder;
        set
        {
            value ??= "";
            if (value == _folder)
            {
                return;
            }

            _folder = value;
            FolderBox.Text = value;
            _content = null; // "Reading…" until the new folder was read
            ShowTiles();
            ReadFolder();
        }
    }

    /// <summary>The label-csv that is open in the window: its tile is the chosen one (light blue).</summary>
    [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
    internal string? OpenFile
    {
        get => Tiles.OpenPath;
        set => Tiles.OpenPath = value;
    }

    /// <summary>False while the window shows a label-xml (it has its own data): the tiles are pale and do nothing.</summary>
    [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
    internal bool FilesUsable
    {
        get => Tiles.Usable;
        set => Tiles.Usable = value;
    }

    /// <summary>What was read of the folder last time; null while it is read for the first time.</summary>
    internal CsvFolderContent? Content => _content;

    /// <summary>Puts every text in the selected language.</summary>
    internal void ApplyTexts()
    {
        TitleLabel.Text = Strings.CsvFolderTitle;
        SearchBox.PlaceholderText = Strings.SearchPlaceholder;
        _toolTip.SetToolTip(FolderButton, Strings.ChooseCsvFolderTooltip);
        FolderButton.AccessibleName = Strings.ChooseCsvFolderTooltip;
        _toolTip.SetToolTip(RefreshButton, Strings.RefreshCsvFolderTooltip);
        RefreshButton.AccessibleName = Strings.RefreshCsvFolderTooltip;
        SearchBox.AccessibleName = Strings.SearchPlaceholder;
        ShowTiles(); // the count, the group titles and the messages
    }

    // ------------------------------------------------------------------ reading the folder

    /// <summary>
    /// Reads the folder on a background thread and shows it when done. While a reading is busy a second one is not
    /// started; it is done right after (so a folder chosen meanwhile is not missed).
    /// </summary>
    internal void ReadFolder()
    {
        if (!Visible || !IsHandleCreated)
        {
            return; // read when the column is shown (OnVisibleChanged)
        }

        if (_reading)
        {
            _readAgain = true;
            return;
        }

        _reading = true;
        string folder = _folder;
        Task.Run(() =>
        {
            CsvFolderContent content;
            try
            {
                content = _reader.Read(folder);
            }
            catch (Exception)
            {
                // Read never throws by itself; anything unexpected must not end the program: show it as not reachable.
                content = new CsvFolderContent(folder, Array.Empty<CsvFileSummary>(), reachable: false);
            }

            try
            {
                BeginInvoke(() => ReadingDone(content));
            }
            catch (InvalidOperationException)
            {
                // The window was closed meanwhile.
            }
        });
    }

    /// <summary>Tests only: reads the folder on THIS thread and shows it at once (no waiting for a background thread).</summary>
    internal void ReadFolderNow()
    {
        _content = _reader.Read(_folder);
        ShowTiles();
    }

    private void ReadingDone(CsvFolderContent content)
    {
        _reading = false;
        if (IsDisposed)
        {
            return;
        }

        if (content.Folder == _folder)
        {
            _content = content;
            ShowTiles();
        }

        if (_readAgain || content.Folder != _folder)
        {
            _readAgain = false;
            ReadFolder();
        }
    }

    /// <summary>The tiles of what was read, filtered by the search; the number of files at the top.</summary>
    private void ShowTiles()
    {
        string count = _content is { Reachable: true } ? Strings.FileCount(_content.Files.Count) : "";
        if (CountLabel.Text != count)
        {
            CountLabel.Text = count;
            PerformLayout(); // its width follows its text
        }

        Tiles.ShowFiles(_content, SearchBox.Text, DateTime.Now);
    }

    /// <summary>The folder button: Windows' folder dialog, starting in the folder in use.</summary>
    private void ChooseFolder()
    {
        using var dialog = new FolderBrowserDialog
        {
            Description = Strings.ChooseCsvFolderDescription,
            UseDescriptionForTitle = true,
            ShowNewFolderButton = false,
        };
        if (Directory.Exists(_folder))
        {
            dialog.InitialDirectory = _folder;
        }

        if (dialog.ShowDialog(FindForm()) == DialogResult.OK && !string.Equals(dialog.SelectedPath, _folder, StringComparison.OrdinalIgnoreCase))
        {
            FolderChosen?.Invoke(dialog.SelectedPath);
        }
    }

    /// <summary>The title is 2 points bigger than the window's font (like the other panel titles), also after a DPI change.</summary>
    protected override void OnFontChanged(EventArgs e)
    {
        base.OnFontChanged(e);
        Font? old = _titleFont;
        _titleFont = Theme.CreateFont(Font, Font.SizeInPoints + 2);
        TitleLabel.Font = _titleFont;
        old?.Dispose();
        PerformLayout();
    }

    protected override void OnVisibleChanged(EventArgs e)
    {
        base.OnVisibleChanged(e);
        _rescanTimer.Enabled = Visible;
        if (Visible)
        {
            ReadFolder();
        }
    }

    protected override void OnHandleCreated(EventArgs e)
    {
        base.OnHandleCreated(e);
        _rescanTimer.Enabled = Visible;
        ReadFolder();
    }

    // ------------------------------------------------------------------ layout and painting

    protected override void OnLayout(LayoutEventArgs levent)
    {
        base.OnLayout(levent);
        int header = LogicalToDeviceUnits(HeaderHeight);
        int side = LogicalToDeviceUnits(Side);
        int gap = LogicalToDeviceUnits(RowGap);
        int button = LogicalToDeviceUnits(ButtonSize);
        int width = Math.Max(1, Width);

        // The header: the title at the left, the number of files at the right, both in the middle of its height.
        int countWidth = CountLabel.PreferredWidth;
        CountLabel.Bounds = new Rectangle(Math.Max(0, width - side - countWidth), 0, countWidth, header);
        int titleLeft = LogicalToDeviceUnits(SideLeft);
        TitleLabel.Bounds = new Rectangle(titleLeft, 0, Math.Max(1, CountLabel.Left - LogicalToDeviceUnits(8) - titleLeft), header);

        // The folder and its two buttons.
        int y = header + 1 + LogicalToDeviceUnits(12);
        RefreshButton.Bounds = new Rectangle(width - side - button, y, button, button);
        FolderButton.Bounds = new Rectangle(RefreshButton.Left - gap - button, y, button, button);
        _folderFrame.Bounds = new Rectangle(side, y, Math.Max(1, FolderButton.Left - gap - side), button);

        // The search, then the tiles to the bottom (below a thin line).
        y += button + gap;
        int search = LogicalToDeviceUnits(SearchHeight);
        _searchFrame.Bounds = new Rectangle(side, y, Math.Max(1, width - 2 * side), search);
        y += search + LogicalToDeviceUnits(12);
        Tiles.Bounds = new Rectangle(0, y + 1, width, Math.Max(1, Height - y - 1));
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        using var pen = new Pen(Theme.GridLine);
        int header = LogicalToDeviceUnits(HeaderHeight);
        e.Graphics.DrawLine(pen, 0, header, Width, header);   // below the title
        e.Graphics.DrawLine(pen, 0, Tiles.Top - 1, Width, Tiles.Top - 1); // above the tiles
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            _rescanTimer.Dispose();
            _titleFont?.Dispose();
        }

        base.Dispose(disposing);
    }
}

/// <summary>The search box: a grey field with a magnifier before the text.</summary>
internal class SearchBoxFrame : TextBoxFrame
{
    private const int GlassRoom = 34; // at 100%: the magnifier and the room after it

    public SearchBoxFrame(TextBox box)
        : base(box)
    {
    }

    protected override void OnLayout(LayoutEventArgs levent)
    {
        base.OnLayout(levent);
        int left = LogicalToDeviceUnits(GlassRoom);
        Content.SetBounds(left, Content.Top, Math.Max(0, Width - left - LogicalToDeviceUnits(8)), Content.Height);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        Graphics g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        float size = LogicalToDeviceUnits(16);
        float left = LogicalToDeviceUnits(12);
        float top = (Height - size) / 2f;
        float ring = size * 0.68f;
        using var pen = new Pen(Theme.TextSoft, Math.Max(1.5f, LogicalToDeviceUnits(2))) { StartCap = LineCap.Round, EndCap = LineCap.Round };
        g.DrawEllipse(pen, left, top, ring, ring);
        g.DrawLine(pen, left + ring * 0.85f, top + ring * 0.85f, left + size, top + size);
    }
}

/// <summary>
/// The tiles of the label-csv column: an owner-drawn list (Windows' own ListBox: it scrolls with the wheel, the scroll bar
/// and a finger) of group titles (TODAY / YESTERDAY / OLDER) and tiles. A tile: a plain page sign with a folded corner
/// (like Maestro's file list, Daan 2026-12-25: the mockup's "CSV" badge looked busy), the file name in bold ("…" when too
/// long), "{SHEET} · {n} labels" and the date and time of the file. The tile of the open file is light blue with navy text.
/// When the folder holds nothing to show, one line says why. One click (mouse button up) on a tile opens its file.
/// </summary>
internal class CsvTileList : ListBox
{
    // Sizes at 100%.
    private const int TilePadding = 10;     // above and below the text of a tile
    private const int TileLeft = 14;
    private const int IconWidth = 18;
    private const int IconHeight = 22;
    private const int IconGap = 12;
    private const int LineGap = 2;
    private const int MessageHeight = 90;

    /// <summary>A group title in the list.</summary>
    private sealed record GroupItem(CsvFileAge Age);

    /// <summary>A line that says why there are no tiles.</summary>
    private sealed record MessageItem(string Text);

    private string? _openPath;
    private bool _usable = true;
    private int _hover = -1;
    private string _shownKey = "";
    private Font? _tileFont;
    private Font? _boldFont;
    private int _sizePercent = AppSettings.DefaultCsvRowSize;

    /// <summary>
    /// How big the tiles are, in percent (Magic parameter RowHeightCSVFolder, 70 – 200; 2.1.0, Daan): the text, the page
    /// sign and the room around them. The window's own font stays as it is (it follows the screen scaling).
    /// </summary>
    [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
    internal int SizePercent
    {
        get => _sizePercent;
        set
        {
            if (_sizePercent != value)
            {
                _sizePercent = value;
                ForgetFonts();
                MeasureAgain();
            }
        }
    }

    /// <summary>A size at 100% (window scaling) times <see cref="SizePercent"/>, in pixels.</summary>
    private int Scaled(int logical) => LogicalToDeviceUnits((int)Math.Round(logical * _sizePercent / 100.0));

    /// <summary>A tile was clicked: the path of its file.</summary>
    internal event Action<string>? FileClicked;

    public CsvTileList()
    {
        DrawMode = DrawMode.OwnerDrawVariable;
        SelectionMode = SelectionMode.None; // the chosen tile is the OPEN file, not a selection of the list
        IntegralHeight = false;
        BorderStyle = BorderStyle.None;
        BackColor = Theme.White;
        ForeColor = Theme.Text;
        TabStop = false;
        Cursor = Cursors.Hand;
    }

    [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
    internal string? OpenPath
    {
        get => _openPath;
        set
        {
            if (!string.Equals(_openPath, value, StringComparison.OrdinalIgnoreCase))
            {
                _openPath = value;
                Invalidate();
            }
        }
    }

    [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
    internal bool Usable
    {
        get => _usable;
        set
        {
            if (_usable != value)
            {
                _usable = value;
                Invalidate();
            }
        }
    }

    /// <summary>The files of the tiles that are shown now, top to bottom.</summary>
    internal IEnumerable<CsvFileSummary> Files() => Items.OfType<CsvFileSummary>();

    /// <summary>The group titles that are shown now, top to bottom.</summary>
    internal IEnumerable<CsvFileAge> Groups() => Items.OfType<GroupItem>().Select(group => group.Age);

    /// <summary>The line that says why there are no tiles; null when there are tiles.</summary>
    internal string? Message => Items.OfType<MessageItem>().Select(item => item.Text).FirstOrDefault();

    /// <summary>
    /// Shows the files of <paramref name="content"/> that match the search, in groups (newest first), or the line that
    /// says why there are none. The list is only filled again when something changed, so it does not jump while the
    /// folder is read again every 10 seconds.
    /// </summary>
    internal void ShowFiles(CsvFolderContent? content, string search, DateTime now)
    {
        var items = new List<object>();
        if (content == null)
        {
            items.Add(new MessageItem(Strings.CsvFolderReading));
        }
        else if (!content.Reachable)
        {
            items.Add(new MessageItem(Strings.CsvFolderNotReachable(content.Folder)));
        }
        else if (content.Files.Count == 0)
        {
            items.Add(new MessageItem(Strings.CsvFolderEmpty));
        }
        else
        {
            CsvFileAge? group = null;
            foreach (CsvFileSummary file in content.Files.Where(file => file.Matches(search)))
            {
                CsvFileAge age = CsvFolderContent.AgeOf(file.LastWrite, now);
                if (age != group)
                {
                    items.Add(new GroupItem(age));
                    group = age;
                }

                items.Add(file);
            }

            if (items.Count == 0)
            {
                items.Add(new MessageItem(Strings.CsvFolderNothingFound(search.Trim())));
            }
        }

        string key = string.Join("\n", items.Select(KeyOf));
        if (key == _shownKey)
        {
            Invalidate(); // the same tiles: only the group titles may be in another language now
            return;
        }

        _shownKey = key;
        int top = TopIndex;
        BeginUpdate();
        Items.Clear();
        Items.AddRange(items.ToArray());
        if (Items.Count > 0)
        {
            TopIndex = Math.Min(top, Items.Count - 1);
        }

        EndUpdate();
        _hover = -1;
    }

    /// <summary>What makes an item look different: a change means the list must be filled again.</summary>
    private static string KeyOf(object item) => item switch
    {
        CsvFileSummary file => $"{file.Path}|{file.LastWrite.Ticks}|{file.Sheet}|{file.LabelCount}|{file.Readable}",
        GroupItem group => "#" + group.Age,
        MessageItem message => "!" + message.Text,
        _ => "",
    };

    /// <summary>The window moved to a screen with another scaling: the tiles get the heights of the new font.</summary>
    protected override void OnFontChanged(EventArgs e)
    {
        base.OnFontChanged(e);
        ForgetFonts();
        MeasureAgain();
    }

    private void ForgetFonts()
    {
        _tileFont?.Dispose();
        _tileFont = null;
        _boldFont?.Dispose();
        _boldFont = null;
    }

    /// <summary>The items get their heights again (a ListBox measures an item only when it is added).</summary>
    private void MeasureAgain()
    {
        object[] items = Items.Cast<object>().ToArray();
        BeginUpdate();
        Items.Clear();
        Items.AddRange(items);
        EndUpdate();
    }

    /// <summary>The text of the tiles: the list's font times <see cref="SizePercent"/>.</summary>
    internal Font TileFont => _tileFont ??= new Font(Font.FontFamily, Font.SizeInPoints * _sizePercent / 100f, FontStyle.Regular, GraphicsUnit.Point);

    private Font BoldFont => _boldFont ??= new Font(TileFont, FontStyle.Bold);

    protected override void OnMeasureItem(MeasureItemEventArgs e)
    {
        base.OnMeasureItem(e);
        if (e.Index < 0 || e.Index >= Items.Count)
        {
            return;
        }

        int line = TileFont.Height;
        e.ItemHeight = Items[e.Index] switch
        {
            GroupItem => line + Scaled(14),
            MessageItem => Scaled(MessageHeight),
            _ => 2 * Scaled(TilePadding) + 3 * line + 2 * Scaled(LineGap),
        };
        e.ItemHeight = Math.Min(255, e.ItemHeight); // a ListBox item cannot be higher
    }

    protected override void OnDrawItem(DrawItemEventArgs e)
    {
        if (e.Index < 0 || e.Index >= Items.Count)
        {
            return;
        }

        Graphics g = e.Graphics;
        Rectangle bounds = e.Bounds;
        switch (Items[e.Index])
        {
            case GroupItem group:
                DrawGroup(g, bounds, group.Age);
                break;
            case MessageItem message:
                using (var white = new SolidBrush(Theme.White))
                {
                    g.FillRectangle(white, bounds);
                }

                var area = Rectangle.Inflate(bounds, -LogicalToDeviceUnits(TileLeft), -LogicalToDeviceUnits(8));
                TextRenderer.DrawText(g, message.Text, TileFont, area, Theme.TextSoft,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.WordBreak | TextFormatFlags.NoPrefix);
                break;
            case CsvFileSummary file:
                DrawTile(g, bounds, file, e.Index == _hover);
                break;
        }
    }

    private void DrawGroup(Graphics g, Rectangle bounds, CsvFileAge age)
    {
        using (var fill = new SolidBrush(Theme.GroupHeader))
        {
            g.FillRectangle(fill, bounds);
        }

        string text = age switch
        {
            CsvFileAge.Today => Strings.GroupToday,
            CsvFileAge.Yesterday => Strings.GroupYesterday,
            _ => Strings.GroupOlder,
        };
        var area = new Rectangle(bounds.Left + LogicalToDeviceUnits(20), bounds.Top, Math.Max(0, bounds.Width - LogicalToDeviceUnits(28)), bounds.Height);
        TextRenderer.DrawText(g, text, BoldFont, area, Theme.TextSoft, TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
        BottomLine(g, bounds);
    }

    private void DrawTile(Graphics g, Rectangle bounds, CsvFileSummary file, bool hover)
    {
        bool chosen = string.Equals(file.Path, _openPath, StringComparison.OrdinalIgnoreCase);
        Color fill = chosen ? Theme.Selection : hover && _usable ? Theme.Field : Theme.White;
        // Navy on the light blue of the chosen tile (white would be 2:1, as with the chosen row of the csv table).
        Color strong = !_usable ? Theme.DisabledText : chosen ? Theme.ButtonNavy : Theme.Text;
        Color soft = !_usable ? Theme.DisabledText : chosen ? Theme.ButtonNavy : Theme.TextSoft;

        using (var brush = new SolidBrush(fill))
        {
            g.FillRectangle(brush, bounds);
        }

        // The page sign, in the middle of the tile's height (it grows with the tile, the margins do not).
        int iconWidth = Scaled(IconWidth);
        int iconHeight = Scaled(IconHeight);
        int left = bounds.Left + LogicalToDeviceUnits(TileLeft);
        DrawPage(g, new RectangleF(left, bounds.Top + (bounds.Height - iconHeight) / 2f, iconWidth, iconHeight), chosen ? Theme.ButtonNavy : soft);

        // The three lines of text, in the middle of the tile's height (a tile can be at most 255 px high: a ListBox).
        int textLeft = left + iconWidth + Scaled(IconGap);
        int textWidth = Math.Max(0, bounds.Right - LogicalToDeviceUnits(TileLeft) - textLeft);
        int line = TileFont.Height;
        int gap = Scaled(LineGap);
        int y = bounds.Top + Math.Max(0, (bounds.Height - 3 * line - 2 * gap) / 2);
        const TextFormatFlags flags = TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix | TextFormatFlags.NoPadding;

        TextRenderer.DrawText(g, file.Name, BoldFont, new Rectangle(textLeft, y, textWidth, line), strong, flags);
        y += line + gap;
        string second = file.Readable ? Strings.TileSheetAndLabels(file.Sheet, file.LabelCount) : Strings.TileUnreadable;
        Color secondColour = file.Readable || chosen || !_usable ? strong : Theme.Error; // red on white only
        TextRenderer.DrawText(g, second, TileFont, new Rectangle(textLeft, y, textWidth, line), secondColour, flags);
        y += line + gap;
        string time = file.LastWrite.ToString("dd-MM-yyyy  HH:mm", CultureInfo.InvariantCulture);
        TextRenderer.DrawText(g, time, TileFont, new Rectangle(textLeft, y, textWidth, line), soft, flags);

        BottomLine(g, bounds);
    }

    /// <summary>A page with its top right corner folded over (Maestro's file sign): only its outline.</summary>
    internal static void DrawPage(Graphics g, RectangleF place, Color colour)
    {
        SmoothingMode before = g.SmoothingMode;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        float width = Math.Max(1.2f, place.Width / 12f);
        float inset = width / 2;
        float l = place.Left + inset, t = place.Top + inset, r = place.Right - inset, b = place.Bottom - inset;
        float fold = place.Width * 0.38f;
        using var pen = new Pen(colour, width) { LineJoin = LineJoin.Round };
        g.DrawPolygon(pen, new[] { new PointF(l, t), new PointF(r - fold, t), new PointF(r, t + fold), new PointF(r, b), new PointF(l, b) });
        g.DrawLines(pen, new[] { new PointF(r - fold, t), new PointF(r - fold, t + fold), new PointF(r, t + fold) });
        g.SmoothingMode = before;
    }

    private static void BottomLine(Graphics g, Rectangle bounds)
    {
        using var pen = new Pen(Theme.GridLine);
        g.DrawLine(pen, bounds.Left, bounds.Bottom - 1, bounds.Right, bounds.Bottom - 1);
    }

    // ------------------------------------------------------------------ the mouse

    protected override void OnMouseMove(MouseEventArgs e)
    {
        base.OnMouseMove(e);
        int index = IndexFromPoint(e.Location);
        if (index >= 0 && Items[index] is not CsvFileSummary)
        {
            index = -1;
        }

        if (index != _hover)
        {
            InvalidateItem(_hover);
            _hover = index;
            InvalidateItem(_hover);
        }
    }

    protected override void OnMouseLeave(EventArgs e)
    {
        base.OnMouseLeave(e);
        InvalidateItem(_hover);
        _hover = -1;
    }

    protected override void OnMouseClick(MouseEventArgs e)
    {
        base.OnMouseClick(e);
        if (e.Button == MouseButtons.Left)
        {
            ClickAt(e.Location);
        }
    }

    /// <summary>A click at this point of the list: opens the file of the tile there (tests call it too).</summary>
    internal void ClickAt(Point point)
    {
        int index = IndexFromPoint(point);
        if (_usable && index >= 0 && index < Items.Count && Items[index] is CsvFileSummary file
            && GetItemRectangle(index).Contains(point)) // below the last tile IndexFromPoint gives the last one
        {
            FileClicked?.Invoke(file.Path);
        }
    }

    /// <summary>The place of a file's tile in the list (tests); empty when it is not shown.</summary>
    internal Rectangle TileOf(string path)
    {
        for (int i = 0; i < Items.Count; i++)
        {
            if (Items[i] is CsvFileSummary file && string.Equals(file.Path, path, StringComparison.OrdinalIgnoreCase))
            {
                return GetItemRectangle(i);
            }
        }

        return Rectangle.Empty;
    }

    private void InvalidateItem(int index)
    {
        if (index >= 0 && index < Items.Count)
        {
            Invalidate(GetItemRectangle(index));
        }
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            ForgetFonts();
        }

        base.Dispose(disposing);
    }
}
