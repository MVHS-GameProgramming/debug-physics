using NUnit.Framework;
using UnityEngine;

namespace DebugPhysics.Tests
{
    /// <summary>
    /// Focused Edit Mode tests for the four OverlapCapsule wrappers.
    /// Verifies returned colliders and filtering, not debug-line appearance.
    /// </summary>
    public class OverlapCapsuleTests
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
        public void OverlapCapsule_SingleHit()
        {
            Collider2D hit = DebugPhysics2D.OverlapCapsule(
                new Vector2(5f, 0f), new Vector2(2f, 4f),
                CapsuleDirection2D.Vertical, 0f, m_Settings);

            Assert.AreEqual(m_Collider, hit);
        }

        [Test]
        public void OverlapCapsule_NoHit()
        {
            Collider2D hit = DebugPhysics2D.OverlapCapsule(
                Vector2.zero, new Vector2(2f, 4f),
                CapsuleDirection2D.Vertical, 0f, m_Settings);

            Assert.IsNull(hit);
        }

        // The target's left edge is x = 4.5. A horizontal capsule centered
        // at x = 0 reaches x = width / 2 (for width >= height).
        [TestCase(8f, false)]
        [TestCase(8.95f, false)]
        [TestCase(9.05f, true)]
        [TestCase(10f, true)]
        public void OverlapCapsule_WithSize(float width, bool shouldHit)
        {
            Collider2D hit = DebugPhysics2D.OverlapCapsule(
                Vector2.zero, new Vector2(width, 2f),
                CapsuleDirection2D.Horizontal, 0f, m_Settings);

            Assert.AreEqual(shouldHit, hit != null);
            if (shouldHit)
                Assert.AreEqual(m_Collider, hit);
        }

        // At x = 3, the vertical capsule reaches only x = 4;
        // the horizontal capsule reaches x = 5.
        [TestCase(CapsuleDirection2D.Vertical, 2f, 4f, false)]
        [TestCase(CapsuleDirection2D.Horizontal, 4f, 2f, true)]
        public void OverlapCapsule_WithDirection(
            CapsuleDirection2D capsuleDirection, float width, float height, bool shouldHit)
        {
            Collider2D hit = DebugPhysics2D.OverlapCapsule(
                new Vector2(3f, 0f), new Vector2(width, height),
                capsuleDirection, 0f, m_Settings);

            Assert.AreEqual(shouldHit, hit != null);
            if (shouldHit)
                Assert.AreEqual(m_Collider, hit);
        }

        // A 4x2 horizontal capsule centered at x = 3 overlaps the target
        // at 0 or 180 degrees, but not at 90 degrees.
        [TestCase(0f, true)]
        [TestCase(90f, false)]
        [TestCase(180f, true)]
        public void OverlapCapsule_WithRotation(float angle, bool shouldHit)
        {
            Collider2D hit = DebugPhysics2D.OverlapCapsule(
                new Vector2(3f, 0f), new Vector2(4f, 2f),
                CapsuleDirection2D.Horizontal, angle, m_Settings);

            Assert.AreEqual(shouldHit, hit != null);
            if (shouldHit)
                Assert.AreEqual(m_Collider, hit);
        }

        [TestCase(1 << 0, true)]
        [TestCase(1 << 1, false)]
        [TestCase(0, false)]
        public void OverlapCapsule_WithLayerMask(int layerMask, bool shouldHit)
        {
            Collider2D hit = DebugPhysics2D.OverlapCapsule(
                new Vector2(5f, 0f), new Vector2(2f, 4f),
                CapsuleDirection2D.Vertical, 0f, layerMask, m_Settings);

            Assert.AreEqual(shouldHit, hit != null);
            if (shouldHit)
                Assert.AreEqual(m_Collider, hit);
        }

        [Test]
        public void OverlapCapsuleAll_MultipleHits()
        {
            GameObject secondTarget = new GameObject("Second Target");
            try
            {
                secondTarget.transform.position = new Vector3(7f, 0f, 0f);
                BoxCollider2D secondCollider = secondTarget.AddComponent<BoxCollider2D>();
                secondCollider.size = Vector2.one;
                Physics2D.SyncTransforms();

                Collider2D[] hits = DebugPhysics2D.OverlapCapsuleAll(
                    new Vector2(6f, 0f), new Vector2(4f, 2f),
                    CapsuleDirection2D.Horizontal, 0f, m_Settings);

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
        public void OverlapCapsuleAll_NoHits()
        {
            Collider2D[] hits = DebugPhysics2D.OverlapCapsuleAll(
                Vector2.zero, new Vector2(2f, 4f),
                CapsuleDirection2D.Vertical, 0f, m_Settings);

            Assert.IsNotNull(hits);
            Assert.AreEqual(0, hits.Length);
        }

        [TestCase(1 << 0, 1)]
        [TestCase(1 << 1, 1)]
        [TestCase((1 << 0) | (1 << 1), 2)]
        [TestCase(0, 0)]
        public void OverlapCapsuleAll_WithLayerMask(int layerMask, int expectedHits)
        {
            GameObject secondTarget = new GameObject("Layer 1 Target");
            try
            {
                secondTarget.layer = 1;
                secondTarget.transform.position = new Vector3(7f, 0f, 0f);
                BoxCollider2D secondCollider = secondTarget.AddComponent<BoxCollider2D>();
                secondCollider.size = Vector2.one;
                Physics2D.SyncTransforms();

                Collider2D[] hits = DebugPhysics2D.OverlapCapsuleAll(
                    new Vector2(6f, 0f), new Vector2(4f, 2f),
                    CapsuleDirection2D.Horizontal, 0f, layerMask, m_Settings);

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
        public void OverlapCapsule_WithDrawMode(DrawMode mode)
        {
            m_Settings.Mode = mode;
            m_Settings.Duration = 2f;

            // Visualization settings must not change physics results.
            Assert.AreEqual(m_Collider, DebugPhysics2D.OverlapCapsule(
                new Vector2(5f, 0f), new Vector2(2f, 4f),
                CapsuleDirection2D.Vertical, 0f, m_Settings));

            Assert.IsNull(DebugPhysics2D.OverlapCapsule(
                Vector2.zero, new Vector2(2f, 4f),
                CapsuleDirection2D.Vertical, 0f, m_Settings));

            Collider2D[] hits = DebugPhysics2D.OverlapCapsuleAll(
                new Vector2(5f, 0f), new Vector2(2f, 4f),
                CapsuleDirection2D.Vertical, 0f, m_Settings);

            Assert.AreEqual(1, hits.Length);
            Assert.AreEqual(m_Collider, hits[0]);
        }

        [Test]
        public void OverlapCapsule_MismatchedDimensions_MatchesUnity()
        {
            // When direction and size don't align, let Unity define the
            // geometry. The debug wrapper must return Unity's same result.
            Vector2 point = new Vector2(3.75f, 0f);
            Vector2 size = new Vector2(2f, 3f);

            Collider2D expected = Physics2D.OverlapCapsule(
                point, size, CapsuleDirection2D.Horizontal, 0f);
            Collider2D actual = DebugPhysics2D.OverlapCapsule(
                point, size, CapsuleDirection2D.Horizontal, 0f, m_Settings);

            Assert.AreEqual(expected, actual);
        }
    }
}
