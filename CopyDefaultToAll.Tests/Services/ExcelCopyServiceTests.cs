using ClosedXML.Excel;
using CopyDefaultToAll.Services;

namespace CopyDefaultToAll.Tests.Services;

public class ExcelCopyServiceTests : IDisposable
{
    private readonly string _testDirectory;

    public ExcelCopyServiceTests()
    {
        _testDirectory = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());
        Directory.CreateDirectory(_testDirectory);
    }

    public void Dispose()
    {
        if (Directory.Exists(_testDirectory))
        {
            try
            {
                Directory.Delete(_testDirectory, true);
            }
            catch
            {
                // Ignore cleanup errors
            }
        }
    }

    private string CreateTestExcelFile(string fileName, int worksheetCount = 2)
    {
        var filePath = Path.Combine(_testDirectory, fileName);
        using var workbook = new XLWorkbook();

        for (int i = 0; i < worksheetCount; i++)
        {
            var worksheet = workbook.Worksheets.Add($"Sheet{i + 1}");
            
            // Only add content to the first sheet (template)
            if (i == 0)
            {
                worksheet.Cell(1, 1).Value = "Header1";
                worksheet.Cell(1, 2).Value = "Header2";
                worksheet.Cell(2, 1).Value = "Data1";
                worksheet.Cell(2, 2).Value = "Data2";
                
                // Add some formatting
                worksheet.Cell(1, 1).Style.Font.Bold = true;
                worksheet.Cell(1, 2).Style.Font.Bold = true;
                worksheet.Column(1).Width = 15;
                worksheet.Column(2).Width = 20;
            }
        }

        workbook.SaveAs(filePath);
        return filePath;
    }

    [Fact]
    public void GetWorksheetCount_WhenFileExists_ReturnsCorrectCount()
    {
        // Arrange
        var service = new ExcelCopyService();
        var filePath = CreateTestExcelFile("test.xlsx", 3);

        // Act
        var count = service.GetWorksheetCount(filePath);

        // Assert
        Assert.Equal(3, count);
    }

    [Fact]
    public void GetWorksheetCount_WhenFileDoesNotExist_ThrowsFileNotFoundException()
    {
        // Arrange
        var service = new ExcelCopyService();
        var nonExistentFile = Path.Combine(_testDirectory, "nonexistent.xlsx");

        // Act & Assert
        Assert.Throws<FileNotFoundException>(() => service.GetWorksheetCount(nonExistentFile));
    }

    [Fact]
    public void GetTemplateSheetDimensions_ReturnsCorrectDimensions()
    {
        // Arrange
        var service = new ExcelCopyService();
        var filePath = CreateTestExcelFile("test.xlsx");

        // Act
        var (rows, columns) = service.GetTemplateSheetDimensions(filePath);

        // Assert
        Assert.Equal(2, rows);
        Assert.Equal(2, columns);
    }

    [Fact]
    public void GetTemplateSheetDimensions_WhenFileDoesNotExist_ThrowsFileNotFoundException()
    {
        // Arrange
        var service = new ExcelCopyService();
        var nonExistentFile = Path.Combine(_testDirectory, "nonexistent.xlsx");

        // Act & Assert
        Assert.Throws<FileNotFoundException>(() => service.GetTemplateSheetDimensions(nonExistentFile));
    }

    [Fact]
    public void GetTemplateSheetName_ReturnsFirstSheetName()
    {
        // Arrange
        var service = new ExcelCopyService();
        var filePath = CreateTestExcelFile("test.xlsx");

        // Act
        var name = service.GetTemplateSheetName(filePath);

        // Assert
        Assert.Equal("Sheet1", name);
    }

    [Fact]
    public void GetTemplateSheetName_WhenFileDoesNotExist_ThrowsFileNotFoundException()
    {
        // Arrange
        var service = new ExcelCopyService();
        var nonExistentFile = Path.Combine(_testDirectory, "nonexistent.xlsx");

        // Act & Assert
        Assert.Throws<FileNotFoundException>(() => service.GetTemplateSheetName(nonExistentFile));
    }

    [Fact]
    public void GetOtherSheetNames_ReturnsAllSheetsExceptFirst()
    {
        // Arrange
        var service = new ExcelCopyService();
        var filePath = CreateTestExcelFile("test.xlsx", 4);

        // Act
        var names = service.GetOtherSheetNames(filePath);

        // Assert
        Assert.Equal(3, names.Count);
        Assert.Equal("Sheet2", names[0]);
        Assert.Equal("Sheet3", names[1]);
        Assert.Equal("Sheet4", names[2]);
    }

    [Fact]
    public void GetOtherSheetNames_WhenOnlyOneSheet_ReturnsEmptyList()
    {
        // Arrange
        var service = new ExcelCopyService();
        var filePath = CreateTestExcelFile("test.xlsx", 1);

        // Act
        var names = service.GetOtherSheetNames(filePath);

        // Assert
        Assert.Empty(names);
    }

    [Fact]
    public void GetOtherSheetNames_WhenFileDoesNotExist_ThrowsFileNotFoundException()
    {
        // Arrange
        var service = new ExcelCopyService();
        var nonExistentFile = Path.Combine(_testDirectory, "nonexistent.xlsx");

        // Act & Assert
        Assert.Throws<FileNotFoundException>(() => service.GetOtherSheetNames(nonExistentFile));
    }

    [Fact]
    public void CopyTemplateToAllSheets_WhenLessThanTwoSheets_ThrowsInvalidOperationException()
    {
        // Arrange
        var service = new ExcelCopyService();
        var filePath = CreateTestExcelFile("test.xlsx", 1);

        // Act & Assert
        var exception = Assert.Throws<InvalidOperationException>(
            () => service.CopyTemplateToAllSheets(filePath, _testDirectory));
        
        Assert.Contains("at least 2 worksheets", exception.Message);
    }

    [Fact]
    public void CopyTemplateToAllSheets_WhenFileDoesNotExist_ThrowsFileNotFoundException()
    {
        // Arrange
        var service = new ExcelCopyService();
        var nonExistentFile = Path.Combine(_testDirectory, "nonexistent.xlsx");

        // Act & Assert
        Assert.Throws<FileNotFoundException>(
            () => service.CopyTemplateToAllSheets(nonExistentFile, _testDirectory));
    }

    [Fact]
    public void CopyTemplateToAllSheets_CopiesContentToAllSheets()
    {
        // Arrange
        var service = new ExcelCopyService();
        var filePath = CreateTestExcelFile("test.xlsx", 3);

        // Act
        service.CopyTemplateToAllSheets(filePath, _testDirectory);

        // Assert
        using var workbook = new XLWorkbook(filePath);
        var templateSheet = workbook.Worksheets.First();
        var otherSheets = workbook.Worksheets.Skip(1).ToList();

        foreach (var sheet in otherSheets)
        {
            Assert.Equal("Header1", sheet.Cell(1, 1).Value.ToString());
            Assert.Equal("Header2", sheet.Cell(1, 2).Value.ToString());
            Assert.Equal("Data1", sheet.Cell(2, 1).Value.ToString());
            Assert.Equal("Data2", sheet.Cell(2, 2).Value.ToString());
            
            // Verify formatting
            Assert.True(sheet.Cell(1, 1).Style.Font.Bold);
            Assert.True(sheet.Cell(1, 2).Style.Font.Bold);
        }
    }

    [Fact]
    public void CopyTemplateToAllSheets_CopiesColumnWidths()
    {
        // Arrange
        var service = new ExcelCopyService();
        var filePath = CreateTestExcelFile("test.xlsx", 2);

        // Act
        service.CopyTemplateToAllSheets(filePath, _testDirectory);

        // Assert
        using var workbook = new XLWorkbook(filePath);
        var templateSheet = workbook.Worksheets.First();
        var targetSheet = workbook.Worksheets.Skip(1).First();

        Assert.Equal(templateSheet.Column(1).Width, targetSheet.Column(1).Width);
        Assert.Equal(templateSheet.Column(2).Width, targetSheet.Column(2).Width);
    }

    [Fact]
    public void CopyTemplateToAllSheets_CreatesBackupFile()
    {
        // Arrange
        var service = new ExcelCopyService();
        var filePath = CreateTestExcelFile("test.xlsx", 2);

        // Act
        service.CopyTemplateToAllSheets(filePath, _testDirectory);

        // Assert
        var backupFiles = Directory.GetFiles(_testDirectory, "test_backup_*.xlsx");
        Assert.Single(backupFiles);
        Assert.True(File.Exists(backupFiles[0]));
    }

    [Fact]
    public void CopyTemplateToAllSheets_PreservesSheetNames()
    {
        // Arrange
        var service = new ExcelCopyService();
        var filePath = CreateTestExcelFile("test.xlsx", 3);
        
        using (var workbook = new XLWorkbook(filePath))
        {
            workbook.Worksheets.Worksheet(2).Name = "CustomName1";
            workbook.Worksheets.Worksheet(3).Name = "CustomName2";
            workbook.Save();
        }

        // Act
        service.CopyTemplateToAllSheets(filePath, _testDirectory);

        // Assert
        using var resultWorkbook = new XLWorkbook(filePath);
        Assert.Equal("Sheet1", resultWorkbook.Worksheets.Worksheet(1).Name);
        Assert.Equal("CustomName1", resultWorkbook.Worksheets.Worksheet(2).Name);
        Assert.Equal("CustomName2", resultWorkbook.Worksheets.Worksheet(3).Name);
    }

    [Fact]
    public void CopyTemplateToAllSheets_HandlesEmptyTemplate()
    {
        // Arrange
        var service = new ExcelCopyService();
        var filePath = Path.Combine(_testDirectory, "empty.xlsx");
        
        using (var workbook = new XLWorkbook())
        {
            workbook.Worksheets.Add("Sheet1");
            workbook.Worksheets.Add("Sheet2");
            workbook.SaveAs(filePath);
        }

        // Act
        service.CopyTemplateToAllSheets(filePath, _testDirectory);

        // Assert - Should not throw exception
        using var resultWorkbook = new XLWorkbook(filePath);
        Assert.Equal(2, resultWorkbook.Worksheets.Count);
    }

    [Fact]
    public void CopyTemplateToAllSheets_ClearsExistingContentInTargetSheets()
    {
        // Arrange
        var service = new ExcelCopyService();
        var filePath = CreateTestExcelFile("test.xlsx", 2);
        
        // Add some content to the second sheet
        using (var workbook = new XLWorkbook(filePath))
        {
            var secondSheet = workbook.Worksheets.Worksheet(2);
            secondSheet.Cell(1, 1).Value = "OldData";
            secondSheet.Cell(5, 5).Value = "MoreOldData";
            workbook.Save();
        }

        // Act
        service.CopyTemplateToAllSheets(filePath, _testDirectory);

        // Assert
        using var resultWorkbook = new XLWorkbook(filePath);
        var targetSheet = resultWorkbook.Worksheets.Worksheet(2);
        
        // Should have template content
        Assert.Equal("Header1", targetSheet.Cell(1, 1).Value.ToString());
        
        // Old content should be gone
        Assert.True(targetSheet.Cell(5, 5).IsEmpty());
    }
}
