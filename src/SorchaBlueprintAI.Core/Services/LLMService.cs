using LLama;
using LLama.Common;
using SorchaBlueprintAI.Core.Models;

namespace SorchaBlueprintAI.Core.Services;

/// <summary>
/// Wrapper around LLamaSharp for LLM interactions
/// </summary>
public class LLMService : IDisposable
{
    private readonly LLamaWeights _model;
    private readonly LLamaContext _context;
    private readonly IInferenceParams _inferenceParams;

    public LLMService(string modelPath, int contextSize = 4096, int gpuLayerCount = 0)
    {
        var parameters = new ModelParams(modelPath)
        {
            ContextSize = (uint)contextSize,
            GpuLayerCount = gpuLayerCount, // 0 = CPU only, increase for GPU
            Seed = 42 // Fixed seed for reproducibility in testing
        };

        _model = LLamaWeights.LoadFromFile(parameters);
        _context = _model.CreateContext(parameters);

        _inferenceParams = new InferenceParams
        {
            Temperature = 0.1f,
            MaxTokens = 2048,
            AntiPrompts = new List<string> { "</blueprint>", "Human:", "User:" }
        };
    }

    /// <summary>
    /// Generate text from a prompt using the LLM
    /// </summary>
    public async Task<string> GenerateAsync(string prompt, int maxTokens = 2048, double temperature = 0.1)
    {
        var executor = new InstructExecutor(_context);

        _inferenceParams.Temperature = (float)temperature;
        _inferenceParams.MaxTokens = maxTokens;

        var result = new List<string>();

        await foreach (var text in executor.InferAsync(prompt, _inferenceParams))
        {
            result.Add(text);
        }

        return string.Join("", result);
    }

    /// <summary>
    /// Check if model is loaded and ready
    /// </summary>
    public bool IsReady => _model != null && _context != null;

    public void Dispose()
    {
        _context?.Dispose();
        _model?.Dispose();
    }
}
