using Microsoft.ML.OnnxRuntime;
namespace Feedback.Core;
public sealed class OnnxScorer : IScorer
{
    private readonly InferenceSession session;
    public OnnxScorer(string modelPath)
    {
        session = new InferenceSession(modelPath);
        try
        {
            if (!session.InputMetadata.TryGetValue(ModelSchema.InputName, out NodeMetadata? input)
                || !input.Dimensions.SequenceEqual(new[] { 1, ModelSchema.FeatureCount })
                || !session.OutputMetadata.ContainsKey(ModelSchema.OutputName))
                throw new InvalidDataException("Имена или размеры входа модели не совпадают с заданием.");
        }
        catch { session.Dispose(); throw; }
    }
    public float Predict(float[] features)
    {
        if (features is null || features.Length != ModelSchema.FeatureCount)
            throw new ArgumentException($"Ожидается {ModelSchema.FeatureCount} признаков");

        using var input = OrtValue.CreateTensorValueFromMemory(
            features, new long[] { 1, ModelSchema.FeatureCount });
        using var options = new RunOptions();
        using var outputs = session.Run(
            options,
            new[] { ModelSchema.InputName },
            new[] { input },
            new[] { ModelSchema.OutputName });

        var span = outputs[0].GetTensorDataAsSpan<float>();
        return span[0];
    }
    public void Dispose() => session.Dispose();
}
