namespace Interfaces;

public interface IPayable
{
    void Pay(decimal amount);
}

public class CreditCard : IPayable
{
    public void Pay(decimal amount) =>
        Console.WriteLine($"Карта, {amount:F2} руб.");
}

public class Cash : IPayable
{
    public void Pay(decimal amount) =>
        Console.WriteLine($"Наличные, {amount:F2} руб.");
}

public interface ILogger
{
    void Log(string message);
}

public class ConsoleLogger : ILogger
{
    public void Log(string message) => Console.WriteLine(message);
}

public class FileLogger(string path) : ILogger
{
    public void Log(string message) =>
        File.AppendAllText(path, message + Environment.NewLine);
}
