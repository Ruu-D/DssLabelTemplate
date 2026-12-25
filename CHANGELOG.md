# Changelog

## 2.1.0 — 2026-12-25 — the 3-column view (label-csv files as tiles)

- Delivery file: `dist\v2.1.0\DssLabelTemplate.exe`, 54,607,018 bytes, file version 2.1.0.0, SHA-256
  `7d68ea8e7ffbbdd17de3001fb7ea40e4a8cbaf90b421c949ec9617ecd5d215c3`. Built by `publish.cmd` after all 334 tests passed.
  This is the ELEVENTH build under this number (the same day, before anything was delivered or committed), with Daan's
  changes after his reviews of the earlier ones: the Magic parameters popup reworked, a new refresh sign and the CNC sign on the board (below). The
  first build (`2e56b4c0...`, started once with a scratch data folder in the 3-column view) is in
  `dist\_previous-builds\2026-12-25\v2.1.0\`; the second to ninth (`926861bc...`, `9871c78a...`, `2a3a5a02...`, `662437ef...`, `20f1ecbd...`, `62628ab2...`, `b24c5898...`, `0eee7afe...`, `02126082...`) were
  replaced.
- **The CNC sign on the board** (sixth build, Daan; his mockup "DssLabelTemplate CNC side in board view",
  https://claude.ai/artifact/73es1tQkvgjHPK3PVmzizU, solution A, with the arrows turned round and the arrow next to the
  sheet as short as above it): a new Magic parameter **`CncSideInBoardView`**, radio buttons "Do not show" (`None`,
  default) / CNC on the LEFT / RIGHT / at the TOP of the board view, under WEERGAVE after "Show the board by default".
  The board then draws our navy disc with a white CNC machine, "CNC" below it and an arrow from the machine TOWARDS the
  sheet (the direction the panel follows; it differs from machine to machine) on that side of the screen; the sheet gets
  a strip less room on that side. A hand-edited value is written back with its own name ("left" → "Left"), an unknown
  one is `None`. 8 new tests (where the sign sits on each side, one arrow length, the machine in the middle of its disc,
  the setting's values).
  Seventh build (Daan, after the sixth): the machine sits exactly in the middle of the disc (it was 2.5 / 48 of the disc
  too low and the head half a unit to the right; `SheetBoard.MachineParts`), and in **Dutch the board is now called
  "plaatweergave"** everywhere ("Plaatweergave standaard tonen", "CNC in de plaatweergave", "CNC LINKS van de
  plaatweergave", "… gespiegeld in de plaatweergave", the board button's tooltip "Plaatweergave tonen: …").
- Eighth build (Daan, after the seventh):
  - **The 3-column view starts at 20% / 40% / 40%** (label-csv column / editor / label), and the grey gap after the
    label-csv column is a **second drag line**, like the one between the editor and the label (`MainForm.FolderDivider`).
    Dragging it changes only the first column and the editor (the label keeps its width); a double-click puts the first
    column back at 20%; it is saved when the mouse button is released, as the window setting **`FolderColumnShare`** (the
    first column's part of the three panels, 0.2 by default, 0.1 – 0.6; an impossible hand edit is 0.2 again). The
    column is never narrower than 240 px at 100% and never so wide that the editor or the label get less than their
    minimum. Before, the first column was a fixed 330 px at 100%.
  - Ninth build: a fix for that drag line (Daan: "when changing from 2 to 3 column view, the drag bar is weird"). After
    switching from the 2- to the 3-column view the line was 1 px wide (no grey gap, almost nothing to grab): when it
    became visible the table first put it in its still-empty column, and its width was then read back from the line
    itself. The gap now has its own width (`FolderGap`, 14 at 100%) and the line is given it again. A test switches
    2 → 3 → 2 columns (it failed with the old code: 1 instead of 14).
  - Tenth build (Daan, after the ninth): **a new Magic parameter `RowHeightCSVFolder`**, a slider right under
    `RowHeightCSV` (the same kind: 100 % in the middle, steps of 10): the size of the tiles **and** their text in the
    label-csv column, from 70 % to 200 % (default 100; anything else in a hand edit is 100). Like `LabelCsvFolder` it is
    **only shown while 3 columns are chosen** (Daan); its value is saved either way. A tile is at most 255 px high (a
    Windows list), so at 200 % on a 200 % screen it is a few pixels smaller than asked; its three lines are centred.
    **`RowHeightCSV` now goes from 70 % to 200 %** (was 50 – 300, Daan): a hand-edited value outside it (e.g. 250) is
    100 % again when the program starts. 5 new tests.
  - Eleventh build (Daan, his mockup "DssLabelTemplate sheet border in board view",
    https://claude.ai/artifact/61xTp1kft2Com36NY1c4kE, solution B): **a navy border (`#0B2C6B`) just outside the
    sheet**, on the board AND on the small sheet map next to the label (`LabelPreview.DrawSheetMap`). Outside, like the
    ring around the shown label, so it never covers a label at the edge; the shadow lies below the border. Its
    thickness grows with the drawn sheet (Daan: "2px", "scale accordingly to the size"): 2 px at 100% for a sheet drawn
    900 px long (about the board in a full window; 3 px at 150%), thinner on a smaller sheet, never under 1 pixel; whole
    pixels without smoothing, so it is a sharp line (`LabelPreview.SheetBorderWidth`). 6 new tests.
  - **The sheet tile below the label shows the sheet name** (column `SHEET` of the label-csv, e.g. `Melamine_08#01`, the
    same name as in the file tile on the left) below "mm" (`LabelItem.SheetName`); nothing for a label-xml.
