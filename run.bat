@echo off
REM Quick start script for Sorcha Blueprint AI PoC (Windows)

echo === Sorcha Blueprint AI - Quick Start ===
echo.

REM Check if model path provided
if "%~1"=="" (
    echo Usage: run.bat ^<path-to-model.gguf^>
    echo.
    echo Example:
    echo   run.bat .\models\codellama-7b-instruct.Q4_K_M.gguf
    echo.
    echo Download models from:
    echo   https://huggingface.co/TheBloke/CodeLlama-7B-Instruct-GGUF
    exit /b 1
)

set MODEL_PATH=%~1

if not exist "%MODEL_PATH%" (
    echo Error: Model file not found at '%MODEL_PATH%'
    exit /b 1
)

REM Copy training examples to output directory
echo Copying training examples...
if not exist "src\SorchaBlueprintAI.Console\bin\Debug\net8.0" mkdir "src\SorchaBlueprintAI.Console\bin\Debug\net8.0"
copy /Y "src\SorchaBlueprintAI.Data\training-examples.json" "src\SorchaBlueprintAI.Console\bin\Debug\net8.0\" >nul

REM Build if needed
if not exist "src\SorchaBlueprintAI.Console\bin\Debug\net8.0\SorchaBlueprintAI.Console.exe" (
    echo Building project...
    dotnet build
)

REM Run
echo.
echo Starting Sorcha Blueprint AI...
echo.
dotnet run --project src\SorchaBlueprintAI.Console -- "%MODEL_PATH%"
