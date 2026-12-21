using System.Collections.Generic;
using UnityEngine;

namespace DebugPhysics
{
    public static partial class DebugPhysics2D
    {
        public static RaycastHit2D BoxCast(Vector2 origin, Vector2 size, float angle, Vector2 direction, DebugTraceSettings settings)
        {
            RaycastHit2D hit = Physics2D.BoxCast(origin, size, angle, direction, float.PositiveInfinity);
#if UNITY_EDITOR
            if (settings.Mode != DrawMode.None)
            {
                DrawBoxCastDebug(hit, origin, size, angle, direction, float.PositiveInfinity, settings);
            }
#endif
            return hit;
        }

        public static RaycastHit2D BoxCast(Vector2 origin, Vector2 size, float angle, Vector2 direction, float distance, DebugTraceSettings settings)
        {
            RaycastHit2D hit = Physics2D.BoxCast(origin, size, angle, direction, distance);
#if UNITY_EDITOR
            if (settings.Mode != DrawMode.None)
            {
                DrawBoxCastDebug(hit, origin, size, angle, direction, distance, settings);
            }
#endif
            return hit;
        }

        public static RaycastHit2D BoxCast(Vector2 origin, Vector2 size, float angle, Vector2 direction, float distance, int layerMask, DebugTraceSettings settings)
        {
            RaycastHit2D hit = Physics2D.BoxCast(origin, size, angle, direction, distance, layerMask);
#if UNITY_EDITOR
            if (settings.Mode != DrawMode.None)
            {
                DrawBoxCastDebug(hit, origin, size, angle, direction, distance, settings);
            }
#endif
            return hit;
        }

        public static RaycastHit2D[] BoxCastAll(Vector2 origin, Vector2 size, float angle, Vector2 direction, DebugTraceSettings settings)
        {
            RaycastHit2D[] hits = Physics2D.BoxCastAll(origin, size, angle, direction, float.PositiveInfinity);
#if UNITY_EDITOR
            if (settings.Mode != DrawMode.None)
            {
                DrawBoxCastDebugMulti(hits, origin, size, angle, direction, float.PositiveInfinity, hits.Length, settings);
            }
#endif
            return hits;
        }

        public static RaycastHit2D[] BoxCastAll(Vector2 origin, Vector2 size, float angle, Vector2 direction, float distance, DebugTraceSettings settings)
        {
            RaycastHit2D[] hits = Physics2D.BoxCastAll(origin, size, angle, direction, distance);
#if UNITY_EDITOR
            if (settings.Mode != DrawMode.None)
            {
                DrawBoxCastDebugMulti(hits, origin, size, angle, direction, distance, hits.Length, settings);
            }
#endif
            return hits;
        }

        public static RaycastHit2D[] BoxCastAll(Vector2 origin, Vector2 size, float angle, Vector2 direction, float distance, int layerMask, DebugTraceSettings settings)
        {
            RaycastHit2D[] hits = Physics2D.BoxCastAll(origin, size, angle, direction, distance, layerMask);
#if UNITY_EDITOR
            if (settings.Mode != DrawMode.None)
            {
                DrawBoxCastDebugMulti(hits, origin, size, angle, direction, distance, hits.Length, settings);
            }
#endif
            return hits;
        }




        private static void DrawBoxCastDebug(RaycastHit2D hit, Vector2 origin, Vector2 size, float angle, Vector2 direction, float distance, DebugTraceSettings settings)
        {
            direction.Normalize();

            Vector2 endPoint = origin + direction * GetDrawDistance(distance, hit);
            float drawDuration = GetDrawDuration(settings);

            if (hit)
            {
                DebugDrawExtension.DrawBox2D(origin, size, angle, settings.HitColor, drawDuration);
                DebugDrawExtension.DrawBox2D(hit.centroid, size, angle, settings.HitColor, drawDuration);

                DrawBoxSweep(origin, hit.centroid, size, angle, direction, settings.HitColor, drawDuration);

                DebugDrawExtension.DrawSphere(hit.point, settings.HitPointRadius, Color.yellow, drawDuration);

                DrawBoxSweep(hit.centroid, endPoint, size, angle, direction, settings.MissColor, drawDuration);
                DebugDrawExtension.DrawBox2D(endPoint, size, angle, settings.MissColor, drawDuration);
            }
            else
            {
                DebugDrawExtension.DrawBox2D(origin, size, angle, settings.MissColor, drawDuration);
                DrawBoxSweep(origin, endPoint, size, angle, direction, settings.MissColor, drawDuration);
                DebugDrawExtension.DrawBox2D(endPoint, size, angle, settings.MissColor, drawDuration);
            }
        }

        private static void DrawBoxCastDebugMulti(IReadOnlyList<RaycastHit2D> hits, Vector2 origin, Vector2 size, float angle, Vector2 direction, float distance, int hitCount, DebugTraceSettings settings)
        {
            direction.Normalize();

            Vector2 endPoint = origin + direction * GetDrawDistance(distance, hits, hitCount);
            float drawDuration = GetDrawDuration(settings);

            if (hitCount > 0)
            {
                Vector2 lastHitCentroid = hits[hitCount - 1].centroid;

                DebugDrawExtension.DrawBox2D(origin, size, angle, settings.HitColor, drawDuration);
                DebugDrawExtension.DrawBox2D(lastHitCentroid, size, angle, settings.HitColor, drawDuration);
                DrawBoxSweep(origin, lastHitCentroid, size, angle, direction, settings.HitColor, drawDuration);

                for (int i = 0; i < hitCount; i++)
                {
                    DebugDrawExtension.DrawSphere(hits[i].point, settings.HitPointRadius, Color.yellow, drawDuration);
                }

                DebugDrawExtension.DrawBox2D(endPoint, size, angle, settings.MissColor, drawDuration);
                DrawBoxSweep(lastHitCentroid, endPoint, size, angle, direction, settings.MissColor, drawDuration);
            }
            else
            {
                DebugDrawExtension.DrawBox2D(origin, size, angle, settings.MissColor, drawDuration);
                DrawBoxSweep(origin, endPoint, size, angle, direction, settings.MissColor, drawDuration);
                DebugDrawExtension.DrawBox2D(endPoint, size, angle, settings.MissColor, drawDuration);
            }
        }



        private static void DrawBoxSweep(Vector2 start, Vector2 end, Vector2 size, float angle, Vector2 direction, Color color, float duration)
        {
            Quaternion rotation = Quaternion.Euler(0f, 0f, angle);

            Vector2 right = rotation * Vector2.right * (size.x / 2f);
            Vector2 up = rotation * Vector2.up * (size.y / 2f);

            Vector2 perpendicular = Vector2.Perpendicular(direction);

            if (Vector2.Dot(right, perpendicular) < 0f)
            {
                right = -right;
            }

            if (Vector2.Dot(up, perpendicular) < 0f)
            {
                up = -up;
            }

            Vector2 offset = right + up;

            Debug.DrawLine(start + offset, end + offset, color, duration);
            Debug.DrawLine(start - offset, end - offset, color, duration);
        }


    }
}
