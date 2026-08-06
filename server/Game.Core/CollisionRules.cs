using System.Numerics;

namespace Game.Core
{
    public static class CollisionRules
    {
        public static bool Overlaps(Circle a, Circle b)
        {
            float rSum = a.Radius + b.Radius;
            float dSquare = Vector2.DistanceSquared(a.Position, b.Position);
            float rSquare = rSum * rSum;

            return dSquare <= rSquare;
        }
    }
}
