namespace RaceLog;

public static class RaceRules
{
    public const int MinLapSeconds = 30;
    public const int MaxLapSeconds = 600;

    public static readonly string[] Cars = { "Street", "Sport", "Prototype" };
    public static readonly string[] Tracks = { "Учебный овал", "Городское кольцо", "Спринт" };

    // Проверка одной записи. Выбрасывает ArgumentException с понятным текстом.
    public static void Validate(RaceResult row)
    {
        if (row == null) throw new ArgumentException("Запись отсутствует");
        if (string.IsNullOrWhiteSpace(row.Driver))
            throw new ArgumentException("Введите имя пилота");
        if (!Cars.Contains(row.Car))
            throw new ArgumentException("Неизвестный автомобиль");
        if (!Tracks.Contains(row.Track))
            throw new ArgumentException("Неизвестная трасса");
        if (row.LapSeconds < MinLapSeconds || row.LapSeconds > MaxLapSeconds)
            throw new ArgumentException($"Время должно быть от {MinLapSeconds} до {MaxLapSeconds} секунд");
    }

    // Проверка импортируемого списка: каждая запись + уникальные положительные Id.
    public static void ValidateImport(List<RaceResult> rows)
    {
        if (rows == null) throw new ArgumentException("Пустой файл импорта");
        var seenIds = new List<long>();
        foreach (var row in rows)
        {
            Validate(row);
            if (row.Id <= 0) throw new ArgumentException($"Недопустимый Id: {row.Id}");
            if (seenIds.Contains(row.Id)) throw new ArgumentException($"Повтор Id: {row.Id}");
            seenIds.Add(row.Id);
        }
    }
}