- **The Magic parameters popup reworked** (Daan, after the first and second build):
  - **Radio buttons instead of drop-downs** for `NumberOfColumns`, `SheetRotationInViewer`, `LabelDirection` and
    `SheetReferenceCorner` (still DSSClient's four Dutch names): the choices one under the other in the right column
    (`RadioChoices`, `FluentRadioButton`: a navy circle, a navy dot when chosen, the look of the check boxes; a long text
    wraps, it is never cut off). Tab goes to the chosen choice, the arrow keys move between the choices.
  - `LabelCsvFolder` is **only shown while "3" columns is chosen**; the rows below move up. The folder in the box is kept
    and saved either way.
  - `RowHeightCSV` is a **slider** instead of a number box: 100 % in the middle (with a small mark), 70 % at the left end,
    200 % at the right end (50 % and 300 % until the tenth build) (each half its own scale), steps of 10, the value written at its right; the part between 100 %
    and the value in navy; arrow keys ±10, Home / End to the ends, a double click back to 100 %. A value between two
    steps from a hand edit (155) is kept until the slider is moved.
  - The group titles (WEERGAVE / AFDRUKKEN / MACHINE …) are **1.5 times larger** (Daan).
  - The explanation of `NumberOfColumns` describes **both** choices, one line each (2: chosen at the top with Browse;
    3: the files of one folder as tiles on the left, with a search box, one click opens a file).
  - **A new row `PrinterName`**, first under AFDRUKKEN (Daan: "select the printer name to use"): a drop-down (not radio
    buttons: a PC can have many printers) with "Windows default printer" (= empty) and the installed printers; a printer
    in settings.json that is not installed is kept as "… (not installed)". It is the same setting the Windows print
    dialog already remembers, so it stays a setting of the WINDOW (the window wins for it): the popup's Save writes it
    the way the window does (`MainForm.SaveMagicParameters`), after the other values.
  - The white panel has **square corners** (Daan: the square scroll bar at its right edge looked wrong in a rounded panel;
    `RoundedWhitePanel` became `WhiteRowsPanel`).
- **A new refresh sign**, redrawn twice (Daan: the first one had a thinner line than the folder and an odd arrow; the
  second, with an open arrow head of two short lines, was "still not very nice"; he pointed at a classic flat "refresh
  arrow" icon on vectorstock, whose page could not be read, so it was drawn in that usual style, not copied): a thick
  circle that turns clockwise (↻), open at the top right, with a SOLID triangle arrow head at the top pointing into the
  gap. The circle's line is the folder's pen and the picture is as high as the folder's, so both signs get the same line
  thickness and size on the screen.
- Daan's idea (2026-12-25), from his mockup "DssLabelTemplate 3 columns" (claude.ai Design,
  https://claude.ai/artifact/Xa4mDfbuPpadgoNNuJwVXw): instead of Browse for every label-csv, a first column that shows the
  label folder like a card view in Windows Explorer; one click opens a file. Asked so the operator at the unload belt finds
  the right board quickly (each tile shows its sheet), also because "the last file printed by Duivestein" is usually a few
  boards ahead of the panel in his hands (the PrintServer idea was parked).
- Two new **Magic parameters**, at the top of DISPLAY (Daan: "under DISPLAY, where the 2 or 3 column mode can be done"):
  - `NumberOfColumns`: `2` (default, as before) or `3`. Anything else in settings.json is 2.
  - `LabelCsvFolder`: the folder of the label-csv files, default `Z:\Duivestein\Label` (TsDssConverter's label folder);
    a field with a folder button. An empty value is the default folder.
- **The 3-column view** (`CsvFolderColumn.cs`, logic in `CsvFolder.cs`): the label-csv line at the top (path box +
  Browse) is gone; a first column, 330 px at 100% (narrower, not under 240, in a small window), shows:
  - "Label-csv" and the number of files; the folder with a grey **folder button** (Windows' folder dialog) and a grey
    **refresh button**; typing a folder + Enter works too. **Another folder is saved in settings.json at once** (Daan:
    "Folder should always change permanently"), the same way as the Magic parameters (only that value changes).
  - a **search box** (Daan: yes, no setting): filters on file name, sheet or part ID; a barcode scanner can type into
    it; Enter opens the file when only one is left, Esc empties it. In the Tab order instead of the csv path box.
  - the **tiles**, newest first, grouped TODAY / YESTERDAY / OLDER, one per row (Daan: "fine for now"): a plain page
    sign with a folded corner (Daan: like Maestro's file list; the mockup's "CSV" badge looked busy), the file name in
    bold, "{SHEET} · {n} labels" and the date and time of the file. The open file's tile is light blue with navy text.
    One click opens the file (as Browse did: the table is shown). Next to a label-xml the tiles are pale and do nothing.
    A file that cannot be read (being written) says so; a folder that cannot be reached says so instead of tiles.
  - The folder is read on a background thread when the column is shown, every 10 s while it is shown, and with refresh;
    each file only once (a cache by date and size), so a folder with many old files stays quick.
- The CSV / board switch and the two other columns work as before.
- 309 tests (was 269): `CsvFolderTests` (reading, cache, file in use, search, groups, the two settings),
  `ThreeColumnViewTests` (layout in three languages and the smallest window, tiles, click, search + Enter, label-xml,
  unreachable folder, the folder saved in settings.json, Tab order, switching back to 2 columns), and the existing
  settings / Magic parameters tests for the two new settings; the radio buttons (in three languages, in the narrowest
  popup: no text cut off, a click is what Save takes), the folder row hidden with 2 columns, the slider (100 % in the
  middle, steps of 10, the keys), the printer drop-down, the two-line explanation of the number of columns.
- Rendered at a real 150% and 175% (Daan's two monitors at that moment), in English, Dutch and French, CSV and board
  mode, the smallest window, and the Magic parameters.
- `program-folder\README.md` explains the two settings and that the printer is in the Magic parameters now (a README
  already in `C:\DssLabelTemplate` is not replaced).

## 2.0.2 — 2026-12-25 — safer saving, quotes in the label-csv

- Delivery file: `dist\v2.0.2\DssLabelTemplate.exe`, 54,589,738 bytes, file version 2.0.2.0, SHA-256
  `2adaccda89fd1844604a74d74fe4b93eec1d87801474605700411f63635b8bca`. Built by `publish.cmd` after all 269 tests passed;
  started once with a scratch data folder.
- From a code review Daan asked for (2026-12-25):
  - **Quotes in a label-csv** (`LabelCsv.SplitLine`): a `"` now starts a quoted field only at the START of a field
    (spaces before it allowed). Inside a value it is an ordinary character. Before, a description such as `Deur 18" links`
    or `3/4"` opened a quoted section that swallowed the separators after it, so the rest of the line ended up in the
    wrong columns (wrong X / Y / text on the label). Properly quoted fields (`"a;b"`, `""` = one quote) work as before.
  - **Save checks first** (`MainForm.SaveFile`, Daan chose this "safer variant"): before anything is written the text is
    checked like the preview does (readable XML, outer node `DSSPrintJob`). If it is not a valid label file the user is
    asked "Dit is geen geldig labelbestand - toch opslaan?" with the reason; **No** (the default button) writes nothing
    and the text stays in the editor, unsaved.
  - **A `.bak` of the previous version**: before an existing file is overwritten it is copied to `{name}.bak` next to it
    (`label.xml.bak`, replaced at every save). If that copy fails, nothing is saved (the usual "could not be saved"
    message).
- 269 tests (2 for the quotes, 2 for saving; the old save test now answers the question and checks the `.bak`).

## 2.0.1 — 2026-11-22 — the Magic parameters

- Daan decided the customer must be able to change the hidden settings without editing `settings.json`, the same as in
  TsDssConverter 2.0.1. From his mockup (claude.ai Design "DssLabelTemplate Magic parameters",
  https://claude.ai/artifact/LrgzuUGFasuXu4aU3CoCJa); he chose to show all eight settings that are not in the window, and
  asked that the popup is at most 2/3 of the window's height, the rest scrolling inside the list.
- A **cog** right of the "?" in the top bar (`MagicParametersButton`, the same flat grey disc, `DiscGlyph.Cog`) opens the
  **Magic parameters** (new file `MagicParameters.cs`), in three groups: Weergave (`SheetRotationInViewer`,
  `ShowLabelRotation`, `ShowBoardByDefault`, `RowHeightCSV`), Afdrukken (`PrintLabelWithRotation`,
  `HideWindowsPrintDialog`), Machine (`LabelDirection`, `SheetReferenceCorner`). True/false settings are check boxes in the
  right column; each row shows its settings.json key in a small tag. Styling identical to TsDssConverter 2.0.1: the dark
  grey card with rounded corners, the white rounded panel, smaller Annuleren / Opslaan pills, the window behind it sharp
  under navy at 35%. Enter = Opslaan, Esc = Annuleren; the window's own buttons and shortcuts do nothing meanwhile.
- Opslaan changes ONLY those eight values in settings.json (`SettingsStore.SaveHandEditedSettings`: read again, change,
  write; a file with a mistake is not overwritten) and uses them at once.
- The hidden **Shift+click on the ROGIERS logo is removed** (a normal click still opens rogiers.be). settings.json can still
  be edited by hand; a change is used when the window is active again.
- `PillButton.Sign` (Printer / Tick / None) for Save and Cancel; `FluentCheckBox` restyled navy (it was not used yet);
  `TextBoxFrame` also takes a `NumericUpDown`. `program-folder\README.md` and the README explain the cog.
- Tests: 265 (was 244). Rendered at a real 150% in three languages; 125% not seen.
- Delivery file: `dist\v2.0.1\DssLabelTemplate.exe`, 54,589,508 bytes, file version 2.0.1.0, SHA-256
  `e268c2fedc424bfb3e585a1e875effb0720b185dc07afd426083f94f9c4d15d5`, built by `publish.cmd` after all 265 tests passed
  (run with `MSBUILDDISABLENODEREUSE=1`: a lingering MSBuild node made the restore hang). Started once with a scratch data
  folder and the 60x60 sample: it opened the file, wrote the data folder, and closed.

## Open points — 2026-11-22 (docs only, Daan, no new version)

- **Resolved:** scanning the printed QR code and barcode with the real scanner works (tested 2026-11-20).
- **Removed:** "the real label templates of the working system" is no longer an open point.
- **Still open:** the real label size and a printed label to compare the preview with (position point, rotation
  direction); still to test how Duivestein's PrintServer interprets some elements on the label.
- README *Open points* and CLAUDE.md §10 updated. No code change.

## README banner in the Maestro blues — 2026-11-21 (Daan, no new version)

- `media/header.png` (the README header) is now drawn on the vertical gradient of the bottom bar (`Theme.BarTop` →
  `Theme.BarBottom`) with white text, instead of navy on the brand blue. Same size, logo, fonts and places. Changed in
  `AppIcons.Banner` and written with `--write-icon media` (the icon files came out unchanged). The same change was made to
  TsDssConverter's README banner. The exe is not affected (the window has no banner since 2.0.0), so no new build.
- Test `TheBanner_HasTheLogoAndIsDrawnOnTheBlueOfTheBottomBar` (was `…OnTheBrandColour`). 244 tests.

## 2.0.0 — 2026-11-21 — FIRST CUSTOMER RELEASE in the "Maestro" skin (Daan)

- **Delivery:** `dist\v2.0.0\DssLabelTemplate.exe`, 54,576,664 bytes, file version 2.0.0.0, SHA-256
  `4dca209ffa05ba361e498722bf84b2cc01bb289c13208556be34d9da5638a806`. Built by `publish.cmd` after all 244 tests passed;
  started once with a scratch data folder (window opened, data folder written).
- 2.0.0 = 2.0.0-alpha (below) + the five rounds of Daan's changes listed here, + the French "Version de l'application"
  shortened to "Version app". The README pictures (`media/preview/MainUI-preview.png`, `Board-preview.png`) were
  rendered again: English, the samples HUPPY-PINCKAERS-60x60 + DAAN_ROGIERS-P2026.09_001, label 60 x 60, left column 60%,
  at 150% (the only monitor connected).

### The changes after 2.0.0-alpha (Daan's five rounds, 2026-11-21)

- **Fixed: squares around the round buttons and the print button** on the real screen (white / grey corners, a strange
  hover). They used BackColor = Transparent; now each one asks the bottom bar to paint its band into the button
  (`IPaintsBackgroundForChildren`, `ShapedButton.PaintParentBackground`). A rendered picture (DrawToBitmap) did not show
  the problem, so this must be checked on a real screen.
- **The "Table" and "Board" tabs are gone** (Daan: "since the buttons on the bar below work"); only "Template (xml)" is
  left in the left panel's title, with "Save template" right below it (both against the panel's right edge).
- **The signs of the mockup** on the round buttons and print (Daan: "better than mine"): "CSV" in bold, a drawn board
  (`DiscGlyph.Board`), a drawn printer (`MaestroDrawing.DrawPrinterIcon`). The pictures `CSV.png`, `Board.png`,
  `Print.png` are no longer used in the window.
- **The white fade in the round buttons is softer** (`Theme.DiscSoftLight`; the brighter spot only under the mouse).
- **The chosen csv or board button is 10% bigger** (`DiscButton.GrowWhenSelected`: the button is 66 x 66, the disc is
  drawn at 60 and fills the 66 when chosen, so nothing moves).
- **No Windows title bar** (Daan, like Maestro): the top bar has a clock (`ClockDisplay`, "HH:mm") and the minimise,
  maximise and close buttons (`WindowButton`, dark grey squares with a white sign). Dragging the top bar moves the window
  (also to another monitor, snapping to the edges), a double-click maximises it or back; a 4 px edge around the window
  resizes it; maximised it keeps the taskbar free (`NativeWindowMethods`). Close still asks about unsaved changes.
  Window 1180 x 820 at 100%, at least 960 x 640.
- **F11 = full screen**, like a browser (Daan): the window covers the whole monitor, the Windows taskbar included; F11
  again, or the maximise button, goes back (`ToggleFullScreen`; a maximised window whose maximised size is then the
  whole monitor, `NativeWindowMethods.LimitMaximizedToWorkingArea(wholeMonitor)`).
- The name in the title tab 2 pt bigger (body + 7 pt), the line below it bold.
- The ROGIERS logo and the "?" as high as the clock sign (18 px at 100%); the "?" flat and dark grey like the clock
  (`DiscButton.Flat`), its button 28 x 28 so it is still easy to hit.
- 242 tests (the window test now also checks F11 and the sizes of the logo and the "?").
- Third round (Daan): the clock's digits as high as the clock sign (`ClockDisplay.TimeFont`); the name and the line below
  it in the title tab start at the same left edge (`NoPadding`: Windows' extra room before a text grows with the font);
  the white title tab sticks to the top of the window (no grey above it: no resize edge at the top, the top corners
  still resize); the chosen csv / board button 20% bigger (was 10%; 72 x 72, the disc 60 at rest) with a short white
  line below it in the bar, like Maestro.
- The round disc behind the logo in the title tab and the app icon's square (exe, taskbar, title of a shortcut) in the
  blue of the bottom bar (Daan: "the same color blue as the bar below"; they were a brighter blue); the logo on the disc
  20% bigger. `media\app.ico`, `icon-256.png` and `icon-512.png` written again with `--write-icon` (`header.png` stayed
  the same).
- Fourth round (Daan): the csv table's title is "Gegevens = / Données = / Data =" followed by the csv's file name in
  bold (`TitleLabel.Emphasis`); the right panel's title is "Label" / "Étiquette" / "Label" (the same word in Dutch and
  English on purpose: an exception in `LocalizationTests`); the two "?" before the file lines became ONE "?" right after
  "Label files" (`FilesHowToPicture`); each file line got a "v" (`FoldButton`) that folds it up to its caption and path
  as one line of text, so the panels below get about 20 px per line; remembered in settings.json (`XmlFileLineFolded`,
  `CsvFileLineFolded`, window settings). 244 tests.
- Fifth round (Daan): the title of the csv table AND of the board is "Gegevens : / Données : / Data :" + the file name in
  bold + "  |  13 label(s)" (`TitleLabel.Suffix`, `Strings.LabelCount`; on the board of a label-xml: that xml's name);
  when the column is narrow the name ends in "…" and the count stays. The status line below the file lines is gone
  (its count is in that title, the preview shows what to do when nothing or broken xml is open), and so is the board's
  own title "Plaat met de labelposities". The csv table has lines between the columns too, a little darker
  (`Theme.TableLine`). 244 tests.

## 2.0.0-alpha — 2026-11-21 — the "Maestro" skin (Daan)

A test version with a new look; the functions are exactly those of 1.2.1.

- **Delivery:** `dist\v2.0.0-alpha\DssLabelTemplate.exe`, 54,567,694 bytes, file version 2.0.0.0 (product version
  2.0.0-alpha), SHA-256 `8298e3ce21df0ceef7ea6efbba2a647b0747ccbc6d72c220bfc499f950e2483b`. Built by `publish.cmd` after
  all 241 tests passed; started once with a scratch data folder (window opened, data folder written).
- **Why:** the customer works all day with the SCM machine software (Maestro) and likes its colours. Claude made a mockup
  (claude.ai artifact "DssLabelTemplate Maestro skin", a table view and a board view); Daan tweaked it and asked for this
  version: "the functions of the app remain exactly the same as version 1.2.1", the Shift+click on the ROGIERS logo kept,
  and a save button just below "Template (xml)" when the xml is edited.
- **The new window** (CLAUDE.md §5): a grey top bar with a white title tab (logo on a blue disc, name, subtitle), the
  language, the credit and version on two small lines, the ROGIERS logo (still Shift+click = settings.json) and a round
  navy "?"; a white panel "Label files" with flat grey path boxes and navy Browse buttons with a folder; two white panels:
  left three tabs (Template (xml) / Table / Board) with "Save template" just below "Template (xml)" after a change, right
  the preview on a grey work area with the sheet map LEFT of the label, and two tiles below it (Position: X, Y, label ID,
  rotation; Sheet: its size), which replace the info line below the label; at the bottom a blue bar with round buttons
  (csv table, board, ◀ counter ▶; the chosen one with a dark ring) and a grey print button "Print" with the printer.
- Font Verdana 8.5 pt (like Maestro). Window 1100 x 820 at 100% (was 940 x 780), at least 900 x 640. The banner is gone
  from the window (`AppIcons.Banner` stays for the README picture). The grey gap between the panels is the draggable
  divider (14 px). The selected table row is light blue with navy text (the mockup's white text would be too pale).
- A problem with the shown label (objects outside, a variable not in the csv) is a red line in a white box over the
  bottom of the work area; a message ("choose a file", an xml error) is in a white box too.
- The version in the window is now the full `<Version>` of the csproj, with "-alpha" (`AppInfo`).
- 241 tests (window tests rewritten for the new layout; new: the tiles, the map beside the label, the version text).
  Checked with the render program at 150% (the only monitor connected), in Dutch, French and English, in the table, board,
  edited-xml and label-xml views and in the narrowest window.

## 1.2.1 — 2026-11-19 — no code for an empty value (Daan)

- **Delivery:** `dist\v1.2.1\DssLabelTemplate.exe`, 54,561,815 bytes, file version 1.2.1.0, SHA-256
  `63e43200a1ae93fbad3c254e8c6f03dc2fc873ea2baccc05a705a702779ff5f0`. Built by `publish.cmd` after all 238 tests passed;
  started once with a scratch data folder (window opened, data folder written).
- **Bug fix:** a `QRCode` or `Barcode` whose value is empty after the csv is filled in (e.g. `$CAM3$` for a part without a
  third program, or `$CAM2$` when empty) printed an empty but valid code, and the operator tried to scan it. Such a code is
  now not drawn, in the preview nor on paper, and not reported as a problem (`LabelRenderer.DrawQrCode` / `DrawBarcode`).
  Without a csv the variable stays visible as text, so the template on its own still shows where the code goes.
- 238 tests (four new in `PrintingTests`: empty value → nothing drawn and no problem; without a csv → still drawn, both for
  QR code and barcode).

## 1.2.0 rebuild — 2026-11-08 — csv button below the left column (Daan)

Released under the same number on Daan's request.

- **Delivery:** `dist\v1.2.0\DssLabelTemplate.exe`, 54,561,753 bytes, file version 1.2.0.0, SHA-256
  `b9cdce71554da5484f5c82d5f4f453f62988b75ec6f54b611f0c3c5feb86bd91`. Built by `publish.cmd` after all 234 tests passed;
  started once with a scratch data folder (window opened, data folder written). The first 1.2.0 build (`d9c60786…`, below)
  is kept in `dist\_previous-builds\2026-11-08\v1.2.0\`.

- **The `Label-csv` text button above the left column became an icon button below it** (`CsvViewButton`, icon
  `media\CSV.png`), just left of the board button and as big (touch-sized, like the arrows). `Template (xml)` stays above
  the column and moved into the place of `Label-csv`, against the right edge.
- **The csv and board buttons are the switch:** the csv button shows the table (and closes the board); closing the board
  now shows the table when a label-csv is open, also when the template text was shown before (until now: back to what was
  shown before). Without a csv, closing the board shows the text. Exactly one of the three buttons looks pressed.
- The left column can be dragged narrower: its minimum is now 291 px at 100% (the logo + both buttons at their widest),
  was 398 (save + two view buttons). Tooltip of the csv button in three languages; the board tooltip says "back to the table".
- 234 tests (one new: the switch). Checked with the render program at 175% (table and board view); the README pictures
  were rendered again.

## 1.2.0 — 2026-11-08 — board view, touch-sized Browse, ShowBoardByDefault, RowHeightCSV (Daan)

- **Delivery (first build, replaced by the rebuild above):** 53,934,090 bytes, file version 1.2.0.0, SHA-256
  `d9c607865e485b9e7bc1b9c3abb027f7bceee76d099ec4855034612906304de2`, now in `dist\_previous-builds\2026-11-08\v1.2.0\`.
  Built by `publish.cmd` after all 233 tests passed.
  The exe was started once with a scratch data folder: window opened, data folder written (its README explains
  ShowBoardByDefault and RowHeightCSV). Known, not fixed: a csv column can cut a value of the same length as its longest
  one ("9…", see CLAUDE.md).

- **"View board" button** below the left column, against the vertical line, so just left of the label counter
  (`BoardButton`, icon `media\Board.png`, the same size as the arrows; first placed between the counter and the left arrow,
  moved the same day on Daan's request). A toggle: pressed (brand colour, like the chosen Template / Label-csv button) the LEFT column shows the
  board, the sheet seen from above with ONLY the label positions, as big as the column allows, on the same pale blue panel
  as the preview (`SheetBoard.cs`); pressed again it goes back to the text or table of before. The board is the small sheet
  map of the preview made big: the drawing code was made shared (`LabelPreview.DrawSheetMap`, `DrawPanel`), so it follows the
  same reference corner, sheet turn and label size, and the label of the preview is the one in the brand colour. Only when
  the shown label knows its sheet; the Template / Label-csv buttons close it.
- **While the board is shown the small sheet map below the label is left out** (`LabelPreview.ShowSheetMap`): the label in
  the preview gets that room and is shown bigger.
- **Tap a label on the board to show it** (touch screen): `SheetBoard` reacts on the finger going down; the same squares as
  drawn (`LabelPreview.LabelSquares` / `FindLabelAt`), a tap up to 16 px (at 100%) beside a small square still counts, of
  several the nearest wins. Hand cursor over the board.
- **The label counter ("3 / 12") is 1.5 x bigger** (bold, 13.5 pt instead of 9). The width rule of the buttons now also
  keeps room for the widest counter of the file (`CounterWidthNeeded`); in a very narrow preview with a long counter the
  buttons may get narrower than 72, down to 44.
- **`ShowBoardByDefault` in settings.json** (true / false, default false; only in the file): every newly opened file (also
  the ones opened again at the start) is shown on the board when its labels know their sheet. A hand-edited setting like
  the others (kept when the program saves, read again on Activated; used from the next opened file). Explained in
  `program-folder\README.md`.
- **Touch-sized Browse buttons** (Daan, "option A"): both Browse buttons 120 x 44 at 100% (`FileButtonSize`, were
  100 x 28) and the two path boxes just as high, so each file line stays in line; row 1 is about 32 px higher, taken from
  the editor and the preview. The now unused `ButtonSize` was removed.
- **`RowHeightCSV` in settings.json** (percent, default 100, from 50 to 300, anything else = 100; only in the file): the text
  AND the rows of the csv table, e.g. 150 = both 1.5 times as big, for reading at a distance. 100 = the size of before (text
  4 points bigger than the window's, rows 14 px higher than the text); the column titles and widths follow. A hand-edited
  setting: a change is used at once when the window is active again (`ResizeCsvTable`, in proportion to the font in use,
  so the screen scaling stays). Explained in `program-folder\README.md`.
- New tests: the board button's place and size, the counter size, the toggle with the hidden small map, tapping,
  ShowBoardByDefault in the window and in settings.json, the touch-sized Browse buttons, RowHeightCSV in the table (also
  while running) and in settings.json (13). 233 tests.

## 1.1.5 — 2026-11-08 (Daan)

- **Delivery:** `dist\v1.1.5\DssLabelTemplate.exe`, 53,216,407 bytes, file version 1.1.5.0, SHA-256
  `5d1ffc7f4a94d41500e6e6365f90a53ac5e3024d903b1a147038b00da65b3599`. Built by `publish.cmd` after all 220 tests passed;
  the exe itself was not started.
- **Banner 15% smaller:** 551 x 86 at 100% (was 648 x 101 = 1.2 x 540 x 84), the same as TsDssConverter 1.1.3. Proportions kept.
- **Shift+click on the ROGIERS logo opens `settings.json` in Notepad** (`MainForm.LogoClicked`); a normal click still opens
  rogiers.be. Hidden on purpose. A deleted file is written first with the settings in use.
- **Hand edits of `settings.json` are kept and used at once.** Every save reads the file again and takes the hand-edited
  settings from it (`SettingsStore.SaveKeepingHandEdits`, `AppSettings.CopyHandEditedSettingsFrom`); before, the next save
  (at the latest the window position when closing) wrote the values read at start back and threw the edit away. A file with a
  mistake, or one that cannot be opened right now, is not overwritten (that save is skipped, quietly). When the window becomes
  active again and the file's date changed (`OnActivated`), the hand-edited settings are read again and used
  (`UseHandEditedSettings`: sheet map, rotation, print button); a file with a mistake gives ONE message per change.
  `SettingsStore.Read` now says whether the file could be used (`SettingsReadResult`). `program-folder\README.md` explains it
  (an existing README in `C:\DssLabelTemplate` is not replaced: delete it to get the new one).
- New tests: settings saving / reading (5), using hand-edited settings in the window (1). 220 tests.

## 1.1.4 rebuild — 2026-10-27 (same version number, Daan)

- **Delivery:** `dist\v1.1.4\DssLabelTemplate.exe`, 53,214,092 bytes, file version 1.1.4.0, SHA-256
  `858ed3f2a94c86006ff783b9f1186a07f4227402151a5d770056b3f73f04f369`. Built by `publish.cmd` after all 214 tests passed;
  the exe itself was not started. Rebuilt under the SAME number twice on Daan's request, so three different exes say
  1.1.4: tell them apart by this checksum. Kept: the first 1.1.4 build (`58e7f644...`) in
  `dist\_previous-builds\2026-10-27\v1.1.4\`, the second (`37f8893b...`, with HideWindowsPrintDialog but without the
  draggable columns) in `dist\_previous-builds\2026-10-27-second\v1.1.4\`.
- **Tested by Daan on the Zebra ZD220 (2026-10-27): printing works perfectly with dithering OFF** in the printer driver
  (the first real test on the reprint printer; tested with the first 1.1.4 build).
- **Columns of the csv table can be dragged into another order** (the operator's question): the order is saved at once in
  `settings.json` as `CsvColumnOrder` and used for every label-csv that is opened; columns not in the list follow in file
  order; the label number column stays first (frozen). Only the view: the csv file is never changed. Explained in the
  packed README. 214 tests (was 211): a drag is saved, the saved order is applied (any case, unknown names skipped and
  kept), the setting saved / loaded / without blank names.
- **`HideWindowsPrintDialog`** in `settings.json` ONLY (default false): the print button (and Ctrl+P) prints the shown
  label at once, without the Windows print dialog, on `PrinterName` when it is installed, otherwise Windows' default
  printer, with the driver's own settings. The page check and the square-label question still come when needed. The
  print button's tooltip then reads "Print this label (Ctrl+P)" (three languages). Explained in the packed README.
- 211 tests (was 210): the setting off by default, saved and loaded; the print button's text with and without it.

## 1.1.4 — 2026-10-26 (Daan)

- **Delivery:** `dist\v1.1.4\DssLabelTemplate.exe`, 53,212,137 bytes, file version 1.1.4.0, SHA-256
  `58e7f644e4380c6adeb5b272ce5904b1138d6a553867e5a992174589de8d9963`. Built by `publish.cmd` after all 210 tests passed;
  the exe itself was not started.

- **The turned preview and the turned print follow the operator's view:** `ShowLabelRotation` and `PrintLabelWithRotation`
  now turn the label by its ROTATION **plus `SheetRotationInViewer`** (`LabelRenderer.QuarterTurnsAsTheOperatorSees`).
  Daan's logic: ROTATION is how the label sits on the sheet; the operator sees the sheet turned by SheetRotationInViewer
  (standing at the unloading table, facing the screen and the reprint printer) and must stick the printed label on without
  turning it. Example: ROTATION 0 with SheetRotationInViewer -90 prints a quarter turn clockwise. In 1.1.3 the viewer turn
  was not added. Packed README updated (an existing README in the program folder is still never replaced).
- **`LabelDirection`** in `settings.json` ONLY: `"CCW"` (default, the earlier assumption) or `"CW"`: which way a positive
  ROTATION turns the label (for the turned preview and print). `SheetRotationInViewer` stays counter-clockwise. ROTATION 0
  = the label upright on the sheet, its bottom towards the Y = 0 edge (confirmed by Daan with his sample and
  SheetRotationInViewer -90). Explained in the packed README.
- 210 tests (was 194): printed square labels for ROTATION + viewer combinations (0 / -90, 0 / 270, 90 / -90, 180 / 90,
  1 / 90), the same with LabelDirection CW (90, 270, 180, 0 / -90, 90 / -90), upright without the setting even with a
  turned sheet map; LabelDirection loaded (CW / cw / CCW / unknown / missing) and saved, its helper not written. Rendered
  at a real 150% with SheetRotationInViewer -90.

## 1.1.3 — 2026-10-26 (Daan)

- **Delivery:** `dist\v1.1.3\DssLabelTemplate.exe`, 53,211,033 bytes, file version 1.1.3.0, SHA-256
  `5b5cf2641134720e02d9edabdefe44de642ebff1b59337d6647c1959ee5e1fb1`. Built by `publish.cmd` after all 194 tests passed;
  the exe itself was not started.

- **Preview height 60 / 40:** with a sheet map, the map (with the gap above and the margin below it) gets 40 % of the
  preview's height, the label with its info and problem lines 60 % (was about 70 / 30; `SheetMapShare` 0.40,
  `LabelPreview.MapHeight`).
- **`ShowLabelRotation`** in `settings.json` ONLY (default false): the preview shows the label turned by its ROTATION from
  the csv, counter-clockwise, as it will sit on the sheet. Only the preview.
- **`PrintLabelWithRotation`** in `settings.json` ONLY (default false): the print is turned by the ROTATION,
  counter-clockwise, around the middle of the label. Only for a square label; for another size the window asks whether
  to print upright (three languages, `Strings.RotationNeedsSquareLabelQuestion`).
- Both explained in the packed README (`program-folder\README.md`). An existing README in the program folder is never
  replaced, so a PC that already has one does not get these two sections.
- Rendered at a real 150% (60 x 60 template, ROTATION 0 / 90 / 180 / 270). 194 tests (was 183): the 40 % map, the two
  settings (off by default, saved and loaded), a printed square label turned to the right quarter for 0 / 90 / 180 / 270 /
  360 / 1, upright without the setting, the square check.

## 1.1.2 rebuild — 2026-10-26 (same version number, Daan)

- **Delivery:** `dist\v1.1.2\DssLabelTemplate.exe`, 53,210,028 bytes, file version 1.1.2.0, SHA-256
  `41d6038814d5ef9b7074f2b38441c93ae33659ee264a17f089f1e424df747a8a`. Built by `publish.cmd` after all 183 tests passed;
  the exe itself was not started. Rebuilt under the SAME number on Daan's request, so different exes say 1.1.2: tell
  them apart by this checksum. The first 1.1.2 build (`4ea7e7fb...`) was copied to `dist\_previous-builds\2026-10-26\v1.1.2\`
  first (publish.cmd empties `dist\v1.1.2`). An intermediate rebuild of the same evening (`7c3f1718...`, without the
  README) was replaced.
- **README.md in the program folder (Daan):** his `C:\DssLabelTemplate\README.MD` (the hidden settings of settings.json:
  `PrinterName`, `SheetRotationInViewer`, `SheetReferenceCorner`) is packed into the exe (`program-folder\README.md` in
  the repository) and written next to settings.json at the start when no README is there; an existing one (any case of
  the name) is never touched. Packed as a CLEANED copy: the original was saved with escaped Markdown (`\#`, `\*\*`, `\-`)
  and an empty line after every line; the text itself is unchanged.

- **Zero-point dot on the sheet map:** a round navy dot with a thin white ring on the corner the label X / Y are measured
  from, the same look as TsDssConverter's corner schematic. Drawn last (a label in that corner does not hide it); it turns
  with `SheetRotationInViewer`.
- **The reference corner is a setting:** `SheetReferenceCorner` in `settings.json` ONLY (not in the window), DSSClient's
  own names `Linksonder` (default) / `Linksboven` / `Rechtsonder` / `Rechtsboven`; the English names (`TopRight`,
  `Top-right`, …, any case) are understood too and written back with DSSClient's name; anything else becomes
  `Linksonder`. It must be the same corner as TsDssConverter's zero-point drop-down (= DSSClient's "Oriëntatie"):
  TsDssConverter converts TopSolid's bottom-left positions to that corner, so before this the sheet map showed the labels
  mirrored for any corner other than Linksonder. The map converts every position back (`LabelPreview.ToBottomLeft`) and
  puts the dot on that corner. Rendered at a real 150% with a csv converted to Rechtsboven: the same map as Linksonder
  with the original csv, only the dot moved.
- 183 tests (was 165): every corner gives the same spot for the sample part (X 399 / Y 540 from the bottom left), the dot's
  corner, the setting saved / loaded / understood / repaired; the README written byte for byte, an existing one untouched.

## 1.1.2 — 2026-10-26 (after Daan's test of 1.1.1)

- **The sheet map can be turned:** a new setting `SheetRotationInViewer` in `settings.json` ONLY (not in the window,
  Daan's request): 0, 90, 180, 270 or -90, -180, -270 degrees, counter-clockwise (a negative value = clockwise). The
  label PC sits on a console that can be turned, so the operator may see the sheet on the machine from another side than
  along its length. Only the sheet map under the label turns (the sheet and all its labels); the label itself stays upright.
  Any other value (45, 360, …) becomes 0. Not in the file yet = 0, and the program writes it the next time it saves its
  settings (e.g. when it is closed).
- **More height for the editor / csv table and the preview** (Daan): the description of the two kinds of label files
  is no longer a text above the path boxes but the hover text of a "?" icon (`media\howto.png`) before each path
  caption; tapping or clicking the icon shows it too (touch screen). The text is cut into lines of at most 80
  characters and stays up 32 seconds. The divider line between the status line and the two columns is gone.
- **Big files open about 3 x faster** (Daan: the window froze for almost 6 seconds). The cause, measured: the csv table
  sized its columns by measuring every cell of every line when it was shown (about 1 s per 1000 lines). Now every column
  is sized once, from its title and its longest text. 1000 lines: 1.3 → 0.4 s; 5000 lines (1.4 MB): about 6 → 1.7 s.
- **A gray "loading" layer** while files of 200 KB or more are opened: see-through gray over the whole window (also the
  title bar) with a white box "Bezig met laden…" / "Chargement…" / "Loading…" and the wait cursor. Clicks and keys
  during that time are caught by the layer and ignored, instead of being carried out afterwards. Small files: no layer.
- **The buttons below the preview:** the counter `2 / 3` against the left edge of the preview, the arrows in the middle,
  the print button against its right edge; the counter in bold. The three buttons have the same width, wider than before: they grow with
  the preview column, from 72 up to 120 px at 100% (100 in the standard window); the height is unchanged.
- 165 tests (sheet-map geometry, the setting, the "?" icons and their text, big files, the gray layer, the button row).
  Rendered at 0°, 90° and -90° with Daan's sample (sheet 2850 x 2100), and the whole window at a real 150%.
- **Delivery:** `dist\v1.1.2\DssLabelTemplate.exe`, 53,208,020 bytes, file version 1.1.2.0, SHA-256
  `4ea7e7fb80a0628ea75e45dc787dd407c95ed4db93f6eb4dda37a667fc58f86c`. Built by `publish.cmd` after all 165 tests passed;
  it contains `media\Print.png` as it was in the working copy (changed by Daan). The exe itself was not started.

## 1.1.1 — 2026-10-25 (after Daan's test of 1.1.0)

- **The window's place is remembered:** position, size (stored at 100%, so it fits a monitor with another scaling) and
  maximised, in `settings.json` (`WindowLeft`, `WindowTop`, `WindowWidth`, `WindowHeight`, `WindowMaximized`). A place
  that is on no screen any more gives the standard window in the middle of the screen.
- **The column share is no longer lost:** in 1.1.0 a share chosen in a maximised window was squeezed to fit the standard
  window at the next start and that squeezed value was then saved (opening the last files saves the settings). Now only
  dragging changes the remembered share; a window that is too small uses a squeezed share without saving it, and the
  chosen share comes back as soon as there is room.
- **A label CSV is shown as its table first** (opening a pair or choosing a csv); closing the csv shows the text again.
- **The bold title "Labelbestanden" above the description is gone** (the description stays).
- 143 tests. The window place checked at a real 150%.
- **Delivery:** `dist\v1.1.1\DssLabelTemplate.exe`, 53,202,577 bytes, file version 1.1.1.0, SHA-256
  `840500501d6c80e9f98f27a4006a903742b52589634e2e137e0fb1372ba62905`. Started once with `--data` on an empty folder and
  closed normally: it wrote the examples and saved its window place in settings.json.

## 1.1.0 — 2026-10-25 (step 6: printing; waiting for Daan's check)

- **Print button** (Daan: a reprint station for damaged labels, a Zebra ZD220 via USB, direct thermal, peel-off, next to
  the unloading belt): right of the ▶ arrow, the same size as the arrows, with the printer icon `media\Print.png`
  (Daan's picture, built into the exe, `AppIcons.Print`). Also Ctrl+P. It opens the Windows print dialog with the printer
  of the last time (`settings.json` → `PrinterName`) and "current page" = the label in the preview; "pages" are the label
  numbers, so all labels or a range can be printed too. One label per page, 1 to 1 in mm from the top left corner of the
  paper, drawn by the same `LabelRenderer` as the preview (`LabelPrinter.cs`). The page size comes from the printer driver
  (set up for the label on the reprint PC); when it differs more than 1 mm from the label size of the window, the
  program asks before printing. The button is shown as soon as there is a label (also just one).
- **Real QR codes** with **QRCoder** (NuGet, MIT, approved by Daan; pinned to 1.6.0 because 1.8.1 was only 12 days old):
  in the preview and on paper (`QrCode.cs`, error correction M, no white border: the template places the code).
- **Printer dots:** on the printer, barcode bars and QR squares are a whole number of printer dots and start on a dot
  (a 203 dpi printer has 7.99 dots per mm), so the codes stay scannable. Barcodes are still always Code 128 B.
- **Banner:** "Visualize, edit and print label files for DUIVESTEIN" (was "Visualize and manually edit label files for a
  Duivestein system"); `media\header.png` written again.
- **The vertical line between the editor and the preview can be dragged** (Daan) to make one column wider; double-click =
  two equal halves again. Each column keeps at least 330 px (at 100%). The share is remembered (`EditorColumnShare` in
  `settings.json`, 0.1 – 0.9, default 0.5). The line is now a 41 px wide handle (`ColumnSplitter`) with the 1 px line in the
  middle, thicker and darker under the mouse.
- **After Daan's first test (same day):** the counter, the arrows and the print button moved BELOW the preview, centred,
  and are twice as big (72 x 56 at 100%, arrow signs and icon twice as big too); the editor and the vertical line run
  down to the bottom of that row. The label size moved from below the path boxes to their old place, right of the
  preview title; the status line now has the whole width.
- **After Daan's second test (same evening, touch screen in mind):** the `Sluiten` / Close button is gone (the window's X
  still asks about unsaved changes). The blue Save button moved above the editor, left of `Template (xml)`, renamed
  `Template opslaan` / `Enregistrer le modèle` / `Save template`, and is only shown while there are unsaved changes. The
  footer row is gone: the preview's bottom is in line with the editor's again, and the big counter / arrows / print row
  moved down into the freed place (centred below the preview, the ROGIERS logo at the left). The editor column now keeps
  at least the width of its three title buttons when the line is dragged.
- **After Daan's test with a real TsDssConverter label CSV:** X and Y below the label showed "?". Cause: the
  HUPPY-PINCKAERS templates used the column names of Duivestein's example (`$XPOS$`, `$YPOS$`, `$LENGTH$`, `$WIDTH$`),
  TsDssConverter's csv calls them `X`, `Y`, `SHEETLENGTH`, `SHEETWIDTH`. The two sample templates now use those names (and
  `$PANELLENGTH$` / `$PANELWIDTH$` for the dimensions, as in Daan's own copy); `DAAN_ROGIERS-P2026.09_001.csv`
  (TsDssConverter's expected output) is added as their example data. The preview now names, in red below the label,
  every variable of the template that is not a column of the csv (`LabelItem.MissingVariables`), instead of a silent "?".
  Daan's own copy in `C:\DssLabelTemplate\labels` is not touched (he edits it).
- **CSV table for a touch screen:** font 4 points bigger (13 pt), rows 14 px (at 100%) higher than their text.
- 138 tests. Rendered at a real 150% in Dutch and French (the only scaling of Daan's monitors at that moment).
- **Delivery (customer test version):** `dist\v1.1.0\DssLabelTemplate.exe`, 53,201,994 bytes, file version 1.1.0.0, SHA-256
  `ce52bf29e37890e8d491044b0e59488b5506f3129229932d01d995c79660760e`. Started once with `--data` on an empty folder: it
  kept running and wrote settings.json, `labels\` (4 xml) and `CSV examples\` (2 csv). Not yet tried on the Zebra ZD220.

## 1.0.0 — 2026-10-25 (first release)

- Version 0.5.0, checked by Daan, with a grey editor background `#E8E8E8` (`Theme.XmlBackground`; `#A0A0A0` was too dark to read the tags, a test checks the contrast now).
- The user-guide icon opens this tool's own GitHub page, https://github.com/Ruu-D/DssLabelTemplate/ (was TsDssConverter's).
- README: the banner of the window at the top (`media\header.png`, written by `--write-icon media` from the same code as
  the window) and Daan's screenshot `media\Main-UI.png`.
- Pushed to GitHub by Daan.
- Delivery (rebuilt with the GitHub link, on Daan's request under the same number): `dist\v1.0.0\DssLabelTemplate.exe`,
  53,119,368 bytes, file version 1.0.0.0, SHA-256 `766202f7c658e9baac88984d0dd9ac8ce22da91331331542e1a04d18bbd1dc4b`.
  The build before it (`5df2ec24…`) still opened TsDssConverter's page. (The very first publish under 1.0.0 still had
  version 0.5.0.0 inside: the PC clock had gone back, so the old generated version file in `obj\` looked newer than the
  csproj. Clean `obj\` + `bin\` builds fixed it.)

## 0.5.0 — 2026-10-25 (step 5)

- The source code moved to `C:\Dev\DssLabelTemplate` (Daan).
- **Program folder `C:\DssLabelTemplate`** (Daan): `settings.json` is there (was `%APPDATA%\DssLabelTemplate`) and is
  written at the first start, with two example folders: `labels\` (the xml files of `samples\pdf-manual`) and
  `CSV examples\` (its csv). The examples are built into the exe and written only when their folder does not exist yet
  (`AppDataFolder.cs`). `--data <folder>` still points everything elsewhere.
- **Tab order** (Daan): Tab only goes through template path → csv path → label length → label width; entering a field
  (Tab or click) selects all its text, so typing replaces it.
- **Two separate file lines** (Daan: no more second dialog asking for the other file): `Template of label-xml:` and
  `Label-csv:`, each with its own Browse. The csv can be chosen before or after the template; another template keeps the
  csv; a label-xml closes it and greys out the csv line; an empty csv box + Enter = the template without data. The Browse
  dialogs start in the example folders. Section title `Labelbestanden`, description and status texts adapted.
- **Editor background grey** (Daan): `Theme.XmlBackground` (first `#F3F3F3`), also inside the rounded frame.
- 117 tests.
- First delivery build (before the grey background): `dist\v0.5.0\DssLabelTemplate.exe`, 53,119,197 bytes, SHA-256
  `4fd129236462fbed57f404a2eb44cba69f06e84790bc02a57292926f54413da6`. Started once with `--data` on an empty folder: it
  wrote settings.json, `labels\` (4 xml) and `CSV examples\` (1 csv).

## 0.4.0 — 2026-10-25 (step 4)

- **XML editor with colours** (Daan): the plain text box is replaced by Scintilla (NuGet `Scintilla5.NET` 7.1.1, MIT, the
  editor of Notepad++), approved by Daan. Tags, attribute names, values and comments in palette colours, line numbers,
  a brand-blue box around every `$VARIABLE$`; opening a file cannot be undone with Ctrl+Z (`XmlEditor.cs`).
- The exe stays ONE file: the two native Scintilla DLLs are built into it and written once to
  `%LOCALAPPDATA%\DssLabelTemplate\scintilla\<hash>\` at start (`ScintillaFiles.cs`); the loose copies of the package are kept
  out of the publish folder. Checked by starting the published exe.
- **View of the loaded csv** (Daan): with a label-csv, two buttons above the left column, `Template (xml)` / `Label-csv`,
  switch between the editor and a read-only table of the csv (`#` + its columns). The table and the arrows follow each
  other: the arrows select the label's row, clicking a row shows that label.
- The column titles next to buttons are always one line ("…" when too long): the French csv title wrapped at first.
- `RoundedFrame` (shared by `TextBoxFrame` and the new `ContentFrame`); `Theme.Xml*` colours and `StyleToggleButton`.
- 101 tests.
- Delivery: `dist\v0.4.0\DssLabelTemplate.exe`, 53,115,797 bytes, SHA-256
  `d086c1fd1a8fb151b476b81eb81388e0aee6dd702415eeebd81cbb3cb09f5ac8`.

## 0.3.0 — 2026-10-24 (step 3)

- **Label size fields** (Daan): `Labelformaat (mm): [100] × [100]` on the status line, against the right edge in line with
  Browse. Length = horizontal (X), width = vertical (Y), 1 – 1000 mm, dot or comma; saved in settings.json
  (`LabelLength`, `LabelWidth`, default 100 × 100; an impossible value in the file is back to 100). An invalid entry turns
  red and the last valid size stays.
- The preview draws the paper at that size (before: 100 × 100, growing with the objects). Objects that stick out are still
  drawn on the pale blue around it, and a red line says how many objects are (partly) outside the label.
- 85 tests.
- Delivery: `dist\v0.3.0\DssLabelTemplate.exe`, 51,795,676 bytes, SHA-256
  `4483732c8db1a30a0528775c770b61f0d7fd3a3c4e2b36e5ca8614e85a34f4ff`.

## 0.2.0 — 2026-10-24 (step 2)

Daan's 6 requests after checking 0.1.0, based on Duivestein's "DSS Software Interface v1.7" (2024-11-08):
- **Own logo** (Claude's design): a white label with a QR-code-like pattern and a peeled corner, drawn in code
  (`AppLogo.cs`). It replaces TsDssConverter's icon in the banner and in `media\app.ico` (16 – 256 px, written with
  `--write-icon media`; also `icon-256.png`, `icon-512.png`). `header@2x.png` and `app-icon.svg` of TsDssConverter removed.
- **Banner subtitle**: "Visualize and manually edit label files for a Duivestein system".
- **The examples of the PDF as test data** in `samples/pdf-manual/`: label-csv + template (p. 26, the template's typo
  `Width="$WIDTH$""` corrected) and the label-xml (p. 27).
- **Only label files can be opened**: Browse offers `*.csv` (label-csv; then the template is asked) and `*.xml` (label-xml,
  or a template; then its label-csv is asked, Cancel = without data). The same for a typed path and the command line.
  The last xml + csv are opened again at start (`LastCsvFile` in settings.json).
- **Description of the two kinds** below "Labeltemplate (bestand)", and a status line below the path box.
- **Arrows** ◀ ▶ with "2 / 3" next to "Voorbeeld van het label", against the right edge of the preview, when there is more
  than one label (a label-xml of a sheet, or a template with a csv of several lines — the merged labels have several IDs too).
- The preview draws the labels: Text, Line, Rectangle, Image (placeholder when the picture is not on this PC), Barcode
  (drawn as Code 128 B), QRCode (a QR-looking pattern), Arrow (8 directions, 8 fills), with an info line (ID, X, Y,
  rotation, sheet size), a red line for objects that cannot be drawn (with their line number) and a small sheet map.
  Assumptions where the manual is silent: see CLAUDE.md §7 (label 100 x 100 mm, counter-clockwise rotation, …).
- Disabled look for `RoundedButton`. 74 tests.
- Delivery: `dist\v0.2.0\DssLabelTemplate.exe`, 51,793,947 bytes, SHA-256
  `c1c8a937165f1b7b8539196135ac387862cf35278f0360dd306ce2b669c4e5b5`.

## 0.1.0 — 2026-10-24 (step 1)

- New project, started from the look of TsDssConverter 1.1.0's settings window (banner, top row with language, credit,
  version and user-guide icon, footer with logo, `Theme`, `FluentControls`, 940 x 780 window). The conversion, tray and CLI
  code of TsDssConverter were not taken over.
- Row 1: template file (path box, Enter opens, Browse). Row 2: text editor (Consolas, no word wrap) and a preview panel
  (placeholder until the template format is known).
- Open / Save (Ctrl+O / Ctrl+S) with the encoding and line endings of the file kept; unsaved-changes question; `*` in the
  title; the last file is opened again at start.
- Banner drawn in code with the name `DssLabelTemplate` (the picture of TsDssConverter has its name in it).
- Settings (`Language`, `LastFile`) in `%APPDATA%\DssLabelTemplate\settings.json`.
- `publish.cmd`: one self-contained `DssLabelTemplate.exe`. 30 tests.
