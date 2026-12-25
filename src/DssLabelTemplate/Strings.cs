namespace DssLabelTemplate;

/// <summary>
/// ALL texts of the user interface, in Dutch, French and English, in one place so they are easy to change.
/// The three versions of a text always sit next to each other: nl, fr, en. The language is chosen by
/// <see cref="Localizer"/>. Never write a text that the user can see anywhere else.
/// </summary>
internal static class Strings
{
    private static string T(string dutch, string french, string english) => Localizer.T(dutch, french, english);

    // ---- Names that are the same in every language ----
    public const string AppName = "DssLabelTemplate";
    public const string DeveloperCredit = "Dev.: Daan Verhoost";
    public const string CompanyName = "ROGIERS NV/SA";
    public const string CompanyUrl = "https://www.rogiers.be/";
    public const string UserGuideUrl = "https://github.com/Ruu-D/DssLabelTemplate/"; // opened by the user-guide icon: the GitHub page of this tool

    /// <summary>
    /// The line below the program name in the title tab at the top left (and in the README banner). English in every
    /// language, like the banner of TsDssConverter.
    /// </summary>
    public const string BannerSubtitle = "Visualize, edit and print label files for DUIVESTEIN";

    /// <summary>The tiles below the preview (2.0.0): the same in every language (letters and signs only).</summary>
    public const string PositionFormat = "X: {0}  |  Y: {1}"; // "X: 410  |  Y: 1787"
    public const string SheetSizeFormat = "{0} × {1}";       // "2850 × 2100"
    public const string Millimetres = "mm";
    public const string NoValue = "–";                       // a tile without a value (nothing open, no sheet)

    /// <summary>At the top right of the window, after the credit, e.g. "App version: 0.1.0".</summary>
    public static string AppVersion(string version) => T(
        $"App-versie: {version}",
        $"Version app : {version}", // shorter (Daan, 2026-11-21)
        $"App version: {version}");

    /// <summary>The tooltip of the user-guide icon right after the app version.</summary>
    public static string UserGuideTooltip => T(
        "Gebruikershandleiding (opent de website)",
        "Guide d'utilisation (ouvre le site web)",
        "User guide (opens the website)");

    // ---- Language box: its title has all three languages, so it can be found in any language ----
    public const string LanguageTitle = "Taal / Langue / Language";
    public const string LanguageDutch = "Dutch - Nederlands";
    public const string LanguageFrench = "French - Français";
    public const string LanguageEnglish = "English - Engels";

    // ---- Row 1: the two files ----
    /// <summary>The title of the white panel with the two file lines (2.0.0).</summary>
    public static string FilesCaption => T("Labelbestanden", "Fichiers d'étiquettes", "Label files");

    /// <summary>The hover text of the "?" icons before the path boxes: the two kinds of label files of Duivestein (DSS Software Interface, "Label"). Cut into tooltip lines by MainForm.WrapForToolTip.</summary>
    public static string FileDescription => T(
        "Labeltemplate + label-csv: het template (xml) beschrijft de opmaak van één label, met variabelen zoals $LENGTH$; de " +
        "label-csv bevat per label één regel met de plaats op de plaat en de gegevens die bij het afdrukken worden ingevuld.\n" +
        "Label-xml: één bestand per plaat met opmaak én gegevens van alle labels samen (één <PrintLabel> per label): geen csv nodig.",
        "Modèle + CSV d'étiquettes : le modèle (xml) décrit la mise en page d'une étiquette, avec des variables comme $LENGTH$ ; " +
        "le csv contient une ligne par étiquette avec la position sur le panneau et les données remplies à l'impression.\n" +
        "XML d'étiquettes : un fichier par panneau avec la mise en page et les données de toutes les étiquettes (un <PrintLabel> par étiquette) : pas de csv.",
        "Label template + label CSV: the template (XML) describes the layout of one label, with variables like $LENGTH$; the " +
        "label CSV has one line per label with its place on the sheet and the data that is filled in when printing.\n" +
        "Label XML: one file per sheet with the layout and the data of all its labels together (one <PrintLabel> per label): no CSV needed.");

    /// <summary>In front of the two path boxes.</summary>
    public static string XmlFileCaption => T("Template of label-xml:", "Modèle ou XML d'étiquettes :", "Template or label XML:");
    public static string CsvFileCaption => T("Label-csv:", "CSV d'étiquettes :", "Label CSV:");

