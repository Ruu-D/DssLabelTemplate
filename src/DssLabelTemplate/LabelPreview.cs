using System.Drawing.Drawing2D;
using System.Drawing.Text;

namespace DssLabelTemplate;

/// <summary>
/// The right column: the preview of ONE label (<see cref="Index"/>) of the <see cref="LabelSet"/>, as it would be printed,
/// on the grey work area of the Maestro skin (2.0.0), with a small map of the sheet with all its labels: LEFT of the label
/// when the preview is wider than high (Daan's mockup, 2026-11-21), below it otherwise. At the bottom a line for problems
/// (in a white box, so the red stays readable on the grey). Where the label sits (ID, X, Y, rotation, sheet) is no longer
/// written here: the window shows it in the two tiles below the preview.
/// </summary>
internal class LabelPreview : Control
{
    private const int Margin16 = 16;   // room around everything, at 100%
    private const int Gap = 8;         // between the parts, at 100%
    private const int BoxPadding = 6;  // inside the white box of a message, at 100%
    private const int ShadowOffset = 3; // the grey shadow below the label and the sheet, at 100%
    // The sheet map gets this part of the room: 40 % of the height when it is below the label (Daan, 2026-10-26; was
    // about 30 %), 40 % of the width when it is beside it (2.0.0).
    private const float SheetMapShare = 0.40f;
    private const int OriginDot = 9;   // the round zero-point dot on the sheet map, at 100%
    private const int OriginRing = 2;  // white ring around that dot, at 100%

    private readonly LabelImages _images = new();
    private LabelSet? _labels;
    private string? _baseFolder;
    private int _index;
    private SizeF _labelSize = new((float)AppSettings.DefaultLabelSize, (float)AppSettings.DefaultLabelSize);
    private int _sheetRotation;
    private SheetCorner _referenceCorner = SheetCorner.BottomLeft;
    private bool _showRotation;
    private bool _rotationClockwise;
    private bool _showSheetMap = true;

    public LabelPreview()
    {
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        TabStop = false; // nothing to type here
    }

    /// <summary>What is shown now (null = nothing opened).</summary>
    internal LabelSet? Labels => _labels;

    /// <summary>The number of labels that can be shown.</summary>
    internal int Count => _labels?.Labels.Count ?? 0;

    /// <summary>The problems found while drawing the label on screen (print objects that could not be drawn).</summary>
    internal List<string> Problems { get; } = new();

    /// <summary>How many print objects of the shown label lie (partly) outside the label (found while drawing).</summary>
    internal int ObjectsOutside { get; private set; }

