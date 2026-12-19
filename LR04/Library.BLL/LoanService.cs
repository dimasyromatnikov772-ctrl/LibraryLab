using Library.DAL;

namespace Library.BLL;

public enum Result { Issued, Busy, UnknownReader, UnknownCopy }

public sealed class LoanService : IDisposable
{
    private readonly LibraryStore store = new();

    public Result Issue(int copyId, int readerId)
    {
        if (!store.ReaderExists(readerId))
            return Result.UnknownReader;

        if (!store.CopyExists(copyId))
            return Result.UnknownCopy;

        if (store.HasOpenLoan(copyId))
            return Result.Busy;

        // В демонстрации выдачу проводит сотрудник с кодом 1.
        store.AddLoan(copyId, readerId, employeeId: 1);
        return Result.Issued;
    }

    public void Dispose() => store.Dispose();
}
