using SorchaBlueprintAI.Core.Models;

namespace SorchaBlueprintAI.Core.Validation;

/// <summary>
/// Validates Blueprint structure and content
/// </summary>
public class BlueprintValidator
{
    private static readonly HashSet<string> ValidActions = new()
    {
        BlueprintActions.Select,
        BlueprintActions.Transform,
        BlueprintActions.Disclose,
        BlueprintActions.Verify,
        BlueprintActions.Compute,
        BlueprintActions.Filter
    };

    public ValidationResult Validate(Blueprint blueprint)
    {
        var result = new ValidationResult();

        // Check basic structure
        if (string.IsNullOrWhiteSpace(blueprint.Id))
        {
            result.Errors.Add("Blueprint must have an ID");
        }

        if (string.IsNullOrWhiteSpace(blueprint.Description))
        {
            result.Warnings.Add("Blueprint description is empty");
        }

        if (blueprint.Steps == null || blueprint.Steps.Count == 0)
        {
            result.Errors.Add("Blueprint must have at least one step");
            return result; // Can't validate steps if none exist
        }

        // Validate each step
        for (int i = 0; i < blueprint.Steps.Count; i++)
        {
            var step = blueprint.Steps[i];
            ValidateStep(step, i, result);
        }

        // Check for logical flow (simplified - just ensure disclose isn't first)
        if (blueprint.Steps[0].Action == BlueprintActions.Disclose)
        {
            result.Warnings.Add("Blueprint starts with disclosure - typically you'd select/compute data first");
        }

        return result;
    }

    private void ValidateStep(Step step, int index, ValidationResult result)
    {
        var stepPrefix = $"Step {index + 1}";

        if (string.IsNullOrWhiteSpace(step.Id))
        {
            result.Errors.Add($"{stepPrefix}: Step must have an ID");
        }

        if (string.IsNullOrWhiteSpace(step.Action))
        {
            result.Errors.Add($"{stepPrefix}: Step must have an action");
        }
        else if (!ValidActions.Contains(step.Action))
        {
            result.Errors.Add($"{stepPrefix}: Invalid action '{step.Action}'. Valid actions: {string.Join(", ", ValidActions)}");
        }

        if (step.Parameters == null || step.Parameters.Count == 0)
        {
            result.Warnings.Add($"{stepPrefix}: Step has no parameters - this may be intentional but is unusual");
        }

        // Action-specific validation
        switch (step.Action)
        {
            case BlueprintActions.Select:
                if (!step.Parameters.ContainsKey("fields") && !step.Parameters.ContainsKey("field"))
                {
                    result.Warnings.Add($"{stepPrefix}: Select action typically has 'fields' or 'field' parameter");
                }
                break;

            case BlueprintActions.Disclose:
                if (!step.Parameters.ContainsKey("to") && !step.Parameters.ContainsKey("recipient"))
                {
                    result.Warnings.Add($"{stepPrefix}: Disclose action typically has 'to' or 'recipient' parameter");
                }
                break;

            case BlueprintActions.Transform:
                if (!step.Parameters.ContainsKey("function") && !step.Parameters.ContainsKey("transformation"))
                {
                    result.Warnings.Add($"{stepPrefix}: Transform action typically has 'function' or 'transformation' parameter");
                }
                break;
        }
    }
}

public class ValidationResult
{
    public List<string> Errors { get; set; } = new();
    public List<string> Warnings { get; set; } = new();
    public bool IsValid => Errors.Count == 0;
}