    /// <summary>The grey text in the empty csv box: when a csv is useful, and when it is not.</summary>
    public static string CsvPlaceholder => T(
        "Bij een template: de gegevens, één regel per label",
        "Avec un modèle : les données, une ligne par étiquette",
        "With a template: the data, one line per label");

    public static string CsvNotNeededPlaceholder => T(
        "Niet nodig: de label-xml bevat de gegevens al",
        "Inutile : le XML d'étiquettes contient déjà les données",
        "Not needed: the label XML already holds the data");

    public static string Browse => T("Bladeren…", "Parcourir…", "Browse…");

    /// <summary>The "v" before each file line (Daan, 2026-11-21): fold the line up (only its caption and file name), or open it.</summary>
    public static string FoldFileLine => T(
        "Regel inklappen (meer plaats voor de tabel en het label)",
        "Replier la ligne (plus de place pour le tableau et l'étiquette)",
        "Fold the line up (more room for the table and the label)");

    public static string UnfoldFileLine => T("Regel openklappen", "Déplier la ligne", "Unfold the line");

    /// <summary>The file type of the upper Browse button and of saving a new text ("text|pattern", an OpenFileDialog filter).</summary>
    public static string XmlFileFilter => T(
        "Labeltemplate of label-xml (*.xml)|*.xml",
        "Modèle ou XML d'étiquettes (*.xml)|*.xml",
        "Label template or label XML (*.xml)|*.xml");

    public static string CsvFilter => T("Label-csv (*.csv)|*.csv", "CSV d'étiquettes (*.csv)|*.csv", "Label CSV (*.csv)|*.csv");

    // ---- The label-csv folder: the first column of the 3-column view (2.1.0, Daan 2026-12-25) ----
    public static string CsvFolderTitle => T("Label-csv", "CSV d'étiquettes", "Label CSV");

    /// <summary>Right of the title: how many label-csv files the folder holds.</summary>
    public static string FileCount(int files) => files == 1
        ? T("1 bestand", "1 fichier", "1 file")
        : T($"{files} bestanden", $"{files} fichiers", $"{files} files");

    public static string ChooseCsvFolderTooltip => T(
        "Andere map kiezen (wordt meteen bewaard)",
        "Choisir un autre dossier (enregistré tout de suite)",
        "Choose another folder (saved at once)");

    /// <summary>The title of the Windows folder dialog of that button.</summary>
    public static string ChooseCsvFolderDescription => T(
        "Kies de map met de label-csv-bestanden (de labelmap van TsDssConverter)",
        "Choisissez le dossier des fichiers CSV d'étiquettes (le dossier d'étiquettes de TsDssConverter)",
        "Choose the folder of the label CSV files (TsDssConverter's label folder)");

    public static string RefreshCsvFolderTooltip => T("Lijst vernieuwen", "Actualiser la liste", "Refresh the list");

    /// <summary>The grey text in the empty search box (a barcode scanner can type in it too).</summary>
    public static string SearchPlaceholder => T(
        "Zoek bestand, plaat of onderdeel-ID",
        "Chercher fichier, panneau ou ID de pièce",
        "Search file, sheet or part ID");

    // The groups of the tiles, newest first.
    public static string GroupToday => T("VANDAAG", "AUJOURD'HUI", "TODAY");
    public static string GroupYesterday => T("GISTEREN", "HIER", "YESTERDAY");
    public static string GroupOlder => T("OUDER", "PLUS ANCIEN", "OLDER");

    /// <summary>The second line of a tile: the sheet of the file and its number of labels ("MELA_BLANC_18#01 · 13 label(s)").</summary>
    public static string TileSheetAndLabels(string sheet, int labels) => sheet == ""
        ? LabelCount(labels)
        : T($"{sheet} · {labels} label(s)", $"{sheet} · {labels} étiquette(s)", $"{sheet} · {labels} labels");

    /// <summary>The second line of a tile whose file could not be read (in use, not a label-csv).</summary>
    public static string TileUnreadable => T("Kan niet gelezen worden", "Illisible", "Cannot be read");

    public static string CsvFolderReading => T("Bezig met lezen…", "Lecture en cours…", "Reading…");

    public static string CsvFolderNotReachable(string folder) => T(
        $"De map is niet bereikbaar:\n{folder}",
        $"Le dossier est inaccessible :\n{folder}",
        $"The folder cannot be reached:\n{folder}");

