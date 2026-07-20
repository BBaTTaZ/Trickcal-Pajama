using UnityEngine;

namespace TrickalPajama.Client
{
    [DisallowMultipleComponent]
    public sealed class HouseHitTarget : MonoBehaviour
    {
        [SerializeField] private Transform visualRoot;
        [SerializeField, Min(1f)] private float hitScaleMultiplier = 1.2f;
        [SerializeField, Min(0.01f)] private float feedbackDuration = 0.15f;

        private Vector3 defaultScale;
        private float remainingFeedbackTime;

        public int HitCount { get; private set; }

        private void Awake()
        {
            if (visualRoot == null)
            {
                visualRoot = transform.Find("VisualRoot");
            }

            if (visualRoot != null)
            {
                defaultScale = visualRoot.localScale;
            }
        }

        private void Update()
        {
            if (visualRoot == null || remainingFeedbackTime <= 0f)
            {
                return;
            }

            remainingFeedbackTime -= Time.deltaTime;
            if (remainingFeedbackTime <= 0f)
            {
                visualRoot.localScale = defaultScale;
            }
        }

        public void ReceiveHit()
        {
            HitCount++;
            if (visualRoot == null)
            {
                visualRoot = transform.Find("VisualRoot");
                if (visualRoot != null)
                {
                    defaultScale = visualRoot.localScale;
                }
            }

            if (visualRoot == null)
            {
                return;
            }

            visualRoot.localScale = defaultScale * hitScaleMultiplier;
            remainingFeedbackTime = feedbackDuration;
        }

        private void OnValidate()
        {
            hitScaleMultiplier = Mathf.Max(1f, hitScaleMultiplier);
            feedbackDuration = Mathf.Max(0.01f, feedbackDuration);
        }
    }
}
