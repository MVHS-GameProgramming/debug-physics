using System.Collections.Generic;
using System.Xml.Serialization;
using UnityEngine;
using UnityEngine.UIElements;
using static UnityEngine.LowLevelPhysics2D.PhysicsWorld;
using static UnityEngine.UI.Image;

namespace DebugPhysics
{
    public static partial class DebugPhysics2D
    {
        public static Collider2D OverlapCircle(Vector2 point, float radius, DebugDrawSettings settings)
        {
            Collider2D collider = Physics2D.OverlapCircle(point, radius);
#if UNITY_EDITOR
            if (settings.Mode != DrawMode.None)
            {
                DrawOverlapCircleDebug(collider, point, radius, settings);
            }
#endif
            return collider;
        }

        public static Collider2D OverlapCircle(Vector2 point, float radius, int layerMask, DebugDrawSettings settings)
        {
            Collider2D collider = Physics2D.OverlapCircle(point, radius, layerMask);
#if UNITY_EDITOR
            if (settings.Mode != DrawMode.None)
            {
                DrawOverlapCircleDebug(collider, point, radius, settings);
            }
#endif
            return collider;
        }

        public static Collider2D[] OverlapCircleAll(Vector2 point, float radius, DebugDrawSettings settings)
        {
            Collider2D[] colliders = Physics2D.OverlapCircleAll(point, radius);
#if UNITY_EDITOR
            if (settings.Mode != DrawMode.None)
            {
                DrawOverlapCircleDebugMulti(colliders, point, radius, colliders.Length, settings);
            }
#endif
            return colliders;
        }

        public static Collider2D[] OverlapCircleAll(Vector2 point, float radius, int layerMask, DebugDrawSettings settings)
        {
            Collider2D[] colliders = Physics2D.OverlapCircleAll(point, radius, layerMask);
#if UNITY_EDITOR
            if (settings.Mode != DrawMode.None)
            {
                DrawOverlapCircleDebugMulti(colliders, point, radius, colliders.Length, settings);
            }
#endif
            return colliders;
        }



        private static void DrawOverlapCircleDebug(Collider2D collider, Vector2 point, float radius, DebugDrawSettings settings)
        {
            Color drawColor = collider != null ? settings.HitColor : settings.MissColor;
            float drawDuration = GetDrawDuration(settings);
            DebugDrawExtension.DrawCircle(point, radius, drawColor, drawDuration);
        }

        private static void DrawOverlapCircleDebugMulti(IReadOnlyList<Collider2D> colliders, Vector2 point, float radius, int hitCount, DebugDrawSettings settings)
        {
            float drawDuration = GetDrawDuration(settings);
            if (hitCount > 0 && colliders[0] != null)
            {
                DebugDrawExtension.DrawCircle(point, radius, settings.HitColor, drawDuration);
            }
            else
            {
                DebugDrawExtension.DrawCircle(point, radius, settings.MissColor, drawDuration);
            }
        }

    }
}
