namespace PilotNotes.Core;

public class JsonNoteStore : INoteStore
{
    private readonly string _path;
    public JsonNoteStore(string folder, string fileName = "notes.json")
    {
        Directory.CreateDirectory(folder);
        _path = System.IO.Path.Combine(folder, fileName);
    }

    public string Path => _path;

    public List<Note> Load()
    {
        if (!File.Exists(_path)) return new List<Note>();
        try
        {
            var text = File.ReadAllText(_path);
            var list = System.Text.Json.JsonSerializer.Deserialize<List<Note>>(text);
            if (list == null) throw new InvalidOperationException("Не удалось прочитать JSON");
            NoteRules.ValidateCopy(list);
            return list;
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException("Ошибка чтения: " + ex.Message);
        }
    }

    public void Save(List<Note> notes)
    {
        if (notes == null) throw new ArgumentException("Список отсутствует");
        NoteRules.ValidateCopy(notes);
        var options = new System.Text.Json.JsonSerializerOptions { WriteIndented = true };
        var text = System.Text.Json.JsonSerializer.Serialize(notes, options);
        File.WriteAllText(_path, text);
    }
}
