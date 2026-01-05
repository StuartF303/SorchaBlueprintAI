# Sorcha Blueprint AI - Quick Start Guide

## What You Have

Complete .NET 8.0 solution for generating Sorcha Blueprints from natural language using LLMs.

**Project structure:**
```
SorchaBlueprintAI/
├── src/
│   ├── SorchaBlueprintAI.Core/           # Core logic
│   │   ├── Models/                        # Blueprint schema
│   │   ├── Services/                      # LLM + Generator
│   │   └── Validation/                    # Blueprint validator
│   ├── SorchaBlueprintAI.Console/        # Interactive test app
│   └── SorchaBlueprintAI.Data/           # 5 training examples
├── tests/
│   └── SorchaBlueprintAI.Tests/          # Unit tests
├── README.md                              # Full documentation
├── NOTES.md                               # Development notes
├── run.sh / run.bat                       # Quick start scripts
└── SorchaBlueprintAI.sln                 # Solution file
```

## Quick Setup (5 minutes)

### 1. Extract and Navigate
```bash
tar -xzf SorchaBlueprintAI.tar.gz
cd SorchaBlueprintAI
```

### 2. Download Model (~4GB, one-time)
```bash
# Create models directory
mkdir models
cd models

# Download CodeLlama-7B-Instruct (recommended)
wget https://huggingface.co/TheBloke/CodeLlama-7B-Instruct-GGUF/resolve/main/codellama-7b-instruct.Q4_K_M.gguf

cd ..
```

**Alternative models:**
- 13B version for better quality (slower): `codellama-13b-instruct.Q4_K_M.gguf`
- Different quantizations: Q4_K_M (4GB), Q5_K_M (5GB), Q8_0 (7GB)

### 3. Build & Run
```bash
# Linux/Mac
./run.sh ./models/codellama-7b-instruct.Q4_K_M.gguf

# Windows
run.bat .\models\codellama-7b-instruct.Q4_K_M.gguf

# Or manually
dotnet restore
dotnet build
dotnet run --project src/SorchaBlueprintAI.Console -- ./models/codellama-7b-instruct.Q4_K_M.gguf
```

### 4. Test It
```
Enter a requirement:
> Select user name and email, then disclose to verifier

Generating Blueprint...
✓ Blueprint generated successfully
{
  "id": "...",
  "steps": [...]
}
```

## What to Try

**Start simple** (similar to training examples):
- "Select name and age, disclose to verifier"
- "Hash email address then share with analytics"
- "Verify government ID and share verification status"

**Then test complexity:**
- "Calculate user's credit score from payment history, only disclose if above 700"
- "Aggregate monthly transactions, compute average, transform to category, then share with financial advisor"

**Track results in NOTES.md** - note what works, what doesn't.

## Key Files to Understand

1. **`Services/BlueprintGenerator.cs`** - Main generation logic
   - Builds prompt with few-shot examples
   - Calls LLM
   - Extracts and validates JSON

2. **`Services/LLMService.cs`** - LLamaSharp wrapper
   - Loads model
   - Handles inference
   - Configurable temperature/tokens

3. **`Validation/BlueprintValidator.cs`** - Structure validation
   - Checks required fields
   - Validates action types
   - Logical flow warnings

4. **`Data/training-examples.json`** - Few-shot examples
   - Currently 5 examples
   - Add more to improve quality

## Next Steps

1. **Baseline testing** (today):
   - Try 10-20 different requirements
   - Document success rate
   - Note common failure patterns

2. **Iterate on prompts** (if needed):
   - Adjust prompt template in `BlueprintGenerator.cs`
   - Add more training examples
   - Tweak temperature (currently 0.1)

3. **Consider fine-tuning** (if prompting insufficient):
   - Gather 50-100 example pairs
   - Use LoRA (efficient fine-tuning)
   - See NOTES.md for approach

4. **Integration** (when ready):
   - Reference `SorchaBlueprintAI.Core` from main Sorcha
   - Add API layer if needed
   - Connect to full Blueprint engine

## Configuration

Edit these in source if needed:

**LLM parameters** (`Services/LLMService.cs`):
```csharp
Temperature = 0.1f      // Lower = more deterministic
MaxTokens = 2048        // Max response length
ContextSize = 4096      // Model context window
```

**GPU acceleration** (`Core.csproj`):
```xml
<!-- Replace CPU backend with CUDA -->
<PackageReference Include="LLamaSharp.Backend.Cuda12" Version="0.18.0" />
```

Then set GPU layers in constructor:
```csharp
GpuLayerCount = 32  // Offload to GPU
```

## Troubleshooting

**Slow (>30s per generation)?**
- Model too large for RAM → Use Q4_K_M quantization
- Enable GPU acceleration (see above)
- Reduce MaxTokens

**Invalid JSON output?**
- Check training examples format
- Lower temperature (0.05)
- Review prompt template

**Build errors?**
- Ensure .NET 8.0 SDK installed: `dotnet --version`
- Restore packages: `dotnet restore`

## Files Overview

- `README.md` - Full documentation
- `NOTES.md` - Development notes and ideas
- `run.sh` / `run.bat` - Convenience scripts
- `.gitignore` - Excludes models/builds from git

## Git Setup

```bash
git init
git add .
git commit -m "Initial Sorcha Blueprint AI PoC"

# Create GitHub repo, then:
git remote add origin https://github.com/yourusername/SorchaBlueprintAI.git
git push -u origin main
```

## Questions?

Check `NOTES.md` for detailed implementation notes and future ideas.

---

**Ready to go!** Download the model and run your first generation.
