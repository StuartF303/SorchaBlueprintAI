using System.Text.Json;
using SorchaBlueprintAI.Core.Models;
using SorchaBlueprintAI.Core.Services;
using SorchaBlueprintAI.Core.Validation;

namespace SorchaBlueprintAI.Console;

class Program
{
    static async Task Main(string[] args)
    {
        System.Console.WriteLine("=== Sorcha Blueprint AI - PoC ===\n");

        // Check for model path argument
        if (args.Length == 0)
        {
            System.Console.WriteLine("Usage: SorchaBlueprintAI.Console <path-to-model.gguf>");
            System.Console.WriteLine("\nExample:");
            System.Console.WriteLine("  SorchaBlueprintAI.Console ./models/codellama-7b-instruct.Q4_K_M.gguf");
            System.Console.WriteLine("\nDownload models from:");
            System.Console.WriteLine("  https://huggingface.co/TheBloke/CodeLlama-7B-Instruct-GGUF");
            return;
        }

        var modelPath = args[0];

        if (!File.Exists(modelPath))
        {
            System.Console.WriteLine($"Error: Model file not found at '{modelPath}'");
            return;
        }

        System.Console.WriteLine($"Loading model from: {modelPath}");
        System.Console.WriteLine("This may take a minute...\n");

        try
        {
            // Load training examples
            var examplesPath = Path.Combine(AppContext.BaseDirectory, "training-examples.json");
            var examples = LoadTrainingExamples(examplesPath);
            System.Console.WriteLine($"Loaded {examples.Count} training examples\n");

            // Initialize services
            using var llmService = new LLMService(modelPath, contextSize: 4096, gpuLayerCount: 0);
            var validator = new BlueprintValidator();
            var generator = new BlueprintGenerator(llmService, validator, examples);

            System.Console.WriteLine("✓ Model loaded and ready\n");

            // Interactive loop
            while (true)
            {
                System.Console.WriteLine("Enter a requirement (or 'quit' to exit):");
                System.Console.Write("> ");
                var requirement = System.Console.ReadLine();

                if (string.IsNullOrWhiteSpace(requirement) || requirement.ToLower() == "quit")
                {
                    break;
                }

                System.Console.WriteLine("\nGenerating Blueprint...");

                var request = new GenerationRequest
                {
                    Requirement = requirement,
                    MaxTokens = 2048,
                    Temperature = 0.1
                };

                var result = await generator.GenerateAsync(request);

                System.Console.WriteLine($"\n--- Generation Result ({result.GenerationTime.TotalSeconds:F2}s) ---");

                if (result.Success && result.Blueprint != null)
                {
                    System.Console.ForegroundColor = ConsoleColor.Green;
                    System.Console.WriteLine("✓ Blueprint generated successfully");
                    System.Console.ResetColor();

                    if (result.ValidationWarnings.Any())
                    {
                        System.Console.ForegroundColor = ConsoleColor.Yellow;
                        System.Console.WriteLine("\nWarnings:");
                        foreach (var warning in result.ValidationWarnings)
                        {
                            System.Console.WriteLine($"  ⚠ {warning}");
                        }
                        System.Console.ResetColor();
                    }

                    System.Console.WriteLine("\nGenerated Blueprint:");
                    var json = JsonSerializer.Serialize(result.Blueprint, new JsonSerializerOptions 
                    { 
                        WriteIndented = true 
                    });
                    System.Console.WriteLine(json);
                }
                else
                {
                    System.Console.ForegroundColor = ConsoleColor.Red;
                    System.Console.WriteLine("✗ Generation failed");
                    System.Console.WriteLine($"Error: {result.ErrorMessage}");
                    System.Console.ResetColor();

                    if (result.Blueprint != null)
                    {
                        System.Console.WriteLine("\nPartial Blueprint (may be invalid):");
                        var json = JsonSerializer.Serialize(result.Blueprint, new JsonSerializerOptions 
                        { 
                            WriteIndented = true 
                        });
                        System.Console.WriteLine(json);
                    }
                }

                System.Console.WriteLine();
            }

            System.Console.WriteLine("\nGoodbye!");
        }
        catch (Exception ex)
        {
            System.Console.ForegroundColor = ConsoleColor.Red;
            System.Console.WriteLine($"Fatal error: {ex.Message}");
            System.Console.WriteLine($"\nStack trace:\n{ex.StackTrace}");
            System.Console.ResetColor();
        }
    }

    static List<Example> LoadTrainingExamples(string path)
    {
        try
        {
            if (!File.Exists(path))
            {
                System.Console.WriteLine($"Warning: Training examples not found at '{path}'");
                return new List<Example>();
            }

            var json = File.ReadAllText(path);
            return JsonSerializer.Deserialize<List<Example>>(json) ?? new List<Example>();
        }
        catch (Exception ex)
        {
            System.Console.WriteLine($"Warning: Failed to load training examples: {ex.Message}");
            return new List<Example>();
        }
    }
}
