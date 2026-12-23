using DebugPhysics;
using UnityEngine;

public class Physics2DCpasuleOverlapTester : MonoBehaviour
{


    public Vector2 size;

    public CapsuleDirection2D direction2D;

    public float angle;

    public LayerMask mask;



    public DebugDrawSettings traceSettings = DebugDrawSettings.Default;


    // Update is called once per frame
    void Update()
    {
        DebugPhysics2D.OverlapCapsuleAll(transform.position, size, direction2D, angle, mask, traceSettings);
    }
}
