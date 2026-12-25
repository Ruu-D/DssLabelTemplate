using System.Drawing.Drawing2D;

namespace DssLabelTemplate;

/// <summary>
/// The board view (Daan, 2026-11-08): the board button (the round one in the bottom bar, or the "Board" tab) replaces the
/// left column with this — the sheet seen from above with ONLY the label positions, as big as the column allows, on the
/// same grey work area as the preview (2.0.0). It is the small sheet map of the preview, made big: drawn by the same code
/// (<see cref="LabelPreview.DrawSheetMap"/>), so it follows the same corner, turn and label size, and the label shown in
/// the preview is the one in the brand colour.
/// </summary>
internal class SheetBoard : Control
{
    // A tap this far (at 100%) outside a label's square still chooses it: a finger is bigger than the small square of a
    // label on a big sheet (touch screen at the reprint station).
    private const int TapReach = 16;

    private readonly LabelPreview _preview;

    /// <summary>A label was tapped or clicked on the board (Daan, 2026-11-08): its index, to show it in the preview.</summary>
    public event Action<int>? LabelChosen;

    public SheetBoard(LabelPreview preview)
    {
        _preview = preview;
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        TabStop = false; // nothing to type here
        Cursor = Cursors.Hand; // the labels can be clicked

        // Everything the board shows comes from the preview. The preview is drawn again whenever any of it changes (another
        // label, another file, the label size, the corner or turn from settings.json): then the board is drawn again too.
        _preview.Invalidated += (sender, e) => Invalidate();
    }

    /// <summary>
    /// Where the sheet is drawn: the room inside the margin, without the line at the bottom that says a label can be
    /// tapped (2.0.0). Used for drawing AND for finding the tapped label, so the two can never disagree.
    /// </summary>
    internal Rectangle SheetArea()
    {
        Rectangle inside = LabelPreview.PanelInside(this);
        int hint = Font.Height + LogicalToDeviceUnits(HintGap);
        var area = new Rectangle(inside.Left, inside.Top, inside.Width, Math.Max(0, inside.Height - hint));

        // The CNC sign takes a strip on its side; the sheet gets the rest. The sheet is in the middle of what is left, so
        // sheet + sign together stay in the middle of the board.
        Size strip = CncStrip();
        return _cncSide switch
        {
            CncSide.Left => new Rectangle(area.Left + strip.Width, area.Top, Math.Max(0, area.Width - strip.Width), area.Height),
            CncSide.Right => new Rectangle(area.Left, area.Top, Math.Max(0, area.Width - strip.Width), area.Height),
            CncSide.Top => new Rectangle(area.Left, area.Top + strip.Height, area.Width, Math.Max(0, area.Height - strip.Height)),
            _ => area,
        };
    }

    private const int HintGap = 10; // between the sheet and the line below it, at 100%

    // ------------------------------------------------------------------ the CNC sign (2.1.0, Daan 2026-12-25)

    // Sizes at 100%. The arrow is as long next to the sheet as above it (Daan: the same length as with the CNC at the top).
    private const int CncDisc = 40;        // the navy disc with the machine
    private const int CncTextGap = 2;      // between the disc and "CNC" below it
    private const int CncGap = 8;          // between the sign and the arrow, and between the arrow and the sheet
    private const int CncArrowLength = 32; // from its tail to its tip
    private const int CncArrowStroke = 4;
    private const int CncArrowHead = 14;   // the length of the solid head
    private const int CncArrowHeadWidth = 16;

    private CncSide _cncSide = CncSide.None;

