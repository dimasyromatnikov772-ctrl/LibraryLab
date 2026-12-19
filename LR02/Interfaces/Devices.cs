namespace Interfaces.Before
{
    public interface IDevice
    {
        void Print();
        void Scan();
        void Fax();
    }

    public class Printer : IDevice
    {
        public void Print() { }
        public void Scan() { }
        public void Fax() { }
    }

    public class Scanner : IDevice
    {
        public void Print() { }
        public void Scan() { }
        public void Fax() { }
    }
}

namespace Interfaces
{
    public interface IPrinter { void Print(); }
    public interface IScanner { void Scan(); }
    public interface IFax { void Fax(); }

    public class Printer : IPrinter
    {
        public void Print() => Console.WriteLine("Принтер печатает");
    }

    public class Scanner : IScanner
    {
        public void Scan() => Console.WriteLine("Сканер сканирует");
    }

    public class MultifunctionDevice : IPrinter, IScanner, IFax
    {
        public void Print() => Console.WriteLine("МФУ печатает");
        public void Scan() => Console.WriteLine("МФУ сканирует");
        public void Fax() => Console.WriteLine("МФУ отправляет факс");
    }
}
