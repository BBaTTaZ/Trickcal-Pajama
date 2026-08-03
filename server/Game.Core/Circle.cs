using System.Numerics;

namespace Game.Core
{
    public class Circle
    {
        public Vector2 Position { get; private set; }
        public float Radius { get; private set; }
        
        public Circle(Vector2 position, float radius)
        {
            Position = position;
            Radius = radius;
        }
        
    }
}