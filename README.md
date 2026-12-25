<h1 align="center"><img src="media/header.png" width="540" alt="DssLabelTemplate - Visualize, edit and print label files for DUIVESTEIN"></h1>

**View, edit and reprint Duivestein label files.**

DssLabelTemplate is a small Windows tool for the label files of a Duivestein warehouse: it shows every label as it will be
printed, shows where it sits on the sheet, lets you edit the label layout, and reprints a damaged label at the unloading belt.
Sister tool: **[TsDssConverter](https://github.com/Ruu-D/TsDssConverter)** (writes the label CSV files for the warehouse).

> **Status:** version **2.1.0** (2026-12-25): an optional **3-column view**: a first column shows the label CSV folder
> as tiles (newest first, with the sheet and the number of labels, and a search box), one click opens a file. Turned on
> in the *Magic parameters* (`NumberOfColumns` = 3). The board view can show a CNC sign with the direction the panel
> follows, and the sheet has a navy border. Version 2.0.2 (same day) added safer saving and a fix for `"`
> inside label-csv values. Version 2.0.1 (2026-11-22) is in use at the customer, and working. Full history:
> [CHANGELOG.md](CHANGELOG.md).

## At a glance

- **One file**, `DssLabelTemplate.exe`: no installer, no .NET installation, no Excel or Office. It lives in
  `C:\DssLabelTemplate\`, together with `settings.json` and example label files.
- **Made for a touch screen:** big buttons, a large label preview, and a board view where a tap on a label shows it.
- **Looks like the machine software** the operators use all day (SCM Maestro): its colours, its round buttons, its own
  title bar with a clock. F11 shows it full screen.
- **Dutch, French and English** interface.
- Files are saved back in their own encoding and line endings; the provided label CSV from external software itself is never changed.

## What it looks like

At the top the two label files; below them, left the data of the label CSV (or the template text), right the label as it
will be printed with the sheet beside it, and under it where the label sits on the sheet:

<p align="center">
  <img src="media/preview/MainUI-preview.png" width="900" alt="The DssLabelTemplate window in English on a widescreen monitor: its own title bar with the clock and window buttons, the template and label CSV at the top, the CSV data as a table on the left with its file name and 13 labels in the title, on the right label 3 of 13 with the small sheet map beside it and two tiles with its position and sheet size, and the blue bar with round buttons at the bottom.">
</p>

In the **3-column view** (since 2.1.0) a first column shows the label CSV files of the warehouse's label folder as tiles,
newest first, with the sheet and the number of labels and a search box; one click opens a file. The line after that
column can be dragged:

<p align="center">
  <img src="media/preview/ThreeColumn-preview.png" width="900" alt="The 3-column view: on the left the label CSV column with the folder Z:\Duivestein\Label, a search box and three files as tiles under Today and Yesterday, the second one chosen; in the middle the CSV table with label 3 selected; on the right the label and the small sheet map with a navy border.">
</p>

The round buttons at the bottom left switch between the **CSV table** and the **board view** (the open one is bigger,
with a line under it). The board shows the whole sheet, with a navy border, and every label position; the shown label is
highlighted, and tapping another label shows that one. A CNC sign with an arrow can show the direction the panel
follows into the machine:

<p align="center">
  <img src="media/preview/Board-preview.png" width="900" alt="The board view in the 3-column window: the whole sheet with a navy border and all label positions, the shown label highlighted, and on its left the round CNC sign with an arrow pointing at the sheet; the label on the right is bigger, without the small sheet map.">
</p>

## What it does

- Opens the two kinds of Duivestein label files (DSS Software Interface v1.7):
  - a **label CSV + label template**: the CSV has one line per label (its place on the sheet and its data), the template
    (XML) describes the layout with variables like `$LENGTH$` that are filled in from each line;
  - a **label XML**: one file per sheet with the layout and the data of all its labels.
- **Edits** the XML in a coloured editor with line numbers (Scintilla, the editor of Notepad++); the preview follows while typing.
- **Previews** each label at its real proportions, with arrows to go through all labels, its position and rotation on the
  sheet, and a sheet map with the zero point of the warehouse.
- **Reprints** a damaged label on any Windows printer (made for a Zebra ZD220): the shown label, a range or all labels, with
  real scannable QR codes and barcodes. If automatic printing is used from Duivestein, this software does not interfere
  with their own Duivestein's DSSPrintServer. This tool only adds another ability to print elsewhere.

## Main milestones

| Version | Date | |
|---|---|---|
| 1.0.0 | 2026-10-25 | First release: editor, label preview, both kinds of label files, program folder with examples |
| 1.1.0 | 2026-10-25 | **Printing** for the reprint station, real QR codes, touch-friendly layout |
| 1.1.2 | 2026-10-26 | Sheet map with the warehouse's zero point, turnable to the operator's view; big CSV files open much faster |
| 1.1.3 – 1.1.4 | 2026-10-26 / 27 | Turned preview and print, printing without the Windows dialog, CSV columns in your own order |
| 1.1.5 | 2026-11-08 | `settings.json` can be edited while the program runs (see below) |
| 1.2.0 | 2026-11-08 | **Board view** with tap-to-show, bigger touch buttons, adjustable CSV table size |
| 2.0.0 | 2026-11-21 | **New look** ("Maestro" skin, like the SCM machine software the operators use), own title bar with clock, F11 full screen, foldable file lines; the same functions |
| 2.0.1 | 2026-11-22 | *Magic parameters*: the advanced settings in a popup behind a cog, so nobody has to edit `settings.json` |
| 2.1.0 | 2026-12-25 | **3-column view**: the label CSV folder as tiles with a search box, one click opens a file; a CNC sign and a sheet border on the board; the printer and the sizes chosen in the *Magic parameters* |

## Advanced settings (*Magic parameters*)

The language and the label size are set in the window. The other settings are stored in
`C:\DssLabelTemplate\settings.json`. Since 2.0.1 the **cog** at the top right of the window (next to the "?") opens them
in a popup, the *Magic parameters* (the window behind it is dimmed), so nobody has to edit the file; the popup changes
only these values in the file and they are used at once. The file `settings.json` can still be edited by hand; a change
is used as soon as you click back into the window. The `README.md` in that folder explains each setting.

<p align="center">
  <img src="media/preview/MagicParameters-preview.png" width="900" alt="The Magic parameters popup over the dimmed window, its DISPLAY group: the number of columns (2 or 3) as radio buttons, the label CSV folder, the rotation of the sheet in the viewer, two check boxes, the side of the CNC sign, and two sliders for the size of the CSV table and of the label CSV tiles at 100 %; PRINTING starts below.">
</p>

| Setting | Default | Meaning |
|---|---|---|
| `NumberOfColumns` | `2` | `3` = a first column shows the label CSV files of `LabelCsvFolder` as tiles; one click opens a file |
| `LabelCsvFolder` | `Z:\Duivestein\Label` | The folder of the label CSV files (TsDssConverter's label folder); also changed with the folder button of that column |
| `PrinterName` | empty | The printer to use; empty = the default Windows printer |
| `HideWindowsPrintDialog` | `false` | `true` = the print button prints the shown label at once, without the Windows dialog |
| `ShowBoardByDefault` | `false` | `true` = every opened file is shown on the board |
| `CncSideInBoardView` | `None` | `Left`, `Right` or `Top` = a CNC sign on that side of the board, with an arrow: the direction the panel follows |
| `RowHeightCSV` | `100` | Size of the text and rows of the CSV table, in percent (70 – 200) |
| `RowHeightCSVFolder` | `100` | Size of the tiles and their text in the label CSV column (3-column view), in percent (70 – 200) |
| `SheetReferenceCorner` | `Linksonder` | The corner the label positions are measured from; must match TsDssConverter and DSSClient |
| `SheetRotationInViewer` | `0` | Turns the sheet map to how the operator sees the sheet (0, 90, 180, 270 or negative) |
| `ShowLabelRotation` | `false` | `true` = the preview shows the label turned as it sits on the sheet |
| `PrintLabelWithRotation` | `false` | `true` = the print is turned the same way (square labels only) |
| `LabelDirection` | `CCW` | Which way a positive rotation turns: `CCW` or `CW` |

## Good to know

- The label size is not in the label files: it is set in the window (two fields in the title of the label panel).
- Barcodes are always printed as Code 128, whatever type the template names. QR codes are real and scannable.
- The paper size of the label printer is set in its driver (Windows settings); the program warns when it does not match.
  On the Zebra ZD220, switch dithering OFF in the driver.

## Open points

| From | Question | Status |
|---|---|---|
| Duivestein (Justus) | How Duivestein's PrintServer interprets some elements on the label (considering the XML template file). | **Open** |

## Technology

C# on .NET 10 with Windows Forms; [Scintilla.NET](https://github.com/desjarlais/Scintilla.NET) (`Scintilla5.NET`, MIT licence)
for the editor and [QRCoder](https://github.com/Shane32/QRCoder) (MIT licence) for the QR codes. 334 automated tests (xUnit).

## Credits

Developed by Daan Verhoost, together with my best friend Claude AI for [ROGIERS NV/SA](https://www.rogiers.be/).
