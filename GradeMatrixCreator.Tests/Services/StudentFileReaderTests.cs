using GradeMatrixCreator.Services;
using GradeMatrixCreator.Models;

namespace GradeMatrixCreator.Tests.Services
{
    public class StudentFileReaderTests
    {
        private readonly string _testDataPath;

        public StudentFileReaderTests()
        {
            _testDataPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "..", "..", "..", "GradeMatrixCreator", "TestData");
        }

        [Fact]
        public void ReadStudents_ShouldReadAllStudentsFromFile()
        {
            // Arrange
            var reader = new StudentFileReader();
            var filePath = Path.Combine(_testDataPath, "students.txt");

            // Act
            var students = reader.ReadStudents(filePath);

            // Assert
            Assert.NotNull(students);
            Assert.Equal(6, students.Count);
            Assert.Contains(students, s => s.Name == "Anna Andersson");
            Assert.Contains(students, s => s.Name == "Fredrik Fredriksson");
        }

        [Fact]
        public void ReadStudents_ShouldThrowException_WhenFileNotFound()
        {
            // Arrange
            var reader = new StudentFileReader();
            var filePath = "nonexistent.txt";

            // Act & Assert
            Assert.Throws<FileNotFoundException>(() => reader.ReadStudents(filePath));
        }

        [Fact]
        public void ReadStudents_ShouldIgnoreEmptyLines()
        {
            // Arrange
            var reader = new StudentFileReader();
            var tempFile = Path.GetTempFileName();
            File.WriteAllText(tempFile, "Student 1\n\n\nStudent 2\n  \nStudent 3");

            // Act
            var students = reader.ReadStudents(tempFile);

            // Assert
            Assert.Equal(3, students.Count);

            // Cleanup
            File.Delete(tempFile);
        }
    }
}
