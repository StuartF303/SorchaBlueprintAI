using SorchaBlueprintAI.Core.Models;
using SorchaBlueprintAI.Core.Validation;
using Xunit;

namespace SorchaBlueprintAI.Tests;

public class BlueprintValidatorTests
{
    private readonly BlueprintValidator _validator;

    public BlueprintValidatorTests()
    {
        _validator = new BlueprintValidator();
    }

    [Fact]
    public void Validate_ValidBlueprint_ReturnsSuccess()
    {
        // Arrange
        var blueprint = new Blueprint
        {
            Id = "test-1",
            Description = "Test blueprint",
            Steps = new List<Step>
            {
                new Step
                {
                    Id = "step-1",
                    Action = BlueprintActions.Select,
                    Parameters = new Dictionary<string, object>
                    {
                        { "fields", new[] { "name", "email" } }
                    }
                }
            }
        };

        // Act
        var result = _validator.Validate(blueprint);

        // Assert
        Assert.True(result.IsValid);
        Assert.Empty(result.Errors);
    }

    [Fact]
    public void Validate_MissingId_ReturnsError()
    {
        // Arrange
        var blueprint = new Blueprint
        {
            Id = "",
            Description = "Test",
            Steps = new List<Step>
            {
                new Step
                {
                    Id = "step-1",
                    Action = BlueprintActions.Select,
                    Parameters = new Dictionary<string, object> { { "field", "name" } }
                }
            }
        };

        // Act
        var result = _validator.Validate(blueprint);

        // Assert
        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.Contains("ID"));
    }

    [Fact]
    public void Validate_NoSteps_ReturnsError()
    {
        // Arrange
        var blueprint = new Blueprint
        {
            Id = "test-1",
            Description = "Test",
            Steps = new List<Step>()
        };

        // Act
        var result = _validator.Validate(blueprint);

        // Assert
        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.Contains("at least one step"));
    }

    [Fact]
    public void Validate_InvalidAction_ReturnsError()
    {
        // Arrange
        var blueprint = new Blueprint
        {
            Id = "test-1",
            Description = "Test",
            Steps = new List<Step>
            {
                new Step
                {
                    Id = "step-1",
                    Action = "invalid_action",
                    Parameters = new Dictionary<string, object> { { "test", "value" } }
                }
            }
        };

        // Act
        var result = _validator.Validate(blueprint);

        // Assert
        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.Contains("Invalid action"));
    }

    [Fact]
    public void Validate_DiscloseAsFirstStep_ReturnsWarning()
    {
        // Arrange
        var blueprint = new Blueprint
        {
            Id = "test-1",
            Description = "Test",
            Steps = new List<Step>
            {
                new Step
                {
                    Id = "step-1",
                    Action = BlueprintActions.Disclose,
                    Parameters = new Dictionary<string, object> { { "to", "verifier" } }
                }
            }
        };

        // Act
        var result = _validator.Validate(blueprint);

        // Assert
        Assert.True(result.IsValid); // No errors, just warning
        Assert.Contains(result.Warnings, w => w.Contains("starts with disclosure"));
    }
}
