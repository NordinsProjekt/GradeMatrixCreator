# CopyDefaultToAll Tests

This project contains comprehensive unit tests for the CopyDefaultToAll application.

## Test Structure

The test suite is organized into the following test classes:

### 1. ExcelFileFinderTests
Tests for the `ExcelFileFinder` service that locates Excel files in a directory.

**Test Coverage:**
- `FindExcelFiles_WhenNoFilesExist_ReturnsEmptyList` - Verifies empty list when no Excel files exist
- `FindExcelFiles_WhenExcelFilesExist_ReturnsExcelFiles` - Verifies finding multiple Excel files
- `FindExcelFiles_ExcludesTemporaryFiles` - Ensures temporary files (~$*.xlsx) are excluded
- `FindExcelFiles_IgnoresOtherFileTypes` - Verifies only .xlsx files are returned
- `FindExcelFiles_OnlySearchesTopDirectory` - Ensures subdirectories are not searched

### 2. FileSelectionServiceTests
Tests for the `FileSelectionService` that handles user file selection.

**Test Coverage:**
- `SelectFile_WhenNoFiles_ReturnsNull` - Empty file list handling
- `SelectFile_WhenOneFile_ReturnsFileWithoutPrompting` - Auto-selection of single file
- `SelectFile_WhenMultipleFiles_PromptsUser` - User prompt for multiple files
- `SelectFile_WhenUserSelectsValidFile_ReturnsSelectedFile` - Valid selection handling
- `SelectFile_WhenUserEntersInvalidNumber_ReturnsNull` - Out of range selection
- `SelectFile_WhenUserEntersZero_ReturnsNull` - Zero input handling
- `SelectFile_WhenUserEntersNonNumeric_ReturnsNull` - Invalid input handling
- `ValidateSelection_VariousInputs_ReturnsExpectedResults` - Theory test for validation logic

### 3. ExcelCopyServiceTests
Tests for the `ExcelCopyService` that performs the actual Excel sheet copying operations.

**Test Coverage:**

#### File Access Tests
- `GetWorksheetCount_WhenFileExists_ReturnsCorrectCount` - Worksheet counting
- `GetWorksheetCount_WhenFileDoesNotExist_ThrowsFileNotFoundException` - Missing file error
- `GetTemplateSheetDimensions_ReturnsCorrectDimensions` - Template size retrieval
- `GetTemplateSheetDimensions_WhenFileDoesNotExist_ThrowsFileNotFoundException` - Missing file error
- `GetTemplateSheetName_ReturnsFirstSheetName` - Template name retrieval
- `GetTemplateSheetName_WhenFileDoesNotExist_ThrowsFileNotFoundException` - Missing file error
- `GetOtherSheetNames_ReturnsAllSheetsExceptFirst` - Other sheets listing
- `GetOtherSheetNames_WhenOnlyOneSheet_ReturnsEmptyList` - Single sheet handling
- `GetOtherSheetNames_WhenFileDoesNotExist_ThrowsFileNotFoundException` - Missing file error

#### Copy Operation Tests
- `CopyTemplateToAllSheets_WhenLessThanTwoSheets_ThrowsInvalidOperationException` - Minimum sheet validation
- `CopyTemplateToAllSheets_WhenFileDoesNotExist_ThrowsFileNotFoundException` - Missing file error
- `CopyTemplateToAllSheets_CopiesContentToAllSheets` - Content copying verification
- `CopyTemplateToAllSheets_CopiesColumnWidths` - Column width preservation
- `CopyTemplateToAllSheets_CreatesBackupFile` - Backup file creation
- `CopyTemplateToAllSheets_PreservesSheetNames` - Sheet name preservation
- `CopyTemplateToAllSheets_HandlesEmptyTemplate` - Empty template handling
- `CopyTemplateToAllSheets_ClearsExistingContentInTargetSheets` - Content clearing verification

### 4. UserInteractionTests
Tests for the `ConsoleInteraction` service that wraps console I/O.

**Test Coverage:**
- `ConsoleInteraction_ImplementsIUserInteraction` - Interface implementation
- `ConsoleInteraction_WriteLine_DoesNotThrow` - WriteLine method validation
- `ConsoleInteraction_Write_DoesNotThrow` - Write method validation

## Running the Tests

### Run All Tests
```powershell
dotnet test CopyDefaultToAll.Tests\CopyDefaultToAll.Tests.csproj
```

### Run Tests with Detailed Output
```powershell
dotnet test CopyDefaultToAll.Tests\CopyDefaultToAll.Tests.csproj --verbosity normal
```

### Run Tests with Code Coverage
```powershell
dotnet test CopyDefaultToAll.Tests\CopyDefaultToAll.Tests.csproj --collect:"XPlat Code Coverage"
```

### Run Specific Test Class
```powershell
dotnet test CopyDefaultToAll.Tests\CopyDefaultToAll.Tests.csproj --filter "FullyQualifiedName~ExcelCopyServiceTests"
```

## Test Dependencies

- **xUnit** - Testing framework
- **Moq** - Mocking framework for isolating dependencies
- **ClosedXML** - Excel file manipulation library

## Architecture

The application has been refactored to separate concerns:

### Services
1. **ExcelFileFinder** - Finds Excel files in directories
2. **FileSelectionService** - Handles user file selection logic
3. **ExcelCopyService** - Performs Excel sheet operations
4. **ConsoleInteraction** - Wraps console I/O operations

### Interfaces
All services implement interfaces to enable:
- Dependency injection
- Unit testing with mocks
- Loose coupling between components

## Test Best Practices

### Arrange-Act-Assert Pattern
All tests follow the AAA pattern:
```csharp
[Fact]
public void Method_Scenario_ExpectedResult()
{
    // Arrange - Set up test data and dependencies
    var service = new Service();
    
    // Act - Execute the method under test
    var result = service.Method();
    
    // Assert - Verify the expected outcome
    Assert.Equal(expected, result);
}
```

### Test Isolation
- Each test creates its own test files in temporary directories
- IDisposable pattern used for cleanup
- No shared state between tests

### Mocking
- Moq library used for creating test doubles
- User interaction and I/O operations are mocked
- Verify method calls and return values

## Code Coverage

Current test coverage includes:
- ? All public methods in service classes
- ? Error conditions and exceptions
- ? Edge cases (empty files, single sheets, etc.)
- ? File system operations
- ? Excel manipulation operations
- ? User input validation

## Contributing

When adding new features:
1. Write tests first (TDD approach recommended)
2. Ensure all tests pass before committing
3. Maintain >80% code coverage
4. Follow existing naming conventions
5. Add test documentation for complex scenarios
