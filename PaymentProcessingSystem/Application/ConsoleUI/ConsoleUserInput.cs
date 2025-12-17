namespace PaymentProcessingSystem.Application.ConsoleUI;

public sealed class ConsoleUserInput : IUserInput
{
    public string ReadLine(string prompt)
    {
        Console.Write(prompt);
        return Console.ReadLine() ?? string.Empty;
    }

    public void WriteLine(string message) => Console.WriteLine(message);
}
