using UnityEngine;

namespace DebugPhysics
{
    public static partial class DebugPhysics2D
    {
        public static RaycastHit2D CircleCast(Vector2 origin, float radius, Vector2 direction, DebugTraceSettings settings)
        {
            RaycastHit2D hit = Physics2D.CircleCast(origin, radius, direction);
#if UNITY_EDITOR
            if (settings.Mode != DrawMode.None)
            {
                DrawCircleCastDebug(hit, origin, radius, direction, float.PositiveInfinity, settings);
            }
#endif
            return hit;
        }

        public static RaycastHit2D CircleCast(Vector2 origin, float radius, Vector2 direction, float distance, DebugTraceSettings settings)
        {
            RaycastHit2D hit = Physics2D.CircleCast(origin, radius, direction, distance);
#if UNITY_EDITOR
            if (settings.Mode != DrawMode.None)
            {
                DrawCircleCastDebug(hit, origin, radius, direction, distance, settings);
            }
#endif
            return hit;
        }

        private static void DrawCircleCastDebug(RaycastHit2D hit, Vector2 origin, float radius, Vector2 direction, float distance, DebugTraceSettings settings)
        {
            Vector2 endPoint = origin + direction.normalized * GetDrawDistance(distance, hit);
            float drawDuration = GetDrawDuration(settings);


            if (hit)
            {
                Vector2 hitCentroid = origin + (direction * (hit.distance));
                Vector2 hitDirection = (hit.point - origin).normalized;
                hitDirection = Vector2.Perpendicular(hitDirection);

                DebugDrawExtension.DrawCircle(origin, radius, settings.HitColor, drawDuration);
                DebugDrawExtension.DrawCircle(hitCentroid, radius, settings.HitColor, drawDuration);
                Debug.DrawLine(origin + hitDirection * radius, hitCentroid + hitDirection * radius, settings.HitColor, drawDuration);
                Debug.DrawLine(origin - hitDirection * radius, hitCentroid - hitDirection * radius, settings.HitColor, drawDuration);

                DebugDrawExtension.DrawSphere(hit.point, settings.HitPointRadius, Color.yellow, drawDuration);

                Debug.DrawLine(hitCentroid + hitDirection * radius, endPoint + hitDirection * radius, settings.MissColor, drawDuration);
                Debug.DrawLine(hitCentroid - hitDirection * radius, endPoint - hitDirection * radius, settings.MissColor, drawDuration);
                DebugDrawExtension.DrawCircle(endPoint, radius, settings.MissColor, drawDuration);

            }
            else
            {
                Vector2 hitCentroid = origin + (direction * (distance));
                Vector2 traceDirection = Vector2.Perpendicular(direction);

                DebugDrawExtension.DrawCircle(origin, radius, settings.MissColor, drawDuration);
                DebugDrawExtension.DrawCircle(endPoint, radius, settings.MissColor, drawDuration);
                Debug.DrawLine(origin + traceDirection * radius, hitCentroid + traceDirection * radius, settings.MissColor, drawDuration);
                Debug.DrawLine(origin - traceDirection * radius, hitCentroid - traceDirection * radius, settings.MissColor, drawDuration);

            }

        }


    }
}