    public static string CsvFolderEmpty => T(
        "Geen label-csv-bestanden in deze map.",
        "Aucun fichier CSV d'étiquettes dans ce dossier.",
        "No label CSV files in this folder.");

    public static string CsvFolderNothingFound(string search) => T(
        $"Niets gevonden voor \"{search}\".",
        $"Rien trouvé pour « {search} ».",
        $"Nothing found for \"{search}\".");

    // ---- The label size, in the title of the right panel ----
    public static string LabelSizeCaption => T("Labelformaat (mm):", "Format d'étiquette (mm) :", "Label size (mm):");
    public const string LabelSizeTimes = "×";

    public static string LabelLengthTooltip => T(
        "Lengte van het label: horizontaal, langs X (1 – 1000 mm)",
        "Longueur de l'étiquette : horizontale, le long de X (1 – 1000 mm)",
        "Length of the label: horizontal, along X (1 – 1000 mm)");

    public static string LabelWidthTooltip => T(
        "Breedte van het label: verticaal, langs Y (1 – 1000 mm)",
        "Largeur de l'étiquette : verticale, le long de Y (1 – 1000 mm)",
        "Width of the label: vertical, along Y (1 – 1000 mm)");

    // ---- Row 2: the two columns ----
    public static string EditorCaption => T("Tekst van het template", "Texte du modèle", "Template text");
    /// <summary>
    /// The title of the csv table AND of the board, followed by the file name in bold and the number of labels (Daan,
    /// 2026-11-21): "Gegevens : X.csv | 13 label(s)". (It replaces the status line below the files and the board's own title.)
    /// </summary>
    public static string CsvCaption => T("Gegevens :", "Données :", "Data :");

    /// <summary>After the file name in that title: "13 label(s)". The same in Dutch and English on purpose.</summary>
    public static string LabelCount(int labels) => T($"{labels} label(s)", $"{labels} étiquette(s)", $"{labels} label(s)");

    /// <summary>
    /// The tab in the title of the left panel (2.0.0): the template text (only with a label-csv). The csv table and the
    /// board are chosen with the round buttons of the bottom bar; the csv button shows "CSV" and has the tooltip below.
    /// </summary>
    public static string XmlViewButton => T("Template (xml)", "Modèle (xml)", "Template (XML)");
    public const string CsvSign = "CSV";
    public static string CsvViewTooltip => T(
        "Label-csv: de gegevens als tabel in de linkerkolom",
        "CSV d'étiquettes : les données en tableau dans la colonne de gauche",
        "Label CSV: the data as a table in the left column");

    /// <summary>The first column of the csv table: the number of the label, as in "2 / 3" above the preview.</summary>
    public const string CsvNumberColumn = "#";
    /// <summary>The title of the right panel: simply the word for "label" (Daan, 2026-11-21; was "Label preview").</summary>
    public static string PreviewCaption => T("Label", "Étiquette", "Label");
    public static string PreviousLabel => T("Vorig label", "Étiquette précédente", "Previous label");
    public static string NextLabel => T("Volgend label", "Étiquette suivante", "Next label");

    /// <summary>The board view in the left column (the round board button): its tooltip. Its title is <see cref="CsvCaption"/>.</summary>
    public static string BoardTooltip => T(
        "Plaatweergave tonen: alle labelposities in de linkerkolom (nog eens klikken: terug naar de tabel)",
        "Afficher le panneau : toutes les positions des étiquettes dans la colonne de gauche (cliquer à nouveau : retour au tableau)",
        "View board: all label positions in the left column (click again to go back to the table)");
    public static string BoardWithoutSheet => T(
        "Deze labels hebben geen plaatformaat: er is geen plaat om te tonen.",
        "Ces étiquettes n'ont pas de format de panneau : il n'y a pas de panneau à afficher.",
        "These labels have no sheet size: there is no board to show.");

    /// <summary>Below the board (2.0.0, Daan's mockup): what a tap does.</summary>
    public static string BoardHint => T(
        "· Tik op een label om het te tonen ·",
        "· Touchez une étiquette pour l'afficher ·",
        "· Tap a label to show it ·");

    /// <summary>The two tiles below the preview (2.0.0): where the shown label sits, and the size of its sheet.</summary>
    public static string PositionTile => T("Positie", "Position", "Position");
    public static string SheetTile => T("Plaat", "Panneau", "Sheet");

