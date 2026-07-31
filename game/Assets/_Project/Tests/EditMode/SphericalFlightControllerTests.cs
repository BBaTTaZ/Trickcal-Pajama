using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace TrickalPajama.Client.Tests
{
    public sealed class SphericalFlightControllerTests
    {
        [Test]
        public void Simulate_PreservesFlightShellAndClampsAltitude()
        {
            var planet = new GameObject("PlanetCenter");
            var player = new GameObject("PlayerRoot");

            try
            {
                player.SetActive(false);
                player.transform.SetPositionAndRotation(new Vector3(0f, 12f, 0f), Quaternion.identity);
                var controller = player.AddComponent<SphericalFlightController>();
                var serializedController = new SerializedObject(controller);

                serializedController.FindProperty("planetCenter").objectReferenceValue = planet.transform;
                serializedController.FindProperty("surfaceRadius").floatValue = 10f;
                serializedController.FindProperty("minAltitude").floatValue = 1f;
                serializedController.FindProperty("maxAltitude").floatValue = 3f;
                serializedController.FindProperty("moveSpeed").floatValue = 6f;
                serializedController.FindProperty("climbSpeed").floatValue = 2f;
                serializedController.ApplyModifiedPropertiesWithoutUndo();
                player.SetActive(true);

                controller.Simulate(Vector2.up, 0f, 1f);

                var radiusAfterMove = player.transform.position.magnitude;
                var radialUp = player.transform.position.normalized;
                Assert.That(radiusAfterMove, Is.EqualTo(12f).Within(0.0001f));
                Assert.That(player.transform.position.z, Is.GreaterThan(0f));
                Assert.That(Vector3.Dot(player.transform.up, radialUp), Is.GreaterThan(0.9999f));

                controller.Simulate(Vector2.zero, 1f, 10f);
                Assert.That(player.transform.position.magnitude, Is.EqualTo(13f).Within(0.0001f));

                controller.Simulate(Vector2.zero, -1f, 10f);
                Assert.That(player.transform.position.magnitude, Is.EqualTo(11f).Within(0.0001f));
            }
            finally
            {
                Object.DestroyImmediate(player);
                Object.DestroyImmediate(planet);
            }
        }

        [Test]
        public void ApplyLook_PreservesRadialUpAndClampsPitch()
        {
            var player = new GameObject("PlayerRoot");
            var pivot = new GameObject("CameraPivot");

            try
            {
                player.SetActive(false);
                pivot.transform.SetParent(player.transform, false);
                player.transform.rotation = Quaternion.FromToRotation(Vector3.up, Vector3.right);
                var controller = player.AddComponent<FirstPersonCameraController>();
                var serializedController = new SerializedObject(controller);

                serializedController.FindProperty("cameraPivot").objectReferenceValue = pivot.transform;
                serializedController.FindProperty("lookSensitivity").floatValue = 1f;
                serializedController.FindProperty("maxPitch").floatValue = 85f;
                serializedController.ApplyModifiedPropertiesWithoutUndo();

                var radialUp = player.transform.up;
                controller.ApplyLook(new Vector2(90f, 1000f));

                Assert.That(Vector3.Dot(player.transform.up, radialUp), Is.GreaterThan(0.9999f));
                Assert.That(
                    Quaternion.Angle(pivot.transform.localRotation, Quaternion.Euler(-85f, 0f, 0f)),
                    Is.LessThan(0.0001f));
            }
            finally
            {
                Object.DestroyImmediate(player);
            }
        }
    }
}
