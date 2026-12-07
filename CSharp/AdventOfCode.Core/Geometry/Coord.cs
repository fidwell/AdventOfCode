namespace AdventOfCode.Core.Geometry;

public readonly record struct Coord(int X, int Y) : IComparable<Coord>
{
    public static implicit operator Coord((int X, int Y) tuple) => new(tuple.X, tuple.Y);

    public static Coord operator +(Coord left, Coord right) => new(left.X + right.X, left.Y + right.Y);
    public static Coord operator -(Coord left, Coord right) => new(left.X - right.X, left.Y - right.Y);
    public static Coord operator *(Coord coord, int scale) => new(coord.X * scale, coord.Y * scale);

    public override string ToString() => $"({X}, {Y})";
    public int CompareTo(Coord other)
    {
        var xComp = X.CompareTo(other.X);
        if (xComp != 0)
        {
            return xComp;
        }
        return Y.CompareTo(other.Y);
    }
}