    /// <summary>The last line of the position tile, e.g. "LabelID 1608 | rotatie 0°".</summary>
    public static string LabelDetails(string id, string rotation) => T(
        $"LabelID {id}  |  rotatie {rotation}°",
        $"LabelID {id}  |  rotation {rotation}°",
        $"Label ID {id}  |  rotation {rotation}°");

    /// <summary>The text of the print button at the bottom right (2.0.0; was a printer icon only).</summary>
    public static string PrintButtonText => T("Afdrukken", "Imprimer", "Print");

    /// <summary>The tooltip of the print button.</summary>
    public static string PrintTooltip => T(
        "Label(s) afdrukken… (Ctrl+P)",
        "Imprimer l'étiquette / les étiquettes… (Ctrl+P)",
        "Print label(s)… (Ctrl+P)");

    /// <summary>The print button with HideWindowsPrintDialog (settings.json): prints the shown label at once, no dialog.</summary>
    public static string PrintTooltipWithoutDialog => T(
        "Dit label afdrukken (Ctrl+P)",
        "Imprimer cette étiquette (Ctrl+P)",
        "Print this label (Ctrl+P)");

    /// <summary>The tooltip of the vertical line between the two columns.</summary>
    public static string ColumnDividerTooltip => T(
        "Sleep om de kolommen breder of smaller te maken; dubbelklik voor twee gelijke helften",
        "Faites glisser pour élargir ou réduire les colonnes ; double-clic pour deux moitiés égales",
        "Drag to make the columns wider or narrower; double-click for two equal halves");

    /// <summary>In the white box on the gray layer while a big file is opened (BusyOverlay).</summary>
    public static string Loading => T("Bezig met laden…", "Chargement…", "Loading…");

    public static string PreviewNoFile => T(
        "Kies hierboven een labeltemplate (met zijn label-csv) of een label-xml.",
        "Choisissez ci-dessus un modèle d'étiquette (avec son csv) ou un xml d'étiquettes.",
        "Choose a label template (with its label CSV) or a label XML above.");

    public static string PreviewXmlError(string reason) => T(
        $"De xml kan niet worden gelezen:\n{reason}",
        $"Le xml ne peut pas être lu :\n{reason}",
        $"The XML cannot be read:\n{reason}");

    public static string PreviewNotALabelFile => T(
        "Dit is geen labelbestand: de buitenste node moet <DSSPrintJob> zijn.",
        "Ce n'est pas un fichier d'étiquettes : le nœud racine doit être <DSSPrintJob>.",
        "This is not a label file: the outer node must be <DSSPrintJob>.");

    public static string PreviewEmptyLabelFile => T(
        "Leeg labelbestand (geen <PrintLabel>): voor deze plaat worden geen labels geprint.",
        "Fichier d'étiquettes vide (aucun <PrintLabel>) : aucune étiquette n'est imprimée pour ce panneau.",
        "Empty label file (no <PrintLabel>): no labels are printed for this sheet.");

    public static string PreviewCsvWithoutRows => T(
        "De label-csv bevat geen labels (alleen een kopregel).",
        "Le csv d'étiquettes ne contient aucune étiquette (seulement l'en-tête).",
        "The label CSV has no labels (only a header line).");

    /// <summary>A print object that could not be drawn (a number is missing or wrong), e.g. "&lt;Text&gt; on line 5".</summary>
    public static string ObjectNotDrawn(string objectName, int line) => T(
        $"<{objectName}> op regel {line}",
        $"<{objectName}> à la ligne {line}",
        $"<{objectName}> on line {line}");

    public static string ObjectsNotDrawn(int count, string first) => T(
        $"{count} object(en) niet getekend (ontbrekend of ongeldig getal), o.a. {first}",
        $"{count} objet(s) non dessiné(s) (nombre manquant ou invalide), p. ex. {first}",
        $"{count} object(s) not drawn (missing or invalid number), e.g. {first}");

    /// <summary>Below the label: variables of the template that are not a column of the label-csv, e.g. "$XPOS$, $YPOS$".</summary>
    public static string VariablesNotInCsv(string names) => T(
        $"Niet in de label-csv: {names} (pas de kolomnaam in het template aan)",
        $"Absent du csv d'étiquettes : {names} (adaptez le nom de colonne dans le modèle)",
        $"Not in the label CSV: {names} (change the column name in the template)");

    public static string ObjectsOutsideLabel(int count) => T(
        $"{count} object(en) vallen (deels) buiten het label",
        $"{count} objet(s) (en partie) hors de l'étiquette",
        $"{count} object(s) (partly) outside the label");

