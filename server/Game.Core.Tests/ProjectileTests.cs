using Xunit;
using System.Numerics;
namespace Game.Core.Tests;

public class ProjectileTests
{
    [Fact]
    public void ProjectileTest()
    {
        // Arrange  : 투사체를 만든다.
        Projectile arrow = new Projectile(new Vector2(0, 0), new Vector2(10, 0));
        // Act      : 한 틱 굴린다.
        arrow.Tick(0.5f);
        // Assert   : 위치가 (5, 0)인지 확인한다.
        Assert.Equal(new Vector2(5, 0), arrow.Position);
    }
}