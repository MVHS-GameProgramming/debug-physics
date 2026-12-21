using UnityEngine;


namespace DebugPhysics
{

    public static class DebugDrawExtension
    {
        public static void DrawSphere(Vector3 center, float radius, Color color, float duration = 0f, int segments = 16)
        {
            if (segments < 3 || radius <= 0f) return;

            float step = 360f / segments;

            for (int i = 0; i < segments; i++)
            {
                float angleA = Mathf.Deg2Rad * (i * step);
                float angleB = Mathf.Deg2Rad * ((i + 1) * step);

                // XY plane circle
                Vector3 p1 = center + new Vector3(Mathf.Cos(angleA), Mathf.Sin(angleA), 0f) * radius;
                Vector3 p2 = center + new Vector3(Mathf.Cos(angleB), Mathf.Sin(angleB), 0f) * radius;
                Debug.DrawLine(p1, p2, color, duration);

                // XZ plane circle
                p1 = center + new Vector3(Mathf.Cos(angleA), 0f, Mathf.Sin(angleA)) * radius;
                p2 = center + new Vector3(Mathf.Cos(angleB), 0f, Mathf.Sin(angleB)) * radius;
                Debug.DrawLine(p1, p2, color, duration);

                // YZ plane circle
                p1 = center + new Vector3(0f, Mathf.Cos(angleA), Mathf.Sin(angleA)) * radius;
                p2 = center + new Vector3(0f, Mathf.Cos(angleB), Mathf.Sin(angleB)) * radius;
                Debug.DrawLine(p1, p2, color, duration);
            }
        }

        public static void DrawCircle(Vector2 center, float radius, Color color, float duration = 0f, int segments = 32)
        {
            if (segments < 3 || radius <= 0f) return;

            float angleStep = Mathf.PI * 2f / segments;
            Vector2 prevPoint = center + new Vector2(radius, 0f);

            for (int i = 1; i <= segments; i++)
            {
                float angle = angleStep * i;
                Vector2 nextPoint = center + new Vector2(Mathf.Cos(angle) * radius, Mathf.Sin(angle) * radius);

                Debug.DrawLine(prevPoint, nextPoint, color, duration);
                prevPoint = nextPoint;
            }
        }

        public static void DrawBox2D(Vector2 center, Vector2 size, float angleDegrees, Color color, float duration = 0f)
        {
            Quaternion rotation = Quaternion.Euler(0f, 0f, angleDegrees);
            Vector2 halfSize = size * 0.5f;

            Vector2 topLeft = center + (Vector2)(rotation * new Vector2(-halfSize.x, halfSize.y));
            Vector2 topRight = center + (Vector2)(rotation * new Vector2(halfSize.x, halfSize.y));
            Vector2 bottomRight = center + (Vector2)(rotation * new Vector2(halfSize.x, -halfSize.y));
            Vector2 bottomLeft = center + (Vector2)(rotation * new Vector2(-halfSize.x, -halfSize.y));

            Debug.DrawLine(topLeft, topRight, color, duration);
            Debug.DrawLine(topRight, bottomRight, color, duration);
            Debug.DrawLine(bottomRight, bottomLeft, color, duration);
            Debug.DrawLine(bottomLeft, topLeft, color, duration);
        }

        public static void DrawCapsule2D(Vector2 center, Vector2 size, CapsuleDirection2D direction, float angleDeg, Color color, float duration = 0f, int endSegments = 32)
        {
            bool isVertical = direction == CapsuleDirection2D.Vertical;
            float radius = (isVertical ? size.x : size.y) * 0.5f;
            float totalLength = isVertical ? size.y : size.x;
            float straightHalf = Mathf.Max(0f, (totalLength * 0.5f) - radius);

            Quaternion rot = Quaternion.Euler(0, 0, angleDeg);
            Vector2 axis = rot * (isVertical ? Vector2.up : Vector2.right);
            Vector2 perp = new Vector2(axis.y, -axis.x);

            Vector2 capA = center + axis * straightHalf;
            Vector2 capB = center - axis * straightHalf;

            Debug.DrawLine(capA + perp * radius, capB + perp * radius, color, duration);
            Debug.DrawLine(capA - perp * radius, capB - perp * radius, color, duration);

            float startAngle = Mathf.Atan2(perp.y, perp.x);
            for (int i = 0; i < endSegments; i++)
            {
                float a0 = startAngle + (Mathf.PI * i / endSegments);
                float a1 = startAngle + (Mathf.PI * (i + 1) / endSegments);

                Vector2 p0 = new Vector2(Mathf.Cos(a0), Mathf.Sin(a0)) * radius;
                Vector2 p1 = new Vector2(Mathf.Cos(a1), Mathf.Sin(a1)) * radius;

                Debug.DrawLine(capA + p0, capA + p1, color, duration);
                Debug.DrawLine(capB - p0, capB - p1, color, duration);
            }
        }
    }
}
