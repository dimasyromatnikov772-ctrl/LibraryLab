using Microsoft.Data.Sqlite;

public record UserInput(string? Login, string? PassHash);
public record PublicUser(long Id, string Login);

public sealed class UserStore
{
    private readonly string connectionString;

    public UserStore(string file)
    {
        connectionString = new SqliteConnectionStringBuilder
        {
            DataSource = file, Pooling = false
        }.ToString();
        using var db = Open();
        using var cmd = db.CreateCommand();
        cmd.CommandText = """
            CREATE TABLE IF NOT EXISTS "User" (
                Id INTEGER PRIMARY KEY,
                Login TEXT NOT NULL COLLATE NOCASE UNIQUE,
                PassHash TEXT NOT NULL
            );
            """;
        cmd.ExecuteNonQuery();
    }

    private SqliteConnection Open()
    {
        var db = new SqliteConnection(connectionString);
        db.Open();
        return db;
    }

    public PublicUser? Get(long id)
    {
        using var db = Open();
        using var cmd = db.CreateCommand();
        cmd.CommandText = "SELECT Login FROM User WHERE Id = $id";
        cmd.Parameters.AddWithValue("$id", id);
        return cmd.ExecuteScalar() is string login
            ? new PublicUser(id, login) : null;
    }

    public long? Save(long? id, string login, string hash)
    {
        using var db = Open();
        using var cmd = db.CreateCommand();
        if (id is null)
        {
            cmd.CommandText = """
                INSERT INTO User (Login, PassHash)
                VALUES ($login, $hash) RETURNING Id
                """;
        }
        else
        {
            cmd.CommandText = """
                UPDATE User SET Login = $login, PassHash = $hash
                WHERE Id = $id RETURNING Id
                """;
            cmd.Parameters.AddWithValue("$id", id.Value);
        }
        cmd.Parameters.AddWithValue("$login", login);
        cmd.Parameters.AddWithValue("$hash", hash);
        return cmd.ExecuteScalar() as long?;
    }

    public bool Delete(long id)
    {
        using var db = Open();
        using var cmd = db.CreateCommand();
        cmd.CommandText = "DELETE FROM User WHERE Id = $id";
        cmd.Parameters.AddWithValue("$id", id);
        return cmd.ExecuteNonQuery() == 1;
    }
}
