using GradeMatrixCreator.Services;
using GradeMatrixCreator.Models;

namespace GradeMatrixCreator.Tests.Services
{
    public class RequirementFileParserTests
    {
        private readonly string _testDataPath;

        public RequirementFileParserTests()
        {
            _testDataPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "..", "..", "..", "GradeMatrixCreator", "TestData");
        }

        [Fact]
        public void ParseRequirements_ShouldParseAllRequirements()
        {
            // Arrange
            var parser = new RequirementFileParser();
            var filePath = Path.Combine(_testDataPath, "requirements.txt");

            // Act
            var requirements = parser.ParseRequirements(filePath);

            // Assert
            Assert.NotNull(requirements);
            Assert.True(requirements.Count > 0);
        }

        [Fact]
        public void ParseRequirements_ShouldCategorizeCorrectly()
        {
            // Arrange
            var parser = new RequirementFileParser();
            var tempFile = Path.GetTempFileName();
            var content = "#Kunskap\nKrav 1\nKrav 2\nKrav 3\nKrav 4\n\n#Färdigheter\nKrav 5\nKrav 6\nKrav 7\nKrav 8\nKrav 9\n\n#Kompetenser\nKrav 10\nKrav 11\nKrav 12";
            File.WriteAllText(tempFile, content);

            // Act
            var requirements = parser.ParseRequirements(tempFile);

            // Assert
            var kunskaper = requirements.Where(r => r.Type == RequirementType.Kunskap).ToList();
            var färdigheter = requirements.Where(r => r.Type == RequirementType.Färdighet).ToList();
            var kompetenser = requirements.Where(r => r.Type == RequirementType.Kompetens).ToList();

            Assert.Equal(4, kunskaper.Count);
            Assert.Equal(5, färdigheter.Count);
            Assert.Equal(3, kompetenser.Count);

            // Cleanup
            File.Delete(tempFile);
        }

        [Fact]
        public void ParseRequirements_ShouldNumberSequentially()
        {
            // Arrange
            var parser = new RequirementFileParser();
            var tempFile = Path.GetTempFileName();
            var content = "#Kunskap\nKrav 1\nKrav 2\nKrav 3\n\n#Färdigheter\nKrav 4\nKrav 5";
            File.WriteAllText(tempFile, content);

            // Act
            var requirements = parser.ParseRequirements(tempFile);

            // Assert
            var kunskaper = requirements.Where(r => r.Type == RequirementType.Kunskap).ToList();
            Assert.Equal(3, kunskaper.Count);
            Assert.Equal("K01", kunskaper[0].Code);
            Assert.Equal("K02", kunskaper[1].Code);
            Assert.Equal("K03", kunskaper[2].Code);

            var färdigheter = requirements.Where(r => r.Type == RequirementType.Färdighet).ToList();
            Assert.Equal(2, färdigheter.Count);
            // Kontinuerlig numrering: färdigheter fortsätter från 4
            Assert.Equal("F04", färdigheter[0].Code);
            Assert.Equal("F05", färdigheter[1].Code);

            // Cleanup
            File.Delete(tempFile);
        }

        [Fact]
        public void ParseRequirements_ShouldHandleMultipleFiles()
        {
            // Arrange
            var parser = new RequirementFileParser();
            var filePath1 = Path.Combine(_testDataPath, "requirements.txt");
            var filePath2 = Path.Combine(_testDataPath, "requirements_database.txt");

            // Act
            var requirements1 = parser.ParseRequirements(filePath1);
            var requirements2 = parser.ParseRequirements(filePath2);

            // Assert
            Assert.NotEmpty(requirements1);
            Assert.NotEmpty(requirements2);
            
            // Each file should start numbering from 1
            var kunskaper2 = requirements2.Where(r => r.Type == RequirementType.Kunskap).ToList();
            Assert.True(kunskaper2.Count > 0);
            Assert.Equal("K01", kunskaper2[0].Code);
        }

        [Fact]
        public void ParseRequirements_ShouldIgnoreEmptyLines()
        {
            // Arrange
            var parser = new RequirementFileParser();
            var tempFile = Path.GetTempFileName();
            File.WriteAllText(tempFile, "#Kunskap\nKrav 1\n\n\nKrav 2\n  \n#Färdigheter\nKrav 3");

            // Act
            var requirements = parser.ParseRequirements(tempFile);

            // Assert
            Assert.Equal(3, requirements.Count);

            // Cleanup
            File.Delete(tempFile);
        }

        [Fact]
        public void ParseRequirements_ShouldThrowException_WhenFileNotFound()
        {
            // Arrange
            var parser = new RequirementFileParser();
            var filePath = "nonexistent.txt";

            // Act & Assert
            Assert.Throws<FileNotFoundException>(() => parser.ParseRequirements(filePath));
        }
    }
}
