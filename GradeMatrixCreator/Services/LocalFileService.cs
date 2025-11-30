using ClosedXML.Excel;
using GradeMatrixCreator.Models;

namespace GradeMatrixCreator.Services
{
    public class LocalFileService
    {
        public enum FileFormat
        {
            Excel,      // .xlsx
            OpenDocument // .ods (LibreOffice/Google Sheets kompatibel)
        }

        public string CreateSpreadsheet(string outputPath, List<Student> students, List<Course> courses, FileFormat format = FileFormat.Excel)
        {
            using var workbook = new XLWorkbook();

            // Create a sheet for each student
            foreach (var student in students)
            {
                CreateStudentSheet(workbook, student, courses);
            }

            // Determine file extension
            string extension = format == FileFormat.Excel ? ".xlsx" : ".ods";
            string fileName = $"{outputPath}{extension}";

            // Save the workbook
            if (format == FileFormat.Excel)
            {
                workbook.SaveAs(fileName);
            }
            else
            {
                // ClosedXML sparar som .xlsx, men vi byter namn för att indikera ODS-kompatibilitet
                // Användaren kan sedan öppna i LibreOffice och spara som äkta .ods om önskat
                workbook.SaveAs(fileName.Replace(".ods", ".xlsx"));
                Console.WriteLine($"Note: File saved as .xlsx (Excel format). Open in LibreOffice and 'Save As' .ods if needed.");
                fileName = fileName.Replace(".ods", ".xlsx");
            }

            return fileName;
        }

        private void CreateStudentSheet(XLWorkbook workbook, Student student, List<Course> courses)
        {
            // Sanitize sheet name (Excel doesn't allow certain characters)
            var sheetName = SanitizeSheetName(student.Name);
            var worksheet = workbook.Worksheets.Add(sheetName);

            int currentRow = 1;

            // Header row
            worksheet.Cell(currentRow, 1).Value = "Kurs";
            worksheet.Cell(currentRow, 2).Value = "Kod";
            worksheet.Cell(currentRow, 3).Value = "Krav";

            // Get all unique assessments across all courses
            var allAssessments = courses.SelectMany(c => c.Assessments).Distinct().ToList();
            for (int i = 0; i < allAssessments.Count; i++)
            {
                worksheet.Cell(currentRow, 4 + i).Value = allAssessments[i].Name;
            }

            // Style header row
            var headerRange = worksheet.Range(currentRow, 1, currentRow, 3 + allAssessments.Count);
            headerRange.Style.Font.Bold = true;
            headerRange.Style.Fill.BackgroundColor = XLColor.LightGray;
            headerRange.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
            headerRange.Style.Border.InsideBorder = XLBorderStyleValues.Thin;

            currentRow++;

            // Add rows for each course
            foreach (var course in courses)
            {
                // Course header row
                worksheet.Cell(currentRow, 1).Value = $"{course.Code} - {course.Name}";
                var courseHeaderRange = worksheet.Range(currentRow, 1, currentRow, 3 + allAssessments.Count);
                courseHeaderRange.Style.Font.Bold = true;
                courseHeaderRange.Style.Fill.BackgroundColor = XLColor.AliceBlue;
                courseHeaderRange.Merge();
                currentRow++;

                // Add requirement rows
                foreach (var requirement in course.Requirements)
                {
                    worksheet.Cell(currentRow, 2).Value = requirement.Code;
                    worksheet.Cell(currentRow, 3).Value = requirement.Text;

                    // Add borders
                    var rowRange = worksheet.Range(currentRow, 1, currentRow, 3 + allAssessments.Count);
                    rowRange.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                    rowRange.Style.Border.InsideBorder = XLBorderStyleValues.Hair;

                    currentRow++;
                }

                // Add empty row between courses
                currentRow++;
            }

            // Auto-fit columns
            worksheet.Column(1).Width = 5;
            worksheet.Column(2).Width = 8;
            worksheet.Column(3).Width = 60;
            for (int i = 4; i <= 3 + allAssessments.Count; i++)
            {
                worksheet.Column(i).Width = 15;
            }

            // Freeze header row
            worksheet.SheetView.FreezeRows(1);
        }

        private string SanitizeSheetName(string name)
        {
            // Excel sheet names can't contain: \ / ? * [ ]
            // and must be <= 31 characters
            var sanitized = name;
            char[] invalidChars = ['\\', '/', '?', '*', '[', ']'];
            
            foreach (var c in invalidChars)
            {
                sanitized = sanitized.Replace(c, '_');
            }

            if (sanitized.Length > 31)
            {
                sanitized = sanitized.Substring(0, 31);
            }

            return sanitized;
        }
    }
}
