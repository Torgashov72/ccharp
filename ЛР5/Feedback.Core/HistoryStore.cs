using System.Text.Json;
namespace Feedback.Core;
public sealed class HistoryStore
{
    private readonly string path;
    public HistoryStore(string historyPath) => path = historyPath;
    public static void Validate(List<PredictionRecord>? rows)
    {
        if (rows is null) throw new InvalidDataException("В истории отсутствует список.");
        foreach (PredictionRecord? row in rows)
        {
            if (row is null || string.IsNullOrWhiteSpace(row.Text)
                || (row.Engine != "ONNX Runtime" && row.Engine != "ML.NET")
                || !float.IsFinite(row.PositiveProbability)
                || row.PositiveProbability < 0 || row.PositiveProbability > 1
                || !double.IsFinite(row.InferenceMilliseconds) || row.InferenceMilliseconds < 0
                || row.Label != (row.PositiveProbability >= 0.5f ? "Позитив" : "Негатив"))
                throw new InvalidDataException("В истории есть неверная запись.");
        }
    }
    public async Task<List<PredictionRecord>> LoadAsync(CancellationToken token)
    {
        token.ThrowIfCancellationRequested();
        if (!File.Exists(path)) return new List<PredictionRecord>();

        await using FileStream stream = new FileStream(
            path, FileMode.Open, FileAccess.Read, FileShare.Read,
            4096, FileOptions.Asynchronous);
        List<PredictionRecord>? loaded = await JsonSerializer.DeserializeAsync<List<PredictionRecord>>(
            stream, cancellationToken: token).ConfigureAwait(false);
        Validate(loaded);
        return loaded!;
    }
    public async Task SaveAsync(List<PredictionRecord> snapshot, CancellationToken token)
    {
        token.ThrowIfCancellationRequested();
        Validate(snapshot);

        string? folder = Path.GetDirectoryName(path);
        if (!string.IsNullOrEmpty(folder))
            Directory.CreateDirectory(folder);

        string temporary = Path.Combine(folder ?? ".", Path.GetRandomFileName());
        try
        {
            await using (FileStream stream = new FileStream(
                temporary, FileMode.CreateNew, FileAccess.Write, FileShare.None,
                4096, FileOptions.Asynchronous))
            {
                await JsonSerializer.SerializeAsync(
                    stream, snapshot, new JsonSerializerOptions { WriteIndented = true }, token)
                    .ConfigureAwait(false);
                await stream.FlushAsync(token).ConfigureAwait(false);
            }

            token.ThrowIfCancellationRequested();
            File.Move(temporary, path, overwrite: true);
        }
        finally
        {
            try { if (File.Exists(temporary)) File.Delete(temporary); }
            catch { /* ошибка уборки не скрывает основную */ }
        }
    }
}
