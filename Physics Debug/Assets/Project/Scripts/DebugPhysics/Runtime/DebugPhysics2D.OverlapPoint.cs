using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;
using static UnityEngine.LowLevelPhysics2D.PhysicsWorld;

namespace DebugPhysics
{
    public static partial class DebugPhysics2D
    {
        public static Collider2D OverlapPoint(Vector2 point, DebugDrawSettings settings)
        {
            Collider2D collider = Physics2D.OverlapPoint(point);
#if UNITY_EDITOR
            if (settings.Mode != DrawMode.None)
            {
                DrawOverlapPoint(collider, point, settings);
            }
#endif
            return collider;
        }

        public static Collider2D OverlapPoint(Vector2 point, int layerMask, DebugDrawSettings settings)
        {
            Collider2D collider = Physics2D.OverlapPoint(point, layerMask);
#if UNITY_EDITOR
            if (settings.Mode != DrawMode.None)
            {
                DrawOverlapPoint(collider, point, settings);
            }
#endif
            return collider;
        }

        public static Collider2D[] OverlapPointAll(Vector2 point, DebugDrawSettings settings)
        {
            Collider2D[] colliders = Physics2D.OverlapPointAll(point);
#if UNITY_EDITOR
            if (settings.Mode != DrawMode.None)
            {
                DrawOverlapPointMulti(colliders, point, colliders.Length, settings);
            }
#endif
            return colliders;
        }

        public static Collider2D[] OverlapPointAll(Vector2 point, int layerMask, DebugDrawSettings settings)
        {
            Collider2D[] colliders = Physics2D.OverlapPointAll(point, layerMask);
#if UNITY_EDITOR
            if (settings.Mode != DrawMode.None)
            {
                DrawOverlapPointMulti(colliders, point, colliders.Length, settings);
            }
#endif
            return colliders;
        }



        private static void DrawOverlapPoint(Collider2D collider, Vector2 point, DebugDrawSettings settings)
        {
            Color drawColor = collider != null ? settings.HitColor : settings.MissColor;
            float drawDuration = GetDrawDuration(settings);
            DebugDrawExtension.DrawSphere(point, settings.HitPointRadius, drawColor, drawDuration);
        }

        private static void DrawOverlapPointMulti(IReadOnlyList<Collider2D> colliders, Vector2 point, int hitCount, DebugDrawSettings settings)
        {
            float drawDuration = GetDrawDuration(settings);
            if (hitCount > 0 && colliders[0] != null)
            {
                DebugDrawExtension.DrawSphere(point, settings.HitPointRadius, settings.HitColor, drawDuration);
            }
            else
            {
                DebugDrawExtension.DrawSphere(point, settings.HitPointRadius, settings.MissColor, drawDuration);
            }
        }
    }
}
