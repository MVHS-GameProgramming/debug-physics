using System.Collections.Generic;
using UnityEngine;


namespace DebugPhysics
{
    public static partial class DebugPhysics2D
    {
        public static Collider2D OverlapCapsule(Vector2 point, Vector2 size, CapsuleDirection2D direction, float angle, DebugDrawSettings settings)
        {
            Collider2D collider = Physics2D.OverlapCapsule(point, size, direction, angle);
#if UNITY_EDITOR
            if (settings.Mode != DrawMode.None)
            {
                DrawOverlapCapsule(collider, point, size, direction, angle, settings);
            }
#endif
            return collider;
        }

        public static Collider2D OverlapCapsule(Vector2 point, Vector2 size, CapsuleDirection2D direction, float angle, int layerMask, DebugDrawSettings settings)
        {
            Collider2D collider = Physics2D.OverlapCapsule(point, size, direction, angle, layerMask);
#if UNITY_EDITOR
            if (settings.Mode != DrawMode.None)
            {
                DrawOverlapCapsule(collider, point, size, direction, angle, settings);
            }
#endif
            return collider;
        }

        public static Collider2D[] OverlapCapsuleAll(Vector2 point, Vector2 size, CapsuleDirection2D direction, float angle, DebugDrawSettings settings)
        {
            Collider2D[] colliders = Physics2D.OverlapCapsuleAll(point, size, direction, angle);
#if UNITY_EDITOR
            if (settings.Mode != DrawMode.None)
            {
                DrawOverlapCapsuleDebugMulti(colliders, point, size, direction, angle, colliders.Length, settings);
            }
#endif
            return colliders;
        }

        public static Collider2D[] OverlapCapsuleAll(Vector2 point, Vector2 size, CapsuleDirection2D direction, float angle, int layerMask, DebugDrawSettings settings)
        {
            Collider2D[] colliders = Physics2D.OverlapCapsuleAll(point, size, direction, angle, layerMask);
#if UNITY_EDITOR
            if (settings.Mode != DrawMode.None)
            {
                DrawOverlapCapsuleDebugMulti(colliders, point, size, direction, angle, colliders.Length, settings);
            }
#endif
            return colliders;
        }



        private static void DrawOverlapCapsule(Collider2D collider, Vector2 point, Vector2 size, CapsuleDirection2D direction, float angle, DebugDrawSettings settings)
        {
            Color drawColor = collider != null ? settings.HitColor : settings.MissColor;
            float drawDuration = GetDrawDuration(settings);
            DebugDrawExtension.DrawCapsule2D(point, size, direction, angle, drawColor, drawDuration);
        }

        private static void DrawOverlapCapsuleDebugMulti(IReadOnlyList<Collider2D> colliders, Vector2 point, Vector2 size, CapsuleDirection2D direction, float angle, int hitCount, DebugDrawSettings settings)
        {
            float drawDuration = GetDrawDuration(settings);
            if (hitCount > 0 && colliders[0] != null)
            {
                DebugDrawExtension.DrawCapsule2D(point, size, direction, angle, settings.HitColor, drawDuration);
            }
            else
            {
                DebugDrawExtension.DrawCapsule2D(point, size, direction, angle, settings.MissColor, drawDuration);
            }
        }


    }
}
