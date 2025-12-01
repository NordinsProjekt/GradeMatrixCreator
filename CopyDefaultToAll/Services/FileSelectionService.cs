namespace CopyDefaultToAll.Services;

public class FileSelectionService
{
    private readonly IUserInteraction _userInteraction;

    public FileSelectionService(IUserInteraction userInteraction)
    {
        _userInteraction = userInteraction;
    }

    public string? SelectFile(List<string> files)
    {
        if (files.Count == 0)
        {
            return null;
        }

        if (files.Count == 1)
        {
            return files[0];
        }

        _userInteraction.WriteLine("??  Flera Excel-filer hittades:");
        for (int i = 0; i < files.Count; i++)
        {
            _userInteraction.WriteLine($"   {i + 1}. {Path.GetFileName(files[i])}");
        }

        _userInteraction.Write($"\nVälj fil (1-{files.Count}): ");
        var input = _userInteraction.ReadLine();

        if (!int.TryParse(input, out int choice) || choice < 1 || choice > files.Count)
        {
            return null;
        }

        return files[choice - 1];
    }

    public bool ValidateSelection(string? input, int maxValue, out int choice)
    {
        choice = 0;
        
        if (string.IsNullOrWhiteSpace(input))
        {
            return false;
        }

        if (!int.TryParse(input, out choice))
        {
            return false;
        }

        return choice >= 1 && choice <= maxValue;
    }
}
