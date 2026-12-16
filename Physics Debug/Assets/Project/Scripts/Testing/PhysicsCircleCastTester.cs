using DebugPhysics;
using UnityEngine;

public class PhysicsCircleCastTester : MonoBehaviour
{
    public float distance;

    public float radius;

    public DebugTraceSettings traceSettings = DebugTraceSettings.Default;


    // Update is called once per frame
    void Update()
    {
        DebugPhysics2D.CircleCast(transform.position, radius, transform.right, distance, traceSettings);
    }
}