    // ---- Saving ----
    /// <summary>The navy button just below "Template (xml)", only shown when the text was changed.</summary>
    public static string SaveTemplate => T("Template opslaan", "Enregistrer le modèle", "Save template");

    // ---- Questions and messages ----
    /// <summary>The name used for a text that was not saved to a file yet.</summary>
    public static string Untitled => T("(nieuw)", "(nouveau)", "(new)");

    public static string SaveChangesQuestion(string fileName) => T(
        $"De wijzigingen in {fileName} zijn niet opgeslagen. Nu opslaan?",
        $"Les modifications de {fileName} ne sont pas enregistrées. Enregistrer maintenant ?",
        $"The changes to {fileName} have not been saved. Save them now?");

    public static string CannotReadFile(string reason) => T(
        $"Het bestand kon niet worden gelezen: {reason}",
        $"Le fichier n'a pas pu être lu : {reason}",
        $"The file could not be read: {reason}");

    public static string CannotSaveFile(string reason) => T(
        $"Het bestand kon niet worden opgeslagen: {reason}",
        $"Le fichier n'a pas pu être enregistré : {reason}",
        $"The file could not be saved: {reason}");

    /// <summary>Asked before saving a text that is not a valid label file (2.0.2, Daan). "No" is the default.</summary>
    public static string SaveInvalidLabelFileQuestion(string reason) => T(
        $"Dit is geen geldig labelbestand - toch opslaan?\n\n{reason}",
        $"Ce n'est pas un fichier d'étiquettes valide - enregistrer quand même ?\n\n{reason}",
        $"This is not a valid label file - save anyway?\n\n{reason}");

    public static string EditorFilesFailed(string folder, string reason) => T(
        $"De bestanden van de teksteditor konden niet worden geschreven in {folder} ({reason}). Het programma stopt.",
        $"Les fichiers de l'éditeur de texte n'ont pas pu être écrits dans {folder} ({reason}). Le programme s'arrête.",
        $"The files of the text editor could not be written to {folder} ({reason}). The program stops.");

    public static string DataFolderFailed(string folder, string reason) => T(
        $"De map {folder} kon niet worden gemaakt ({reason}). Het programma stopt.",
        $"Le dossier {folder} n'a pas pu être créé ({reason}). Le programme s'arrête.",
        $"The folder {folder} could not be made ({reason}). The program stops.");

    public static string SettingsSaveFailed(string reason) => T(
        $"De instellingen konden niet worden opgeslagen: {reason}",
        $"Les paramètres n'ont pas pu être enregistrés : {reason}",
        $"The settings could not be saved: {reason}");

    /// <summary>Saving the Magic parameters: settings.json has a mistake, so it is not overwritten.</summary>
    public static string SettingsFileNotOverwritten(string path, string reason) => T(
        $"settings.json bevat een fout ({reason}) en wordt niet overschreven. Verbeter eerst het bestand: {path}",
        $"settings.json contient une erreur ({reason}) et n'est pas écrasé. Corrigez d'abord le fichier : {path}",
        $"settings.json contains a mistake ({reason}) and is not overwritten. Fix the file first: {path}");

    // ---- The "Magic parameters" popup (2.0.1, Daan): the settings that are not in the window itself ----
    // The title is the same in every language (Daan's name for it, as in TsDssConverter).
    public const string MagicParametersTitle = "Magic parameters";

    /// <summary>The tooltip of the cog at the top right that opens the popup.</summary>
    public static string MagicParametersTooltip => T(
        "Magic parameters (geavanceerde instellingen)",
        "Magic parameters (paramètres avancés)",
        "Magic parameters (advanced settings)");

    // The three groups of the popup (written in capitals on the panel).
    public static string GroupDisplay => T("WEERGAVE", "AFFICHAGE", "DISPLAY");
    public static string GroupPrinting => T("AFDRUKKEN", "IMPRESSION", "PRINTING");
    public static string GroupMachine => T(
        "MACHINE (zelfde als DSSClient en TsDssConverter)",
        "MACHINE (comme DSSClient et TsDssConverter)",
        "MACHINE (the same as DSSClient and TsDssConverter)");

