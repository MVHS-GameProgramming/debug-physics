using DebugPhysics;
using UnityEngine;

public class Physics2DLineTraceTester : MonoBehaviour
{

    public Transform m_Start1;
    public Transform m_Start2;
    public Transform m_Start3;
    public Transform m_End1;
    public Transform m_End2;
    public Transform m_End3;


    public LayerMask m_Test3LayerMask;

    public DebugTraceSettings settings1 = DebugTraceSettings.Default;
    public DebugTraceSettings settings2 = DebugTraceSettings.Default;
    public DebugTraceSettings settings3 = DebugTraceSettings.Default;


    private void Update()
    {
        DebugPhysics2D.Linecast(m_Start1.position, m_End1.position, settings1);
        DebugPhysics2D.LinecastAll(m_Start2.position, m_End2.position, settings2);
        DebugPhysics2D.LinecastAll(m_Start3.position, m_End3.position, m_Test3LayerMask, settings3);


    }

}
  