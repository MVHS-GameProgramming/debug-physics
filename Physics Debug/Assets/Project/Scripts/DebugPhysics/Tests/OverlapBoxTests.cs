using NUnit.Framework;
using UnityEngine;

namespace DebugPhysics.Tests
{
    /// <summary>
    /// Focused Edit Mode tests for the four OverlapBox wrappers.
    /// Tests returned colliders and filtering, not the appearance of debug lines.
    /// </summary>
    public class OverlapBoxTests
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
        public void OverlapBox_SingleHit()
        {
            Collider2D hit = DebugPhysics2D.OverlapBox(
                Vector2.zero, new Vector2(10f, 2f), 0f, m_Settings);

            Assert.AreEqual(m_Collider, hit);
        }

        [Test]
        public void OverlapBox_NoHit()
        {
            Collider2D hit = DebugPhysics2D.OverlapBox(
                Vector2.zero, new Vector2(2f, 2f), 0f, m_Settings);

            Assert.IsNull(hit);
        }

        // Target left edge is x = 4.5. Query box is centered at x = 0,
        // so its width must exceed 9 units to overlap (avoiding exact contact).
        [TestCase(8f, false)]
        [TestCase(8.95f, false)]
        [TestCase(9.05f, true)]
        [TestCase(10f, true)]
        public void OverlapBox_WithSize(float width, bool shouldHit)
        {
            Collider2D hit = DebugPhysics2D.OverlapBox(
                Vector2.zero, new Vector2(width, 2f), 0f, m_Settings);

            Assert.AreEqual(shouldHit, hit != null);
            if (shouldHit)
                Assert.AreEqual(m_Collider, hit);
        }

        // At x = 3, an unrotated 4x1 box overlaps the target at x = 5.
        // At 90 degrees, its horizontal half-extent is only 0.5 units.
        [TestCase(0f, true)]
        [TestCase(90f, false)]
        [TestCase(180f, true)]
        public void OverlapBox_WithRotation(float angle, bool shouldHit)
        {
            Collider2D hit = DebugPhysics2D.OverlapBox(
                new Vector2(3f, 0f), new Vector2(4f, 1f), angle, m_Settings);

            Assert.AreEqual(shouldHit, hit != null);
            if (shouldHit)
                Assert.AreEqual(m_Collider, hit);
        }

        [TestCase(1 << 0, true)]
        [TestCase(1 << 1, false)]
        [TestCase(0, false)]
        public void OverlapBox_WithLayerMask(int layerMask, bool shouldHit)
        {
            Collider2D hit = DebugPhysics2D.OverlapBox(
                Vector2.zero, new Vector2(10f, 2f), 0f, layerMask, m_Settings);

            Assert.AreEqual(shouldHit, hit != null);
            if (shouldHit)
                Assert.AreEqual(m_Collider, hit);
        }

        [Test]
        public void OverlapBoxAll_MultipleHits()
        {
            GameObject secondTarget = new GameObject("Second Target");
            try
            {
                secondTarget.transform.position = new Vector3(7f, 0f, 0f);
                BoxCollider2D secondCollider = secondTarget.AddComponent<BoxCollider2D>();
                secondCollider.size = Vector2.one;
                Physics2D.SyncTransforms();

                Collider2D[] hits = DebugPhysics2D.OverlapBoxAll(
                    Vector2.zero, new Vector2(16f, 2f), 0f, m_Settings);

                Assert.AreEqual(2, hits.Length);
                CollectionAssert.AreEquivalent(
                    new Collider2D[] { m_Collider, secondCollider }, hits);
            }
            finally
            {
                Object.DestroyImmediate(secondTarget);
            }
        }

        [Test]
        public void OverlapBoxAll_NoHits()
        {
            Collider2D[] hits = DebugPhysics2D.OverlapBoxAll(
                Vector2.zero, new Vector2(2f, 2f), 0f, m_Settings);

            Assert.IsNotNull(hits);
            Assert.AreEqual(0, hits.Length);
        }

        [TestCase(1 << 0, 1)]
        [TestCase(1 << 1, 1)]
        [TestCase((1 << 0) | (1 << 1), 2)]
        [TestCase(0, 0)]
        public void OverlapBoxAll_WithLayerMask(int layerMask, int expectedHits)
        {
            GameObject secondTarget = new GameObject("Layer 1 Target");
            try
            {
                secondTarget.layer = 1;
                secondTarget.transform.position = new Vector3(7f, 0f, 0f);
                BoxCollider2D secondCollider = secondTarget.AddComponent<BoxCollider2D>();
                secondCollider.size = Vector2.one;
                Physics2D.SyncTransforms();

                Collider2D[] hits = DebugPhysics2D.OverlapBoxAll(
                    Vector2.zero, new Vector2(16f, 2f), 0f, layerMask, m_Settings);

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
        public void OverlapBox_WithDrawMode(DrawMode mode)
        {
            m_Settings.Mode = mode;
            m_Settings.Duration = 2f;

            // Visualization settings must not change physics results.
            Assert.AreEqual(m_Collider, DebugPhysics2D.OverlapBox(
                Vector2.zero, new Vector2(10f, 2f), 0f, m_Settings));
            Assert.IsNull(DebugPhysics2D.OverlapBox(
                Vector2.zero, new Vector2(2f, 2f), 0f, m_Settings));

            Collider2D[] hits = DebugPhysics2D.OverlapBoxAll(
                Vector2.zero, new Vector2(10f, 2f), 0f, m_Settings);
            Assert.AreEqual(1, hits.Length);
            Assert.AreEqual(m_Collider, hits[0]);
        }
    }
}
