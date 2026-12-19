using System.Text;
using Library.BLL;
using Library.DAL;

namespace Library.UI;

public static class Program
{
    public static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        using var store = new LibraryStore();
        var service = new LoanService(store);
        Console.WriteLine("Библиотека. А. С. Пушкин, «Капитанская дочка»");
        Console.WriteLine("Б-101 уже на руках. Б-102 на полке А-3.\n");

        Check(service, 101, 2, Result.Busy);
        Check(service, 102, 2, Result.Issued);
        Check(service, 102, 1, Result.Busy);
        Check(service, 102, 9, Result.UnknownReader);
        Check(service, 999, 1, Result.UnknownCopy);
    }

    public static string Message(Result result) => result switch
    {
        Result.Issued => "Выдача оформлена.",
        Result.Busy => "Экземпляр уже выдан.",
        Result.UnknownReader => "Читатель не зарегистрирован.",
        Result.UnknownCopy => "Экземпляр не найден.",
        Result.StorageError => "Ошибка базы данных.",
        _ => throw new ArgumentOutOfRangeException(nameof(result))
    };

    public static void Check(LoanService service, int copy, int reader,
        Result expected)
    {
        var actual = service.Issue(copy, reader);
        Console.WriteLine($"Б-{copy}, читатель {reader}. {Message(actual)}");
        if (actual != expected)
            throw new InvalidOperationException($"Ожидалось {expected}.");
    }
}
