using NUnit.Framework;
using UnityEngine;

namespace DebugPhysics.Tests
{
    /// <summary>
    /// Focused Edit Mode tests for the four OverlapCircle wrappers.
    /// Tests physics results, not the appearance of Debug.DrawLine output.
    /// Assumes the wrappers use DebugTraceSettings; rename if your settings type changed.
    /// </summary>
    public class OverlapCircleTests
    {
        private GameObject m_Target;
        private BoxCollider2D m_Collider;
        private DebugDrawSettings m_Settings;

        [SetUp]
        public void Setup()
        {
            m_Target = new GameObject("Test Target");
            m_Target.layer = 0;
            m_Target.transform.position = new Vector3(5f, 0f, 0f);

            m_Collider = m_Target.AddComponent<BoxCollider2D>();
            m_Collider.size = Vector2.one;

            m_Settings = DebugDrawSettings.Default;
            m_Settings.Mode = DrawMode.ForOneFrame;

            Physics2D.SyncTransforms();
        }

        [TearDown]
        public void Cleanup()
        {
            if (m_Target != null)
                Object.DestroyImmediate(m_Target);
        }

        [Test]
        public void OverlapCircle_SingleHit()
        {
            Collider2D hit = DebugPhysics2D.OverlapCircle(Vector2.zero, 5f, m_Settings);
            Assert.AreEqual(m_Collider, hit);
        }

        [Test]
        public void OverlapCircle_NoHit()
        {
            Collider2D hit = DebugPhysics2D.OverlapCircle(Vector2.zero, 1f, m_Settings);
            Assert.IsNull(hit);
        }

        // The target's left edge is at x = 4.5.
        [TestCase(4f, false)]
        [TestCase(4.48f, false)]
        [TestCase(4.51f, true)]
        [TestCase(5f, true)]
        public void OverlapCircle_WithRadius(float radius, bool shouldHit)
        {
            Collider2D hit = DebugPhysics2D.OverlapCircle(Vector2.zero, radius, m_Settings);
            Assert.AreEqual(shouldHit, hit != null);

            if (shouldHit)
                Assert.AreEqual(m_Collider, hit);
        }

        [TestCase(1 << 0, true)]
        [TestCase(1 << 1, false)]
        [TestCase(0, false)]
        public void OverlapCircle_WithLayerMask(int layerMask, bool shouldHit)
        {
            Collider2D hit = DebugPhysics2D.OverlapCircle(Vector2.zero, 5f, layerMask, m_Settings);
            Assert.AreEqual(shouldHit, hit != null);

            if (shouldHit)
                Assert.AreEqual(m_Collider, hit);
        }

        [Test]
        public void OverlapCircleAll_MultipleHits()
        {
            GameObject secondTarget = new GameObject("Second Target");
            try
            {
                secondTarget.transform.position = new Vector3(7f, 0f, 0f);
                BoxCollider2D secondCollider = secondTarget.AddComponent<BoxCollider2D>();
                secondCollider.size = Vector2.one;
                Physics2D.SyncTransforms();

                Collider2D[] hits = DebugPhysics2D.OverlapCircleAll(Vector2.zero, 8f, m_Settings);

                Assert.AreEqual(2, hits.Length);
                CollectionAssert.AreEquivalent(new Collider2D[] { m_Collider, secondCollider }, hits);
            }
            finally
            {
                Object.DestroyImmediate(secondTarget);
            }
        }

        [Test]
        public void OverlapCircleAll_NoHits()
        {
            Collider2D[] hits = DebugPhysics2D.OverlapCircleAll(Vector2.zero, 1f, m_Settings);
            Assert.IsNotNull(hits);
            Assert.AreEqual(0, hits.Length);
        }

        [TestCase(1 << 0, 1)]
        [TestCase(1 << 1, 1)]
        [TestCase((1 << 0) | (1 << 1), 2)]
        [TestCase(0, 0)]
        public void OverlapCircleAll_WithLayerMask(int layerMask, int expectedHits)
        {
            GameObject secondTarget = new GameObject("Layer 1 Target");
            try
            {
                secondTarget.layer = 1;
                secondTarget.transform.position = new Vector3(7f, 0f, 0f);
                BoxCollider2D secondCollider = secondTarget.AddComponent<BoxCollider2D>();
                secondCollider.size = Vector2.one;
                Physics2D.SyncTransforms();

                Collider2D[] hits = DebugPhysics2D.OverlapCircleAll(Vector2.zero, 8f, layerMask, m_Settings);

                Assert.AreEqual(expectedHits, hits.Length);
                if ((layerMask & (1 << 0)) != 0)
                    CollectionAssert.Contains(hits, m_Collider);
                if ((layerMask & (1 << 1)) != 0)
                    CollectionAssert.Contains(hits, secondCollider);
            }
            finally
            {
                Object.DestroyImmediate(secondTarget);
            }
        }

        [TestCase(DrawMode.None)]
        [TestCase(DrawMode.ForOneFrame)]
        [TestCase(DrawMode.ForDuration)]
        [TestCase(DrawMode.Persistent)]
        public void OverlapCircle_WithDrawMode(DrawMode mode)
        {
            m_Settings.Mode = mode;
            m_Settings.Duration = 2f;

            // Visualization settings must not change the physics results.
            Assert.AreEqual(m_Collider,
                DebugPhysics2D.OverlapCircle(Vector2.zero, 5f, m_Settings));
            Assert.IsNull(
                DebugPhysics2D.OverlapCircle(Vector2.zero, 1f, m_Settings));

            Collider2D[] hits = DebugPhysics2D.OverlapCircleAll(Vector2.zero, 5f, m_Settings);
            Assert.AreEqual(1, hits.Length);
            Assert.AreEqual(m_Collider, hits[0]);
        }
    }
}