    public static string SheetRotationCaption => T(
        "Draaiing van de plaat in de viewer", "Rotation du panneau dans l'aperçu", "Rotation of the sheet in the viewer");
    public static string SheetRotationHint => T(
        "Draait de plaat onder het label, als de label-PC vanaf een andere kant naar de machine kijkt.",
        "Tourne le panneau sous l'étiquette, si le PC d'étiquetage regarde la machine d'un autre côté.",
        "Turns the sheet below the label, when the label PC looks at the machine from another side.");
    public static string RotationNone => T("0° (niet gedraaid)", "0° (pas tourné)", "0° (not turned)");
    public static string RotationLeft90 => T("90° tegen de klok in", "90° sens antihoraire", "90° counter-clockwise");
    public const string Rotation180 = "180°";
    public static string RotationRight90 => T("90° met de klok mee", "90° sens horaire", "90° clockwise");

    public static string NumberOfColumnsCaption => T("Aantal kolommen", "Nombre de colonnes", "Number of columns");
    public static string NumberOfColumnsHint => T(
        "2: de label-xml en de label-csv kies je bovenaan, met Bladeren.\n" +
        "3: de label-csv-bestanden van één map staan als tegels in een kolom links, met een zoekvak; één klik opent een bestand.",
        "2 : le XML et le CSV d'étiquettes se choisissent en haut, avec Parcourir.\n" +
        "3 : les fichiers CSV d'étiquettes d'un dossier sont affichés en tuiles dans une colonne à gauche, avec une recherche ; un clic ouvre un fichier.",
        "2: the label XML and the label CSV are chosen at the top, with Browse.\n" +
        "3: the label CSV files of one folder are shown as tiles in a column on the left, with a search box; one click opens a file.");
    public static string TwoColumnsChoice => T("2 – bestandspaden bovenaan", "2 – chemins de fichiers en haut", "2 – file paths at the top");
    public static string ThreeColumnsChoice => T("3 – label-csv-map links", "3 – dossier CSV à gauche", "3 – label CSV folder on the left");

    public static string LabelCsvFolderCaption => T("Map met label-csv-bestanden", "Dossier des CSV d'étiquettes", "Label CSV folder");
    public static string LabelCsvFolderHint => T(
        "De map van de label-csv-bestanden: dezelfde als de labelmap van TsDssConverter.",
        "Le dossier des fichiers CSV d'étiquettes : le même que le dossier d'étiquettes de TsDssConverter.",
        "The folder of the label CSV files: the same as TsDssConverter's label folder.");

    public static string ShowLabelRotationCaption => T(
        "Label gedraaid tonen in de preview", "Étiquette tournée dans l'aperçu", "Label turned in the preview");
    public static string ShowLabelRotationHint => T(
        "Aan: zoals het op de plaat ligt (ROTATION uit de CSV). Uit: rechtop, zoals het geprint wordt.",
        "Activé : comme sur le panneau (ROTATION du CSV). Désactivé : droite, comme imprimée.",
        "On: as it lies on the sheet (ROTATION from the CSV). Off: upright, as it is printed.");

    public static string ShowBoardCaption => T("Plaatweergave standaard tonen", "Afficher le plateau par défaut", "Show the board by default");
    public static string ShowBoardHint => T(
        "Aan: elk geopend bestand toont meteen de plaatweergave met alle labelposities.",
        "Activé : chaque fichier ouvert affiche tout de suite le plateau avec toutes les positions d'étiquettes.",
        "On: every opened file shows the board with all label positions at once.");

    // The CNC sign next to the sheet on the board (2.1.0, Daan): which side of the board view the CNC machine is drawn on.
    public static string CncSideCaption => T("CNC in de plaatweergave", "CNC sur le plateau", "CNC on the board");
    public static string CncSideHint => T(
        "Een CNC-teken met een pijl naast de plaat: de richting die het paneel volgt. Kies de kant die bij deze machine past.",
        "Un signe CNC avec une flèche à côté du panneau : la direction que suit le panneau. Choisissez le côté de cette machine.",
        "A CNC sign with an arrow next to the sheet: the direction the panel follows. Choose the side that matches this machine.");
    public static string CncSideNone => T("Niet tonen", "Ne pas afficher", "Do not show");
    public static string CncSideLeft => T("CNC LINKS van de plaatweergave", "CNC à GAUCHE du plateau", "CNC on the LEFT of the board");
    public static string CncSideRight => T("CNC RECHTS van de plaatweergave", "CNC à DROITE du plateau", "CNC on the RIGHT of the board");
    public static string CncSideTop => T("CNC BOVEN de plaatweergave", "CNC en HAUT du plateau", "CNC at the TOP of the board");

