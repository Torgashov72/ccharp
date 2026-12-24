namespace RaceLog;

using System.Text.Json;
using Microsoft.Data.Sqlite;

public class RaceTransfer
{
    public Task<List<RaceResult>> LoadAsync(
        string sourcePath,
        bool slowMode,
        IProgress<WorkProgress> progress,
        CancellationToken token)
    {
        return Task.Run(() =>
        {
            token.ThrowIfCancellationRequested();

            if (!File.Exists(sourcePath))
                throw new FileNotFoundException("Источник не найден", sourcePath);

            var builder = new SqliteConnectionStringBuilder
            {
                DataSource = sourcePath,
                Mode = SqliteOpenMode.ReadOnly
            };
            using var connection = new SqliteConnection(builder.ConnectionString);
            connection.Open();

            long total;
            using (var countCmd = connection.CreateCommand())
            {
                countCmd.CommandText = "SELECT COUNT(*) FROM RaceResults;";
                total = (long)countCmd.ExecuteScalar()!;
            }

            progress.Report(new WorkProgress("Чтение", 0, total));

            using var transaction = connection.BeginTransaction(deferred: true);
            using var cmd = connection.CreateCommand();
            cmd.Transaction = transaction;
            cmd.CommandText = "SELECT Id, Driver, Car, Track, LapSeconds FROM RaceResults ORDER BY Id;";
            using var reader = cmd.ExecuteReader();

            var result = new List<RaceResult>();
            long done = 0;
            while (reader.Read())
            {
                token.ThrowIfCancellationRequested();

                if (slowMode)
                {
                    Thread.Sleep(50);
                    token.ThrowIfCancellationRequested();
                }

                var row = new RaceResult
                {
                    Id = reader.GetInt64(0),
                    Driver = reader.GetString(1),
                    Car = reader.GetString(2),
                    Track = reader.GetString(3),
                    LapSeconds = reader.GetInt32(4)
                };
                result.Add(row);
                done++;
                progress.Report(new WorkProgress("Чтение", done, total));
            }

            token.ThrowIfCancellationRequested();
            progress.Report(new WorkProgress("Чтение", total, total));
            return result;
        }, token);
    }

    public async Task<long> ExportAsync(
        string sourcePath,
        string targetPath,
        bool slowMode,
        IProgress<WorkProgress> progress,
        CancellationToken token)
    {
        var fullSource = Path.GetFullPath(sourcePath);
        var fullTarget = Path.GetFullPath(targetPath);
        if (fullSource.Equals(fullTarget, StringComparison.OrdinalIgnoreCase))
            throw new InvalidOperationException("Нельзя перезаписать базу данных");

        // 1. Читаем весь источник (тем же методом, что и для загрузки)
        var rows = await LoadAsync(sourcePath, slowMode, progress, token).ConfigureAwait(false);

        // 2. Стадия записи — неизвестный объём, Marquee в UI
        progress.Report(new WorkProgress("Запись копии", 0, 0));

        // 3. Создаём ВРЕМЕННОЕ сохранение рядом с целевым
        var targetDir = Path.GetDirectoryName(fullTarget) ?? ".";
        var temporary = Path.Combine(targetDir, Path.GetRandomFileName());

        try
        {
            await using (var stream = new FileStream(
                temporary, FileMode.CreateNew, FileAccess.Write, FileShare.None,
                81920, FileOptions.Asynchronous))
            {
                var options = new JsonSerializerOptions { WriteIndented = true };
                await JsonSerializer.SerializeAsync(
                    stream, rows, options, token).ConfigureAwait(false);
                await stream.FlushAsync(token).ConfigureAwait(false);
            }

            token.ThrowIfCancellationRequested();

            // 4. Только после успешной записи заменяем целевой файл
            File.Move(temporary, fullTarget, overwrite: true);
            return rows.Count;
        }
        finally
        {
            try { if (File.Exists(temporary)) File.Delete(temporary); }
            catch { /* ошибка уборки не скрывает основную */ }
        }
    }
}
