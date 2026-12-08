namespace GraphPoint;

internal sealed class Point(string name, int x, int y)
{
    public string Name { get; } = name;
    public int X { get; } = x;
    public int Y { get; } = y;
}
