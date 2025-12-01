namespace CopyDefaultToAll.Services;

public interface IUserInteraction
{
    void WriteLine(string message);
    void Write(string message);
    string? ReadLine();
    ConsoleKeyInfo ReadKey();
}

public class ConsoleInteraction : IUserInteraction
{
    public void WriteLine(string message) => Console.WriteLine(message);
    public void Write(string message) => Console.Write(message);
    public string? ReadLine() => Console.ReadLine();
    public ConsoleKeyInfo ReadKey() => Console.ReadKey();
}
