using Library.BLL;
using Library.DAL;
using Microsoft.Data.Sqlite;
using NUnit.Framework;

namespace Library.Tests;

[TestFixture]
public class StorageTests
{
    [Test]
    public void FreeCopyBecomesBusy()
    {
        using var store = new LibraryStore();
        var service = new LoanService(store);
        Assert.That(store.HasOpenLoan(102), Is.False);
        Assert.That(service.Issue(102, 2), Is.EqualTo(Result.Issued));
        Assert.That(store.HasOpenLoan(102), Is.True);
        Assert.That(service.Issue(102, 1), Is.EqualTo(Result.Busy));
    }

    [Test]
    public void UnknownCopyIsDifferentFromFreeCopy()
    {
        using var store = new LibraryStore();
        Assert.That(store.HasOpenLoan(999), Is.Null);
        Assert.That(store.HasOpenLoan(102), Is.False);
    }

    [Test]
    public void DatabaseRejectsSecondOpenLoan()
    {
        using var store = new LibraryStore();
        var error = Assert.Throws<SqliteException>(
            () => store.AddLoan(101, 2, 1));
        Assert.That(error!.SqliteExtendedErrorCode, Is.EqualTo(2067));
    }

    [Test]
    public void MissingSchemaFailsClearly()
    {
        var error = Assert.Throws<InvalidOperationException>(
            () => new LibraryStore("missing.sql"));
        Assert.That(error!.Message, Does.Contain("missing.sql"));
    }
}