    /// <summary>
    /// On which side of the board the CNC sign is drawn (<see cref="AppSettings.CncSideInBoardView"/>): a navy disc with the
    /// machine, "CNC" below it and an arrow towards the sheet, the direction the panel follows. None: no sign.
    /// </summary>
    [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
    public CncSide CncSide
    {
        get => _cncSide;
        set
        {
            if (_cncSide != value)
            {
                _cncSide = value;
                Invalidate();
            }
        }
    }

    private Font CreateCncFont() => Theme.CreateFont(Font, Font.SizeInPoints, FontStyle.Bold);

    /// <summary>The room the CNC sign takes beside the sheet (left / right: its width; top: its height), in pixels.</summary>
    internal Size CncStrip()
    {
        if (_cncSide == CncSide.None)
        {
            return Size.Empty;
        }

        using Font font = CreateCncFont();
        Size text = TextRenderer.MeasureText(Strings.CncSign, font, Size.Empty, TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix);
        int disc = LogicalToDeviceUnits(CncDisc), gap = LogicalToDeviceUnits(CncGap), arrow = LogicalToDeviceUnits(CncArrowLength);
        int across = Math.Max(disc, text.Width) + gap + arrow + gap;
        int down = disc + LogicalToDeviceUnits(CncTextGap) + text.Height + gap + arrow + gap;
        return new Size(across, down);
    }

    /// <summary>
    /// Where the CNC sign is drawn next to <paramref name="sheet"/> (the sheet as drawn): the disc, the "CNC" text below it,
    /// and the arrow from its tail to its tip (the tip at the sheet). Empty rectangles when there is no sign.
    /// </summary>
    internal (RectangleF Disc, RectangleF Text, PointF Tail, PointF Tip) CncSignPlace(RectangleF sheet)
    {
        if (_cncSide == CncSide.None)
        {
            return (RectangleF.Empty, RectangleF.Empty, PointF.Empty, PointF.Empty);
        }

        using Font font = CreateCncFont();
        Size text = TextRenderer.MeasureText(Strings.CncSign, font, Size.Empty, TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix);
        float disc = LogicalToDeviceUnits(CncDisc), gap = LogicalToDeviceUnits(CncGap), arrow = LogicalToDeviceUnits(CncArrowLength);
        float textGap = LogicalToDeviceUnits(CncTextGap);
        float middleX = sheet.Left + sheet.Width / 2, middleY = sheet.Top + sheet.Height / 2;
        float column = Math.Max(disc, text.Width); // the disc and the text below it share one column

        PointF tail, tip;
        float discMiddleX, discTop;
        switch (_cncSide)
        {
            case CncSide.Left:
                tip = new PointF(sheet.Left - gap, middleY);
                tail = new PointF(tip.X - arrow, middleY);
                discMiddleX = tail.X - gap - column / 2;
                discTop = middleY - disc / 2; // the arrow points at the middle of the disc
                break;
            case CncSide.Right:
                tip = new PointF(sheet.Right + gap, middleY);
                tail = new PointF(tip.X + arrow, middleY);
                discMiddleX = tail.X + gap + column / 2;
                discTop = middleY - disc / 2;
                break;
            default: // Top
                tip = new PointF(middleX, sheet.Top - gap);
                tail = new PointF(middleX, tip.Y - arrow);
                discMiddleX = middleX;
                discTop = tail.Y - gap - text.Height - textGap - disc;
                break;
        }

        var discRect = new RectangleF(discMiddleX - disc / 2, discTop, disc, disc);
        var textRect = new RectangleF(discMiddleX - text.Width / 2f, discRect.Bottom + textGap, text.Width, text.Height);
        return (discRect, textRect, tail, tip);
    }

    /// <summary>Draws the CNC sign next to the sheet: our navy disc with the machine in white, "CNC" and the arrow.</summary>
    private void DrawCncSign(Graphics g, RectangleF sheet)
    {
        var (disc, text, tail, tip) = CncSignPlace(sheet);
        g.SmoothingMode = SmoothingMode.AntiAlias;

        using (var navy = new SolidBrush(Theme.ButtonNavy))
        using (var white = new SolidBrush(Theme.White))
        {
            g.FillEllipse(navy, disc);

            // The machine, drawn on a grid of 48 x 48 over the disc (as in the mockup), in the middle of the disc.
            float unit = disc.Width / MachineGrid;
            foreach (RectangleF part in MachineParts)
            {
                g.FillRectangle(white, disc.X + part.X * unit, disc.Y + part.Y * unit, part.Width * unit, part.Height * unit);
            }

            // The arrow: a round-ended shaft and a solid head whose point is at the tip.
            float length = Distance(tail, tip);
            float dx = (tip.X - tail.X) / length, dy = (tip.Y - tail.Y) / length; // one pixel along the arrow
            float head = LogicalToDeviceUnits(CncArrowHead), half = LogicalToDeviceUnits(CncArrowHeadWidth) / 2f;
            var headBase = new PointF(tip.X - dx * head, tip.Y - dy * head);
            using (var shaft = new Pen(Theme.ButtonNavy, LogicalToDeviceUnits(CncArrowStroke)) { StartCap = LineCap.Round, EndCap = LineCap.Flat })
            {
                g.DrawLine(shaft, tail, new PointF(headBase.X + dx, headBase.Y + dy)); // one pixel into the head: no gap
            }

            g.FillPolygon(navy, new[]
            {
                tip,
                new PointF(headBase.X - dy * half, headBase.Y + dx * half),
                new PointF(headBase.X + dy * half, headBase.Y - dx * half),
            });
        }

        using Font font = CreateCncFont();
        TextRenderer.DrawText(g, Strings.CncSign, font, Rectangle.Round(text), Theme.ButtonNavy,
            TextFormatFlags.HorizontalCenter | TextFormatFlags.Top | TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix | TextFormatFlags.SingleLine);
    }

    /// <summary>The grid the machine in the CNC disc is drawn on: 48 x 48 over the whole disc.</summary>
    internal const float MachineGrid = 48;

    /// <summary>
    /// The white parts of the machine on <see cref="MachineGrid"/>: the bed with its foot, the gantry's two carriages and the
    /// head. Together they are exactly in the middle of the disc (24, 24), in both directions (Daan: it sat too low).
    /// </summary>
    internal static readonly RectangleF[] MachineParts =
    {
        new(10, 25.5f, 28, 6),    // the bed
        new(12, 32.5f, 24, 2),    // its foot
        new(12, 19.5f, 6, 5),     // left carriage
        new(30, 19.5f, 6, 5),     // right carriage
        new(19.5f, 13.5f, 9, 11), // the head
    };

    private static float Distance(PointF a, PointF b) => MathF.Sqrt((a.X - b.X) * (a.X - b.X) + (a.Y - b.Y) * (a.Y - b.Y));

    protected override void OnPaint(PaintEventArgs e)
    {
        Graphics g = e.Graphics;
        Rectangle inside = LabelPreview.DrawPanel(g, this);

        if (!_preview.ShownLabelHasSheet)
        {
            // Normally not seen: the button is only there when the labels know their sheet.
            TextRenderer.DrawText(g, Strings.BoardWithoutSheet, Font, inside, Theme.Text,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.WordBreak | TextFormatFlags.NoPrefix);
            return;
        }

        Rectangle sheet = SheetArea();
        LabelPreview.DrawSheetMap(g, this, sheet, _preview.Labels!.Labels, _preview.Index, _preview.LabelSize,
            _preview.SheetRotation, _preview.ReferenceCorner);

        if (_cncSide != CncSide.None)
        {
            DrawCncSign(g, SheetDrawn(sheet));
        }

        // "· Tap a label to show it ·" below the sheet (Daan's mockup).
        var hintLine = new Rectangle(inside.Left, inside.Bottom - Font.Height, inside.Width, Font.Height);
        TextRenderer.DrawText(g, Strings.BoardHint, Font, hintLine, Theme.ButtonNavy,
            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
    }

    /// <summary>Where the sheet of the shown label is drawn in <paramref name="area"/> (the same sum as the drawing).</summary>
    internal RectangleF SheetDrawn(Rectangle area)
    {
        LabelItem shown = _preview.Labels!.Labels[_preview.Index];
        return LabelPreview.SheetRectangle(area, (float)shown.SheetLength!.Value, (float)shown.SheetWidth!.Value,
            LabelPreview.QuarterTurns(_preview.SheetRotation));
    }

    /// <summary>
    /// The label at this point of the board (in the board's own pixels), or -1: the same squares as drawn, plus
    /// <see cref="TapReach"/> around them for a finger.
    /// </summary>
    internal int LabelAt(Point point)
    {
        if (!_preview.ShownLabelHasSheet)
        {
            return -1;
        }

        return LabelPreview.FindLabelAt(this, SheetArea(), _preview.Labels!.Labels, _preview.Index,
            _preview.LabelSize, _preview.SheetRotation, _preview.ReferenceCorner, point, LogicalToDeviceUnits(TapReach));
    }

    /// <summary>
    /// A tap or click on a label shows that label. On the mouse button going DOWN (not up): on a touch screen that is the
    /// moment the finger touches, so the preview answers at once.
    /// </summary>
    protected override void OnMouseDown(MouseEventArgs e)
    {
        base.OnMouseDown(e);
        if (e.Button != MouseButtons.Left)
        {
            return;
        }

        ChooseLabelAt(e.Location);
    }

    /// <summary>Shows the label at this point (a tap); nothing when there is no label near it. Returns the label or -1.</summary>
    internal int ChooseLabelAt(Point point)
    {
        int index = LabelAt(point);
        if (index >= 0)
        {
            LabelChosen?.Invoke(index);
        }

        return index;
    }
}
