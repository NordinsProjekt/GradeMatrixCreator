using GradeMatrixCreator.Services;
using System.Text;

namespace GradeMatrixCreator.Tests.Services
{
    public class CourseParsingTests
    {
        [Fact]
        public void ParseRequirementsFile_ShouldParseCourseNameAndCode()
        {
            // Arrange
            var parser = new RequirementFileParser();
            var tempFile = Path.GetTempFileName();
            var content = "## PRRPRR01 - Programmering 1\n\n#Kunskap\nEleven kan redogöra för grundläggande programmering";
            File.WriteAllText(tempFile, content, Encoding.UTF8);

            // Act
            var result = parser.ParseRequirementsFile(tempFile);

            // Assert
            Assert.Equal("PRRPRR01", result.CourseCode);
            Assert.Equal("Programmering 1", result.CourseName);
            Assert.Single(result.Requirements);

            // Cleanup
            File.Delete(tempFile);
        }

        [Fact]
        public void ParseRequirementsFile_ShouldHandleCourseNameOnly()
        {
            // Arrange
            var parser = new RequirementFileParser();
            var tempFile = Path.GetTempFileName();
            var content = "## Programmering 1\n\n#Kunskap\nEleven kan programmera";
            File.WriteAllText(tempFile, content, Encoding.UTF8);

            // Act
            var result = parser.ParseRequirementsFile(tempFile);

            // Assert
            Assert.Equal("", result.CourseCode);
            Assert.Equal("Programmering 1", result.CourseName);

            // Cleanup
            File.Delete(tempFile);
        }

        [Fact]
        public void ParseRequirementsFile_ShouldParseFullCourse()
        {
            // Arrange
            var parser = new RequirementFileParser();
            var tempFile = Path.GetTempFileName();
            var content = @"## DATDAT01 - Databasteknik

#Kunskap
Eleven kan redogöra för databaser
Eleven kan förklara SQL

#Färdigheter
Eleven kan skapa tabeller
Eleven kan skriva queries

#Kompetenser
Eleven kan designa databaser";
            File.WriteAllText(tempFile, content, Encoding.UTF8);

            // Act
            var result = parser.ParseRequirementsFile(tempFile);

            // Assert
            Assert.Equal("DATDAT01", result.CourseCode);
            Assert.Equal("Databasteknik", result.CourseName);
            Assert.Equal(5, result.Requirements.Count);
            
            var kunskaper = result.Requirements.Where(r => r.Type == GradeMatrixCreator.Models.RequirementType.Kunskap).ToList();
            var färdigheter = result.Requirements.Where(r => r.Type == GradeMatrixCreator.Models.RequirementType.Färdighet).ToList();
            var kompetenser = result.Requirements.Where(r => r.Type == GradeMatrixCreator.Models.RequirementType.Kompetens).ToList();
            
            Assert.Equal(2, kunskaper.Count);
            Assert.Equal(2, färdigheter.Count);
            Assert.Single(kompetenser);

            // Verifiera kontinuerlig numrering
            Assert.Equal("K01", kunskaper[0].Code);
            Assert.Equal("K02", kunskaper[1].Code);
            Assert.Equal("F03", färdigheter[0].Code); // Fortsätter från 3
            Assert.Equal("F04", färdigheter[1].Code);
            Assert.Equal("Ko05", kompetenser[0].Code); // Fortsätter från 5

            // Cleanup
            File.Delete(tempFile);
        }
    }
}
