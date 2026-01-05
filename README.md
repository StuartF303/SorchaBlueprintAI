# Sorcha Blueprint AI - PoC

Natural language to Blueprint generation using LLMs. This is a standalone proof-of-concept to test AI-powered Blueprint generation before integration into the main Sorcha codebase.

## Architecture

```
Natural Language Requirement → LLM (CodeLlama) → Blueprint JSON → Validator → Executable Blueprint
```

## Project Structure

```
SorchaBlueprintAI/
├── src/
│   ├── SorchaBlueprintAI.Core/           # Core logic and models
│   │   ├── Models/                        # Blueprint, Step, Request/Response models
│   │   ├── Services/                      # LLM service, Blueprint generator
│   │   └── Validation/                    # Blueprint validator
│   ├── SorchaBlueprintAI.Console/        # Interactive test harness
│   └── SorchaBlueprintAI.Data/           # Training examples
└── tests/
    └── SorchaBlueprintAI.Tests/          # Unit tests
```

## Prerequisites

- **.NET 8.0 SDK** - [Download](https://dotnet.microsoft.com/download/dotnet/8.0)
- **LLM Model** - CodeLlama 7B Instruct (GGUF format, ~4GB)

## Setup

### 1. Clone or Download

If you haven't already initialized git:

```bash
cd SorchaBlueprintAI
git init
git add .
git commit -m "Initial scaffold"
```

### 2. Download Model

Get CodeLlama-7B-Instruct in GGUF format:

```bash
# Create models directory
mkdir models
cd models

# Download from HuggingFace (example using wget)
wget https://huggingface.co/TheBloke/CodeLlama-7B-Instruct-GGUF/resolve/main/codellama-7b-instruct.Q4_K_M.gguf
```

**Alternative sources:**
- [TheBloke/CodeLlama-7B-Instruct-GGUF](https://huggingface.co/TheBloke/CodeLlama-7B-Instruct-GGUF)
- [TheBloke/CodeLlama-13B-Instruct-GGUF](https://huggingface.co/TheBloke/CodeLlama-13B-Instruct-GGUF) (better quality, slower)

**Quantization options:**
- `Q4_K_M` - Recommended balance (4GB)
- `Q5_K_M` - Better quality (5GB)
- `Q8_0` - Highest quality (7GB)

### 3. Restore Dependencies

```bash
dotnet restore
```

### 4. Build

```bash
dotnet build
```

### 5. Copy Training Examples

The console app needs the training examples at runtime:

```bash
# From project root
cp src/SorchaBlueprintAI.Data/training-examples.json src/SorchaBlueprintAI.Console/bin/Debug/net8.0/
```

Or add to `.csproj`:

```xml
<ItemGroup>
  <None Include="../SorchaBlueprintAI.Data/training-examples.json" CopyToOutputDirectory="PreserveNewest" />
</ItemGroup>
```

## Usage

### Run Console App

```bash
dotnet run --project src/SorchaBlueprintAI.Console -- ./models/codellama-7b-instruct.Q4_K_M.gguf
```

**Interactive mode:**

```
Enter a requirement (or 'quit' to exit):
> Select user name and age, compute tax bracket, then disclose to tax authority

Generating Blueprint...

--- Generation Result (12.34s) ---
✓ Blueprint generated successfully

Generated Blueprint:
{
  "id": "generated-123",
  "description": "Tax bracket disclosure",
  "steps": [
    {
      "id": "step-1",
      "action": "select",
      "parameters": {
        "fields": ["name", "age"]
      }
    },
    ...
  ]
}
```

### Run Tests

```bash
dotnet test
```

## Training Examples

Located in `src/SorchaBlueprintAI.Data/training-examples.json`. These are used for few-shot prompting.

**Current examples cover:**
- Simple data selection and disclosure
- Age verification with conditions
- Data transformation (hashing)
- Identity verification workflows
- Tax bracket computation

**Add more examples** to improve generation quality for your specific use cases.

## Configuration

### LLM Parameters

In `BlueprintGenerator.cs` and `LLMService.cs`:

```csharp
Temperature = 0.1      // Low for structured output (0.0-1.0)
MaxTokens = 2048       // Maximum response length
ContextSize = 4096     // Model context window
GpuLayerCount = 0      // 0 = CPU only, increase for GPU acceleration
```

### GPU Acceleration

To use GPU (if CUDA available):

1. Replace package reference:
   ```bash
   dotnet remove package LLamaSharp.Backend.Cpu
   dotnet add package LLamaSharp.Backend.Cuda12
   ```

2. Set GPU layers in `LLMService` constructor:
   ```csharp
   GpuLayerCount = 32  // Offload layers to GPU
   ```

## Next Steps

### Phase 1: Baseline Testing (Current)
- ✓ Basic infrastructure
- ✓ Few-shot prompting
- ✓ Simple validation
- → Test with various requirements
- → Measure quality/accuracy

### Phase 2: Improvement
- Expand training examples (50-100 pairs)
- Add iterative refinement (feed validation errors back to LLM)
- Implement constraint-based generation for guaranteed valid JSON

### Phase 3: Fine-tuning (Optional)
- If prompting isn't sufficient
- Use LoRA for efficient fine-tuning
- Tools: Axolotl, LLaMA Factory

### Phase 4: Integration
- Reference `SorchaBlueprintAI.Core` from main Sorcha
- Add REST API layer
- Connect to full Sorcha Blueprint engine

## Troubleshooting

**Model not loading:**
- Verify model file exists and is GGUF format
- Check you have enough RAM (4GB+ for Q4_K_M model)

**Slow generation:**
- Use smaller quantization (Q4_K_M instead of Q8_0)
- Enable GPU acceleration (see above)
- Reduce MaxTokens

**Invalid JSON output:**
- Check training examples format
- Lower temperature (closer to 0)
- Add more examples of similar requirements

**Validation failures:**
- Review generated Blueprint structure
- Check validator logic in `BlueprintValidator.cs`
- Add iterative refinement loop

## Blueprint Schema Reference

```json
{
  "id": "unique-id",
  "description": "What this blueprint does",
  "steps": [
    {
      "id": "step-id",
      "action": "select|transform|disclose|verify|compute|filter",
      "parameters": {
        "key": "value"
      },
      "condition": "optional conditional expression"
    }
  ],
  "metadata": {
    "optional": "metadata"
  }
}
```

**Common actions:**
- `select` - Choose data fields
- `transform` - Apply function to data
- `disclose` - Share data with party
- `verify` - Verify data against source
- `compute` - Calculate derived value
- `filter` - Apply conditional logic

## License

Part of the Sorcha project.

## Contact

Stuart Fraser - stuartfraser.net
