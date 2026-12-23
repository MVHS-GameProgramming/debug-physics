using System;
using UnityEngine;


namespace DebugPhysics
{
    public enum DrawMode {None, ForOneFrame, ForDuration, Persistent }

    [Serializable]
    public struct DebugDrawSettings
    {
        public DrawMode Mode;
        public float Duration;
        public Color HitColor;
        public Color MissColor;

        [Min(0.001f)]
        public float HitPointRadius;

        public static DebugDrawSettings Default => new()
        {
            Mode = DrawMode.None,
            Duration = 0f,
            HitColor = Color.green,
            MissColor = Color.red,
            HitPointRadius = 0.05f
        };
    }


}





