using Google.Apis.Auth.OAuth2;
using Google.Apis.Services;
using Google.Apis.Sheets.v4;
using Google.Apis.Sheets.v4.Data;
using GradeMatrixCreator.Models;

namespace GradeMatrixCreator.Services
{
    public class GoogleSheetsService
    {
        private readonly SheetsService _sheetsService;
        private const string ApplicationName = "Grade Matrix Creator";

        public GoogleSheetsService(string credentialsPath)
        {
            GoogleCredential credential;

            using (var stream = new FileStream(credentialsPath, FileMode.Open, FileAccess.Read))
            {
                credential = GoogleCredential.FromStream(stream)
                    .CreateScoped(SheetsService.Scope.Spreadsheets);
            }

            _sheetsService = new SheetsService(new BaseClientService.Initializer
            {
                HttpClientInitializer = credential,
                ApplicationName = ApplicationName
            });
        }

        public string CreateSpreadsheet(string title)
        {
            var spreadsheet = new Spreadsheet
            {
                Properties = new SpreadsheetProperties
                {
                    Title = title
                }
            };

            var request = _sheetsService.Spreadsheets.Create(spreadsheet);
            var response = request.Execute();

            return response.SpreadsheetId;
        }

        public void CreateStudentSheet(string spreadsheetId, Student student, List<Course> courses)
        {
            // Create a new sheet for the student
            var addSheetRequest = new Request
            {
                AddSheet = new AddSheetRequest
                {
                    Properties = new SheetProperties
                    {
                        Title = student.Name
                    }
                }
            };

            var batchUpdateRequest = new BatchUpdateSpreadsheetRequest
            {
                Requests = new List<Request> { addSheetRequest }
            };

            _sheetsService.Spreadsheets.BatchUpdate(batchUpdateRequest, spreadsheetId).Execute();

            // Build the matrix data
            var matrixData = BuildMatrixData(courses);

            // Write data to the sheet
            var range = $"{student.Name}!A1";
            var valueRange = new ValueRange
            {
                Values = matrixData
            };

            var updateRequest = _sheetsService.Spreadsheets.Values.Update(valueRange, spreadsheetId, range);
            updateRequest.ValueInputOption = SpreadsheetsResource.ValuesResource.UpdateRequest.ValueInputOptionEnum.RAW;
            updateRequest.Execute();
        }

        private List<IList<object>> BuildMatrixData(List<Course> courses)
        {
            var data = new List<IList<object>>();

            // Header row
            var headerRow = new List<object> { "Kurs", "Kod", "Krav" };
            
            // Get all unique assessments across all courses
            var allAssessments = courses.SelectMany(c => c.Assessments).Distinct().ToList();
            headerRow.AddRange(allAssessments.Select(a => (object)a.Name));
            data.Add(headerRow);

            // Add rows for each requirement in each course
            foreach (var course in courses)
            {
                // Add course header row
                var courseHeaderRow = new List<object> { course.Name };
                for (int i = 1; i < headerRow.Count; i++)
                {
                    courseHeaderRow.Add("");
                }
                data.Add(courseHeaderRow);

                // Add requirement rows
                foreach (var requirement in course.Requirements)
                {
                    var row = new List<object>
                    {
                        "", // Empty course column (course name is only on first row)
                        requirement.Code,
                        requirement.Text
                    };

                    // Add empty cells for each assessment
                    for (int i = 0; i < allAssessments.Count; i++)
                    {
                        row.Add("");
                    }

                    data.Add(row);
                }

                // Add empty row between courses
                var emptyRow = new List<object>();
                for (int i = 0; i < headerRow.Count; i++)
                {
                    emptyRow.Add("");
                }
                data.Add(emptyRow);
            }

            return data;
        }

        public void DeleteSheet(string spreadsheetId, string sheetTitle)
        {
            // Get the sheet ID by title
            var spreadsheet = _sheetsService.Spreadsheets.Get(spreadsheetId).Execute();
            var sheet = spreadsheet.Sheets.FirstOrDefault(s => s.Properties.Title == sheetTitle);

            if (sheet == null)
            {
                throw new ArgumentException($"Sheet with title '{sheetTitle}' not found.");
            }

            var deleteRequest = new Request
            {
                DeleteSheet = new DeleteSheetRequest
                {
                    SheetId = sheet.Properties.SheetId
                }
            };

            var batchUpdateRequest = new BatchUpdateSpreadsheetRequest
            {
                Requests = new List<Request> { deleteRequest }
            };

            _sheetsService.Spreadsheets.BatchUpdate(batchUpdateRequest, spreadsheetId).Execute();
        }
    }
}
