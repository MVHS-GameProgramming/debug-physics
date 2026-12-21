using System.Collections.Generic;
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

        public static RaycastHit2D CircleCast(Vector2 origin, float radius, Vector2 direction, float distance, int layerMask, DebugTraceSettings settings)
        {
            RaycastHit2D hit = Physics2D.CircleCast(origin, radius, direction, distance, layerMask);
#if UNITY_EDITOR
            if (settings.Mode != DrawMode.None)
            {
                DrawCircleCastDebug(hit, origin, radius, direction, distance, settings);
            }
#endif
            return hit;
        }

        public static RaycastHit2D[] CircleCastAll(Vector2 origin, float radius, Vector2 direction, DebugTraceSettings settings)
        {
            RaycastHit2D[] hits = Physics2D.CircleCastAll(origin, radius, direction);
#if UNITY_EDITOR
            if (settings.Mode != DrawMode.None)
            {
                DrawCircleCastDebugMulti(hits, origin, radius, direction, float.PositiveInfinity, hits.Length, settings);
            }
#endif
            return hits;
        }

        public static RaycastHit2D[] CircleCastAll(Vector2 origin, float radius, Vector2 direction, float distance, DebugTraceSettings settings)
        {
            RaycastHit2D[] hits = Physics2D.CircleCastAll(origin, radius, direction, distance);
#if UNITY_EDITOR
            if (settings.Mode != DrawMode.None)
            {
                DrawCircleCastDebugMulti(hits, origin, radius, direction, distance, hits.Length, settings);
            }
#endif
            return hits;
        }

        public static RaycastHit2D[] CircleCastAll(Vector2 origin, float radius, Vector2 direction, float distance, int layerMask, DebugTraceSettings settings)
        {
            RaycastHit2D[] hits = Physics2D.CircleCastAll(origin, radius, direction, distance, layerMask);
#if UNITY_EDITOR
            if (settings.Mode != DrawMode.None)
            {
                DrawCircleCastDebugMulti(hits, origin, radius, direction, distance, hits.Length, settings);
            }
#endif
            return hits;
        }

        private static void DrawCircleCastDebug(RaycastHit2D hit, Vector2 origin, float radius, Vector2 direction, float distance, DebugTraceSettings settings)
        {
            direction.Normalize();
            Vector2 endPoint = origin + direction * GetDrawDistance(distance, hit);
            Vector2 offset = Vector2.Perpendicular(direction) * radius;
            float drawDuration = GetDrawDuration(settings);

            if (hit)
            {
                DebugDrawExtension.DrawCircle(origin, radius, settings.HitColor, drawDuration);
                DebugDrawExtension.DrawCircle(hit.centroid, radius, settings.HitColor, drawDuration);
                Debug.DrawLine(origin + offset, hit.centroid + offset, settings.HitColor, drawDuration);
                Debug.DrawLine(origin - offset, hit.centroid - offset, settings.HitColor, drawDuration);

                DebugDrawExtension.DrawSphere(hit.point, settings.HitPointRadius, Color.yellow, drawDuration);

                Debug.DrawLine(hit.centroid + offset, endPoint + offset, settings.MissColor, drawDuration);
                Debug.DrawLine(hit.centroid - offset, endPoint - offset, settings.MissColor, drawDuration);
                DebugDrawExtension.DrawCircle(endPoint, radius, settings.MissColor, drawDuration);
            }
            else
            {
                DebugDrawExtension.DrawCircle(origin, radius, settings.MissColor, drawDuration);
                DebugDrawExtension.DrawCircle(endPoint, radius, settings.MissColor, drawDuration);
                Debug.DrawLine(origin + offset, endPoint + offset, settings.MissColor, drawDuration);
                Debug.DrawLine(origin - offset, endPoint - offset, settings.MissColor, drawDuration);
            }

        }

        private static void DrawCircleCastDebugMulti(IReadOnlyList<RaycastHit2D> hits, Vector2 origin, float radius, Vector2 direction, float distance, int hitCount, DebugTraceSettings settings)
        {
            direction.Normalize();
            Vector2 endPoint = origin + direction * GetDrawDistance(distance, hits, hitCount);
            Vector2 offset = Vector2.Perpendicular(direction) * radius;
            float drawDuration = GetDrawDuration(settings);

            if (hitCount > 0)
            {
                Vector2 lastHitCenter = hits[hitCount - 1].centroid;

                DebugDrawExtension.DrawCircle(origin, radius, settings.HitColor, drawDuration);
                DebugDrawExtension.DrawCircle(lastHitCenter, radius, settings.HitColor, drawDuration);
                Debug.DrawLine(origin + offset, lastHitCenter + offset, settings.HitColor, drawDuration);
                Debug.DrawLine(origin - offset, lastHitCenter - offset, settings.HitColor, drawDuration);

                for (int i = 0; i < hitCount; i++)
                {
                    DebugDrawExtension.DrawSphere(hits[i].point,settings.HitPointRadius, Color.yellow, drawDuration);
                }

                Debug.DrawLine(lastHitCenter + offset, endPoint + offset, settings.MissColor, drawDuration);
                Debug.DrawLine(lastHitCenter - offset, endPoint - offset, settings.MissColor, drawDuration);
                DebugDrawExtension.DrawCircle(endPoint, radius, settings.MissColor, drawDuration);
            }
            else
            {
                DebugDrawExtension.DrawCircle(origin, radius, settings.MissColor, drawDuration);
                DebugDrawExtension.DrawCircle(endPoint, radius, settings.MissColor, drawDuration);
                Debug.DrawLine(origin + offset, endPoint + offset, settings.MissColor, drawDuration);
                Debug.DrawLine(origin - offset, endPoint - offset, settings.MissColor, drawDuration);
            }
        }


    }
}
