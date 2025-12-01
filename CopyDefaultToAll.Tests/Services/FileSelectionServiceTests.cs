using CopyDefaultToAll.Services;
using Moq;

namespace CopyDefaultToAll.Tests.Services;

public class FileSelectionServiceTests
{
    [Fact]
    public void SelectFile_WhenNoFiles_ReturnsNull()
    {
        // Arrange
        var mockUserInteraction = new Mock<IUserInteraction>();
        var service = new FileSelectionService(mockUserInteraction.Object);
        var files = new List<string>();

        // Act
        var result = service.SelectFile(files);

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public void SelectFile_WhenOneFile_ReturnsFileWithoutPrompting()
    {
        // Arrange
        var mockUserInteraction = new Mock<IUserInteraction>();
        var service = new FileSelectionService(mockUserInteraction.Object);
        var files = new List<string> { "C:\\test\\file1.xlsx" };

        // Act
        var result = service.SelectFile(files);

        // Assert
        Assert.Equal("C:\\test\\file1.xlsx", result);
        mockUserInteraction.Verify(x => x.WriteLine(It.IsAny<string>()), Times.Never);
        mockUserInteraction.Verify(x => x.Write(It.IsAny<string>()), Times.Never);
    }

    [Fact]
    public void SelectFile_WhenMultipleFiles_PromptsUser()
    {
        // Arrange
        var mockUserInteraction = new Mock<IUserInteraction>();
        mockUserInteraction.Setup(x => x.ReadLine()).Returns("1");
        var service = new FileSelectionService(mockUserInteraction.Object);
        var files = new List<string> 
        { 
            "C:\\test\\file1.xlsx", 
            "C:\\test\\file2.xlsx" 
        };

        // Act
        var result = service.SelectFile(files);

        // Assert
        Assert.Equal("C:\\test\\file1.xlsx", result);
        mockUserInteraction.Verify(x => x.WriteLine("??  Flera Excel-filer hittades:"), Times.Once);
        mockUserInteraction.Verify(x => x.Write("\nVälj fil (1-2): "), Times.Once);
    }

    [Fact]
    public void SelectFile_WhenUserSelectsValidFile_ReturnsSelectedFile()
    {
        // Arrange
        var mockUserInteraction = new Mock<IUserInteraction>();
        mockUserInteraction.Setup(x => x.ReadLine()).Returns("2");
        var service = new FileSelectionService(mockUserInteraction.Object);
        var files = new List<string> 
        { 
            "C:\\test\\file1.xlsx", 
            "C:\\test\\file2.xlsx",
            "C:\\test\\file3.xlsx"
        };

        // Act
        var result = service.SelectFile(files);

        // Assert
        Assert.Equal("C:\\test\\file2.xlsx", result);
    }

    [Fact]
    public void SelectFile_WhenUserEntersInvalidNumber_ReturnsNull()
    {
        // Arrange
        var mockUserInteraction = new Mock<IUserInteraction>();
        mockUserInteraction.Setup(x => x.ReadLine()).Returns("5");
        var service = new FileSelectionService(mockUserInteraction.Object);
        var files = new List<string> 
        { 
            "C:\\test\\file1.xlsx", 
            "C:\\test\\file2.xlsx"
        };

        // Act
        var result = service.SelectFile(files);

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public void SelectFile_WhenUserEntersZero_ReturnsNull()
    {
        // Arrange
        var mockUserInteraction = new Mock<IUserInteraction>();
        mockUserInteraction.Setup(x => x.ReadLine()).Returns("0");
        var service = new FileSelectionService(mockUserInteraction.Object);
        var files = new List<string> 
        { 
            "C:\\test\\file1.xlsx",
            "C:\\test\\file2.xlsx"
        };

        // Act
        var result = service.SelectFile(files);

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public void SelectFile_WhenUserEntersNonNumeric_ReturnsNull()
    {
        // Arrange
        var mockUserInteraction = new Mock<IUserInteraction>();
        mockUserInteraction.Setup(x => x.ReadLine()).Returns("abc");
        var service = new FileSelectionService(mockUserInteraction.Object);
        var files = new List<string> 
        { 
            "C:\\test\\file1.xlsx", 
            "C:\\test\\file2.xlsx"
        };

        // Act
        var result = service.SelectFile(files);

        // Assert
        Assert.Null(result);
    }

    [Theory]
    [InlineData("1", 3, true, 1)]
    [InlineData("2", 3, true, 2)]
    [InlineData("3", 3, true, 3)]
    [InlineData("0", 3, false, 0)]
    [InlineData("4", 3, false, 4)]  // Changed: returns parsed value even if invalid
    [InlineData("-1", 3, false, -1)]  // Changed: returns parsed value even if invalid
    [InlineData("abc", 3, false, 0)]
    [InlineData("", 3, false, 0)]
    [InlineData(null, 3, false, 0)]
    public void ValidateSelection_VariousInputs_ReturnsExpectedResults(
        string? input, int maxValue, bool expectedValid, int expectedChoice)
    {
        // Arrange
        var mockUserInteraction = new Mock<IUserInteraction>();
        var service = new FileSelectionService(mockUserInteraction.Object);

        // Act
        var isValid = service.ValidateSelection(input, maxValue, out int choice);

        // Assert
        Assert.Equal(expectedValid, isValid);
        Assert.Equal(expectedChoice, choice);
    }
}
