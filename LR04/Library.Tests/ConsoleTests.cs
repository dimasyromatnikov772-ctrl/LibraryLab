using Library.BLL;
using Library.UI;
using NSubstitute;
using NUnit.Framework;

namespace Library.Tests;

[TestFixture]
public class ConsoleTests
{
    [TestCase(Result.Issued, "Выдача оформлена.")]
    [TestCase(Result.Busy, "Экземпляр уже выдан.")]
    [TestCase(Result.UnknownReader, "Читатель не зарегистрирован.")]
    [TestCase(Result.UnknownCopy, "Экземпляр не найден.")]
    [TestCase(Result.StorageError, "Ошибка базы данных.")]
    public void MessageMatchesResult(Result result, string expected)
    {
        Assert.That(Program.Message(result), Is.EqualTo(expected));
    }

    [Test]
    public void InvalidCodeIsRejected()
    {
        Assert.Throws<ArgumentOutOfRangeException>(
            () => Program.Message((Result)99));
    }

    [Test]
    public void UnexpectedResultBreaksDemo()
    {
        var store = Substitute.For<ILoanStore>();
        store.ReaderExists(9).Returns(false);
        var service = new LoanService(store);
        Assert.Throws<InvalidOperationException>(
            () => Program.Check(service, 102, 9, Result.Issued));
    }

    [Test]
    public void FiveOriginalExamplesStillPass()
    {
        Assert.DoesNotThrow(Program.Main);
    }
}
