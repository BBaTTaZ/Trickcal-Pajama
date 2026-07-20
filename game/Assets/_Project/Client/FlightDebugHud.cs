using UnityEngine;

namespace TrickalPajama.Client
{
    [RequireComponent(typeof(SphericalFlightController))]
    public sealed class FlightDebugHud : MonoBehaviour
    {
        private SphericalFlightController flightController;

        private void Awake()
        {
            flightController = GetComponent<SphericalFlightController>();
        }

        private void OnGUI()
        {
            var position = transform.position;

            GUI.Box(
                new Rect(12f, 12f, 320f, 52f),
                $"Position: {position.x:F2}, {position.y:F2}, {position.z:F2}\n" +
                $"Altitude: {flightController.Altitude:F2}");
        }
    }
}
