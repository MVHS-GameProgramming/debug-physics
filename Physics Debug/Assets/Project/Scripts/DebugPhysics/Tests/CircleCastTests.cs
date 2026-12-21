using NUnit.Framework;
using UnityEngine;

namespace DebugPhysics.Tests
{
    public class CircleCastTests
    {
        private GameObject m_Target;
        private BoxCollider2D m_Collider;
        private DebugTraceSettings m_Settings;

        [SetUp]
        public void Setup()
        {
            m_Target = new GameObject("Test Target");
            m_Target.transform.position = new Vector3(5f, 0f, 0f);

            m_Collider = m_Target.AddComponent<BoxCollider2D>();
            m_Collider.size = Vector2.one;

            m_Settings = DebugTraceSettings.Default;
            m_Settings.Mode = DrawMode.ForOneFrame;

            Physics2D.SyncTransforms();
        }

        [TearDown]
        public void Cleanup()
        {
            Object.DestroyImmediate(m_Target);
        }

        [Test]
        public void CircleCast_SingleHit()
        {
            RaycastHit2D hit = DebugPhysics2D.CircleCast(Vector2.zero, 1f, Vector2.right, m_Settings);

            Assert.AreEqual(m_Collider, hit.collider);
            Assert.AreEqual(3.5f, hit.distance, 0.01f);
        }
    }
}