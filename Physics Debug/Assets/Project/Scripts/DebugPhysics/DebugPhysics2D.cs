
using System.Collections.Generic;
using UnityEngine;



namespace DebugPhysics
{

    public static partial class DebugPhysics2D
    {

        private const float MAX_INFINITE_DRAW_DISTANCE = 1000f;
        private const float PERSISTENT_DRAW_TIME = 1000f;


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


      
    }
}