    /// <summary>Below the CNC sign on the board: the same in every language.</summary>
    public const string CncSign = "CNC";

    public static string CsvSizeCaption => T("Grootte van de CSV-tabel", "Taille du tableau CSV", "Size of the CSV table");
    public static string CsvSizeHint => T(
        $"Rijen en tekst van de tabel, om op afstand te lezen ({AppSettings.MinimumCsvRowSize}\u00A0–\u00A0{AppSettings.MaximumCsvRowSize}\u00A0%).",
        $"Lignes et texte du tableau, pour lire à distance ({AppSettings.MinimumCsvRowSize}\u00A0–\u00A0{AppSettings.MaximumCsvRowSize}\u00A0%).",
        $"Rows and text of the table, for reading at a distance ({AppSettings.MinimumCsvRowSize}\u00A0–\u00A0{AppSettings.MaximumCsvRowSize}\u00A0%).");

    public static string CsvFolderSizeCaption => T("Grootte van de label-CSV-tegels", "Taille des tuiles CSV d'étiquettes", "Size of the label CSV tiles");
    public static string CsvFolderSizeHint => T(
        $"Tegels en tekst van de label-csv-kolom, om op afstand te lezen ({AppSettings.MinimumCsvRowSize}\u00A0–\u00A0{AppSettings.MaximumCsvRowSize}\u00A0%).",
        $"Tuiles et texte de la colonne CSV d'étiquettes, pour lire à distance ({AppSettings.MinimumCsvRowSize}\u00A0–\u00A0{AppSettings.MaximumCsvRowSize}\u00A0%).",
        $"Tiles and text of the label CSV column, for reading at a distance ({AppSettings.MinimumCsvRowSize}\u00A0–\u00A0{AppSettings.MaximumCsvRowSize}\u00A0%).");

    public static string PrintRotationCaption => T("Label gedraaid afdrukken", "Imprimer l'étiquette tournée", "Print the label turned");
    public static string PrintRotationHint => T(
        "Aan: de print draait mee met ROTATION. Werkt alleen voor een vierkant label.",
        "Activé : l'impression tourne avec ROTATION. Seulement pour une étiquette carrée.",
        "On: the print turns with ROTATION. Only works for a square label.");

    public static string PrinterCaption => T("Printer", "Imprimante", "Printer");
    public static string PrinterHint => T(
        "De printer van Print. Wat je in het Windows-printvenster kiest, komt hier ook te staan.",
        "L'imprimante d'Imprimer. Ce que vous choisissez dans la fenêtre d'impression Windows s'affiche aussi ici.",
        "The printer of Print. What you choose in the Windows print dialog shows up here too.");
    public static string DefaultPrinterChoice => T("Windows-standaardprinter", "Imprimante par défaut de Windows", "Windows default printer");
    public static string PrinterNotInstalled(string name) => T($"{name} (niet geïnstalleerd)", $"{name} (non installée)", $"{name} (not installed)");

    public static string HidePrintDialogCaption => T(
        "Zonder Windows-printvenster afdrukken", "Imprimer sans la fenêtre d'impression Windows", "Print without the Windows print dialog");
    public static string HidePrintDialogHint => T(
        "Aan: Print drukt meteen af op de laatst gekozen printer (of de standaardprinter).",
        "Activé : Imprimer imprime tout de suite sur la dernière imprimante choisie (ou celle par défaut).",
        "On: Print prints at once on the printer chosen last (or the default printer).");

    public static string LabelDirectionCaption => T("Draairichting van het label", "Sens de rotation de l'étiquette", "Turning direction of the label");
    public static string LabelDirectionHint => T(
        "Naar welke kant een positieve ROTATION het label draait. Te controleren met een label op 90°.",
        "Le sens dans lequel une ROTATION positive tourne l'étiquette. À vérifier avec une étiquette à 90°.",
        "Which way a positive ROTATION turns the label. To check with a label at 90°.");
    public static string DirectionCounterClockwise => T("Tegen de klok in (CCW)", "Sens antihoraire (CCW)", "Counter-clockwise (CCW)");
    public static string DirectionClockwise => T("Met de klok mee (CW)", "Sens horaire (CW)", "Clockwise (CW)");

