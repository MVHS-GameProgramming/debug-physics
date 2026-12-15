using DebugPhysics;
using UnityEngine;

public class Physics2DRayTraceTester : MonoBehaviour
{


    public float m_TraceDistance = 1000;

    public DebugTraceSettings settings = DebugTraceSettings.Default;


    private void Update()
    {
        //var hit = DebugPhysics2D.Raycast(transform.position, transform.right, m_TraceDistance, settings);
        //if (hit)
        //{
        //    Debug.Log($"Hit: {hit.collider.gameObject}, Position: {hit.point}");
        //}

        var hits = DebugPhysics2D.RaycastAll(transform.position, transform.right, settings);
        Physics.Linecast(transform.position,  Vector2.up);
    }

}
  