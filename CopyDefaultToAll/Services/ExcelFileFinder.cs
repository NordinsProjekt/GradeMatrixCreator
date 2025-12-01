namespace CopyDefaultToAll.Services;

public interface IExcelFileFinder
{
    List<string> FindExcelFiles(string directory);
}

public class ExcelFileFinder : IExcelFileFinder
{
    public List<string> FindExcelFiles(string directory)
    {
        return Directory.GetFiles(directory, "*.xlsx", SearchOption.TopDirectoryOnly)
            .Where(f => !Path.GetFileName(f).StartsWith("~$")) // Ignorera temporära filer
            .ToList();
    }
}
