using Microsoft.Data.Sqlite;

namespace Library.DAL;

public sealed class LibraryStore : IDisposable
{
    // У каждого запуска своя учебная база с одинаковыми исходными данными.
    private readonly SqliteConnection db = new("Data Source=:memory:");

    public LibraryStore()
    {
        db.Open();
        using var sql = typeof(LibraryStore).Assembly.GetManifestResourceStream("Schema.sql")
            ?? throw new InvalidOperationException("Не найден ресурс Schema.sql.");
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

    public bool CopyExists(int copyId)
    {
        using var command = db.CreateCommand();
        command.CommandText = "SELECT 1 FROM Copy WHERE Id = $copy";
        command.Parameters.AddWithValue("$copy", copyId);
        return command.ExecuteScalar() is not null;
    }

    public bool HasOpenLoan(int copyId)
    {
        using var command = db.CreateCommand();
        command.CommandText =
            "SELECT 1 FROM Loan WHERE CopyId = $copy AND ReturnedOn IS NULL";
        command.Parameters.AddWithValue("$copy", copyId);
        return command.ExecuteScalar() is not null;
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
