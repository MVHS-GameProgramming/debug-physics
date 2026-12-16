using UnityEngine;


namespace DebugPhysics
{

    public static class DebugDrawExtension
    {
        public static void DrawSphere(Vector3 center, float radius, Color color, float duration = 0f, int segments = 16)
        {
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

        public static void DrawCircle(Vector3 center, float radius, Color color, float duration = 0f, int segments = 32)
        {
            if (segments < 3 || radius <= 0f) return;

            float angleStep = Mathf.PI * 2f / segments;
            Vector2 prevPoint = center + new Vector3(radius, 0f, 0f);

            for (int i = 1; i <= segments; i++)
            {
                float angle = angleStep * i;
                Vector2 nextPoint = center + new Vector3(
                    Mathf.Cos(angle) * radius,
                    Mathf.Sin(angle) * radius,
                    0f
                );

                Debug.DrawLine(prevPoint, nextPoint, color, duration);
                prevPoint = nextPoint;
            }
        }
    }
}
