using CopyDefaultToAll.Services;

namespace CopyDefaultToAll.Tests.Services;

public class UserInteractionTests
{
    [Fact]
    public void ConsoleInteraction_ImplementsIUserInteraction()
    {
        // Arrange & Act
        var interaction = new ConsoleInteraction();

        // Assert
        Assert.IsAssignableFrom<IUserInteraction>(interaction);
    }

    [Fact]
    public void ConsoleInteraction_WriteLine_DoesNotThrow()
    {
        // Arrange
        var interaction = new ConsoleInteraction();

        // Act & Assert
        var exception = Record.Exception(() => interaction.WriteLine("Test message"));
        Assert.Null(exception);
    }

    [Fact]
    public void ConsoleInteraction_Write_DoesNotThrow()
    {
        // Arrange
        var interaction = new ConsoleInteraction();

        // Act & Assert
        var exception = Record.Exception(() => interaction.Write("Test message"));
        Assert.Null(exception);
    }
}
