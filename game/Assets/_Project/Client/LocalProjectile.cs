using UnityEngine;

namespace TrickalPajama.Client
{
    [DisallowMultipleComponent]
    public sealed class LocalProjectile : MonoBehaviour
    {
        private const float DirectionEpsilon = 0.000001f;

        private Vector3 direction;
        private float speed;
        private float remainingLifetime;
        private bool launched;

        public void Launch(Vector3 launchDirection, float launchSpeed, float lifetime)
        {
            direction = launchDirection.sqrMagnitude > DirectionEpsilon
                ? launchDirection.normalized
                : transform.forward;
            speed = Mathf.Max(0f, launchSpeed);
            remainingLifetime = Mathf.Max(0f, lifetime);
            launched = true;
        }

        private void Update()
        {
            if (Simulate(Time.deltaTime))
            {
                Destroy(gameObject);
            }
        }

        public bool Simulate(float deltaTime)
        {
            if (!launched || deltaTime <= 0f)
            {
                return false;
            }

            var travelDistance = speed * deltaTime;
            if (travelDistance > 0f && Physics.Raycast(
                    transform.position,
                    direction,
                    out var hit,
                    travelDistance,
                    Physics.DefaultRaycastLayers,
                    QueryTriggerInteraction.Ignore))
            {
                hit.collider.GetComponentInParent<HouseHitTarget>()?.ReceiveHit();
                return true;
            }

            transform.position += direction * travelDistance;
            remainingLifetime -= deltaTime;
            return remainingLifetime <= 0f;
        }
    }
}
