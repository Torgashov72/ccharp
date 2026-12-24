namespace PilotNotes.Core;

public static class NoteRules
{
    // Удаляет пробелы по краям. Для пустого/пробельного текста выбрасывает ArgumentException.
    public static string CleanText(string text)
    {
        if (text == null) throw new ArgumentException("Введите заметку");
        var trimmed = text.Trim();
        if (trimmed.Length == 0) throw new ArgumentException("Введите заметку");
        return trimmed;
    }

    // Находит максимальный Id в списке и прибавляет 1. Для пустого списка возвращает 1.
    public static long NextId(List<Note> notes)
    {
        if (notes == null || notes.Count == 0) return 1;
        long max = 0;
        foreach (var n in notes)
            if (n.Id > max) max = n.Id;
        return max + 1;
    }

    // Поиск подстроки без учёта регистра. Пустой запрос возвращает все заметки.
    public static List<Note> Find(List<Note> notes, string query)
    {
        if (notes == null) return new List<Note>();
        var q = (query ?? "").Trim();
        if (q.Length == 0) return new List<Note>(notes);
        return notes
            .Where(n => n.Text.Contains(q, StringComparison.OrdinalIgnoreCase))
            .ToList();
    }

    // Проверка импортируемой копии: каждая заметка с положительным Id, без повторов.
    public static void ValidateCopy(List<Note> notes)
    {
        if (notes == null) throw new ArgumentException("Пустая копия");
        var seen = new List<long>();
        foreach (var n in notes)
        {
            if (n == null) throw new ArgumentException("Пустая заметка");
            if (n.Id <= 0) throw new ArgumentException($"Недопустимый Id: {n.Id}");
            if (string.IsNullOrWhiteSpace(n.Text)) throw new ArgumentException("Пустой текст заметки");
            if (seen.Contains(n.Id)) throw new ArgumentException($"Повтор Id: {n.Id}");
            seen.Add(n.Id);
        }
    }
}
