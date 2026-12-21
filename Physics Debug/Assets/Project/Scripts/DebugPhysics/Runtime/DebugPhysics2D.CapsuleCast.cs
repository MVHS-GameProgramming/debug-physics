using System.Collections.Generic;
using UnityEngine;

namespace DebugPhysics
{
    public static partial class DebugPhysics2D
    {
        public static RaycastHit2D CapsuleCast(Vector2 origin, Vector2 size, CapsuleDirection2D capsuleDirection, float angle, Vector2 direction, DebugTraceSettings settings)
        {
            RaycastHit2D hit = Physics2D.CapsuleCast(origin, size, capsuleDirection, angle, direction);
#if UNITY_EDITOR
            if (settings.Mode != DrawMode.None)
            {
                DrawCaspuleCastDebug(hit, origin, size, capsuleDirection, angle, direction, float.PositiveInfinity, settings);
            }
#endif
            return hit;
        }

        public static RaycastHit2D CapsuleCast(Vector2 origin, Vector2 size, CapsuleDirection2D capsuleDirection, float angle, Vector2 direction, float distance, DebugTraceSettings settings)
        {
            RaycastHit2D hit = Physics2D.CapsuleCast(origin, size, capsuleDirection, angle, direction, distance);
#if UNITY_EDITOR
            if (settings.Mode != DrawMode.None)
            {
                DrawCaspuleCastDebug(hit, origin, size, capsuleDirection, angle, direction, distance, settings);
            }
#endif
            return hit;
        }

        public static RaycastHit2D CapsuleCast(Vector2 origin, Vector2 size, CapsuleDirection2D capsuleDirection, float angle, Vector2 direction, float distance, int layerMask, DebugTraceSettings settings)
        {
            RaycastHit2D hit = Physics2D.CapsuleCast(origin, size, capsuleDirection, angle, direction, distance, layerMask);
#if UNITY_EDITOR
            if (settings.Mode != DrawMode.None)
            {
                DrawCaspuleCastDebug(hit, origin, size, capsuleDirection, angle, direction, distance, settings);
            }
#endif
            return hit;
        }



        public static RaycastHit2D[] CapsuleCastAll(Vector2 origin, Vector2 size, CapsuleDirection2D capsuleDirection, float angle, Vector2 direction, DebugTraceSettings settings)
        {
            RaycastHit2D[] hits = Physics2D.CapsuleCastAll(origin, size, capsuleDirection, angle, direction);
#if UNITY_EDITOR
            if (settings.Mode != DrawMode.None)
            {
                DrawCaspuleCastDebugMulti(hits, origin, size, capsuleDirection, angle, direction, float.PositiveInfinity, hits.Length, settings);
            }
#endif
            return hits;
        }

        public static RaycastHit2D[] CapsuleCastAll(Vector2 origin, Vector2 size, CapsuleDirection2D capsuleDirection, float angle, Vector2 direction, float distance, DebugTraceSettings settings)
        {
            RaycastHit2D[] hits = Physics2D.CapsuleCastAll(origin, size, capsuleDirection, angle, direction, distance);
#if UNITY_EDITOR
            if (settings.Mode != DrawMode.None)
            {
                DrawCaspuleCastDebugMulti(hits, origin, size, capsuleDirection, angle, direction, distance, hits.Length, settings);
            }
#endif
            return hits;
        }

        public static RaycastHit2D[] CapsuleCastAll(Vector2 origin, Vector2 size, CapsuleDirection2D capsuleDirection, float angle, Vector2 direction, float distance, int layerMask, DebugTraceSettings settings)
        {
            RaycastHit2D[] hits = Physics2D.CapsuleCastAll(origin, size, capsuleDirection, angle, direction, distance, layerMask);
#if UNITY_EDITOR
            if (settings.Mode != DrawMode.None)
            {
                DrawCaspuleCastDebugMulti(hits, origin, size, capsuleDirection, angle, direction, distance, hits.Length, settings);
            }
#endif
            return hits;
        }

