using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Microsoft.ML.OnnxRuntime.Tensors;
using Microsoft.ML.Tokenizers;

namespace SmartSort.AI;
using Microsoft.ML.OnnxRuntime;

public class EmbeddingService
{
    private readonly InferenceSession _inferenceSession;
    private readonly BertTokenizer _tokenizer;
    private readonly object _sessionLock = new();

    public EmbeddingService()
    {
        string modelPath = Path.Combine(AppContext.BaseDirectory,"AI", "EmbeddingModel", "model_qint8_arm64.onnx");
        Console.WriteLine(modelPath);

        if (!File.Exists(modelPath))
        {
            throw new FileNotFoundException($"The model file was not found at: {modelPath}", modelPath);
        }

        using var options = new SessionOptions()
        {
            IntraOpNumThreads = 1,
            InterOpNumThreads = 1,
            ExecutionMode = ExecutionMode.ORT_SEQUENTIAL,
            EnableCpuMemArena = false,
            EnableMemoryPattern = false,
            GraphOptimizationLevel = GraphOptimizationLevel.ORT_ENABLE_BASIC
        };
        options.AddSessionConfigEntry("session.intra_op.allow_spinning", "0");
        
        using var vocabStream = File.OpenRead(
            Path.Combine(AppContext.BaseDirectory, "AI", "EmbeddingModel", "vocab.txt"));
        _tokenizer = BertTokenizer.Create(vocabStream, new BertOptions { LowerCaseBeforeTokenization = true });
        
        _inferenceSession = new InferenceSession(modelPath, options);
    }
    
    public void Dispose()
    {
        _inferenceSession.Dispose();
    }
    
    private (long[] InputIds, long[] AttentionMask, long[] TokenTypeIds) Tokenize(string text, int maxLen = 256)
    {
        var ids = _tokenizer.EncodeToIds(text)
            .Take(maxLen)
            .Select(id => (long)id)
            .ToArray();

        var mask = Enumerable.Repeat(1L, ids.Length).ToArray();
        var types = new long[ids.Length];
        return (ids, mask, types);
    }
    
    public float[] Embed(string text)
    {
        if (string.IsNullOrWhiteSpace(text))
            throw new ArgumentException("Text cannot be empty.", nameof(text));

        var (inputIds, attentionMask, tokenTypeIds) = Tokenize(text);
        int seqLen = inputIds.Length;
        int[] shape = [1, seqLen];

        var inputs = new List<NamedOnnxValue>(3)
        {
            NamedOnnxValue.CreateFromTensor("input_ids", new DenseTensor<long>(inputIds, shape)),
            NamedOnnxValue.CreateFromTensor("attention_mask", new DenseTensor<long>(attentionMask, shape)),
            NamedOnnxValue.CreateFromTensor("token_type_ids", new DenseTensor<long>(tokenTypeIds, shape))
        };

        Tensor<float> hiddenState;
        lock (_sessionLock)
        {
            using var results = _inferenceSession.Run(inputs);
            hiddenState = results.First(r => r.Name == "last_hidden_state").AsTensor<float>().Clone();
        }

        float[] pooled = MeanPool(hiddenState, attentionMask);
        NormalizeInPlace(pooled);
        return pooled;
    }
    


    private static float[] MeanPool(Tensor<float> hiddenState, long[] attentionMask)
    {
        int seqLen = hiddenState.Dimensions[1];
        int hiddenSize = hiddenState.Dimensions[2];
        var pooled = new float[hiddenSize];
        float activeTokens = 0f;

        for (int t = 0; t < seqLen; t++)
        {
            if (attentionMask[t] == 0)
                continue;

            activeTokens += 1f;
            for (int d = 0; d < hiddenSize; d++)
                pooled[d] += hiddenState[0, t, d];
        }

        float inv = activeTokens > 0f ? 1f / activeTokens : 1f;
        for (int d = 0; d < hiddenSize; d++)
            pooled[d] *= inv;

        return pooled;
    }
    
    public static float CosineSimilarity(ReadOnlySpan<float> a, ReadOnlySpan<float> b)
    {
        if (a.Length != b.Length)
            throw new ArgumentException("Vectors must have the same length.");

        float dot = 0f;
        for (int i = 0; i < a.Length; i++)
            dot += a[i] * b[i];

        return dot;
    }
    
    
    private static void NormalizeInPlace(float[] vector)
    {
        float sumSq = 0f;
        for (int i = 0; i < vector.Length; i++)
            sumSq += vector[i] * vector[i];

        float norm = MathF.Sqrt(sumSq);
        if (norm == 0f)
            return;

        float inv = 1f / norm;
        for (int i = 0; i < vector.Length; i++)
            vector[i] *= inv;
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