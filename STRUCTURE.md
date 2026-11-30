# C# 100 Coding Exercises - Solution Structure

## Overview
This solution is refactored for scalability to handle 100+ exercises from the Udemy course. It follows a clean, organized structure with separation of concerns across three projects.

## Solution Layout

```
C#100CodingExercises/
├── Coding.Exercise/                    (Console App - Entry Point)
│   ├── Program.cs                      (Main runner that executes exercises)
│   └── Coding.Exercise.csproj
│
├── Coding.Exercise.Exercises/          (Class Library - Exercise Implementations)
│   ├── Exercise.cs                     (Partial base class with all exercise methods)
│   ├── Exercises/
│   │   ├── Exercise_001_040/           (Exercises 1-40)
│   │   │   ├── ReadFileContent.cs
│   │   │   ├── SeparateMixedObjects.cs
│   │   │   └── SumInRange.cs
│   │   ├── Exercise_041_080/           (Exercises 41-80) [Ready for new exercises]
│   │   └── Exercise_081_100/           (Exercises 81-100) [Ready for new exercises]
│   └── Coding.Exercise.Exercises.csproj
│
└── Coding.Exercise.Utilities/          (Class Library - Helper Classes)
    ├── MethodBenchmark.cs              (Benchmarking utility)
    ├── WeekSchedule.cs                 (Supporting data structure)
    └── Coding.Exercise.Utilities.csproj
```

## Project Purposes

### 1. **Coding.Exercise** (Console App)
- **Purpose**: Entry point and runner for the application
- **Contains**: `Program.cs` with demonstration/testing code
- **Dependencies**: References both class libraries
- **Output**: Executable that runs exercises and displays results

### 2. **Coding.Exercise.Exercises** (Class Library)
- **Purpose**: Contains all 100 exercise implementations
- **Contains**: 
  - `Exercise.cs` - Partial class with static methods for each exercise
  - `Exercises/` - Organized subfolder structure for related classes/interfaces
- **Namespace**: `Coding.Exercise.Exercises`
- **Scalability**: Split into 3 ranges:
  - `Exercise_001_040/` - First 40 exercises
  - `Exercise_041_080/` - Exercises 41-80
  - `Exercise_081_100/` - Final 20 exercises (or more)

### 3. **Coding.Exercise.Utilities** (Class Library)
- **Purpose**: Reusable helper/utility classes
- **Contains**: 
  - `MethodBenchmark.cs` - Performance benchmarking utility
  - `WeekSchedule.cs` - Custom data structure for exercises
- **Namespace**: `Coding.Exercise.Utilities`
- **Usage**: Referenced by exercises and console app

## Namespace Structure

```
Coding.Exercise.Exercises        → All exercise logic
Coding.Exercise.Utilities         → Utility/helper classes
```

## Adding New Exercises

### Steps to add Exercise #41:

1. Create the implementation file in `Coding.Exercise.Exercises/Exercises/Exercise_041_080/`
2. Use namespace: `namespace Coding.Exercise.Exercises;`
3. Add method to the partial `Exercise` class:
   ```csharp
   public static <ReturnType> ExerciseName<Params>()
   {
       // Implementation
   }
   ```
4. Update `Program.cs` to call the new exercise
5. Build and test

## Build & Run

```bash
# Build entire solution
dotnet build

# Run console app
dotnet run --project Coding.Exercise

# Build specific project
dotnet build Coding.Exercise.Exercises
```

## Benefits of This Structure

✅ **Scalability**: Designed to handle 100+ exercises without cluttering
✅ **Organization**: Exercises grouped by ranges for easy navigation
✅ **Separation of Concerns**: Utilities isolated from exercises
✅ **Maintainability**: Clear namespace and folder structure
✅ **Compilation**: Faster compile times with separate projects
✅ **Reusability**: Utilities can be used by multiple exercises
✅ **Testing**: Easy to unit test individual projects
✅ **Growth**: Ready for future enhancements (e.g., separate testing project)

## Notes

- All exercise methods are **static** in the partial `Exercise` class
- Supporting classes/interfaces go in the `Exercises/Exercise_00X_0XX/` folders
- The partial class pattern allows spreading `Exercise.cs` across multiple files if needed
- Current exercises are grouped in `Exercise_001_040/` as a starting point
