using NUnit.Framework;
using UnityEngine;

namespace TrickalPajama.Client.Tests
{
    public sealed class LocalProjectileTests
    {
        [Test]
        public void Simulate_HitsHouseAndAppliesScaleFeedback()
        {
            var houseRoot = new GameObject("HouseRoot");
            var projectileRoot = new GameObject("ProjectileRoot");

            try
            {
                var visualRoot = GameObject.CreatePrimitive(PrimitiveType.Cube);
                visualRoot.name = "VisualRoot";
                visualRoot.transform.SetParent(houseRoot.transform, false);
                houseRoot.transform.position = Vector3.forward * 2f;

                var house = houseRoot.AddComponent<HouseHitTarget>();
                var projectile = projectileRoot.AddComponent<LocalProjectile>();
                projectile.Launch(Vector3.forward, 10f, 1f);
                Physics.SyncTransforms();

                Assert.That(projectile.Simulate(0.25f), Is.True);
                Assert.That(house.HitCount, Is.EqualTo(1));
                Assert.That(visualRoot.transform.localScale.x, Is.EqualTo(1.2f).Within(0.0001f));
            }
            finally
            {
                Object.DestroyImmediate(projectileRoot);
                Object.DestroyImmediate(houseRoot);
            }
        }
    }
}
