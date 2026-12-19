using System.Text;
using Library.BLL;

Console.OutputEncoding = Encoding.UTF8;
using var service = new LoanService();
Console.WriteLine("Библиотека. А. С. Пушкин, «Капитанская дочка»");
Console.WriteLine("Б-101 уже на руках. Б-102 находится на полке А-3.\n");

Check(101, 2, Result.Busy);
Check(102, 2, Result.Issued);
Check(102, 1, Result.Busy);
Check(102, 9, Result.UnknownReader);
Check(999, 1, Result.UnknownCopy);

void Check(int copy, int reader, Result expected)
{
    var actual = service.Issue(copy, reader);
    string message = actual switch
    {
        Result.Issued => "Выдача оформлена.",
        Result.Busy => "Экземпляр уже выдан.",
        Result.UnknownReader => "Читатель не зарегистрирован.",
        Result.UnknownCopy => "Экземпляр не найден.",
        _ => throw new InvalidOperationException()
    };

    Console.WriteLine($"Б-{copy}, читатель {reader}. {message}");
    if (actual != expected)
        throw new InvalidOperationException($"Ожидалось {expected}, получено {actual}.");
}
