using Library.BLL;
using Microsoft.Data.Sqlite;
using NSubstitute;
using NUnit.Framework;

namespace Library.Tests;

[TestFixture]
public class LoanTests
{
    private ILoanStore store = null!;
    private LoanService service = null!;

    [SetUp]
    public void SetUp()
    {
        store = Substitute.For<ILoanStore>();
        service = new LoanService(store);
        store.ReaderExists(2).Returns(true);
        store.HasOpenLoan(102).Returns(false);
    }

    [Test, Category("Baseline")]
    public void FreeCopyIsIssuedOnce()
    {
        var result = service.Issue(102, 2);
        Assert.That(result, Is.EqualTo(Result.Issued));
        store.Received(1).AddLoan(102, 2, 1);
    }

    [Test]
    public void UnknownReaderStopsLookup()
    {
        store.ReaderExists(9).Returns(false);
        var result = service.Issue(102, 9);
        Assert.That(result, Is.EqualTo(Result.UnknownReader));
        store.DidNotReceive().HasOpenLoan(Arg.Any<int>());
        store.DidNotReceiveWithAnyArgs().AddLoan(0, 0, 0);
    }

    [TestCase(null, Result.UnknownCopy)]
    [TestCase(true, Result.Busy)]
    public void UnavailableCopyIsNotIssued(bool? busy, Result expected)
    {
        store.HasOpenLoan(101).Returns(busy);
        Assert.That(service.Issue(101, 2), Is.EqualTo(expected));
        store.DidNotReceiveWithAnyArgs().AddLoan(0, 0, 0);
    }

    [Test]
    public void ReadFailureStopsIssue()
    {
        store.ReaderExists(2).Returns<bool>(
            _ => throw new SqliteException("Ошибка чтения", 10));
        Assert.That(service.Issue(102, 2), Is.EqualTo(Result.StorageError));
        store.DidNotReceiveWithAnyArgs().AddLoan(0, 0, 0);
    }

    [Test]
    public void WriteFailureDoesNotReportSuccess()
    {
        store.When(s => s.AddLoan(102, 2, 1))
            .Do(_ => throw new SqliteException("Ошибка записи", 10));
        Assert.That(service.Issue(102, 2), Is.EqualTo(Result.StorageError));
        store.Received(1).AddLoan(102, 2, 1);
    }
}
