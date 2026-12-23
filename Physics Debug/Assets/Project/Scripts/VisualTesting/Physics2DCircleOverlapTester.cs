using DebugPhysics;
using UnityEngine;

public class Physics2DCircleOverlapTester : MonoBehaviour
{


    public float radius;

    public LayerMask mask;



    public DebugDrawSettings traceSettings = DebugDrawSettings.Default;


    // Update is called once per frame
    void Update()
    {
        DebugPhysics2D.OverlapCircleAll(transform.position, radius, mask, traceSettings);
    }
}
