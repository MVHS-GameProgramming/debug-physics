using UnityEngine;

using NUnit.Framework;


namespace DebugPhysics.Tests
{
    /// <summary>
    /// Edit Mode tests for the six DebugPhysics2D.CapsuleCast / CapsuleCastAll overloads.
    /// Mirrors the BoxCastTests fixture and intentionally tests physics results,
    /// not the appearance of Debug.DrawLine visualizations.
    /// </summary>
    public class CapsuleCastTests
    {
        private static readonly Vector2 VerticalSize = new Vector2(2f, 4f);
        private static readonly Vector2 HorizontalSize = new Vector2(4f, 2f);
        private const float Tolerance = 0.02f;

        // The first target is a 1x1 box centered at (5, 0), with its left edge at x = 4.5.
        // A vertical 2x4 capsule extends 1 unit to its right, so the hit is at 3.5.
        // A horizontal 4x2 capsule extends 2 units to its right, so the hit is at 2.5.
        private const float VerticalHitDistance = 3.5f;
        private const float HorizontalHitDistance = 2.5f;

        private GameObject m_Target;
        private BoxCollider2D m_Collider;
        private GameObject m_SecondTarget;
        private BoxCollider2D m_SecondCollider;
        private DebugTraceSettings m_Settings;

        [SetUp]
        public void Setup()
        {
            m_Target = new GameObject("Test Target");
            m_Target.transform.position = new Vector3(5f, 0f, 0f);
            m_Target.layer = 0;

            m_Collider = m_Target.AddComponent<BoxCollider2D>();
            m_Collider.size = Vector2.one;

            m_Settings = DebugTraceSettings.Default;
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

        private void AddSecondTarget(int layer = 0)
        {
            m_SecondTarget = new GameObject("Second Target");
            m_SecondTarget.transform.position = new Vector3(10f, 0f, 0f);
            m_SecondTarget.layer = layer;

            m_SecondCollider = m_SecondTarget.AddComponent<BoxCollider2D>();
            m_SecondCollider.size = Vector2.one;

            Physics2D.SyncTransforms();
        }

        private static void AssertSameHit(RaycastHit2D expected, RaycastHit2D actual)
        {
            Assert.AreEqual(expected.collider, actual.collider);

            if (expected.collider == null)
                return;

            Assert.AreEqual(expected.distance, actual.distance, Tolerance);
            Assert.AreEqual(expected.centroid.x, actual.centroid.x, Tolerance);
            Assert.AreEqual(expected.centroid.y, actual.centroid.y, Tolerance);
            Assert.AreEqual(expected.point.x, actual.point.x, Tolerance);
            Assert.AreEqual(expected.point.y, actual.point.y, Tolerance);
            Assert.AreEqual(expected.normal.x, actual.normal.x, Tolerance);
            Assert.AreEqual(expected.normal.y, actual.normal.y, Tolerance);
        }

        // -------------------- SINGLE HIT / NO HIT --------------------

        [Test]
        public void CapsuleCast_SingleHit_DefaultDistance()
        {
            RaycastHit2D hit = DebugPhysics2D.CapsuleCast(
                Vector2.zero, VerticalSize, CapsuleDirection2D.Vertical, 0f,
                Vector2.right, m_Settings);

            Assert.AreEqual(m_Collider, hit.collider);
            Assert.AreEqual(VerticalHitDistance, hit.distance, Tolerance);
        }

        [Test]
        public void CapsuleCast_NoHit_DefaultDistance()
        {
            RaycastHit2D hit = DebugPhysics2D.CapsuleCast(
                Vector2.zero, VerticalSize, CapsuleDirection2D.Vertical, 0f,
                Vector2.left, m_Settings);

            Assert.IsNull(hit.collider);
        }

        [TestCase(1f, false)]
        [TestCase(3f, false)]
        [TestCase(3.49f, false)]
        [TestCase(3.51f, true)]
        [TestCase(4f, true)]
        [TestCase(10f, true)]
        [TestCase(1000f, true)]
        [TestCase(float.PositiveInfinity, true)]
        public void CapsuleCast_WithDistance(float distance, bool shouldHit)
        {
            RaycastHit2D hit = DebugPhysics2D.CapsuleCast(
                Vector2.zero, VerticalSize, CapsuleDirection2D.Vertical, 0f,
                Vector2.right, distance, m_Settings);

            Assert.AreEqual(shouldHit, hit.collider != null);
            if (shouldHit)
            {
                Assert.AreEqual(m_Collider, hit.collider);
                Assert.AreEqual(VerticalHitDistance, hit.distance, Tolerance);
            }
        }

        [TestCase(1 << 0, true)]
        [TestCase(1 << 1, false)]
        [TestCase(0, false)]
        public void CapsuleCast_WithLayerMask(int layerMask, bool shouldHit)
        {
            RaycastHit2D hit = DebugPhysics2D.CapsuleCast(
                Vector2.zero, VerticalSize, CapsuleDirection2D.Vertical, 0f,
                Vector2.right, 20f, layerMask, m_Settings);

            Assert.AreEqual(shouldHit, hit.collider != null);
            if (shouldHit)
            {
                Assert.AreEqual(m_Collider, hit.collider);
                Assert.AreEqual(VerticalHitDistance, hit.distance, Tolerance);
            }
        }

        // -------------------- CAPSULE GEOMETRY --------------------

        [TestCase(1f, 4f)]
        [TestCase(2f, 3.5f)]
        [TestCase(3f, 3f)]
        public void CapsuleCast_VerticalCapsule_WidthControlsSideClearance(
            float width, float expectedDistance)
        {
            RaycastHit2D hit = DebugPhysics2D.CapsuleCast(
                Vector2.zero, new Vector2(width, 4f), CapsuleDirection2D.Vertical,
                0f, Vector2.right, 10f, m_Settings);

            Assert.AreEqual(m_Collider, hit.collider);
            Assert.AreEqual(expectedDistance, hit.distance, Tolerance);
        }

        [TestCase(2f, 3.5f)]
        [TestCase(4f, 2.5f)]
        [TestCase(6f, 1.5f)]
        public void CapsuleCast_HorizontalCapsule_LengthControlsForwardClearance(
            float length, float expectedDistance)
        {
            RaycastHit2D hit = DebugPhysics2D.CapsuleCast(
                Vector2.zero, new Vector2(length, 2f), CapsuleDirection2D.Horizontal,
                0f, Vector2.right, 10f, m_Settings);

            Assert.AreEqual(m_Collider, hit.collider);
            Assert.AreEqual(expectedDistance, hit.distance, Tolerance);
        }

        [Test]
        public void CapsuleCast_HorizontalCapsule_SingleHit()
        {
            RaycastHit2D hit = DebugPhysics2D.CapsuleCast(
                Vector2.zero, HorizontalSize, CapsuleDirection2D.Horizontal,
                0f, Vector2.right, m_Settings);

            Assert.AreEqual(m_Collider, hit.collider);
            Assert.AreEqual(HorizontalHitDistance, hit.distance, Tolerance);
        }

        [TestCase(0f, 3.5f)]
        [TestCase(90f, 2.5f)]
        [TestCase(180f, 3.5f)]
        [TestCase(270f, 2.5f)]
        public void CapsuleCast_VerticalCapsule_RightAngleRotations(
            float angle, float expectedDistance)
        {
            RaycastHit2D hit = DebugPhysics2D.CapsuleCast(
                Vector2.zero, VerticalSize, CapsuleDirection2D.Vertical,
                angle, Vector2.right, 10f, m_Settings);

            Assert.AreEqual(m_Collider, hit.collider);
            Assert.AreEqual(expectedDistance, hit.distance, Tolerance);
        }

        [TestCase(0f, 2.5f)]
        [TestCase(90f, 3.5f)]
        [TestCase(180f, 2.5f)]
        [TestCase(270f, 3.5f)]
        public void CapsuleCast_HorizontalCapsule_RightAngleRotations(
            float angle, float expectedDistance)
        {
            RaycastHit2D hit = DebugPhysics2D.CapsuleCast(
                Vector2.zero, HorizontalSize, CapsuleDirection2D.Horizontal,
                angle, Vector2.right, 10f, m_Settings);

            Assert.AreEqual(m_Collider, hit.collider);
            Assert.AreEqual(expectedDistance, hit.distance, Tolerance);
        }

        [TestCase(CapsuleDirection2D.Vertical, 30f)]
        [TestCase(CapsuleDirection2D.Vertical, 45f)]
        [TestCase(CapsuleDirection2D.Vertical, 135f)]
        [TestCase(CapsuleDirection2D.Horizontal, 30f)]
        [TestCase(CapsuleDirection2D.Horizontal, 45f)]
        [TestCase(CapsuleDirection2D.Horizontal, 135f)]
        public void CapsuleCast_ArbitraryRotation_MatchesUnity(
            CapsuleDirection2D capsuleDirection, float angle)
        {
            Vector2 size = capsuleDirection == CapsuleDirection2D.Vertical
                ? VerticalSize : HorizontalSize;

            RaycastHit2D expected = Physics2D.CapsuleCast(
                Vector2.zero, size, capsuleDirection, angle, Vector2.right, 10f);
            RaycastHit2D actual = DebugPhysics2D.CapsuleCast(
                Vector2.zero, size, capsuleDirection, angle, Vector2.right,
                10f, m_Settings);

            Assert.AreEqual(m_Collider, expected.collider);
            AssertSameHit(expected, actual);
        }

        [Test]
        public void CapsuleCast_CentroidAndContactPoint()
        {
            RaycastHit2D hit = DebugPhysics2D.CapsuleCast(
                Vector2.zero, VerticalSize, CapsuleDirection2D.Vertical, 0f,
                Vector2.right, 10f, m_Settings);

            Assert.AreEqual(m_Collider, hit.collider);
            Assert.AreEqual(3.5f, hit.centroid.x, Tolerance);
            Assert.AreEqual(0f, hit.centroid.y, Tolerance);
            Assert.AreEqual(4.5f, hit.point.x, Tolerance);
        }

        [Test]
        public void CapsuleCast_NonNormalizedDirection()
        {
            RaycastHit2D hit = DebugPhysics2D.CapsuleCast(
                Vector2.zero, VerticalSize, CapsuleDirection2D.Vertical, 0f,
                new Vector2(10f, 0f), 10f, m_Settings);

            Assert.AreEqual(m_Collider, hit.collider);
            Assert.AreEqual(VerticalHitDistance, hit.distance, Tolerance);
        }

        [Test]
        public void CapsuleCast_MovingUp_AlongVerticalAxis()
        {
            m_Target.transform.position = new Vector3(0f, 5f, 0f);
            Physics2D.SyncTransforms();

            RaycastHit2D hit = DebugPhysics2D.CapsuleCast(
                Vector2.zero, VerticalSize, CapsuleDirection2D.Vertical, 0f,
                Vector2.up, 10f, m_Settings);

            Assert.AreEqual(m_Collider, hit.collider);
            Assert.AreEqual(2.5f, hit.distance, Tolerance);
        }

        [Test]
        public void CapsuleCast_MovingUp_AcrossHorizontalAxis()
        {
            m_Target.transform.position = new Vector3(0f, 5f, 0f);
            Physics2D.SyncTransforms();

            RaycastHit2D hit = DebugPhysics2D.CapsuleCast(
                Vector2.zero, HorizontalSize, CapsuleDirection2D.Horizontal, 0f,
                Vector2.up, 10f, m_Settings);

            Assert.AreEqual(m_Collider, hit.collider);
            Assert.AreEqual(3.5f, hit.distance, Tolerance);
        }

        [Test]
        public void CapsuleCast_OffsetOrigin()
        {
            RaycastHit2D hit = DebugPhysics2D.CapsuleCast(
                new Vector2(1f, 0f), VerticalSize, CapsuleDirection2D.Vertical,
                0f, Vector2.right, 10f, m_Settings);

            Assert.AreEqual(m_Collider, hit.collider);
            Assert.AreEqual(2.5f, hit.distance, Tolerance);
        }

        [Test]
        public void CapsuleCast_StartingInsideCollider_MatchesUnity()
        {
            m_Target.transform.position = Vector3.zero;
            Physics2D.SyncTransforms();

            RaycastHit2D expected = Physics2D.CapsuleCast(
                Vector2.zero, VerticalSize, CapsuleDirection2D.Vertical, 0f,
                Vector2.right, 5f);
            RaycastHit2D actual = DebugPhysics2D.CapsuleCast(
                Vector2.zero, VerticalSize, CapsuleDirection2D.Vertical, 0f,
                Vector2.right, 5f, m_Settings);

            AssertSameHit(expected, actual);
        }

        [Test]
        public void CapsuleCast_ZeroDistance_MatchesUnity()
        {
            RaycastHit2D expected = Physics2D.CapsuleCast(
                Vector2.zero, VerticalSize, CapsuleDirection2D.Vertical, 0f,
                Vector2.right, 0f);
            RaycastHit2D actual = DebugPhysics2D.CapsuleCast(
                Vector2.zero, VerticalSize, CapsuleDirection2D.Vertical, 0f,
                Vector2.right, 0f, m_Settings);

            AssertSameHit(expected, actual);
        }

        // -------------------- MULTI HIT --------------------

        [Test]
        public void CapsuleCastAll_MultipleHits_DefaultDistance()
        {
            AddSecondTarget();

            RaycastHit2D[] hits = DebugPhysics2D.CapsuleCastAll(
                Vector2.zero, VerticalSize, CapsuleDirection2D.Vertical, 0f,
                Vector2.right, m_Settings);

            Assert.AreEqual(2, hits.Length);
            Assert.AreEqual(m_Collider, hits[0].collider);
            Assert.AreEqual(m_SecondCollider, hits[1].collider);
            Assert.AreEqual(3.5f, hits[0].distance, Tolerance);
            Assert.AreEqual(8.5f, hits[1].distance, Tolerance);
        }

        [Test]
        public void CapsuleCastAll_MultipleHits_HorizontalCapsule()
        {
            AddSecondTarget();

            RaycastHit2D[] hits = DebugPhysics2D.CapsuleCastAll(
                Vector2.zero, HorizontalSize, CapsuleDirection2D.Horizontal,
                0f, Vector2.right, m_Settings);

            Assert.AreEqual(2, hits.Length);
            Assert.AreEqual(m_Collider, hits[0].collider);
            Assert.AreEqual(m_SecondCollider, hits[1].collider);
            Assert.AreEqual(2.5f, hits[0].distance, Tolerance);
            Assert.AreEqual(7.5f, hits[1].distance, Tolerance);
        }

        [Test]
        public void CapsuleCastAll_NoHits()
        {
            RaycastHit2D[] hits = DebugPhysics2D.CapsuleCastAll(
                Vector2.zero, VerticalSize, CapsuleDirection2D.Vertical, 0f,
                Vector2.left, m_Settings);

            Assert.IsNotNull(hits);
            Assert.AreEqual(0, hits.Length);
        }

        [TestCase(1f, 0)]
        [TestCase(3.49f, 0)]
        [TestCase(3.51f, 1)]
        [TestCase(5f, 1)]
        [TestCase(8.49f, 1)]
        [TestCase(8.51f, 2)]
        [TestCase(20f, 2)]
        [TestCase(float.PositiveInfinity, 2)]
        public void CapsuleCastAll_WithDistance(float distance, int expectedHits)
        {
            AddSecondTarget();

            RaycastHit2D[] hits = DebugPhysics2D.CapsuleCastAll(
                Vector2.zero, VerticalSize, CapsuleDirection2D.Vertical, 0f,
                Vector2.right, distance, m_Settings);

            Assert.AreEqual(expectedHits, hits.Length);
            if (expectedHits > 0)
            {
                Assert.AreEqual(m_Collider, hits[0].collider);
                Assert.AreEqual(3.5f, hits[0].distance, Tolerance);
            }
            if (expectedHits > 1)
            {
                Assert.AreEqual(m_SecondCollider, hits[1].collider);
                Assert.AreEqual(8.5f, hits[1].distance, Tolerance);
            }
        }

        [TestCase(1 << 0, 1)]
        [TestCase(1 << 1, 1)]
        [TestCase((1 << 0) | (1 << 1), 2)]
        [TestCase(0, 0)]
        public void CapsuleCastAll_WithLayerMask(int layerMask, int expectedHits)
        {
            AddSecondTarget(layer: 1);

            RaycastHit2D[] hits = DebugPhysics2D.CapsuleCastAll(
                Vector2.zero, VerticalSize, CapsuleDirection2D.Vertical, 0f,
                Vector2.right, 20f, layerMask, m_Settings);

            Assert.AreEqual(expectedHits, hits.Length);
            for (int i = 0; i < hits.Length; i++)
            {
                Assert.IsTrue(hits[i].collider == m_Collider ||
                              hits[i].collider == m_SecondCollider);
                Assert.IsTrue((layerMask &
                               (1 << hits[i].collider.gameObject.layer)) != 0);
            }

            if (layerMask == (1 << 0))
                Assert.AreEqual(m_Collider, hits[0].collider);
            if (layerMask == (1 << 1))
                Assert.AreEqual(m_SecondCollider, hits[0].collider);
            if (expectedHits == 2)
            {
                Assert.AreEqual(m_Collider, hits[0].collider);
                Assert.AreEqual(m_SecondCollider, hits[1].collider);
            }
        }

        [TestCase(CapsuleDirection2D.Vertical, 35f)]
        [TestCase(CapsuleDirection2D.Horizontal, 35f)]
        public void CapsuleCastAll_ArbitraryRotation_MatchesUnity(
            CapsuleDirection2D capsuleDirection, float angle)
        {
            AddSecondTarget();
            Vector2 size = capsuleDirection == CapsuleDirection2D.Vertical
                ? VerticalSize : HorizontalSize;

            RaycastHit2D[] expected = Physics2D.CapsuleCastAll(
                Vector2.zero, size, capsuleDirection, angle, Vector2.right, 20f);
            RaycastHit2D[] actual = DebugPhysics2D.CapsuleCastAll(
                Vector2.zero, size, capsuleDirection, angle, Vector2.right,
                20f, m_Settings);

            Assert.AreEqual(2, expected.Length);
            Assert.AreEqual(expected.Length, actual.Length);
            for (int i = 0; i < actual.Length; i++)
                AssertSameHit(expected[i], actual[i]);
        }

        [Test]
        public void CapsuleCastAll_StartingInsideCollider_MatchesUnity()
        {
            m_Target.transform.position = Vector3.zero;
            Physics2D.SyncTransforms();

            RaycastHit2D[] expected = Physics2D.CapsuleCastAll(
                Vector2.zero, VerticalSize, CapsuleDirection2D.Vertical, 0f,
                Vector2.right, 5f);
            RaycastHit2D[] actual = DebugPhysics2D.CapsuleCastAll(
                Vector2.zero, VerticalSize, CapsuleDirection2D.Vertical, 0f,
                Vector2.right, 5f, m_Settings);

            Assert.AreEqual(expected.Length, actual.Length);
            for (int i = 0; i < actual.Length; i++)
                AssertSameHit(expected[i], actual[i]);
        }

        // -------------------- DIAGONAL SWEEPS --------------------

        [TestCase(CapsuleDirection2D.Vertical)]
        [TestCase(CapsuleDirection2D.Horizontal)]
        public void CapsuleCast_DiagonalMovement_MatchesUnity(
            CapsuleDirection2D capsuleDirection)
        {
            m_Target.transform.position = new Vector3(5f, 5f, 0f);
            Physics2D.SyncTransforms();

            Vector2 size = capsuleDirection == CapsuleDirection2D.Vertical
                ? VerticalSize : HorizontalSize;
            Vector2 castDirection = new Vector2(2f, 2f); // Deliberately not normalized.

            RaycastHit2D expected = Physics2D.CapsuleCast(
                Vector2.zero, size, capsuleDirection, 25f, castDirection, 15f);
            RaycastHit2D actual = DebugPhysics2D.CapsuleCast(
                Vector2.zero, size, capsuleDirection, 25f, castDirection,
                15f, m_Settings);

            Assert.AreEqual(m_Collider, expected.collider);
            AssertSameHit(expected, actual);
        }

        [Test]
        public void CapsuleCastAll_DiagonalMovement_MatchesUnity()
        {
            AddSecondTarget();
            m_Target.transform.position = new Vector3(5f, 5f, 0f);
            m_SecondTarget.transform.position = new Vector3(10f, 10f, 0f);
            Physics2D.SyncTransforms();

            Vector2 castDirection = new Vector2(1f, 1f);
            RaycastHit2D[] expected = Physics2D.CapsuleCastAll(
                Vector2.zero, VerticalSize, CapsuleDirection2D.Vertical,
                30f, castDirection, 20f);
            RaycastHit2D[] actual = DebugPhysics2D.CapsuleCastAll(
                Vector2.zero, VerticalSize, CapsuleDirection2D.Vertical,
                30f, castDirection, 20f, m_Settings);

            Assert.AreEqual(2, expected.Length);
            Assert.AreEqual(expected.Length, actual.Length);
            for (int i = 0; i < actual.Length; i++)
                AssertSameHit(expected[i], actual[i]);
        }

        // -------------------- DRAW MODES (PHYSICS MUST BE UNCHANGED) --------------------

        [TestCase(DrawMode.None)]
        [TestCase(DrawMode.ForOneFrame)]
        [TestCase(DrawMode.ForDuration)]
        [TestCase(DrawMode.Persistent)]
        public void CapsuleCast_WithDrawMode_DoesNotChangePhysics(DrawMode mode)
        {
            m_Settings.Mode = mode;
            m_Settings.Duration = 0.2f;

            RaycastHit2D hit = DebugPhysics2D.CapsuleCast(
                Vector2.zero, VerticalSize, CapsuleDirection2D.Vertical, 0f,
                Vector2.right, 10f, m_Settings);
            RaycastHit2D miss = DebugPhysics2D.CapsuleCast(
                Vector2.zero, VerticalSize, CapsuleDirection2D.Vertical, 0f,
                Vector2.left, 10f, m_Settings);

            Assert.AreEqual(m_Collider, hit.collider);
            Assert.AreEqual(VerticalHitDistance, hit.distance, Tolerance);
            Assert.IsNull(miss.collider);
        }

        [TestCase(DrawMode.None)]
        [TestCase(DrawMode.ForOneFrame)]
        [TestCase(DrawMode.ForDuration)]
        [TestCase(DrawMode.Persistent)]
        public void CapsuleCastAll_WithDrawMode_DoesNotChangePhysics(DrawMode mode)
        {
            AddSecondTarget();
            m_Settings.Mode = mode;
            m_Settings.Duration = 0.2f;

            RaycastHit2D[] hits = DebugPhysics2D.CapsuleCastAll(
                Vector2.zero, VerticalSize, CapsuleDirection2D.Vertical, 0f,
                Vector2.right, 20f, m_Settings);
            RaycastHit2D[] misses = DebugPhysics2D.CapsuleCastAll(
                Vector2.zero, VerticalSize, CapsuleDirection2D.Vertical, 0f,
                Vector2.left, 20f, m_Settings);

            Assert.AreEqual(2, hits.Length);
            Assert.AreEqual(0, misses.Length);
            Assert.AreEqual(m_Collider, hits[0].collider);
            Assert.AreEqual(m_SecondCollider, hits[1].collider);
        }
    }
}

