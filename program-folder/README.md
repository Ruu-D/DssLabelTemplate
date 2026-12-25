# Usage

The main application, **DssLabelTemplate.exe**, can be used to:

- Edit label templates
- Visualize labels
- Print labels

# Remarks - Settings

There are several advanced parameters in the **settings.json** file:

- Since version 2.0.1 the **cog** at the top right of the window (right of the round "?") opens them in the **Magic parameters**: change them there and press Save. Only those values are changed in settings.json, and they are used at once. Since version 2.1.0 the printer (`PrinterName`) can be chosen there too.
- The file can still be edited by hand in Notepad: save it, then click back into the DssLabelTemplate window: the new values are used at once, no restart needed.
- The program never overwrites your changes when it saves its own settings (window position, language, ...).
- If the file contains a mistake, a message tells you so: the previous settings stay in use and the file is not overwritten until it is fixed.

### NumberOfColumns

```json
"NumberOfColumns": 3
```

`2` (default): the label CSV is chosen at the top of the window, with its path box and the Browse button.
`3`: the window gets a first column with all label CSV files of `LabelCsvFolder` as tiles, newest first, grouped by Today / Yesterday / Older. One click on a tile opens that file. The search box above the tiles finds a file by its name, its sheet or a part ID (a barcode scanner can type into it; Enter opens the file when only one is left). The label CSV line at the top is then not shown. Any other value counts as 2.

### LabelCsvFolder

```json
"LabelCsvFolder": "Z:\\Duivestein\\Label"
```

The folder whose label CSV files the 3-column view shows: the same folder as TsDssConverter's label folder, where it writes them (default `Z:\Duivestein\Label`). In JSON every `\` is written twice. The folder button of that column changes it too, and saves it here at once.

### PrinterName

```json
"PrinterName": "CutePDF Writer"
```

Can be used to force a specific printer.

- If a printer name is specified, that printer will always be used.
- If left blank (`""`), the default Windows printer will be used.
- In the Magic parameters (under PRINTING) it is a list of the installed printers, with "Windows default printer" (blank) at the top.

### HideWindowsPrintDialog

```json
"HideWindowsPrintDialog": true
```

If `true`, the print button (and Ctrl+P) skips the Windows print dialog: the label shown in the preview is printed at once, with the printer driver's own settings. If `false` (default), the Windows print dialog opens first (to choose a printer, or print several labels).

- The printer is `PrinterName` if it is filled in and installed, otherwise the default Windows printer.
- Note: every print WITH the dialog stores the chosen printer in `PrinterName`. To print without the dialog on the default Windows printer, empty it: `"PrinterName": ""`.

### ShowBoardByDefault

```json
"ShowBoardByDefault": true
```

If `true`, every file that is opened (also the files opened again when the program starts) is shown on the **board**: the left column shows the whole sheet with all label positions, as after pressing the board button. If `false` (default), a label CSV is shown as its table first. Only for labels that have a sheet size; the board button still switches the board off.

### CncSideInBoardView

```json
"CncSideInBoardView": "Left"
```

Draws a **CNC sign** (a navy disc with the machine, "CNC" below it) next to the sheet on the board, with an arrow towards the sheet: the direction the panel follows. `"Left"`, `"Right"` or `"Top"` is the side of the board view (of the screen, also when the sheet is turned with `SheetRotationInViewer`). `"None"` (default) shows no sign. Choose the side that matches this machine; it is also set with the radio buttons in the Magic parameters.

### RowHeightCSV

```json
"RowHeightCSV": 150
```

How big the rows **and** the text of the label CSV table are, in percent: `100` (default) is the standard size, `150` makes both 1.5 times as big (easier to read at a distance), `70` smaller. From 70 to 200; any other value counts as 100. A change is used as soon as you click back into the window. It is also set with a slider in the Magic parameters.

### RowHeightCSVFolder

```json
"RowHeightCSVFolder": 150
```

The same for the **tiles of the label CSV column** (the first column of the 3-column view): how big the tiles and their text are, in percent. `100` (default) is the standard size. From 70 to 200; any other value counts as 100. Set with the slider under the CSV table's slider in the Magic parameters, which only shows it while 3 columns are chosen.

### CsvColumnOrder

```json
"CsvColumnOrder": [ "ID", "DESCRIPTION", "PANELLENGTH" ]
```

The order of the columns in the label CSV table. You do not need to type it: drag a column title to another place in the table and the program saves the order here by itself. It is used again for every label CSV that is opened. Columns that are not in the list follow in the order of the file. The label number column always stays first. The CSV file itself is never changed. Empty (`[]`) = the order of the file.

### SheetRotationInViewer

```json
"SheetRotationInViewer": -90
```

Used to adjust the operator's view of the CNC-machined sheet.

This can be useful when the computer display is rotated and the displayed sheet orientation differs from the actual printer orientation.

### SheetReferenceCorner

```json
"SheetReferenceCorner": "BottomLeft"
```

Accepted values:

| English | Dutch |
|----------|----------|
| `BottomLeft` | `Linksonder` |
| `TopLeft` | `Linksboven` |
| `BottomRight` | `Rechtsonder` |
| `TopRight` | `Rechtsboven` |

> **Important:** This parameter must match the sheet reference corner configured in the DUIVESTEIN automatic printer system.

### ShowLabelRotation

```json
"ShowLabelRotation": true
```

Only for the preview: if `true`, the label preview is turned by the rotation value from the CSV (in the direction of `LabelDirection`) plus `SheetRotationInViewer`, as the label sits on the sheet map (= as the operator sees it). If `false` (default), the label is shown upright.

### PrintLabelWithRotation

```json
"PrintLabelWithRotation": true
```

If `true`, the print is turned by the rotation value from the CSV (in the direction of `LabelDirection`) plus `SheetRotationInViewer`, around the middle of the label. The operator then takes the label off the printer and places it onto the sheet without turning it. Example: rotation 0 in the CSV with `"SheetRotationInViewer": -90` prints the label a quarter turn clockwise. If `false` (default), the label is printed upright.

This assumes the printer is placed so that the operator reads a normal (unturned) label upright, looking the same way as at the screen.

> **Important:** This only works if the label length and width are the same value (a square label). For any other label size, the program asks whether to print the label upright instead.

### LabelDirection

```json
"LabelDirection": "CCW"
```

Which way a positive rotation value from the CSV turns the label on the sheet: `CCW` (counter-clockwise, default) or `CW` (clockwise). Used by `ShowLabelRotation` and `PrintLabelWithRotation`.

A label with rotation 0 sits upright on the sheet: the bottom of the label points to the Y = 0 edge of the sheet. Check the direction on the machine with a label at rotation 90 or 270. `SheetRotationInViewer` itself always turns counter-clockwise.