    public static string ReferenceCornerCaption => T("Nulpunt van de plaat", "Point zéro du panneau", "Zero point of the sheet");
    public static string ReferenceCornerHint => T(
        "Dezelfde hoek als in DSSClient en TsDssConverter, anders staan de labels gespiegeld in de plaatweergave.",
        "Le même coin que dans DSSClient et TsDssConverter, sinon les étiquettes sont en miroir sur le plateau.",
        "The same corner as in DSSClient and TsDssConverter, otherwise the labels are mirrored on the board.");

    /// <summary>The four corners, with DSSClient's own (Dutch) names in every language: the customer picks the same word there.</summary>
    public const string CornerBottomLeft = "Linksonder";
    public const string CornerTopLeft = "Linksboven";
    public const string CornerBottomRight = "Rechtsonder";
    public const string CornerTopRight = "Rechtsboven";

    /// <summary>Above the path of settings.json at the bottom left of the popup.</summary>
    public static string SavedIn => T("Wordt bewaard in", "Enregistré dans", "Saved in");
    public static string Save => T("Opslaan", "Enregistrer", "Save");
    public static string Cancel => T("Annuleren", "Annuler", "Cancel");

    /// <summary>Before printing: the page of the printer driver is not the label size of the window.</summary>
    public static string PaperSizeQuestion(string printer, string paperLength, string paperWidth, string labelLength, string labelWidth) => T(
        $"Het papier van printer {printer} is {paperLength} × {paperWidth} mm, het label is {labelLength} × {labelWidth} mm. " +
        "Stel het papierformaat in bij de printer (Windows-instellingen) of pas het labelformaat aan.\n\nToch afdrukken?",
        $"Le papier de l'imprimante {printer} mesure {paperLength} × {paperWidth} mm, l'étiquette {labelLength} × {labelWidth} mm. " +
        "Réglez le format du papier de l'imprimante (paramètres Windows) ou adaptez le format d'étiquette.\n\nImprimer quand même ?",
        $"The paper of printer {printer} is {paperLength} × {paperWidth} mm, the label is {labelLength} × {labelWidth} mm. " +
        "Set the paper size of the printer (Windows settings) or change the label size.\n\nPrint anyway?");

    /// <summary>Before printing: PrintLabelWithRotation is on in settings.json, but the label is not square.</summary>
    public static string RotationNeedsSquareLabelQuestion(string labelLength, string labelWidth) => T(
        $"Het label is {labelLength} × {labelWidth} mm. Gedraaid afdrukken (PrintLabelWithRotation in settings.json) kan " +
        "alleen bij een vierkant label: een gedraaid label past niet meer op zijn papier.\n\nRechtop afdrukken, zonder draaiing?",
        $"L'étiquette mesure {labelLength} × {labelWidth} mm. L'impression tournée (PrintLabelWithRotation dans settings.json) " +
        "n'est possible qu'avec une étiquette carrée : une étiquette tournée ne tient plus sur son papier.\n\nImprimer droite, sans rotation ?",
        $"The label is {labelLength} × {labelWidth} mm. Printing turned (PrintLabelWithRotation in settings.json) only works " +
        "with a square label: a turned label no longer fits its paper.\n\nPrint upright, without rotation?");

    public static string CannotPrint(string reason) => T(
        $"Er kon niet worden afgedrukt: {reason}",
        $"L'impression a échoué : {reason}",
        $"Could not print: {reason}");

    /// <summary>settings.json was edited by hand while the program runs and now has a mistake (shown once per change).</summary>
    public static string SettingsFileHasMistake(string path, string reason) => T(
        $"settings.json werd gewijzigd maar bevat een fout ({reason}). De vorige instellingen blijven in gebruik, en het " +
        $"bestand wordt niet overschreven tot het verbeterd is: {path}",
        $"settings.json a été modifié mais contient une erreur ({reason}). Les paramètres précédents restent utilisés et le " +
        $"fichier n'est pas écrasé jusqu'à ce qu'il soit corrigé : {path}",
        $"settings.json was changed but contains a mistake ({reason}). The previous settings stay in use, and the file is " +
        $"not overwritten until it is fixed: {path}");

    public static string CannotOpenFile(string reason) => T(
        $"Het bestand kon niet worden geopend: {reason}",
        $"Le fichier n'a pas pu être ouvert : {reason}",
        $"The file could not be opened: {reason}");

    public static string CannotOpenLink(string reason) => T(
        $"De website kon niet worden geopend: {reason}",
        $"Le site web n'a pas pu être ouvert : {reason}",
        $"The website could not be opened: {reason}");
}
