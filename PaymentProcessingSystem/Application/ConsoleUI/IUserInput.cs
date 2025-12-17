namespace PaymentProcessingSystem.Application.ConsoleUI;

public interface IUserInput
{
    string ReadLine(string prompt);
    void WriteLine(string message);
}
