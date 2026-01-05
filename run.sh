#!/bin/bash

# Quick start script for Sorcha Blueprint AI PoC

echo "=== Sorcha Blueprint AI - Quick Start ==="
echo ""

# Check if model path provided
if [ -z "$1" ]; then
    echo "Usage: ./run.sh <path-to-model.gguf>"
    echo ""
    echo "Example:"
    echo "  ./run.sh ./models/codellama-7b-instruct.Q4_K_M.gguf"
    echo ""
    echo "Download models from:"
    echo "  https://huggingface.co/TheBloke/CodeLlama-7B-Instruct-GGUF"
    exit 1
fi

MODEL_PATH=$1

if [ ! -f "$MODEL_PATH" ]; then
    echo "Error: Model file not found at '$MODEL_PATH'"
    exit 1
fi

# Copy training examples to output directory
echo "Copying training examples..."
mkdir -p src/SorchaBlueprintAI.Console/bin/Debug/net8.0
cp src/SorchaBlueprintAI.Data/training-examples.json src/SorchaBlueprintAI.Console/bin/Debug/net8.0/

# Build if needed
if [ ! -d "src/SorchaBlueprintAI.Console/bin/Debug/net8.0" ]; then
    echo "Building project..."
    dotnet build
fi

# Run
echo ""
echo "Starting Sorcha Blueprint AI..."
echo ""
dotnet run --project src/SorchaBlueprintAI.Console -- "$MODEL_PATH"
