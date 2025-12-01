using ClosedXML.Excel;

namespace CopyDefaultToAll.Services;

public interface IExcelCopyService
{
    void CopyTemplateToAllSheets(string excelFilePath, string backupDirectory);
    int GetWorksheetCount(string excelFilePath);
    (int rows, int columns) GetTemplateSheetDimensions(string excelFilePath);
    string GetTemplateSheetName(string excelFilePath);
    List<string> GetOtherSheetNames(string excelFilePath);
}

public class ExcelCopyService : IExcelCopyService
{
    public void CopyTemplateToAllSheets(string excelFilePath, string backupDirectory)
    {
        if (!File.Exists(excelFilePath))
        {
            throw new FileNotFoundException($"Excel file not found: {excelFilePath}");
        }

        using var workbook = new XLWorkbook(excelFilePath);

        if (workbook.Worksheets.Count < 2)
        {
            throw new InvalidOperationException("Excel file must have at least 2 worksheets (one template + at least one to copy to).");
        }

        var templateSheet = workbook.Worksheets.First();
        var otherSheets = workbook.Worksheets.Skip(1).ToList();

        foreach (var sheet in otherSheets)
        {
            CopySheetContent(templateSheet, sheet);
        }

        // Create backup
        var backupPath = GenerateBackupPath(excelFilePath, backupDirectory);
        File.Copy(excelFilePath, backupPath, overwrite: true);

        // Save changes
        workbook.Save();
    }

    public int GetWorksheetCount(string excelFilePath)
    {
        if (!File.Exists(excelFilePath))
        {
            throw new FileNotFoundException($"Excel file not found: {excelFilePath}");
        }

        using var workbook = new XLWorkbook(excelFilePath);
        return workbook.Worksheets.Count;
    }

    public (int rows, int columns) GetTemplateSheetDimensions(string excelFilePath)
    {
        if (!File.Exists(excelFilePath))
        {
            throw new FileNotFoundException($"Excel file not found: {excelFilePath}");
        }

        using var workbook = new XLWorkbook(excelFilePath);
        var templateSheet = workbook.Worksheets.First();
        
        var rows = templateSheet.LastRowUsed()?.RowNumber() ?? 0;
        var columns = templateSheet.LastColumnUsed()?.ColumnNumber() ?? 0;
        
        return (rows, columns);
    }

    public string GetTemplateSheetName(string excelFilePath)
    {
        if (!File.Exists(excelFilePath))
        {
            throw new FileNotFoundException($"Excel file not found: {excelFilePath}");
        }

        using var workbook = new XLWorkbook(excelFilePath);
        return workbook.Worksheets.First().Name;
    }

    public List<string> GetOtherSheetNames(string excelFilePath)
    {
        if (!File.Exists(excelFilePath))
        {
            throw new FileNotFoundException($"Excel file not found: {excelFilePath}");
        }

        using var workbook = new XLWorkbook(excelFilePath);
        return workbook.Worksheets.Skip(1).Select(ws => ws.Name).ToList();
    }

    private void CopySheetContent(IXLWorksheet sourceSheet, IXLWorksheet targetSheet)
    {
        // Clear all content but keep the sheet name
        targetSheet.Clear();

        // Get dimensions
        var lastRow = sourceSheet.LastRowUsed()?.RowNumber() ?? 1;
        var lastCol = sourceSheet.LastColumnUsed()?.ColumnNumber() ?? 1;

        if (lastRow > 0 && lastCol > 0)
        {
            // Copy cell by cell to ensure all data and formatting is copied
            for (int row = 1; row <= lastRow; row++)
            {
                for (int col = 1; col <= lastCol; col++)
                {
                    var sourceCell = sourceSheet.Cell(row, col);
                    var targetCell = targetSheet.Cell(row, col);

                    // Copy value
                    if (!sourceCell.IsEmpty())
                    {
                        targetCell.Value = sourceCell.Value;
                    }

                    // Copy style
                    targetCell.Style = sourceCell.Style;
                }
            }

            // Copy column widths
            for (int col = 1; col <= lastCol; col++)
            {
                targetSheet.Column(col).Width = sourceSheet.Column(col).Width;
            }

            // Copy row heights
            for (int row = 1; row <= lastRow; row++)
            {
                targetSheet.Row(row).Height = sourceSheet.Row(row).Height;
            }
        }
    }

    private string GenerateBackupPath(string excelFilePath, string backupDirectory)
    {
        var fileName = Path.GetFileNameWithoutExtension(excelFilePath);
        var timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
        var backupFileName = $"{fileName}_backup_{timestamp}.xlsx";
        
        return Path.Combine(backupDirectory, backupFileName);
    }
}
