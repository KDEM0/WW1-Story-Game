using UnityEngine;
using UnityEngine.UI;

namespace Simulacrum.Scripts.Minigames
{
    [RequireComponent(typeof(RectTransform))]
    public sealed class WireGraphic : Graphic
    {
        [Header("Shape")]
        [SerializeField, Min(0.5f)] private float thickness = 6f;
        [SerializeField, Range(2, 64)] private int segments = 24;

        [Header("Motion")]
        [SerializeField, Min(0f)] private float smoothTime = 0.05f;

        [Header("Sag (concave)")]
        [SerializeField] private Vector2 sagDirection = Vector2.down;   // local-space "gravity"
        [SerializeField] private float sagPixels = 18f;                 // base sag in UI units
        [SerializeField] private float sagByLength = 0.10f;             // extra sag = len * this

        [Header("Inertia (extra dangle)")]
        [SerializeField, Min(0f)] private float inertia = 0.02f;        // how much endVel bends the curve

        private Vector2 start;
        private Vector2 endTarget;
        private Vector2 endSmoothed;
        private Vector2 endVel;

        private bool hasEnd;

        public RectTransform RectT => (RectTransform)transform;

        public void SetStartEnd(Vector2 startLocal, Vector2 endLocal)
        {
            start = startLocal;
            endTarget = endLocal;

            if (!hasEnd)
            {
                endSmoothed = endTarget;
                hasEnd = true;
            }

            SetVerticesDirty();
        }

        public void SetEndTarget(Vector2 endLocal)
        {
            endTarget = endLocal;
            SetVerticesDirty();
        }

        private void Update()
        {
            if (!hasEnd) return;

            var prev = endSmoothed;
            endSmoothed = Vector2.SmoothDamp(endSmoothed, endTarget, ref endVel, smoothTime);

            // Keep animating while settling (so it actually "dangles" after input stops).
            if ((endSmoothed - prev).sqrMagnitude > 0.0001f)
                SetVerticesDirty();
        }

        protected override void OnPopulateMesh(VertexHelper vh)
        {
            vh.Clear();

            var a = start;
            var b = endSmoothed;

            var chord = b - a;
            var len = chord.magnitude;
            if (len < 0.001f) return;

            // Control point: midpoint + sag + inertial offset
            var sagDir = sagDirection.sqrMagnitude < 1e-6f ? Vector2.down : sagDirection.normalized;
            var sagAmt = sagPixels + sagByLength * len;

            var mid = (a + b) * 0.5f;

            // Inertia: bend opposite motion (endVel points where the end is moving)
            var control = mid + sagDir * sagAmt - endVel * inertia;

            var half = thickness * 0.5f;
            var col32 = color;

            // Build a thick strip: 2 verts per sample point
            for (int i = 0; i <= segments; i++)
            {
                float t = i / (float)segments;

                Vector2 p = QuadBezier(a, control, b, t);
                Vector2 tan = QuadBezierTangent(a, control, b, t);
                if (tan.sqrMagnitude < 1e-6f) tan = chord;

                tan.Normalize();
                Vector2 n = new Vector2(-tan.y, tan.x) * half;

                // Optional UVs: along-wire t, across-wire 0/1 (handy if you add a texture later)
                vh.AddVert(p - n, col32, new Vector2(t, 0f));
                vh.AddVert(p + n, col32, new Vector2(t, 1f));
            }

            // Stitch triangles between consecutive segments
            for (int i = 0; i < segments; i++)
            {
                int idx = i * 2;

                // (L0, R0, L1) and (L1, R0, R1)
                vh.AddTriangle(idx, idx + 1, idx + 2);
                vh.AddTriangle(idx + 2, idx + 1, idx + 3);
            }
        }

        private static Vector2 QuadBezier(Vector2 a, Vector2 c, Vector2 b, float t)
        {
            float u = 1f - t;
            return (u * u) * a + (2f * u * t) * c + (t * t) * b;
        }

        private static Vector2 QuadBezierTangent(Vector2 a, Vector2 c, Vector2 b, float t)
        {
            // Derivative of quadratic Bézier:
            // 2(1-t)(c-a) + 2t(b-c)
            return 2f * (1f - t) * (c - a) + 2f * t * (b - c);
        }
    }
}
