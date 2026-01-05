using System.Diagnostics;
using System.Text.Json;
using SorchaBlueprintAI.Core.Models;
using SorchaBlueprintAI.Core.Validation;

namespace SorchaBlueprintAI.Core.Services;

/// <summary>
/// Main service for generating Blueprints from natural language requirements
/// </summary>
public class BlueprintGenerator
{
    private readonly LLMService _llmService;
    private readonly BlueprintValidator _validator;
    private readonly List<Example> _trainingExamples;

    public BlueprintGenerator(LLMService llmService, BlueprintValidator validator, List<Example>? trainingExamples = null)
    {
        _llmService = llmService;
        _validator = validator;
        _trainingExamples = trainingExamples ?? new List<Example>();
    }

    /// <summary>
    /// Generate a Blueprint from a natural language requirement
    /// </summary>
    public async Task<GenerationResult> GenerateAsync(GenerationRequest request)
    {
        var stopwatch = Stopwatch.StartNew();
        var result = new GenerationResult();

        try
        {
            // Build prompt with few-shot examples
            var prompt = BuildPrompt(request);

            // Generate Blueprint JSON from LLM
            var llmOutput = await _llmService.GenerateAsync(
                prompt,
                request.MaxTokens,
                request.Temperature
            );

            if (string.IsNullOrWhiteSpace(llmOutput))
            {
                result.Success = false;
                result.ErrorMessage = "LLM returned empty output";
                return result;
            }

            // Extract JSON from response
            var blueprintJson = ExtractJson(llmOutput);

            if (string.IsNullOrWhiteSpace(blueprintJson))
            {
                result.Success = false;
                result.ErrorMessage = "Failed to extract valid JSON from LLM output";
                return result;
            }

            // Parse to Blueprint object
            var blueprint = JsonSerializer.Deserialize<Blueprint>(blueprintJson);

            if (blueprint == null)
            {
                result.Success = false;
                result.ErrorMessage = "Failed to deserialize Blueprint JSON";
                return result;
            }

            // Validate Blueprint
            var validationResult = _validator.Validate(blueprint);
            result.ValidationWarnings = validationResult.Warnings;

            if (!validationResult.IsValid)
            {
                result.Success = false;
                result.ErrorMessage = $"Blueprint validation failed: {string.Join(", ", validationResult.Errors)}";
                result.Blueprint = blueprint; // Return anyway for debugging
                return result;
            }

            result.Success = true;
            result.Blueprint = blueprint;
        }
        catch (Exception ex)
        {
            result.Success = false;
            result.ErrorMessage = $"Generation error: {ex.Message}";
        }
        finally
        {
            stopwatch.Stop();
            result.GenerationTime = stopwatch.Elapsed;
        }

        return result;
    }

    private string BuildPrompt(GenerationRequest request)
    {
        var examples = request.FewShotExamples ?? _trainingExamples;
        var examplesText = string.Join("\n\n", examples.Select(FormatExample));

        return $@"You are a Blueprint generation assistant. Generate a valid Sorcha Blueprint JSON from the given requirement.

A Blueprint consists of:
- id: unique identifier
- description: what the blueprint does
- steps: array of steps, each with:
  - id: unique identifier
  - action: one of [select, transform, disclose, verify, compute, filter]
  - parameters: key-value pairs specific to the action
  - condition: optional conditional expression

Examples:
{examplesText}

Now generate a Blueprint for this requirement:
<requirement>{request.Requirement}</requirement>

Output only valid JSON with no explanation:
<blueprint>";
    }

    private string FormatExample(Example example)
    {
        var blueprintJson = JsonSerializer.Serialize(example.Blueprint, new JsonSerializerOptions 
        { 
            WriteIndented = true 
        });

        return $@"<requirement>{example.Requirement}</requirement>
<blueprint>{blueprintJson}</blueprint>";
    }

    private string ExtractJson(string llmOutput)
    {
        // Try to extract JSON between <blueprint> tags first
        var startTag = "<blueprint>";
        var endTag = "</blueprint>";
        var startIndex = llmOutput.IndexOf(startTag);
        
        if (startIndex >= 0)
        {
            startIndex += startTag.Length;
            var endIndex = llmOutput.IndexOf(endTag, startIndex);
            if (endIndex > startIndex)
            {
                return llmOutput.Substring(startIndex, endIndex - startIndex).Trim();
            }
        }

        // Fallback: try to find JSON object boundaries
        var jsonStart = llmOutput.IndexOf('{');
        var jsonEnd = llmOutput.LastIndexOf('}');
        
        if (jsonStart >= 0 && jsonEnd > jsonStart)
        {
            return llmOutput.Substring(jsonStart, jsonEnd - jsonStart + 1).Trim();
        }

        return string.Empty;
    }
}
