using System.Text.Json;
using System.Text.RegularExpressions;
namespace Feedback.Core;
public sealed class TextFeatures
{
    private readonly string[] vocabulary;
    public TextFeatures(string vocabularyPath)
    {
        vocabulary = JsonSerializer.Deserialize<string[]>(File.ReadAllText(vocabularyPath))
            ?? throw new InvalidDataException("Словарь отсутствует.");
        if (vocabulary.Length != ModelSchema.FeatureCount || vocabulary.Any(string.IsNullOrWhiteSpace)
            || vocabulary.Distinct(StringComparer.Ordinal).Count() != vocabulary.Length)
            throw new InvalidDataException("Словарь не соответствует подготовленной модели.");
    }
    public PreparedText Prepare(string text)
    {
        if (string.IsNullOrWhiteSpace(text))
            throw new ArgumentException("Введите отзыв");

        string normalized = text.ToLowerInvariant().Replace('ё', 'е');
        string[] words = Regex.Matches(normalized, "[a-zа-я]+")
            .Select(m => m.Value)
            .ToArray();

        float[] features = new float[ModelSchema.FeatureCount];
        List<string> knownWords = new();
        for (int i = 0; i < vocabulary.Length; i++)
        {
            bool found = false;
            foreach (string w in words)
            {
                if (w == vocabulary[i])
                {
                    found = true;
                    break;
                }
            }

            if (found)
            {
                features[i] = 1f;
                if (!knownWords.Contains(vocabulary[i]))
                    knownWords.Add(vocabulary[i]);
            }
        }

        if (knownWords.Count == 0)
            throw new ArgumentException("Нет известных модели слов");

        return new PreparedText
        {
            Normalized = normalized,
            Words = words,
            KnownWords = knownWords.ToArray(),
            Features = features
        };
    }
}
