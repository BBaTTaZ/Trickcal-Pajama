using Xunit;
using System.Numerics;
using Game.Core;
namespace Game.Core.Tests;

public class CollisionRulesTests
{
    [Fact]
    public void Circle_Overlap_Collision()
    {
        Circle player1 = new Circle(new Vector2(1, 1), 3);
        Circle player2 = new Circle(new Vector2(4, 5), 3);

        Assert.True(CollisionRules.Overlaps(player2, player1));
    }

    [Fact]
    public void Circle_Non_Collision()
    {
        Circle player1 = new Circle(new Vector2(1, 1), 3);
        Circle dream = new Circle(new Vector2(4, 5), 1);

        Assert.False(CollisionRules.Overlaps(dream, player1));
    }

    [Fact]
    public void Circle_Boundary_Collision()
    {
        Circle home = new Circle(new Vector2(1, 1), 4);
        Circle dream = new Circle(new Vector2(4, 5), 1);

        Assert.True(CollisionRules.Overlaps(dream, home));
    }
}
