using GradeMatrixCreator;
using GradeMatrixCreator.Configuration;
using Microsoft.Extensions.Configuration;

Console.WriteLine("=== Bedömningsmatris Generator ===\n");

// Load configuration
var configuration = new ConfigurationBuilder()
    .SetBasePath(Directory.GetCurrentDirectory())
    .AddJsonFile("config.json", optional: false)
    .Build();

var config = configuration.Get<MatrixConfiguration>();

if (config == null)
{
    Console.WriteLine("Error: Could not load configuration from config.json");
    return;
}

// Validate configuration
if (!File.Exists(config.StudentsFile))
{
    Console.WriteLine($"Error: Students file not found: {config.StudentsFile}");
    return;
}


Console.WriteLine($"Output type: {config.OutputType}");
Console.WriteLine($"Output path: {config.OutputPath}");


foreach (var course in config.Courses.Where(course => !File.Exists(course.RequirementsFile)))
{
    Console.WriteLine($"Error: Requirements file not found: {course.RequirementsFile}");
    return;
}

try
{
    // Generate matrix
    var generator = new MatrixGenerator();
    generator.GenerateMatrix(config);

    Console.WriteLine("\n✓ Success!");
}
catch (Exception ex)
{
    Console.WriteLine($"\n✗ Error: {ex.Message}");
    Console.WriteLine($"\nFull error:\n{ex}");
}