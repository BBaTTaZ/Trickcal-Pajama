using UnityEngine;
using UnityEngine.InputSystem;

namespace TrickalPajama.Client
{
    [DisallowMultipleComponent]
    public sealed class LocalProjectileShooter : MonoBehaviour
    {
        [SerializeField, Min(0f)] private float spawnOffset = 0.5f;
        [SerializeField, Min(0.01f)] private float projectileSpeed = 20f;
        [SerializeField, Min(0.01f)] private float projectileLifetime = 2f;
        [SerializeField, Min(0.01f)] private float projectileScale = 0.2f;

        private InputAction attackAction;

        private void OnEnable()
        {
            var actions = InputSystem.actions;
            if (actions == null)
            {
                Debug.LogError("Project-wide Input Actions are not configured.", this);
                enabled = false;
                return;
            }

            attackAction = actions.FindAction("Player/Attack");
            if (attackAction == null)
            {
                Debug.LogError("Player/Attack Input Action is required.", this);
                enabled = false;
            }
        }

        private void Update()
        {
            if (attackAction.WasPressedThisFrame())
            {
                Fire();
            }
        }

        public LocalProjectile Fire()
        {
            var projectileRoot = new GameObject("ProjectileRoot");
            projectileRoot.transform.SetPositionAndRotation(
                transform.position + transform.forward * spawnOffset,
                transform.rotation);

            var visualRoot = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            visualRoot.name = "VisualRoot";
            visualRoot.transform.SetParent(projectileRoot.transform, false);
            visualRoot.transform.localScale = Vector3.one * projectileScale;
            Destroy(visualRoot.GetComponent<Collider>());

            var projectile = projectileRoot.AddComponent<LocalProjectile>();
            projectile.Launch(transform.forward, projectileSpeed, projectileLifetime);
            return projectile;
        }

        private void OnValidate()
        {
            spawnOffset = Mathf.Max(0f, spawnOffset);
            projectileSpeed = Mathf.Max(0.01f, projectileSpeed);
            projectileLifetime = Mathf.Max(0.01f, projectileLifetime);
            projectileScale = Mathf.Max(0.01f, projectileScale);
        }
    }
}
