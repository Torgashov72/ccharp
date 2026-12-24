namespace RaceLog;

using System.Text.Json;
using System.Xml;
using System.Xml.Serialization;

public static class RaceTransfer
{
    public static void SaveJson(string path, List<RaceResult> rows)
    {
        var options = new JsonSerializerOptions { WriteIndented = true };
        string text = JsonSerializer.Serialize(rows, options);
        File.WriteAllText(path, text);
    }

    public static void SaveXml(string path, List<RaceResult> rows)
    {
        var serializer = new XmlSerializer(typeof(List<RaceResult>));
        using var stream = File.Create(path);
        serializer.Serialize(stream, rows);
    }

    public static List<RaceResult> LoadJson(string path)
    {
        string text = File.ReadAllText(path);
        var result = JsonSerializer.Deserialize<List<RaceResult>>(text);
        if (result == null) throw new InvalidOperationException("Не удалось прочитать JSON");
        return result;
    }

    public static List<RaceResult> LoadXml(string path)
    {
        var settings = new XmlReaderSettings
        {
            DtdProcessing = DtdProcessing.Prohibit,
            XmlResolver = null
        };
        using var reader = XmlReader.Create(path, settings);
        var serializer = new XmlSerializer(typeof(List<RaceResult>));
        var obj = serializer.Deserialize(reader) as List<RaceResult>;
        if (obj == null) throw new InvalidOperationException("Не удалось прочитать XML");
        return obj;
    }
}
