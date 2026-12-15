
using System.Collections.Generic;
using UnityEngine;



namespace DebugPhysics
{

    public static partial class DebugPhysics2D
    {

        private const float MAX_INFINITE_DRAW_DISTANCE = 1000f;
        private const float PERSISTENT_DRAW_TIME = 1000f;


        public static RaycastHit2D Raycast(Vector2 origin, Vector2 direction, DebugTraceSettings settings)
        {
            RaycastHit2D hit = Physics2D.Raycast(origin, direction);
#if UNITY_EDITOR
            if (settings.Mode != DrawMode.None)
            {
                DrawRaycastDebug(hit, origin, direction, float.PositiveInfinity, settings);
            }
#endif
            return hit;
        }


        public static RaycastHit2D Raycast(Vector2 origin, Vector2 direction, float distance, DebugTraceSettings settings)
        {
            RaycastHit2D hit = Physics2D.Raycast(origin, direction, distance);
#if UNITY_EDITOR
            if (settings.Mode != DrawMode.None)
            {
                DrawRaycastDebug(hit, origin, direction, distance, settings);
            }
#endif
            return hit;
        }


        public static RaycastHit2D Raycast(Vector2 origin, Vector2 direction, float distance, int layerMask, DebugTraceSettings settings)
        {
            RaycastHit2D hit = Physics2D.Raycast(origin, direction, distance, layerMask);
#if UNITY_EDITOR
            if (settings.Mode != DrawMode.None)
            {
                DrawRaycastDebug(hit, origin, direction, distance, settings);
            }
#endif
            return hit;
        }


        public static RaycastHit2D Raycast(Vector2 origin, Vector2 direction, float distance, int layerMask, float minDepth, DebugTraceSettings settings)
        {
            RaycastHit2D hit = Physics2D.Raycast(origin, direction, distance, layerMask, minDepth);
#if UNITY_EDITOR
            if (settings.Mode != DrawMode.None)
            {
                DrawRaycastDebug(hit, origin, direction, distance, settings);
            }
#endif
            return hit;
        }

        public static RaycastHit2D Raycast(Vector2 origin, Vector2 direction, float distance, int layerMask, float minDepth, float maxDepth, DebugTraceSettings settings)
        {
            RaycastHit2D hit = Physics2D.Raycast(origin, direction, distance, layerMask, minDepth, maxDepth);
#if UNITY_EDITOR
            if (settings.Mode != DrawMode.None)
            {
                DrawRaycastDebug(hit, origin, direction, distance, settings);
            }
#endif
            return hit;
        }


        public static int Raycast(Vector2 origin, Vector2 direction, ContactFilter2D contactFilter, RaycastHit2D[] results, [UnityEngine.Internal.DefaultValue("Mathf.Infinity")] float distance, DebugTraceSettings settings)
        {
            int hits = Physics2D.Raycast(origin, direction, contactFilter, results, distance);
#if UNITY_EDITOR
            if (settings.Mode != DrawMode.None)
            {
                DrawRaycastDebugMulti(results, origin, direction, distance, hits, settings);
            }
#endif
            return hits;
        }

        public static int Raycast(Vector2 origin, Vector2 direction, ContactFilter2D contactFilter, List<RaycastHit2D> results, float distance, DebugTraceSettings settings)
        {
            int hits = Physics2D.Raycast(origin, direction, contactFilter, results, distance);
#if UNITY_EDITOR
            if (settings.Mode != DrawMode.None)
            {
                DrawRaycastDebugMulti(results, origin, direction, distance, hits, settings);
            }
#endif
            return hits;
        }


        public static RaycastHit2D[] RaycastAll(Vector2 origin, Vector2 direction, DebugTraceSettings settings)
        {
            RaycastHit2D[] hits = Physics2D.RaycastAll(origin, direction);
#if UNITY_EDITOR
            if (settings.Mode != DrawMode.None)
            {
                DrawRaycastDebugMulti(hits, origin, direction, float.PositiveInfinity, hits.Length, settings);
            }
#endif
            return hits;
        }


        public static RaycastHit2D[] RaycastAll(Vector2 origin, Vector2 direction, float distance, DebugTraceSettings settings)
        {
            RaycastHit2D[] hits = Physics2D.RaycastAll(origin, direction, distance);
#if UNITY_EDITOR
            if (settings.Mode != DrawMode.None)
            {
                DrawRaycastDebugMulti(hits, origin, direction, distance, hits.Length, settings);
            }
#endif
            return hits;
        }

