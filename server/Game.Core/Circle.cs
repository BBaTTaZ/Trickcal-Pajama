using System.Numerics;

namespace Game.Core
{
    public readonly struct Circle
    {
        public Vector2 Position { get; }
        public float Radius { get; }
    
        public Circle(Vector2 position, float radius)
        {
            Position = position;
            Radius = radius;
        }
    
    }
}