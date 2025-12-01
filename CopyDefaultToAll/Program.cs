using ClosedXML.Excel;
using CopyDefaultToAll.Services;

var userInteraction = new ConsoleInteraction();
var fileFinder = new ExcelFileFinder();
var fileSelector = new FileSelectionService(userInteraction);
var excelCopyService = new ExcelCopyService();

userInteraction.WriteLine("=== Copy Default Sheet to All ===\n");

// Leta efter Excel-filer i nuvarande mapp
var currentDirectory = Directory.GetCurrentDirectory();
var excelFiles = fileFinder.FindExcelFiles(currentDirectory);

if (excelFiles.Count == 0)
{
    userInteraction.WriteLine("❌ Ingen Excel-fil hittades i denna mapp.");
    userInteraction.WriteLine($"   Sökväg: {currentDirectory}");
    userInteraction.WriteLine("\nTips: Placera denna .exe i samma mapp som din Excel-fil.");
    return;
}

var selectedFile = fileSelector.SelectFile(excelFiles);

if (selectedFile == null)
{
    userInteraction.WriteLine("❌ Ogiltigt val.");
    return;
}

userInteraction.WriteLine($"📂 Öppnar: {Path.GetFileName(selectedFile)}");

try
{
    var worksheetCount = excelCopyService.GetWorksheetCount(selectedFile);
    
    if (worksheetCount < 2)
    {
        userInteraction.WriteLine("❌ Excel-filen måste ha minst 2 flikar (en mall + minst en att kopiera till).");
        return;
    }
    
    var templateName = excelCopyService.GetTemplateSheetName(selectedFile);
    var (rows, columns) = excelCopyService.GetTemplateSheetDimensions(selectedFile);
    
    userInteraction.WriteLine($"\n📋 Mall-flik: '{templateName}'");
    userInteraction.WriteLine($"   Antal rader: {rows}");
    userInteraction.WriteLine($"   Antal kolumner: {columns}");
    
    var otherSheets = excelCopyService.GetOtherSheetNames(selectedFile);
    userInteraction.WriteLine($"\n📝 Kopierar till {otherSheets.Count} flikar:");
    
    foreach (var sheetName in otherSheets)
    {
        userInteraction.Write($"   • {sheetName}...");
        userInteraction.WriteLine(" ✓");
    }
    
    userInteraction.Write($"\n💾 Skapar backup och sparar ändringar...");
    excelCopyService.CopyTemplateToAllSheets(selectedFile, currentDirectory);
    userInteraction.WriteLine(" ✓");
    
    userInteraction.WriteLine("\n✅ Klart! Alla flikar har uppdaterats med mall-innehållet.");
    userInteraction.WriteLine($"   Backup finns i samma mapp.");
}
catch (Exception ex)
{
    userInteraction.WriteLine($"\n❌ Fel: {ex.Message}");
    userInteraction.WriteLine($"\nFullständigt fel:\n{ex}");
}

userInteraction.WriteLine("\nTryck på valfri tangent för att avsluta...");
userInteraction.ReadKey();
