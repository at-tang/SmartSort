using System;
using System.IO;

namespace SmartSort.AI;
using Microsoft.ML.OnnxRuntime;

public class EmbeddingService
{
    private readonly InferenceSession _inferenceSession;

    public EmbeddingService()
    {
        string modelPath = Path.Combine(AppContext.BaseDirectory,"AI", "Models", "model.onnx");
        Console.WriteLine(modelPath);

        if (!File.Exists(modelPath))
        {
            throw new FileNotFoundException($"The model file was not found at: {modelPath}", modelPath);
        }

        using var options = new SessionOptions()
        {
            IntraOpNumThreads = 2,
            InterOpNumThreads = 1,
            ExecutionMode = ExecutionMode.ORT_SEQUENTIAL
        };
        options.AddSessionConfigEntry("session.intra_op.allow_spinning", "0");
        
        _inferenceSession = new InferenceSession(modelPath, options);
    }
    
    public void Dispose()
    {
        _inferenceSession.Dispose();
    }
    
    public string DescribeModel()
    {
        /*
         * Test method
         */
        var inputs = string.Join(", ", _inferenceSession.InputMetadata.Keys);
        var outputs = string.Join(", ", _inferenceSession.OutputMetadata.Keys);
        return $"Inputs: [{inputs}] | Outputs: [{outputs}]";
    }
    
}