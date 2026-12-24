using Microsoft.Data.Sqlite;
namespace RaceLog;



public class RaceRepository
{
    private readonly string _connectionString;

    public RaceRepository(string dbPath)
    {
        var builder = new SqliteConnectionStringBuilder { DataSource = dbPath };
        _connectionString = builder.ConnectionString;
        Initialize();
    }

    private void Initialize()
    {
        using var connection = new SqliteConnection(_connectionString);
        connection.Open();
        using var cmd = connection.CreateCommand();
        cmd.CommandText = @"
            CREATE TABLE IF NOT EXISTS RaceResults(
                Id INTEGER PRIMARY KEY,
                Driver TEXT NOT NULL,
                Car TEXT NOT NULL,
                Track TEXT NOT NULL,
                LapSeconds INTEGER NOT NULL CHECK(LapSeconds BETWEEN 30 AND 600)
            );";
        cmd.ExecuteNonQuery();
    }

    public List<RaceResult> GetAll()
    {
        var result = new List<RaceResult>();
        using var connection = new SqliteConnection(_connectionString);
        connection.Open();
        using var cmd = connection.CreateCommand();
        cmd.CommandText = "SELECT Id, Driver, Car, Track, LapSeconds FROM RaceResults ORDER BY Id;";
        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            result.Add(new RaceResult
            {
                Id = reader.GetInt64(0),
                Driver = reader.GetString(1),
                Car = reader.GetString(2),
                Track = reader.GetString(3),
                LapSeconds = reader.GetInt32(4)
            });
        }
        return result;
    }

    public long Add(RaceResult row)
    {
        RaceRules.Validate(row);
        using var connection = new SqliteConnection(_connectionString);
        connection.Open();
        using var cmd = connection.CreateCommand();
        cmd.CommandText = "INSERT INTO RaceResults(Driver, Car, Track, LapSeconds) VALUES (@d, @c, @t, @l);";
        cmd.Parameters.AddWithValue("@d", row.Driver);
        cmd.Parameters.AddWithValue("@c", row.Car);
        cmd.Parameters.AddWithValue("@t", row.Track);
        cmd.Parameters.AddWithValue("@l", row.LapSeconds);
        cmd.ExecuteNonQuery();

        cmd.CommandText = "SELECT last_insert_rowid();";
        return (long)(cmd.ExecuteScalar() ?? 0L);
    }

    public void Update(RaceResult row)
    {
        RaceRules.Validate(row);
        using var connection = new SqliteConnection(_connectionString);
        connection.Open();
        using var cmd = connection.CreateCommand();
        cmd.CommandText = "UPDATE RaceResults SET Driver=@d, Car=@c, Track=@t, LapSeconds=@l WHERE Id=@id;";
        cmd.Parameters.AddWithValue("@id", row.Id);
        cmd.Parameters.AddWithValue("@d", row.Driver);
        cmd.Parameters.AddWithValue("@c", row.Car);
        cmd.Parameters.AddWithValue("@t", row.Track);
        cmd.Parameters.AddWithValue("@l", row.LapSeconds);
        int affected = cmd.ExecuteNonQuery();
        if (affected != 1) throw new InvalidOperationException("Запись не обновлена");
    }

    public void Delete(long id)
    {
        using var connection = new SqliteConnection(_connectionString);
        connection.Open();
        using var cmd = connection.CreateCommand();
        cmd.CommandText = "DELETE FROM RaceResults WHERE Id=@id;";
        cmd.Parameters.AddWithValue("@id", id);
        cmd.ExecuteNonQuery();
    }

    // Атомарная замена всего журнала. Используется при импорте.
    public void ReplaceAll(List<RaceResult> rows)
    {
        using var connection = new SqliteConnection(_connectionString);
        connection.Open();
        using var transaction = connection.BeginTransaction();
        try
        {
            using (var del = connection.CreateCommand())
            {
                del.Transaction = transaction;
                del.CommandText = "DELETE FROM RaceResults;";
                del.ExecuteNonQuery();
            }
            foreach (var row in rows)
            {
                using var ins = connection.CreateCommand();
                ins.Transaction = transaction;
                ins.CommandText = "INSERT INTO RaceResults(Id, Driver, Car, Track, LapSeconds) VALUES (@id, @d, @c, @t, @l);";
                ins.Parameters.AddWithValue("@id", row.Id);
                ins.Parameters.AddWithValue("@d", row.Driver);
                ins.Parameters.AddWithValue("@c", row.Car);
                ins.Parameters.AddWithValue("@t", row.Track);
                ins.Parameters.AddWithValue("@l", row.LapSeconds);
                ins.ExecuteNonQuery();
            }
            transaction.Commit();
        }
        catch
        {
            // using + отсутствие Commit → автоматический откат
            throw;
        }
    }
}
