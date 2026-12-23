using NUnit.Framework;
using UnityEngine;

namespace DebugPhysics.Tests
{
    public class OverlapPointTests
    {
        private GameObject m_Target;
        private GameObject m_SecondTarget;
        private BoxCollider2D m_Collider;
        private DebugDrawSettings m_Settings;

        [SetUp]
        public void Setup()
        {
            m_Target = new GameObject("Test Target");
            m_Target.transform.position = new Vector3(5f, 0f, 0f);
            m_Target.layer = 0;

            m_Collider = m_Target.AddComponent<BoxCollider2D>();
            m_Collider.size = Vector2.one;

            m_SecondTarget = null;
            m_Settings = DebugDrawSettings.Default;
            m_Settings.Mode = DrawMode.ForOneFrame;

            Physics2D.SyncTransforms();
        }

        [TearDown]
        public void Cleanup()
        {
            if (m_SecondTarget != null)
                Object.DestroyImmediate(m_SecondTarget);

            if (m_Target != null)
                Object.DestroyImmediate(m_Target);
        }

        private BoxCollider2D CreateSecondCollider(int layer)
        {
            m_SecondTarget = new GameObject("Second Target");
            m_SecondTarget.transform.position = new Vector3(5.25f, 0f, 0f);
            m_SecondTarget.layer = layer;

            BoxCollider2D collider = m_SecondTarget.AddComponent<BoxCollider2D>();
            collider.size = Vector2.one;

            Physics2D.SyncTransforms();
            return collider;
        }

        [Test]
        public void OverlapPoint_SingleHit()
        {
            Collider2D hit = DebugPhysics2D.OverlapPoint(new Vector2(5f, 0f), m_Settings);
            Assert.AreEqual(m_Collider, hit);
        }

        [Test]
        public void OverlapPoint_NoHit()
        {
            Collider2D hit = DebugPhysics2D.OverlapPoint(Vector2.zero, m_Settings);
            Assert.IsNull(hit);
        }

        [TestCase(5f, 0f, true)]
        [TestCase(5.4f, 0f, true)]
        [TestCase(4.4f, 0f, false)]
        [TestCase(5.6f, 0f, false)]
        [TestCase(5f, 0.6f, false)]
        public void OverlapPoint_WithPosition(float x, float y, bool shouldHit)
        {
            Collider2D hit = DebugPhysics2D.OverlapPoint(new Vector2(x, y), m_Settings);
            Assert.AreEqual(shouldHit, hit != null);

            if (shouldHit)
                Assert.AreEqual(m_Collider, hit);
        }

        [TestCase(1 << 0, true)]
        [TestCase(1 << 1, false)]
        [TestCase(0, false)]
        public void OverlapPoint_WithLayerMask(int layerMask, bool shouldHit)
        {
            Collider2D hit = DebugPhysics2D.OverlapPoint(new Vector2(5f, 0f), layerMask, m_Settings);
            Assert.AreEqual(shouldHit, hit != null);

            if (shouldHit)
                Assert.AreEqual(m_Collider, hit);
        }

        [Test]
        public void OverlapPointAll_MultipleHits()
        {
            BoxCollider2D secondCollider = CreateSecondCollider(0);

            Collider2D[] hits = DebugPhysics2D.OverlapPointAll(new Vector2(5f, 0f), m_Settings);

            Assert.AreEqual(2, hits.Length);
            CollectionAssert.AreEquivalent(new Collider2D[] { m_Collider, secondCollider }, hits);
        }

        [Test]
        public void OverlapPointAll_NoHits()
        {
            Collider2D[] hits = DebugPhysics2D.OverlapPointAll(Vector2.zero, m_Settings);

            Assert.IsNotNull(hits);
            Assert.AreEqual(0, hits.Length);
        }

        [TestCase(1 << 0, 1)]
        [TestCase(1 << 1, 1)]
        [TestCase((1 << 0) | (1 << 1), 2)]
        [TestCase(0, 0)]
        public void OverlapPointAll_WithLayerMask(int layerMask, int expectedHits)
        {
            BoxCollider2D secondCollider = CreateSecondCollider(1);

            Collider2D[] hits = DebugPhysics2D.OverlapPointAll(
                new Vector2(5f, 0f), layerMask, m_Settings);

            Assert.AreEqual(expectedHits, hits.Length);

            if ((layerMask & (1 << 0)) != 0)
                CollectionAssert.Contains(hits, m_Collider);

            if ((layerMask & (1 << 1)) != 0)
                CollectionAssert.Contains(hits, secondCollider);
        }

        [TestCase(DrawMode.None)]
        [TestCase(DrawMode.ForOneFrame)]
        [TestCase(DrawMode.ForDuration)]
        [TestCase(DrawMode.Persistent)]
        public void OverlapPoint_WithDrawMode(DrawMode mode)
        {
            m_Settings.Mode = mode;
            m_Settings.Duration = 0.1f;

            Collider2D hit = DebugPhysics2D.OverlapPoint(new Vector2(5f, 0f), m_Settings);
            Collider2D miss = DebugPhysics2D.OverlapPoint(Vector2.zero, m_Settings);
            Collider2D[] allHits = DebugPhysics2D.OverlapPointAll(new Vector2(5f, 0f), m_Settings);

            Assert.AreEqual(m_Collider, hit);
            Assert.IsNull(miss);
            Assert.AreEqual(1, allHits.Length);
            Assert.AreEqual(m_Collider, allHits[0]);
        }
    }
}
