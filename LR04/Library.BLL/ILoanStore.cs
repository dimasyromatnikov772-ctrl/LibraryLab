namespace Library.BLL;

public interface ILoanStore
{
    bool ReaderExists(int readerId);

    // null — нет экземпляра, true — занят, false — свободен.
    bool? HasOpenLoan(int copyId);

    void AddLoan(int copyId, int readerId, int employeeId);
}
