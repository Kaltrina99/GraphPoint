using System.Globalization;
using System.Numerics;

namespace GraphPoint;

internal static class Program
{
    private const int GraphWidth = 80;
    private const int GraphHeight = 40;

    private static int Main()
    {
        string inputFilePath = Path.Combine(AppContext.BaseDirectory, "input.txt");
        if (!File.Exists(inputFilePath))
        {
            Console.Error.WriteLine($"Input file not found: {inputFilePath}");
            return 1;
        }

        List<Point> points;
        try
        {
            points = ReadPointsFromFile(inputFilePath);
        }
        catch (IOException ex)
        {
            Console.Error.WriteLine($"Could not read the input file: {ex.Message}");
            return 1;
        }
        catch (UnauthorizedAccessException ex)
        {
            Console.Error.WriteLine($"Could not read the input file: {ex.Message}");
            return 1;
        }

        if (points.Count == 0)
        {
            Console.Error.WriteLine("No valid points were found in the input file.");
            return 1;
        }

        DrawGraph(points);
        List<Point> furthestPoints = FindFurthestPoints(points);
        PrintFurthestPoints(furthestPoints);

        string outputPath = Path.Combine(AppContext.BaseDirectory, "output.txt");
        try
        {
            WriteFurthestPointsToFile(furthestPoints, outputPath);
        }
        catch (IOException ex)
        {
            Console.Error.WriteLine($"Could not write the output file: {ex.Message}");
            return 1;
        }
        catch (UnauthorizedAccessException ex)
        {
            Console.Error.WriteLine($"Could not write the output file: {ex.Message}");
            return 1;
        }

        Console.WriteLine($"Results written to: {outputPath}");
        return 0;
    }

    private static List<Point> ReadPointsFromFile(string filePath)
    {
        List<Point> points = [];
        int lineNumber = 0;

        foreach (string line in File.ReadLines(filePath))
        {
            lineNumber++;
            if (TryParsePoint(line, out Point? point) && point is not null)
            {
                points.Add(point);
            }
            else if (!string.IsNullOrWhiteSpace(line))
            {
                Console.Error.WriteLine($"Skipping invalid point on line {lineNumber}: {line}");
            }
        }

        return points;
    }

    private static bool TryParsePoint(string line, out Point? point)
    {
        point = null;
        string value = line.Trim();
        int openParenthesis = value.IndexOf('(');
        int closeParenthesis = value.LastIndexOf(')');

        if (openParenthesis <= 0 ||
            closeParenthesis != value.Length - 1 ||
            value.IndexOf('(', openParenthesis + 1) >= 0)
        {
            return false;
        }

        string name = value[..openParenthesis].Trim();
        string[] coordinates = value[(openParenthesis + 1)..closeParenthesis].Split(',');
        if (name.Length == 0 ||
            coordinates.Length != 2 ||
            !int.TryParse(coordinates[0].Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out int x) ||
            !int.TryParse(coordinates[1].Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out int y))
        {
            return false;
        }

        point = new Point(name, x, y);
        return true;
    }

    private static List<Point> FindFurthestPoints(List<Point> points)
    {
        BigInteger maxDistanceSquared = points.Max(GetDistanceSquared);
        return points.Where(point => GetDistanceSquared(point) == maxDistanceSquared).ToList();
    }

    private static BigInteger GetDistanceSquared(Point point)
    {
        BigInteger x = point.X;
        BigInteger y = point.Y;
        return x * x + y * y;
    }

    private static void PrintFurthestPoints(List<Point> furthestPoints)
    {
        Console.WriteLine("Furthest point(s) from the origin (0, 0):");
        foreach (Point point in furthestPoints)
        {
            Console.WriteLine($"{point.Name} ({point.X}, {point.Y})");
            Console.WriteLine($"Quadrant: {GetQuadrant(point.X, point.Y)}");
        }
    }

    private static void WriteFurthestPointsToFile(List<Point> furthestPoints, string fileName)
    {
        using StreamWriter writer = new(fileName);
        writer.WriteLine("Furthest point(s) from the origin (0, 0):");
        foreach (Point point in furthestPoints)
        {
            writer.WriteLine($"{point.Name} ({point.X}, {point.Y})");
            writer.WriteLine($"Quadrant: {GetQuadrant(point.X, point.Y)}");
        }
    }

    private static string GetQuadrant(int x, int y)
    {
        if (x > 0 && y > 0)
        {
            return "Quadrant I";
        }

        if (x < 0 && y > 0)
        {
            return "Quadrant II";
        }

        if (x < 0 && y < 0)
        {
            return "Quadrant III";
        }

        if (x > 0 && y < 0)
        {
            return "Quadrant IV";
        }

        return "On an axis";
    }

    private static void DrawGraph(List<Point> points)
    {
        double maxX = points.Max(point => Math.Abs((double)point.X));
        double maxY = points.Max(point => Math.Abs((double)point.Y));
        double scaleX = GraphWidth / (2.0 * (maxX + 1));
        double scaleY = GraphHeight / (2.0 * (maxY + 1));
        char[,] graph = new char[GraphHeight, GraphWidth];

        for (int row = 0; row < GraphHeight; row++)
        {
            for (int column = 0; column < GraphWidth; column++)
            {
                graph[row, column] = ' ';
            }
        }

        int xAxis = GraphHeight / 2;
        int yAxis = GraphWidth / 2;
        for (int row = 0; row < GraphHeight; row++)
        {
            graph[row, yAxis] = '|';
        }

        for (int column = 0; column < GraphWidth; column++)
        {
            graph[xAxis, column] = '-';
        }

        foreach (Point point in points)
        {
            int x = (int)(point.X * scaleX) + yAxis;
            int y = (int)(-(double)point.Y * scaleY) + xAxis;

            graph[y, x] = graph[y, x] == ' ' ? 'o' : '*';

            int labelX = x + 1;
            if (point.Name.Length <= GraphWidth - labelX &&
                Enumerable.Range(labelX, point.Name.Length).All(column => graph[y, column] == ' '))
            {
                for (int index = 0; index < point.Name.Length; index++)
                {
                    graph[y, labelX + index] = point.Name[index];
                }
            }
        }

        for (int row = 0; row < GraphHeight; row++)
        {
            for (int column = 0; column < GraphWidth; column++)
            {
                Console.Write(graph[row, column]);
            }

            Console.WriteLine();
        }

        Console.WriteLine($"\nX-axis range: {-maxX} to {maxX}");
        Console.WriteLine($"Y-axis range: {-maxY} to {maxY}");
    }
}