        public static RaycastHit2D[] RaycastAll(Vector2 origin, Vector2 direction, float distance, int layerMask, DebugTraceSettings settings)
        {
            RaycastHit2D[] hits = Physics2D.RaycastAll(origin, direction, distance, layerMask);
#if UNITY_EDITOR
            if (settings.Mode != DrawMode.None)
            {
                DrawRaycastDebugMulti(hits, origin, direction, distance, hits.Length, settings);
            }
#endif
            return hits;
        }

        public static RaycastHit2D[] RaycastAll(Vector2 origin, Vector2 direction, float distance, int layerMask, float minDepth, DebugTraceSettings settings)
        {
            RaycastHit2D[] hits = Physics2D.RaycastAll(origin, direction, distance, layerMask, minDepth);
#if UNITY_EDITOR
            if (settings.Mode != DrawMode.None)
            {
                DrawRaycastDebugMulti(hits, origin, direction, distance, hits.Length, settings);
            }
#endif
            return hits;
        }

        public static RaycastHit2D[] RaycastAll(Vector2 origin, Vector2 direction, [UnityEngine.Internal.DefaultValue("Mathf.Infinity")] float distance, [UnityEngine.Internal.DefaultValue("DefaultRaycastLayers")] int layerMask, [UnityEngine.Internal.DefaultValue("-Mathf.Infinity")] float minDepth, [UnityEngine.Internal.DefaultValue("Mathf.Infinity")] float maxDepth, DebugTraceSettings settings)
        {
            RaycastHit2D[] hits = Physics2D.RaycastAll(origin, direction, distance, layerMask, minDepth, maxDepth);
#if UNITY_EDITOR
            if (settings.Mode != DrawMode.None)
            {
                DrawRaycastDebugMulti(hits, origin, direction, distance, hits.Length, settings);
            }
#endif
            return hits;
        }


        private static float GetDrawDuration(DebugTraceSettings settings)
        {
            switch (settings.Mode)
            {
                case DrawMode.None:
                    return 0f;
                case DrawMode.ForDuration:
                    return settings.Duration;
                case DrawMode.Persistent:
                    return PERSISTENT_DRAW_TIME;
                default:
                    return 0f;
            }
        }


        private static float GetDrawDistance(float distance, RaycastHit2D hit)
        {
            if (float.IsPositiveInfinity(distance))
            {
                distance = MAX_INFINITE_DRAW_DISTANCE;
            }
            return Mathf.Max(distance, hit.distance);
        }


        private static float GetDrawDistance(float distance, IReadOnlyList<RaycastHit2D> hits, int hitCount)
        {
            if (float.IsPositiveInfinity(distance))
            {
                distance = MAX_INFINITE_DRAW_DISTANCE;
            }

            if (hitCount > 0)
            {
                distance = Mathf.Max(distance, hits[hitCount - 1].distance);
            }

            return distance;
        }


        private static void DrawRaycastDebug(RaycastHit2D hit, Vector2 origin, Vector2 direction, float distance, DebugTraceSettings settings)
        {
            Vector2 endPoint = origin + direction.normalized * GetDrawDistance(distance, hit);
            float drawDuration = GetDrawDuration(settings);

            if (hit)
            {
                Debug.DrawLine(origin, hit.point, settings.HitColor, drawDuration);
                DebugDrawExtension.DrawSphere(hit.point, settings.HitPointRadius, Color.yellow, drawDuration);
                Debug.DrawLine(hit.point, endPoint, settings.MissColor, drawDuration);
            }
            else
            {
                Debug.DrawLine(origin, endPoint, settings.MissColor, drawDuration);
            }
        }


        private static void DrawRaycastDebugMulti(IReadOnlyList<RaycastHit2D> hits, Vector2 origin, Vector2 direction, float distance, int hitCount, DebugTraceSettings settings)
        {
            Vector2 endPoint = origin + direction.normalized * GetDrawDistance(distance, hits, hitCount);
            float drawDuration = GetDrawDuration(settings);

            if (hitCount > 0)
            {
                for (int i = 0; i < hitCount; i++)
                {
                    RaycastHit2D hit = hits[i];
                    DebugDrawExtension.DrawSphere(hit.point, settings.HitPointRadius, Color.yellow, drawDuration);
                }

                RaycastHit2D lastHit = hits[hitCount - 1];
                Debug.DrawLine(origin, lastHit.point, settings.HitColor, drawDuration);
                Debug.DrawLine(lastHit.point, endPoint, settings.MissColor, drawDuration);
            }
            else
            {
                Debug.DrawLine(origin, endPoint, settings.MissColor, drawDuration);
            }
        }




    }
}
