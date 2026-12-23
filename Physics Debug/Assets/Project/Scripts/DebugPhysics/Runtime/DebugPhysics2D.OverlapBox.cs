using System.Collections.Generic;
using UnityEngine;

namespace DebugPhysics
{
    public static partial class DebugPhysics2D
    {
        public static Collider2D OverlapBox(Vector2 point, Vector2 size, float angle, DebugDrawSettings settings)
        {
            Collider2D collider = Physics2D.OverlapBox(point, size, angle);
#if UNITY_EDITOR
            if (settings.Mode != DrawMode.None)
            {
                DrawOverlapBoxDebug(collider, point, size, angle, settings);
            }
#endif
            return collider;
        }

        public static Collider2D OverlapBox(Vector2 point, Vector2 size, float angle, int layerMask, DebugDrawSettings settings)
        {
            Collider2D collider = Physics2D.OverlapBox(point, size, angle, layerMask);
#if UNITY_EDITOR
            if (settings.Mode != DrawMode.None)
            {
                DrawOverlapBoxDebug(collider, point, size, angle, settings);
            }
#endif
            return collider;
        }

        public static Collider2D[] OverlapBoxAll(Vector2 point, Vector2 size, float angle, DebugDrawSettings settings)
        {
            Collider2D[] colliders = Physics2D.OverlapBoxAll(point, size, angle);
#if UNITY_EDITOR
            if (settings.Mode != DrawMode.None)
            {
                DrawOverlapBoxDebugMulti(colliders, point, size, angle, colliders.Length, settings);
            }
#endif
            return colliders;
        }

        public static Collider2D[] OverlapBoxAll(Vector2 point, Vector2 size, float angle, int layerMask, DebugDrawSettings settings)
        {
            Collider2D[] colliders = Physics2D.OverlapBoxAll(point, size, angle, layerMask);
#if UNITY_EDITOR
            if (settings.Mode != DrawMode.None)
            {
                DrawOverlapBoxDebugMulti(colliders, point, size, angle, colliders.Length, settings);
            }
#endif
            return colliders;
        }
        

        private static void DrawOverlapBoxDebug(Collider2D collider, Vector2 point, Vector2 size, float angle, DebugDrawSettings settings)
        {
            Color drawColor = collider != null ? settings.HitColor : settings.MissColor;
            float drawDuration = GetDrawDuration(settings);
            DebugDrawExtension.DrawBox2D(point, size, angle, drawColor, drawDuration);
        }

        private static void DrawOverlapBoxDebugMulti(IReadOnlyList<Collider2D> colliders, Vector2 point, Vector2 size, float angle, int hitCount, DebugDrawSettings settings)
        {
            float drawDuration = GetDrawDuration(settings);
            if (hitCount > 0 && colliders[0] != null)
            {
                DebugDrawExtension.DrawBox2D(point, size, angle, settings.HitColor, drawDuration);
            }
            else
            {
                DebugDrawExtension.DrawBox2D(point, size, angle, settings.MissColor, drawDuration);
            }
        }


    }
}
