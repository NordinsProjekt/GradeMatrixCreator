using GradeMatrixCreator.Models;
using System.Text;

namespace GradeMatrixCreator.Services
{
    public class StudentFileReader
    {
        public List<Student> ReadStudents(string filePath)
        {
            if (!File.Exists(filePath))
            {
                throw new FileNotFoundException($"Student file not found: {filePath}");
            }

            var students = new List<Student>();
            var lines = File.ReadAllLines(filePath, Encoding.UTF8);

            foreach (var line in lines)
            {
                var trimmedLine = line.Trim();
                if (!string.IsNullOrWhiteSpace(trimmedLine))
                {
                    students.Add(new Student(trimmedLine));
                }
            }

            return students;
        }
    }
}
