using GradeMatrixCreator.Models;
using System.Text;

namespace GradeMatrixCreator.Services
{
    public class RequirementFileParser
    {
        public class ParsedCourse
        {
            public string CourseName { get; set; } = string.Empty;
            public string CourseCode { get; set; } = string.Empty;
            public List<Requirement> Requirements { get; set; } = new();
        }

        public ParsedCourse ParseRequirementsFile(string filePath)
        {
            if (!File.Exists(filePath))
            {
                throw new FileNotFoundException($"Requirements file not found: {filePath}");
            }

            var result = new ParsedCourse();
            var lines = File.ReadAllLines(filePath, Encoding.UTF8);

            RequirementType? currentType = null;
            int kunskapCounter = 1;
            int färdighetCounter = 1;
            int kompetensCounter = 1;

            foreach (var line in lines)
            {
                var trimmedLine = line.Trim();

                if (string.IsNullOrWhiteSpace(trimmedLine))
                {
                    continue;
                }

                // Check if line is course name (starts with ##)
                if (trimmedLine.StartsWith("##"))
                {
                    var courseInfo = trimmedLine.Substring(2).Trim();
                    // Parse format: "CourseCode - Course Name" or just "Course Name"
                    if (courseInfo.Contains(" - "))
                    {
                        var parts = courseInfo.Split(new[] { " - " }, 2, StringSplitOptions.None);
                        result.CourseCode = parts[0].Trim();
                        result.CourseName = parts[1].Trim();
                    }
                    else
                    {
                        result.CourseName = courseInfo;
                        result.CourseCode = "";
                    }
                    continue;
                }

                // Check if line is a category header (starts with #)
                if (trimmedLine.StartsWith("#"))
                {
                    var categoryName = trimmedLine.Substring(1).Trim();
                    currentType = ParseRequirementType(categoryName);
                    continue;
                }

                // Add requirement with appropriate numbering
                if (currentType.HasValue)
                {
                    int number = currentType.Value switch
                    {
                        RequirementType.Kunskap => kunskapCounter++,
                        RequirementType.Färdighet => färdighetCounter++,
                        RequirementType.Kompetens => kompetensCounter++,
                        _ => 0
                    };

                    result.Requirements.Add(new Requirement(currentType.Value, number, trimmedLine));
                }
            }

            return result;
        }

        // Keep old method for backward compatibility with tests
        public List<Requirement> ParseRequirements(string filePath)
        {
            return ParseRequirementsFile(filePath).Requirements;
        }

        private RequirementType? ParseRequirementType(string categoryName)
        {
            var lowerCategory = categoryName.ToLower().Trim();
            
            // Check for variations and normalize special characters
            if (lowerCategory.Contains("kunskap"))
            {
                return RequirementType.Kunskap;
            }
            else if (lowerCategory.Contains("färdighet") || lowerCategory.Contains("fardighet"))
            {
                return RequirementType.Färdighet;
            }
            else if (lowerCategory.Contains("kompetens"))
            {
                return RequirementType.Kompetens;
            }
            
            return null;
        }
    }
}
