using GradeMatrixCreator.Services;
using System.Text;

namespace GradeMatrixCreator.Tests.Services
{
    public class EncodingTests
    {
        [Fact]
        public void RequirementFileParser_ShouldHandleSwedishCharacters()
        {
            // Arrange
            var parser = new RequirementFileParser();
            var tempFile = Path.GetTempFileName();
            var content = "#Kunskap\nEleven kan redogöra för grundläggande programmering\nEleven kan förklara datatyper\n\n#Färdigheter\nEleven kan använda loopar";
            File.WriteAllText(tempFile, content, Encoding.UTF8);

            // Act
            var requirements = parser.ParseRequirements(tempFile);

            // Assert
            Assert.NotEmpty(requirements);
            Assert.Contains(requirements, r => r.Text.Contains("redogöra"));
            Assert.Contains(requirements, r => r.Text.Contains("förklara"));
            Assert.Contains(requirements, r => r.Text.Contains("använda"));

            // Cleanup
            File.Delete(tempFile);
        }

        [Fact]
        public void StudentFileReader_ShouldHandleSwedishCharacters()
        {
            // Arrange
            var reader = new StudentFileReader();
            var tempFile = Path.GetTempFileName();
            var content = "Åsa Andersson\nÖrjan Öberg\nÄlva Ström";
            File.WriteAllText(tempFile, content, Encoding.UTF8);

            // Act
            var students = reader.ReadStudents(tempFile);

            // Assert
            Assert.Equal(3, students.Count);
            Assert.Contains(students, s => s.Name == "Åsa Andersson");
            Assert.Contains(students, s => s.Name == "Örjan Öberg");
            Assert.Contains(students, s => s.Name == "Älva Ström");

            // Cleanup
            File.Delete(tempFile);
        }
    }
}
