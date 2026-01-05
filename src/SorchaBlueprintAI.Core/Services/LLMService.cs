using LLama;
using LLama.Common;
using LLama.Sampling;
using SorchaBlueprintAI.Core.Models;

namespace SorchaBlueprintAI.Core.Services;

/// <summary>
/// Wrapper around LLamaSharp for LLM interactions
/// </summary>
public class LLMService : IDisposable
{
    private readonly LLamaWeights _model;
    private readonly ModelParams _modelParams;

    public LLMService(string modelPath, int contextSize = 4096, int gpuLayerCount = 0)
    {
        _modelParams = new ModelParams(modelPath)
        {
            ContextSize = (uint)contextSize,
            GpuLayerCount = gpuLayerCount // 0 = CPU only, increase for GPU
        };

        _model = LLamaWeights.LoadFromFile(_modelParams);
    }

    /// <summary>
    /// Generate text from a prompt using the LLM
    /// </summary>
    public async Task<string> GenerateAsync(string prompt, int maxTokens = 2048, double temperature = 0.1)
    {
        if (_model == null)
        {
            throw new InvalidOperationException("LLM model is not initialized");
        }

        var executor = new StatelessExecutor(_model, _modelParams);

        // Create a new InferenceParams for each call
        var inferenceParams = new InferenceParams
        {
            MaxTokens = maxTokens,
            AntiPrompts = new List<string> { "</blueprint>", "Human:", "User:" },
            SamplingPipeline = new DefaultSamplingPipeline
            {
                Temperature = (float)temperature
            }
        };

        var result = new List<string>();

        try
        {
            await foreach (var text in executor.InferAsync(prompt, inferenceParams, CancellationToken.None))
            {
                if (text != null)
                {
                    result.Add(text);
                }
            }
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException($"LLM inference failed: {ex.Message}", ex);
        }

        return string.Join("", result);
    }

    /// <summary>
    /// Check if model is loaded and ready
    /// </summary>
    public bool IsReady => _model != null;

    public void Dispose()
    {
        _model?.Dispose();
    }
}
