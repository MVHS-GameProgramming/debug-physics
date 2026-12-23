using DebugPhysics;
using UnityEngine;
using UnityEngine.InputSystem;

public class Physics2DPointOverlapTester : MonoBehaviour
{


    public float radius;

    public LayerMask mask;



    public DebugDrawSettings traceSettings = DebugDrawSettings.Default;


    // Update is called once per frame
    void Update()
    {

        DebugPhysics2D.OverlapPointAll(transform.position, mask, traceSettings);


    }
}
