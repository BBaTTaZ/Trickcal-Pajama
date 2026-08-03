namespace Game.Core
{
    public static class CollisionRules
    {
        public static bool Overlaps(Circle a, Circle b)
        {
            float dx = b.Position.X - a.Position.X;
            float dy = b.Position.Y - a.Position.Y;

            float dSquare = dx*dx + dy*dy;
            float rSquare = (a.Radius + b.Radius) * (a.Radius + b.Radius);

            return (dSquare <= rSquare);
        }
    }
}