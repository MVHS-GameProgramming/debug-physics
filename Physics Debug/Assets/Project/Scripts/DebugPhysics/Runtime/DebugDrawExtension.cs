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
    }
}
