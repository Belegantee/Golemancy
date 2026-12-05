// PROTOTYPE - NOT FOR PRODUCTION
namespace Microsoft.Xna.Framework
{
    // The linked policies only need integer coordinates, value equality and addition.
    internal readonly record struct Point(int X, int Y)
    {
        public static Point operator +(Point a, Point b) => new(a.X + b.X, a.Y + b.Y);
    }
}
