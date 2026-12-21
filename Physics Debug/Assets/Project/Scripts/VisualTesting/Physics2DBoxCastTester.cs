using DebugPhysics;
using UnityEngine;

public class Physics2DBoxCastTester : MonoBehaviour
{
    public float distance;

    public float angle;

    public Vector2 size;



    public DebugTraceSettings traceSettings = DebugTraceSettings.Default;


    // Update is called once per frame
    void Update()
    {
        DebugPhysics2D.BoxCastAll(transform.position, size, angle, transform.right, distance, traceSettings);
    }
}
