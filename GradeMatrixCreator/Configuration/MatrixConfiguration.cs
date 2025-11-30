using GradeMatrixCreator.Models;

namespace GradeMatrixCreator.Configuration
{
    public class CourseConfiguration
    {
        public string RequirementsFile { get; set; } = string.Empty;
        public List<string> Assessments { get; set; } = new();
    }

    public enum OutputType
    {
        LocalExcel,         // .xlsx fil
        LocalOpenDocument,  // .ods fil (LibreOffice/Google Sheets kompatibel)
        GoogleSheets        // Google Sheets online
    }

    public class MatrixConfiguration
    {
        public string StudentsFile { get; set; } = string.Empty;
        public List<CourseConfiguration> Courses { get; set; } = new();
        public OutputType OutputType { get; set; } = OutputType.LocalExcel;
        
        // För lokal fil
        public string OutputPath { get; set; } = "Output/Bedömningsmatris";
        
        // För Google Sheets (endast om OutputType = GoogleSheets)
        public string GoogleCredentialsPath { get; set; } = string.Empty;
        public string SpreadsheetTitle { get; set; } = "Bedömningsmatris";
    }
}
