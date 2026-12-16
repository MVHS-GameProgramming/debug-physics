using System.Collections.Generic;
using UnityEngine;



namespace DebugPhysics
{

    public static partial class DebugPhysics2D
    {
        public static RaycastHit2D Linecast(Vector2 start, Vector2 end, DebugTraceSettings settings)
        {
            RaycastHit2D hit = Physics2D.Linecast(start, end);
#if UNITY_EDITOR
            if (settings.Mode != DrawMode.None)
            {
                DrawLinecastDebug(hit, start, end, settings);
            }
#endif
            return hit;
        }

        public static RaycastHit2D Linecast(Vector2 start, Vector2 end, int layerMask, DebugTraceSettings settings)
        {
            RaycastHit2D hit = Physics2D.Linecast(start, end, layerMask);
#if UNITY_EDITOR
            if (settings.Mode != DrawMode.None)
            {
                DrawLinecastDebug(hit, start, end, settings);
            }
#endif
            return hit;
        }

        public static RaycastHit2D[] LinecastAll(Vector2 start, Vector2 end, DebugTraceSettings settings)
        {
            RaycastHit2D[] hits = Physics2D.LinecastAll(start, end);
#if UNITY_EDITOR
            if (settings.Mode != DrawMode.None)
            {
                DrawLinecastDebugMulti(hits, start, end, hits.Length, settings);
            }
#endif
            return hits;
        }

        public static RaycastHit2D[] LinecastAll(Vector2 start, Vector2 end, int layerMask, DebugTraceSettings settings)
        {
            RaycastHit2D[] hits = Physics2D.LinecastAll(start, end, layerMask);
#if UNITY_EDITOR
            if (settings.Mode != DrawMode.None)
            {
                DrawLinecastDebugMulti(hits, start, end, hits.Length, settings);
            }
#endif
            return hits;
        }


        private static void DrawLinecastDebug(RaycastHit2D hit, Vector2 start, Vector2 end, DebugTraceSettings settings)
        { 
            float drawDuration = GetDrawDuration(settings);

            if (hit)
            {
                Debug.DrawLine(start, hit.point, settings.HitColor, drawDuration);
                DebugDrawExtension.DrawSphere(hit.point, settings.HitPointRadius, Color.yellow, drawDuration);
                Debug.DrawLine(hit.point, end, settings.MissColor, drawDuration);
            }
            else
            {
                Debug.DrawLine(start, end, settings.MissColor, drawDuration);
            }
        }


        private static void DrawLinecastDebugMulti(IReadOnlyList<RaycastHit2D> hits, Vector2 start, Vector2 end, int hitCount, DebugTraceSettings settings)
        {
            float drawDuration = GetDrawDuration(settings);

            if (hitCount > 0)
            {
                for (int i = 0; i < hitCount; i++)
                {
                    RaycastHit2D hit = hits[i];
                    DebugDrawExtension.DrawSphere(hit.point, settings.HitPointRadius, Color.yellow, drawDuration);
                }

                RaycastHit2D lastHit = hits[hitCount - 1];
                Debug.DrawLine(start, lastHit.point, settings.HitColor, drawDuration);
                Debug.DrawLine(lastHit.point, end, settings.MissColor, drawDuration);
            }
            else
            {
                Debug.DrawLine(start, end, settings.MissColor, drawDuration);
            }
        }
    }


}