        private static void DrawCaspuleCastDebug(RaycastHit2D hit, Vector2 origin, Vector2 size, CapsuleDirection2D capsuleDirection, float angle, Vector2 direction, float distance, DebugTraceSettings settings)
        {
            direction.Normalize();

            Vector2 endPoint = origin + direction * GetDrawDistance(distance, hit);
            float drawDuration = GetDrawDuration(settings);

            if (hit)
            {
                DebugDrawExtension.DrawCapsule2D(origin, size, capsuleDirection, angle, settings.HitColor, drawDuration);
                DebugDrawExtension.DrawCapsule2D(hit.centroid, size, capsuleDirection, angle, settings.HitColor, drawDuration);
                
                DrawCapsuleSweep(origin, hit.centroid, size, capsuleDirection, angle, direction, settings.HitColor, drawDuration);

                DebugDrawExtension.DrawSphere(hit.point, settings.HitPointRadius, Color.yellow, drawDuration);

                DrawCapsuleSweep(hit.centroid, endPoint, size, capsuleDirection, angle, direction, settings.MissColor, drawDuration);
                DebugDrawExtension.DrawCapsule2D(endPoint, size, capsuleDirection, angle, settings.MissColor, drawDuration);
            }
            else
            {
                DebugDrawExtension.DrawCapsule2D(origin, size, capsuleDirection, angle, settings.MissColor, drawDuration);
                DrawCapsuleSweep(origin, endPoint, size, capsuleDirection, angle, direction, settings.MissColor, drawDuration);
                DebugDrawExtension.DrawCapsule2D(endPoint, size, capsuleDirection, angle, settings.MissColor, drawDuration);
            }
        }

        private static void DrawCaspuleCastDebugMulti(IReadOnlyList<RaycastHit2D> hits, Vector2 origin, Vector2 size, CapsuleDirection2D capsuleDirection, float angle, Vector2 direction, float distance, int hitCount, DebugTraceSettings settings)
        {
            direction.Normalize();

            Vector2 endPoint = origin + direction * GetDrawDistance(distance, hits, hitCount);
            float drawDuration = GetDrawDuration(settings);

            if (hitCount > 0)
            {
                Vector2 lastHitCentroid = hits[hitCount - 1].centroid;


                DebugDrawExtension.DrawCapsule2D(origin, size, capsuleDirection, angle, settings.HitColor, drawDuration);
                DebugDrawExtension.DrawCapsule2D(lastHitCentroid, size, capsuleDirection, angle, settings.HitColor, drawDuration);

                DrawCapsuleSweep(origin, lastHitCentroid, size, capsuleDirection, angle, direction, settings.HitColor, drawDuration);


                for (int i = 0; i < hitCount; i++)
                {
                    DebugDrawExtension.DrawSphere(hits[i].point, settings.HitPointRadius, Color.yellow, drawDuration);
                }

                
                DrawCapsuleSweep(lastHitCentroid, endPoint, size, capsuleDirection, angle, direction, settings.MissColor, drawDuration);
                DebugDrawExtension.DrawCapsule2D(endPoint, size, capsuleDirection, angle, settings.MissColor, drawDuration);
            }
            else
            {
                DebugDrawExtension.DrawCapsule2D(origin, size, capsuleDirection, angle, settings.MissColor, drawDuration);
                DrawCapsuleSweep(origin, endPoint, size, capsuleDirection, angle, direction, settings.MissColor, drawDuration);
                DebugDrawExtension.DrawCapsule2D(endPoint, size, capsuleDirection, angle, settings.MissColor, drawDuration);
            }
        }


        private static void DrawCapsuleSweep(Vector2 start, Vector2 end, Vector2 size, CapsuleDirection2D capsuleDirection, float angle, Vector2 direction, Color color, float duration)
        {
            if (direction.sqrMagnitude == 0f)
                return;

            direction.Normalize();

            float radius = capsuleDirection == CapsuleDirection2D.Vertical ? size.x / 2f : size.y / 2f;
            float halfLength = capsuleDirection == CapsuleDirection2D.Vertical ? Mathf.Max(0f, size.y / 2f - radius) : Mathf.Max(0f, size.x / 2f - radius);
            Vector2 axis = capsuleDirection == CapsuleDirection2D.Vertical ? Vector2.up : Vector2.right;

            Quaternion rotation = Quaternion.Euler(0f, 0f, angle);
            axis = rotation * axis;

            Vector2 perpendicular = Vector2.Perpendicular(direction);

            // Select the end of the straight section on the
            // positive perpendicular side of the capsule.
            float sign = Mathf.Sign(Vector2.Dot(axis, perpendicular));

            Vector2 offset = axis * (halfLength * sign) + perpendicular * radius;

            Debug.DrawLine(start + offset, end + offset, color, duration);
            Debug.DrawLine(start - offset, end - offset, color, duration);
        }

    }
}