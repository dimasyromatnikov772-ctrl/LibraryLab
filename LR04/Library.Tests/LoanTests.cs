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
}
