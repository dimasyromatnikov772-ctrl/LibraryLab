using System.Data.Common;

namespace Library.BLL;

public enum Result
{
    Issued, Busy, UnknownReader, UnknownCopy, StorageError
}

public sealed class LoanService(ILoanStore store)
{
    public Result Issue(int copyId, int readerId)
    {
        try
        {
            if (!store.ReaderExists(readerId))
                return Result.UnknownReader;

            bool? busy = store.HasOpenLoan(copyId);
            if (busy is null)
                return Result.UnknownCopy;
            if (busy.Value)
                return Result.Busy;

            // В демонстрации выдачу проводит сотрудник с кодом 1.
            store.AddLoan(copyId, readerId, employeeId: 1);
            return Result.Issued;
        }
        catch (DbException)
        {
            return Result.StorageError;
        }
    }
}
