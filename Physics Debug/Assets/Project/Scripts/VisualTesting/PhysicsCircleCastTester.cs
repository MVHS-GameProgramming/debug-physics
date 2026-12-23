using DebugPhysics;
using UnityEngine;

public class PhysicsCircleCastTester : MonoBehaviour
{
    public float distance;

    public float radius;

    public DebugDrawSettings traceSettings = DebugDrawSettings.Default;


    // Update is called once per frame
    void Update()
    {
        DebugPhysics2D.CircleCastAll(transform.position, radius, transform.right, traceSettings);
    }
}
