namespace AdventOfCode.Core.Geometry;

public readonly record struct CoordLong(long X, long Y)
{
    public static implicit operator CoordLong((int X, int Y) tuple) => new(tuple.X, tuple.Y);

    public static CoordLong operator +(CoordLong left, CoordLong right) => new(left.X + right.X, left.Y + right.Y);
    public static CoordLong operator -(CoordLong left, CoordLong right) => new(left.X - right.X, left.Y - right.Y);
    public static CoordLong operator *(CoordLong coord, int scale) => new(coord.X * scale, coord.Y * scale);

    public override string ToString() => $"({X}, {Y})";
}