    /// <summary>The size of the label in mm (length along X, width along Y): the two fields in the window.</summary>
    [System.ComponentModel.Browsable(false)]
    [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
    public SizeF LabelSize
    {
        get => _labelSize;
        set
        {
            _labelSize = value;
            Invalidate();
        }
    }

    /// <summary>
    /// How far the sheet map is turned, in degrees counter-clockwise (<see cref="AppSettings.SheetRotationInViewer"/>):
    /// 0, 90, 180, 270 or the negative ones. Only the sheet map turns; the label itself stays upright (as printed).
    /// </summary>
    [System.ComponentModel.Browsable(false)]
    [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
    public int SheetRotation
    {
        get => _sheetRotation;
        set
        {
            _sheetRotation = value;
            Invalidate();
        }
    }

    /// <summary>
    /// The corner of the sheet the label X / Y in the csv are measured from (<see cref="AppSettings.SheetReferenceCorner"/>).
    /// The sheet map puts the labels and the zero-point dot accordingly.
    /// </summary>
    [System.ComponentModel.Browsable(false)]
    [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
    public SheetCorner ReferenceCorner
    {
        get => _referenceCorner;
        set
        {
            _referenceCorner = value;
            Invalidate();
        }
    }

    /// <summary>
    /// True: the label is shown turned by its ROTATION, as it will sit on the sheet (<see cref="AppSettings.ShowLabelRotation"/>);
    /// false: upright, as printed.
    /// </summary>
    [System.ComponentModel.Browsable(false)]
    [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
    public bool ShowRotation
    {
        get => _showRotation;
        set
        {
            _showRotation = value;
            Invalidate();
        }
    }

    /// <summary>
    /// False while the board (<see cref="SheetBoard"/>) shows the sheet big in the left column (Daan, 2026-11-08): then the
    /// small sheet map below the label is left out and the label gets its room.
    /// </summary>
    [System.ComponentModel.Browsable(false)]
    [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
    public bool ShowSheetMap
    {
        get => _showSheetMap;
        set
        {
            _showSheetMap = value;
            Invalidate();
        }
    }

    /// <summary>True: a positive ROTATION turns the label clockwise (<see cref="AppSettings.LabelDirection"/> "CW").</summary>
    [System.ComponentModel.Browsable(false)]
    [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
    public bool RotationClockwise
    {
        get => _rotationClockwise;
        set
        {
            _rotationClockwise = value;
            Invalidate();
        }
    }

    /// <summary>The label that is shown (0 = the first). Always within 0 .. Count - 1.</summary>
    [System.ComponentModel.Browsable(false)] // these two attributes tell the Visual Studio designer to ignore it
    [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
    public int Index
    {
        get => _index;
        set
        {
            _index = Math.Max(0, Math.Min(value, Count - 1));
            Invalidate();
        }
    }

    /// <param name="baseFolder">The folder of the label file: an Image may have a path relative to it.</param>
    /// <param name="keepIndex">True while typing (stay at the same label); false for a newly opened file (the first label).</param>
    public void ShowLabels(LabelSet? labels, string? baseFolder, bool keepIndex)
    {
        _labels = labels;
        _baseFolder = baseFolder;
        Index = keepIndex ? _index : 0;
    }

    /// <summary>Forget the pictures that were read: another file was opened.</summary>
    public void ForgetImages() => _images.Clear();

    protected override void OnPaint(PaintEventArgs e)
    {
        Graphics g = e.Graphics;
        Problems.Clear();
        ObjectsOutside = 0;

        Rectangle inside = DrawPanel(g, this);

        if (_labels == null)
        {
            DrawMessage(g, inside, Strings.PreviewNoFile, Theme.Text);
        }
        else if (_labels.Error != null)
        {
            DrawMessage(g, inside, _labels.Error, Theme.Error);
        }
        else if (Count == 0)
        {
            DrawMessage(g, inside, _labels.Message ?? Strings.PreviewEmptyLabelFile, Theme.Text);
        }
        else
        {
            DrawLabelAndSheet(g, inside);
        }
    }

    /// <summary>
    /// The background of the preview and of the board (<see cref="SheetBoard"/>): the grey work area of the Maestro skin
    /// (2.0.0, like Maestro's "Charger un programme" area). Returns the room inside it, within the margin.
    /// </summary>
    internal static Rectangle DrawPanel(Graphics g, Control control)
    {
        g.Clear(Theme.WorkArea);
        g.SmoothingMode = SmoothingMode.AntiAlias;
        return PanelInside(control);
    }

    /// <summary>The room inside the panel's frame, within the margin (where the board draws the sheet).</summary>
    internal static Rectangle PanelInside(Control control)
    {
        int margin = control.LogicalToDeviceUnits(Margin16);
        return new Rectangle(margin, margin, Math.Max(0, control.Width - 2 * margin), Math.Max(0, control.Height - 2 * margin));
    }

    /// <summary>True when the shown label knows its sheet (length and width): only then is there a sheet map / board.</summary>
    internal bool ShownLabelHasSheet =>
        Count > 0 && _labels!.Error == null && _labels.Labels[_index] is { SheetLength: > 0, SheetWidth: > 0 };

    /// <summary>
    /// Where the label and the sheet map go in <paramref name="content"/>: the map left of the label (40 % of the width)
    /// when the room is wider than high, otherwise below it (40 % of the preview's height); no map = all for the label.
    /// </summary>
    internal (Rectangle Label, Rectangle Map) SplitLabelAndMap(Rectangle content, bool drawMap)
    {
        if (!drawMap)
        {
            return (content, Rectangle.Empty);
        }

        int gap = LogicalToDeviceUnits(Gap);
        if (content.Width >= content.Height)
        {
            int between = 3 * gap;
            int mapWidth = (int)((content.Width - between) * SheetMapShare);
            var map = new Rectangle(content.Left, content.Top, mapWidth, content.Height);
            return (new Rectangle(map.Right + between, content.Top, content.Width - mapWidth - between, content.Height), map);
        }

        int mapHeight = MapHeight(Height, gap, LogicalToDeviceUnits(Margin16));
        var label = new Rectangle(content.Left, content.Top, content.Width, content.Height - mapHeight - gap);
        return (label, new Rectangle(content.Left, label.Bottom + gap, content.Width, mapHeight));
    }

    private void DrawLabelAndSheet(Graphics g, Rectangle inside)
    {
        LabelItem label = _labels!.Labels[_index];
        int gap = LogicalToDeviceUnits(Gap);
        bool hasSheet = label.SheetLength > 0 && label.SheetWidth > 0;
        bool drawMap = hasSheet && _showSheetMap; // not while the board shows the same map big: the label gets its room

        // A problem is written in a white box at the bottom, ON the work area (over the label if the room is small): no room
        // is kept free for it, so a small window still shows the label as big as it can.
        int problemHeight = Font.Height + 2 * LogicalToDeviceUnits(BoxPadding);
        var (labelArea, mapArea) = SplitLabelAndMap(inside, drawMap);
        if (labelArea.Width <= 0 || labelArea.Height <= 0)
        {
            return; // the window is too small to show anything sensible
        }

        // 1. The label (the size of the two fields in the window), as big as fits, in the middle. Objects that stick out
        //    of the label are drawn too, on the pale blue around it: the view is made big enough for them.
        //    With ShowRotation (settings.json: ShowLabelRotation) the label is turned by its ROTATION plus the turn of the
        //    sheet map, as it sits on the sheet map below (= as the operator sees it, and as it is printed with
        //    PrintLabelWithRotation); a quarter turn swaps its length and width on the screen.
        SizeF size = _labelSize;
        List<RectangleF> objects = LabelRenderer.ObjectBounds(label);
        ObjectsOutside = LabelRenderer.CountOutside(objects, size);
        RectangleF view = LabelRenderer.ViewArea(objects, size);
        int turns = _showRotation ? LabelRenderer.QuarterTurnsAsTheOperatorSees(label.Rotation, _sheetRotation, _rotationClockwise) : 0;
        float viewAcross = turns % 2 == 0 ? view.Width : view.Height;
        float viewUpDown = turns % 2 == 0 ? view.Height : view.Width;
        int shadow = LogicalToDeviceUnits(ShadowOffset);
        float scale = Math.Min((labelArea.Width - shadow) / viewAcross, (labelArea.Height - shadow) / viewUpDown);

        GraphicsState state = g.Save();
        g.TranslateTransform(labelArea.Left + labelArea.Width / 2f, labelArea.Top + labelArea.Height / 2f); // the middle of the room
        g.RotateTransform(-90 * turns); // on the screen Y counts downwards: a negative angle turns counter-clockwise
        g.ScaleTransform(scale, scale); // from here on, one unit is one millimetre on the label
        g.TranslateTransform(-(view.X + view.Width / 2), -(view.Y + view.Height / 2)); // the middle of the view there

        // The paper with a grey shadow below it (it lies on the grey work area). The shadow goes DOWN ON THE SCREEN, also
        // when the label is turned: the screen's "down" turned back by the label's turn, in mm.
        PointF[] down = { new(0, shadow / scale) };
        using (var back = new Matrix())
        {
            back.Rotate(90 * turns);
            back.TransformVectors(down);
        }

        using (var shade = new SolidBrush(Theme.Shadow))
        using (var white = new SolidBrush(Theme.LabelPaper))
        {
            g.FillRectangle(shade, down[0].X, down[0].Y, size.Width, size.Height);
            g.FillRectangle(white, 0, 0, size.Width, size.Height);
        }

        g.TextRenderingHint = TextRenderingHint.AntiAlias;
        LabelRenderer.Draw(g, label, _baseFolder, _images, Problems);
        g.Restore(state);

        // 2. The sheet with all its labels.
        if (drawMap)
        {
            DrawSheetMap(g, this, mapArea, _labels.Labels, _index, size, _sheetRotation, _referenceCorner);
        }

        // 3. What could not be drawn, in a white box at the bottom.
        var problemLine = new Rectangle(inside.Left, inside.Bottom - problemHeight, inside.Width, problemHeight);
        if (label.MissingVariables.Count > 0)
        {
            // First: it is usually the cause of the other problems (a "?" above, an object that cannot be drawn).
            string names = string.Join(", ", label.MissingVariables.Select(name => "$" + name + "$"));
            DrawLineInBox(g, problemLine, Strings.VariablesNotInCsv(names), Theme.Error);
        }
        else if (Problems.Count > 0)
        {
            DrawLineInBox(g, problemLine, Strings.ObjectsNotDrawn(Problems.Count, Problems[0]), Theme.Error);
        }
        else if (ObjectsOutside > 0)
        {
            DrawLineInBox(g, problemLine, Strings.ObjectsOutsideLabel(ObjectsOutside), Theme.Error);
        }
    }

    /// <summary>
    /// The sheet seen from above, with a small square for every label and the shown label in the brand colour. X along the
    /// length, Y along the width, measured from <see cref="ReferenceCorner"/> (DSSClient's corner, marked with a round dot).
    /// X, Y is the middle of the label (Duivestein's description of the label-csv).
    /// The whole map (sheet and labels) is turned by <see cref="SheetRotation"/>, so it matches how the operator sees the
    /// sheet from the label PC. Static: the small map below the label and the big board in the left column
    /// (<see cref="SheetBoard"/>) are drawn by this same code.
    /// </summary>
    /// <param name="control">The control drawn on: its screen scaling sizes the zero-point dot and the smallest square.</param>
    /// <param name="shownIndex">The label that is shown in the preview: drawn in the brand colour.</param>
    internal static void DrawSheetMap(Graphics g, Control control, Rectangle area, IReadOnlyList<LabelItem> labels, int shownIndex,
        SizeF labelSize, int sheetRotation, SheetCorner referenceCorner)
    {
        LabelItem shown = labels[shownIndex];
        float length = (float)shown.SheetLength!.Value, width = (float)shown.SheetWidth!.Value;
        int turns = QuarterTurns(sheetRotation);
        RectangleF sheet = SheetRectangle(area, length, width, turns);

        // The sheet: white on the grey work area, with a navy border just OUTSIDE it (2.1.0, Daan's mockup "DssLabelTemplate
        // sheet border in board view", solution B: like the ring around the shown label, it never covers a label at the
        // edge) and a grey shadow below the whole (Maestro skin, 2.0.0).
        float shadow = control.LogicalToDeviceUnits(ShadowOffset);
        float border = SheetBorderWidth(sheet);
        RectangleF outer = RectangleF.Inflate(sheet, border, border);
        using (var shade = new SolidBrush(Theme.Shadow))
        using (var navy = new SolidBrush(Theme.ButtonNavy))
        using (var white = new SolidBrush(Theme.White))
        {
            // On whole pixels (no smoothing): the border is then a sharp line of exactly `border` pixels, not a blur.
            SmoothingMode smoothing = g.SmoothingMode;
            g.SmoothingMode = SmoothingMode.None;
            g.FillRectangle(shade, outer.X, outer.Y + shadow, outer.Width, outer.Height);
            g.FillRectangle(navy, outer);
            g.FillRectangle(white, sheet);
            g.SmoothingMode = smoothing;
        }

        // The other labels first in light blue, the shown one last in navy with a light-blue ring (on top).
        using var others = new SolidBrush(Theme.OtherLabel);
        using var current = new SolidBrush(Theme.ButtonNavy);
        float ringWidth = control.LogicalToDeviceUnits(3);
        using var shownRing = new Pen(Theme.Selection, ringWidth);
        List<(int Index, RectangleF Square)> squares = LabelSquares(control, area, labels, labelSize, sheetRotation, referenceCorner, length, width);

        foreach (var (index, square) in squares.Where(item => item.Index != shownIndex))
        {
            g.FillRectangle(others, square);
        }

        foreach (var (_, square) in squares.Where(item => item.Index == shownIndex))
        {
            RectangleF around = RectangleF.Inflate(square, ringWidth / 2, ringWidth / 2);
            g.DrawRectangle(shownRing, around.X, around.Y, around.Width, around.Height);
            g.FillRectangle(current, square);
        }

        // A round dot on the zero point (X 0, Y 0): the corner the label X / Y are measured from. Drawn last, so a label in
        // that corner does not hide it; it turns with the map. Navy with a white ring, as in TsDssConverter's corner schematic.
        var (originX, originY) = ToBottomLeft(referenceCorner, length, width, 0, 0);
        PointF origin = MapPoint(area, length, width, turns, originX, originY);
        float dot = control.LogicalToDeviceUnits(OriginDot);
        float ring = control.LogicalToDeviceUnits(OriginDot + 2 * OriginRing);
        using (var ringBrush = new SolidBrush(Theme.White))
        using (var dotBrush = new SolidBrush(Theme.Navy))
        {
            g.FillEllipse(ringBrush, origin.X - ring / 2, origin.Y - ring / 2, ring, ring);
            g.FillEllipse(dotBrush, origin.X - dot / 2, origin.Y - dot / 2, dot, dot);
        }
    }

    /// <summary>
    /// Where every label (with an X and Y) is drawn on the sheet map in <paramref name="area"/>: one square per label, as
    /// big as the label (at least 4 pixels at 100%). Used for drawing AND for finding the label that was tapped on the
    /// board (<see cref="FindLabelAt"/>), so the two can never disagree.
    /// </summary>
    private static List<(int Index, RectangleF Square)> LabelSquares(Control control, RectangleF area, IReadOnlyList<LabelItem> labels,
        SizeF labelSize, int sheetRotation, SheetCorner referenceCorner, float length, float width)
    {
        int turns = QuarterTurns(sheetRotation);
        float scale = MapScale(area, length, width, turns);

        // A quarter turn also turns the labels: their length then runs up and down the map.
        float labelAcross = turns % 2 == 0 ? labelSize.Width : labelSize.Height;
        float labelUpDown = turns % 2 == 0 ? labelSize.Height : labelSize.Width;
        float minimum = control.LogicalToDeviceUnits(4);
        float squareWidth = Math.Max(minimum, labelAcross * scale), squareHeight = Math.Max(minimum, labelUpDown * scale);

        var squares = new List<(int Index, RectangleF Square)>();
        for (int i = 0; i < labels.Count; i++)
        {
            if (labels[i].X is double x && labels[i].Y is double y)
            {
                var (fromLeft, fromBottom) = ToBottomLeft(referenceCorner, length, width, x, y);
                squares.Add((i, Square(MapPoint(area, length, width, turns, fromLeft, fromBottom), squareWidth, squareHeight)));
            }
        }

        return squares;
    }

    /// <summary>
    /// The label that was tapped or clicked on the sheet map in <paramref name="area"/> (the board), or -1 for none. A
    /// square that holds the point wins; otherwise the nearest label within <paramref name="reach"/> pixels of its edge,
    /// because a finger is bigger than the small square of a label on a big sheet. Of several, the one whose middle is
    /// nearest (labels close together). Uses the sheet of <paramref name="shownIndex"/>, like the drawing.
    /// </summary>
    internal static int FindLabelAt(Control control, Rectangle area, IReadOnlyList<LabelItem> labels, int shownIndex, SizeF labelSize,
        int sheetRotation, SheetCorner referenceCorner, Point point, float reach)
    {
        LabelItem shown = labels[shownIndex];
        if (shown.SheetLength is not > 0 || shown.SheetWidth is not > 0)
        {
            return -1;
        }

        int best = -1;
        float bestDistance = float.MaxValue;
        foreach (var (index, square) in LabelSquares(control, area, labels, labelSize, sheetRotation, referenceCorner,
                     (float)shown.SheetLength.Value, (float)shown.SheetWidth.Value))
        {
            RectangleF grown = RectangleF.Inflate(square, reach, reach);
            if (!grown.Contains(point))
            {
                continue;
            }

            // Inside the square itself counts as distance 0 to its edge; then the middle decides between neighbours.
            float toMiddle = Distance(point, new PointF(square.X + square.Width / 2, square.Y + square.Height / 2));
            float distance = (square.Contains(point) ? 0 : 1_000_000) + toMiddle;
            if (distance < bestDistance)
            {
                bestDistance = distance;
                best = index;
            }
        }

        return best;
    }

    private static float Distance(PointF a, PointF b) => MathF.Sqrt((a.X - b.X) * (a.X - b.X) + (a.Y - b.Y) * (a.Y - b.Y));

    /// <summary>
    /// The height of the sheet map: together with the gap above it and the margin below it, <see cref="SheetMapShare"/> of
    /// the whole preview (all in pixels).
    /// </summary>
    internal static int MapHeight(int previewHeight, int gap, int margin) =>
        Math.Max(0, (int)(previewHeight * SheetMapShare) - gap - margin);

    private static RectangleF Square(PointF centre, float width, float height) =>
        new(centre.X - width / 2, centre.Y - height / 2, width, height);

    /// <summary>
    /// A position measured from <paramref name="corner"/> (as in the csv), measured from the bottom left corner instead (as
    /// <see cref="MapPoint"/> wants it). From the right: X counts from the other end of the length; from the top: Y from the
    /// other side of the width. Example, a sheet of 2850 x 2100 and the corner Rechtsboven: X 2451, Y 1560 = X 399, Y 540.
    /// </summary>
    internal static (double X, double Y) ToBottomLeft(SheetCorner corner, double length, double width, double x, double y)
    {
        bool fromRight = corner is SheetCorner.BottomRight or SheetCorner.TopRight;
        bool fromTop = corner is SheetCorner.TopLeft or SheetCorner.TopRight;
        return (fromRight ? length - x : x, fromTop ? width - y : y);
    }

    /// <summary>
    /// Where the whole sheet lands in the map (in the middle of <paramref name="area"/>, as big as fits, turned): from two
    /// opposite corners, wherever the turn puts them. The board places its CNC sign next to it.
    /// </summary>
    /// <summary>The navy border is <see cref="SheetBorder"/> px thick for a sheet drawn <see cref="SheetBorderReference"/> px long (at 100%).</summary>
    internal const float SheetBorder = 2;
    internal const float SheetBorderReference = 900;

    /// <summary>
    /// How thick the navy border around a sheet drawn as <paramref name="sheet"/> is, in pixels: it grows with the sheet
    /// (Daan: "scale accordingly to the size"), 2 px at 100% for a sheet of about the board's size (its long side 900 px),
    /// thinner on the small sheet map, never under 1 pixel; whole pixels, so the line stays sharp. Pixels against pixels,
    /// so the screen's scaling is in it already.
    /// </summary>
    internal static float SheetBorderWidth(RectangleF sheet) =>
        Math.Max(1f, MathF.Round(SheetBorder * Math.Max(sheet.Width, sheet.Height) / SheetBorderReference));

    internal static RectangleF SheetRectangle(RectangleF area, float length, float width, int turns)
    {
        PointF corner1 = MapPoint(area, length, width, turns, 0, 0);
        PointF corner2 = MapPoint(area, length, width, turns, length, width);
        return RectangleF.FromLTRB(Math.Min(corner1.X, corner2.X), Math.Min(corner1.Y, corner2.Y),
            Math.Max(corner1.X, corner2.X), Math.Max(corner1.Y, corner2.Y));
    }

    /// <summary>The number of quarter turns counter-clockwise (0 – 3) for a rotation in degrees: -90 = 3, 180 = 2, 360 = 0.</summary>
    internal static int QuarterTurns(int degrees) => ((degrees / 90) % 4 + 4) % 4;

    /// <summary>Screen pixels per mm of the sheet: as big as fits in the area, with the sheet turned by <paramref name="turns"/>.</summary>
    internal static float MapScale(RectangleF area, float length, float width, int turns) =>
        turns % 2 == 0
            ? Math.Min(area.Width / length, area.Height / width)
            : Math.Min(area.Width / width, area.Height / length); // a quarter turn: the length runs up and down

    /// <summary>
    /// Where a point of the sheet (mm, X along the length, Y upwards from the bottom left corner) lands in the map: the
    /// sheet in the middle of the area, as big as fits, turned <paramref name="turns"/> quarter turns counter-clockwise.
    /// </summary>
    internal static PointF MapPoint(RectangleF area, float length, float width, int turns, double x, double y)
    {
        float scale = MapScale(area, length, width, turns);

        // From the middle of the sheet, Y still upwards.
        float dx = (float)x - length / 2, dy = (float)y - width / 2;

        // Turn counter-clockwise, a quarter at a time: (dx, dy) becomes (-dy, dx).
        for (int i = 0; i < turns; i++)
        {
            (dx, dy) = (-dy, dx);
        }

        float middleX = area.Left + area.Width / 2, middleY = area.Top + area.Height / 2;
        return new PointF(middleX + dx * scale, middleY - dy * scale); // on the screen Y counts downwards
    }

    /// <summary>
    /// A message in the middle of the preview ("choose a file", an xml error), in a white box: the red of an error is not
    /// readable on the grey work area, and the box makes every message look the same.
    /// </summary>
    private void DrawMessage(Graphics g, Rectangle area, string text, Color color)
    {
        const TextFormatFlags flags = TextFormatFlags.HorizontalCenter | TextFormatFlags.WordBreak | TextFormatFlags.NoPrefix;
        int padding = 2 * LogicalToDeviceUnits(BoxPadding);
        int width = Math.Max(1, area.Width - 2 * padding);
        Size textSize = TextRenderer.MeasureText(g, text, Font, new Size(width, int.MaxValue), flags);
        var box = new Rectangle(area.Left + (area.Width - textSize.Width) / 2 - padding, area.Top + (area.Height - textSize.Height) / 2 - padding,
            textSize.Width + 2 * padding, textSize.Height + 2 * padding);

        using (var white = new SolidBrush(Theme.White))
        {
            g.FillRectangle(white, box);
        }

        TextRenderer.DrawText(g, text, Font, Rectangle.Inflate(box, -padding, -padding), color, flags);
    }

    /// <summary>One line (a problem with the shown label) in a white box, in the middle of <paramref name="area"/>'s width.</summary>
    private void DrawLineInBox(Graphics g, Rectangle area, string text, Color color)
    {
        const TextFormatFlags flags = TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix |
                                      TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter;
        int padding = LogicalToDeviceUnits(BoxPadding);
        int width = Math.Min(area.Width, TextRenderer.MeasureText(g, text, Font).Width + 4 * padding);
        var box = new Rectangle(area.Left + (area.Width - width) / 2, area.Top, width, area.Height);

        using (var white = new SolidBrush(Theme.White))
        {
            g.FillRectangle(white, box);
        }

        TextRenderer.DrawText(g, text, Font, box, color, flags);
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            _images.Dispose();
        }

        base.Dispose(disposing);
    }
}
