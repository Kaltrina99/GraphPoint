# GraphPoint

GraphPoint is a .NET console application that reads named integer coordinates, plots them on a text graph, and reports every point farthest from the origin.

## Requirements

- .NET 10 SDK

## Run

From the repository root:

```powershell
dotnet run --project .\GraphPoint\GraphPoint.csproj
```

The application reads `GraphPoint/input.txt`. Edit this file before running to provide your own points. The input file is copied beside the built application, so the program can be launched from any working directory.

Each non-empty line must use this format:

```text
Name(x, y)
```

For example:

```text
Home(4, -2)
```

Coordinates must be 32-bit integers. Invalid lines are reported and skipped; if no valid points remain, the application exits with an error.

## Results

The console displays a scaled graph, the point or points with the greatest distance from `(0, 0)`, and each point's quadrant (or whether it lies on an axis). The same results are written to `output.txt` beside the application. Each run replaces that output file.
