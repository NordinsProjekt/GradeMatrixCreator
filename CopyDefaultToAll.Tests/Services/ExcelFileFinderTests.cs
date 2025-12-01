using CopyDefaultToAll.Services;

namespace CopyDefaultToAll.Tests.Services;

public class ExcelFileFinderTests : IDisposable
{
    private readonly string _testDirectory;

    public ExcelFileFinderTests()
    {
        _testDirectory = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());
        Directory.CreateDirectory(_testDirectory);
    }

    public void Dispose()
    {
        if (Directory.Exists(_testDirectory))
        {
            Directory.Delete(_testDirectory, true);
        }
    }

    [Fact]
    public void FindExcelFiles_WhenNoFilesExist_ReturnsEmptyList()
    {
        // Arrange
        var finder = new ExcelFileFinder();

        // Act
        var result = finder.FindExcelFiles(_testDirectory);

        // Assert
        Assert.Empty(result);
    }

    [Fact]
    public void FindExcelFiles_WhenExcelFilesExist_ReturnsExcelFiles()
    {
        // Arrange
        var finder = new ExcelFileFinder();
        var file1 = Path.Combine(_testDirectory, "test1.xlsx");
        var file2 = Path.Combine(_testDirectory, "test2.xlsx");
        File.WriteAllText(file1, "test");
        File.WriteAllText(file2, "test");

        // Act
        var result = finder.FindExcelFiles(_testDirectory);

        // Assert
        Assert.Equal(2, result.Count);
        Assert.Contains(file1, result);
        Assert.Contains(file2, result);
    }

    [Fact]
    public void FindExcelFiles_ExcludesTemporaryFiles()
    {
        // Arrange
        var finder = new ExcelFileFinder();
        var normalFile = Path.Combine(_testDirectory, "test.xlsx");
        var tempFile = Path.Combine(_testDirectory, "~$test.xlsx");
        File.WriteAllText(normalFile, "test");
        File.WriteAllText(tempFile, "test");

        // Act
        var result = finder.FindExcelFiles(_testDirectory);

        // Assert
        Assert.Single(result);
        Assert.Contains(normalFile, result);
        Assert.DoesNotContain(tempFile, result);
    }

    [Fact]
    public void FindExcelFiles_IgnoresOtherFileTypes()
    {
        // Arrange
        var finder = new ExcelFileFinder();
        var excelFile = Path.Combine(_testDirectory, "test.xlsx");
        var textFile = Path.Combine(_testDirectory, "test.txt");
        var docFile = Path.Combine(_testDirectory, "test.docx");
        File.WriteAllText(excelFile, "test");
        File.WriteAllText(textFile, "test");
        File.WriteAllText(docFile, "test");

        // Act
        var result = finder.FindExcelFiles(_testDirectory);

        // Assert
        Assert.Single(result);
        Assert.Contains(excelFile, result);
    }

    [Fact]
    public void FindExcelFiles_OnlySearchesTopDirectory()
    {
        // Arrange
        var finder = new ExcelFileFinder();
        var topLevelFile = Path.Combine(_testDirectory, "test.xlsx");
        var subDirectory = Path.Combine(_testDirectory, "sub");
        Directory.CreateDirectory(subDirectory);
        var subDirFile = Path.Combine(subDirectory, "test2.xlsx");
        File.WriteAllText(topLevelFile, "test");
        File.WriteAllText(subDirFile, "test");

        // Act
        var result = finder.FindExcelFiles(_testDirectory);

        // Assert
        Assert.Single(result);
        Assert.Contains(topLevelFile, result);
        Assert.DoesNotContain(subDirFile, result);
    }
}
