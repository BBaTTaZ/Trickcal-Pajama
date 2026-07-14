using UnityEngine;
using UnityEngine.InputSystem;

namespace TrickalPajama.Client
{
    [DisallowMultipleComponent]
    public sealed class SphericalFlightController : MonoBehaviour
    {
        private const float DirectionEpsilon = 0.000001f;

        [Header("Planet")]
        [SerializeField] private Transform planetCenter;
        [SerializeField, Min(0.01f)] private float surfaceRadius = 10f;
        [SerializeField, Min(0f)] private float minAltitude = 1f;
        [SerializeField, Min(0f)] private float maxAltitude = 4f;

        [Header("Flight")]
        [SerializeField, Min(0f)] private float moveSpeed = 6f;
        [SerializeField, Min(0f)] private float climbSpeed = 3f;

        private InputAction moveAction;
        private InputAction ascendAction;
        private InputAction descendAction;

        public float Altitude => planetCenter == null
            ? 0f
            : Vector3.Distance(transform.position, planetCenter.position) - surfaceRadius;

        private void OnEnable()
        {
            var actions = InputSystem.actions;
            if (actions == null)
            {
                Debug.LogError("Project-wide Input Actions are not configured.", this);
                enabled = false;
                return;
            }

            moveAction = actions.FindAction("Player/Move");
            ascendAction = actions.FindAction("Player/Jump");
            descendAction = actions.FindAction("Player/Crouch");

            if (moveAction == null || ascendAction == null || descendAction == null)
            {
                Debug.LogError("Player/Move, Player/Jump, and Player/Crouch Input Actions are required.", this);
                enabled = false;
                return;
            }

            SnapToFlightShell();
        }

        private void Update()
        {
            var moveInput = moveAction.ReadValue<Vector2>();
            var climbInput = (ascendAction.IsPressed() ? 1f : 0f)
                - (descendAction.IsPressed() ? 1f : 0f);

            Simulate(moveInput, climbInput, Time.deltaTime);
        }

        public void Simulate(Vector2 moveInput, float climbInput, float deltaTime)
        {
            if (planetCenter == null || deltaTime <= 0f)
            {
                return;
            }

            var center = planetCenter.position;
            var offset = transform.position - center;
            var localUp = offset.sqrMagnitude > DirectionEpsilon
                ? offset.normalized
                : transform.up;

            var highestAltitude = Mathf.Max(minAltitude, maxAltitude);
            var currentAltitude = Mathf.Clamp(offset.magnitude - surfaceRadius, minAltitude, highestAltitude);
            var nextAltitude = Mathf.Clamp(
                currentAltitude + Mathf.Clamp(climbInput, -1f, 1f) * climbSpeed * deltaTime,
                minAltitude,
                highestAltitude);
            var nextRadius = surfaceRadius + nextAltitude;

            var forward = Vector3.ProjectOnPlane(transform.forward, localUp);
            if (forward.sqrMagnitude <= DirectionEpsilon)
            {
                forward = Vector3.ProjectOnPlane(Vector3.forward, localUp);
            }

            if (forward.sqrMagnitude <= DirectionEpsilon)
            {
                forward = Vector3.ProjectOnPlane(Vector3.right, localUp);
            }

            forward.Normalize();
            var right = Vector3.Cross(localUp, forward);
            var tangentInput = Vector2.ClampMagnitude(moveInput, 1f);
            var tangentDirection = forward * tangentInput.y + right * tangentInput.x;
            var nextUp = localUp;

            if (tangentDirection.sqrMagnitude > DirectionEpsilon)
            {
                var inputMagnitude = tangentDirection.magnitude;
                tangentDirection /= inputMagnitude;

                var rotationAxis = Vector3.Cross(localUp, tangentDirection).normalized;
                var angle = moveSpeed * inputMagnitude * deltaTime / nextRadius * Mathf.Rad2Deg;
                nextUp = Quaternion.AngleAxis(angle, rotationAxis) * localUp;
            }

            var nextPosition = center + nextUp * nextRadius;
            var nextRotation = Quaternion.FromToRotation(transform.up, nextUp) * transform.rotation;
            transform.SetPositionAndRotation(nextPosition, nextRotation);
        }

        private void SnapToFlightShell()
        {
            if (planetCenter == null)
            {
                Debug.LogError("Planet Center is required.", this);
                enabled = false;
                return;
            }

            var center = planetCenter.position;
            var offset = transform.position - center;
            var localUp = offset.sqrMagnitude > DirectionEpsilon
                ? offset.normalized
                : transform.up;
            var highestAltitude = Mathf.Max(minAltitude, maxAltitude);
            var altitude = Mathf.Clamp(offset.magnitude - surfaceRadius, minAltitude, highestAltitude);
            var position = center + localUp * (surfaceRadius + altitude);
            var rotation = Quaternion.FromToRotation(transform.up, localUp) * transform.rotation;

            transform.SetPositionAndRotation(position, rotation);
        }

        private void OnValidate()
        {
            surfaceRadius = Mathf.Max(0.01f, surfaceRadius);
            minAltitude = Mathf.Max(0f, minAltitude);
            maxAltitude = Mathf.Max(minAltitude, maxAltitude);
            moveSpeed = Mathf.Max(0f, moveSpeed);
            climbSpeed = Mathf.Max(0f, climbSpeed);
        }
    }
}
