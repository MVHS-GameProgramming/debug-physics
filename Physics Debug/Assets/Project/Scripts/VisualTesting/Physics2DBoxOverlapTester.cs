using DebugPhysics;
using UnityEngine;

public class Physics2DBoxOverlapTester : MonoBehaviour
{


    public Vector2 size;

    public float angle;

    public LayerMask mask;



    public DebugDrawSettings traceSettings = DebugDrawSettings.Default;


    // Update is called once per frame
    void Update()
    {
        DebugPhysics2D.OverlapBoxAll(transform.position, size, angle, mask, traceSettings);
    }
}
