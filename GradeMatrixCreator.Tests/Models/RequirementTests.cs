using GradeMatrixCreator.Models;

namespace GradeMatrixCreator.Tests.Models
{
    public class RequirementTests
    {
        [Fact]
        public void Kunskap_ShouldGenerateCorrectCode()
        {
            // Arrange & Act
            var requirement = new Requirement(RequirementType.Kunskap, 1, "Test kunskap");

            // Assert
            Assert.Equal("K01", requirement.Code);
        }

        [Fact]
        public void Färdighet_ShouldGenerateCorrectCode()
        {
            // Arrange & Act
            var requirement = new Requirement(RequirementType.Färdighet, 5, "Test färdighet");

            // Assert
            Assert.Equal("F05", requirement.Code);
        }

        [Fact]
        public void Kompetens_ShouldGenerateCorrectCode()
        {
            // Arrange & Act
            var requirement = new Requirement(RequirementType.Kompetens, 12, "Test kompetens");

            // Assert
            Assert.Equal("Ko12", requirement.Code);
        }

        [Theory]
        [InlineData(1, "K01")]
        [InlineData(9, "K09")]
        [InlineData(10, "K10")]
        [InlineData(99, "K99")]
        public void Kunskap_ShouldFormatNumberWithTwoDigits(int number, string expectedCode)
        {
            // Arrange & Act
            var requirement = new Requirement(RequirementType.Kunskap, number, "Test");

            // Assert
            Assert.Equal(expectedCode, requirement.Code);
        }

        [Fact]
        public void ToString_ShouldIncludeCodeAndText()
        {
            // Arrange
            var requirement = new Requirement(RequirementType.Färdighet, 3, "Kan programmera");

            // Act
            var result = requirement.ToString();

            // Assert
            Assert.Contains("F03", result);
            Assert.Contains("Kan programmera", result);
        }
    }
}
