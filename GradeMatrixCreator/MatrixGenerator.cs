using GradeMatrixCreator.Configuration;
using GradeMatrixCreator.Models;
using GradeMatrixCreator.Services;

namespace GradeMatrixCreator
{
    public class MatrixGenerator
    {
        private readonly StudentFileReader _studentReader = new();
        private readonly RequirementFileParser _requirementParser = new();

        public void GenerateMatrix(MatrixConfiguration config)
        {
            // Read students
            var students = _studentReader.ReadStudents(config.StudentsFile);
            Console.WriteLine($"Loaded {students.Count} students");

            // Load courses
            var courses = LoadCourses(config.Courses);
            Console.WriteLine($"Loaded {courses.Count} courses");

            GenerateLocalFile(config, students, courses);
        }

        private void GenerateLocalFile(MatrixConfiguration config, List<Student> students, List<Course> courses)
        {
            var localFileService = new LocalFileService();

            // Ensure output directory exists
            var outputDir = Path.GetDirectoryName(config.OutputPath);
            if (!string.IsNullOrEmpty(outputDir) && !Directory.Exists(outputDir))
            {
                Directory.CreateDirectory(outputDir);
                Console.WriteLine($"Created output directory: {outputDir}");
            }

            var format = config.OutputType == OutputType.LocalExcel
                ? LocalFileService.FileFormat.Excel
                : LocalFileService.FileFormat.OpenDocument;

            var fileName = localFileService.CreateSpreadsheet(config.OutputPath, students, courses, format);

            Console.WriteLine($"Spreadsheet created successfully!");
            Console.WriteLine($"File location: {Path.GetFullPath(fileName)}");
        }

        private List<Course> LoadCourses(List<CourseConfiguration> courseConfigs)
        {
            var courses = new List<Course>();

            foreach (var config in courseConfigs)
            {
                // Parse requirements file which now includes course name/code at the top
                var parsedCourse = _requirementParser.ParseRequirementsFile(config.RequirementsFile);
                
                var course = new Course(parsedCourse.CourseName, parsedCourse.CourseCode);

                // Add requirements
                course.Requirements.AddRange(parsedCourse.Requirements);

                // Add assessments
                foreach (var assessmentName in config.Assessments)
                {
                    course.Assessments.Add(new Assessment(assessmentName));
                }

                courses.Add(course);
            }

            return courses;
        }
    }
}