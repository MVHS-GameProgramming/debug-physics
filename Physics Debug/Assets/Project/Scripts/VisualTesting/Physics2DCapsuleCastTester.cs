using DebugPhysics;
using UnityEngine;

public class Physics2DCapsuleCastTester : MonoBehaviour
{
    public Vector2 size;

    public CapsuleDirection2D capsuleDirection;

    public float angle;

    public float distance;

    public LayerMask mask;






    public DebugTraceSettings traceSettings = DebugTraceSettings.Default;


    // Update is called once per frame
    void Update()
    {
        DebugPhysics2D.CapsuleCastAll(transform.position, size, capsuleDirection, angle, transform.right, traceSettings);
    }
}
