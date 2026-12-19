using Library.BLL;
using Microsoft.Data.Sqlite;

namespace Library.DAL;

public sealed class LibraryStore : ILoanStore, IDisposable
{
    // У каждого запуска своя учебная база с одинаковыми исходными данными.
    private readonly SqliteConnection db = new("Data Source=:memory:");

    public LibraryStore(string resource = "Schema.sql")
    {
        using var sql = typeof(LibraryStore).Assembly
            .GetManifestResourceStream(resource)
            ?? throw new InvalidOperationException($"Не найден ресурс {resource}.");
        db.Open();
        using var reader = new StreamReader(sql);
        using var command = db.CreateCommand();
        command.CommandText = reader.ReadToEnd();
        command.ExecuteNonQuery();
    }

    public bool ReaderExists(int readerId)
    {
        using var command = db.CreateCommand();
        command.CommandText = "SELECT 1 FROM Reader WHERE Id = $reader";
        command.Parameters.AddWithValue("$reader", readerId);
        return command.ExecuteScalar() is not null;
    }

    public bool? HasOpenLoan(int copyId)
    {
        using var command = db.CreateCommand();
        command.CommandText = """
            SELECT EXISTS (
                SELECT 1 FROM Loan
                WHERE CopyId = c.Id AND ReturnedOn IS NULL
            )
            FROM Copy AS c WHERE c.Id = $copy
            """;
        command.Parameters.AddWithValue("$copy", copyId);
        object? value = command.ExecuteScalar();
        if (value is null)
            return null;
        return (long)value == 1;
    }

    public void AddLoan(int copyId, int readerId, int employeeId)
    {
        using var command = db.CreateCommand();
        command.CommandText = """
            INSERT INTO Loan (CopyId, ReaderId, EmployeeId)
            VALUES ($copy, $reader, $employee)
            """;
        command.Parameters.AddWithValue("$copy", copyId);
        command.Parameters.AddWithValue("$reader", readerId);
        command.Parameters.AddWithValue("$employee", employeeId);
        command.ExecuteNonQuery();
    }

    public void Dispose() => db.Dispose();
}
