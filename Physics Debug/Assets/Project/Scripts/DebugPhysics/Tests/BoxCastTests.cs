using NUnit.Framework;
using UnityEngine;

namespace DebugPhysics.Tests
{
    public class BoxCastTests
    {
        private static readonly Vector2 CastSize = new Vector2(2f, 2f);
        private const float ExpectedHitDistance = 3.5f;
        private const float Tolerance = 0.01f;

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
        }

        [Test]
        public void BoxCast_SingleHit()
        {
            RaycastHit2D hit = DebugPhysics2D.BoxCast(Vector2.zero, CastSize, 0f, Vector2.right, m_Settings);

            Assert.AreEqual(m_Collider, hit.collider);
            Assert.AreEqual(ExpectedHitDistance, hit.distance, Tolerance);
        }

        [Test]
        public void BoxCast_NoHit()
        {
            RaycastHit2D hit = DebugPhysics2D.BoxCast(Vector2.zero, CastSize, 0f, Vector2.left, m_Settings);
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
        public void BoxCast_WithDistance(float distance, bool shouldHit)
        {
            RaycastHit2D hit = DebugPhysics2D.BoxCast(Vector2.zero, CastSize, 0f, Vector2.right, distance, m_Settings);

            Assert.AreEqual(shouldHit, hit.collider != null);
            if (shouldHit)
            {
                Assert.AreEqual(m_Collider, hit.collider);
                Assert.AreEqual(ExpectedHitDistance, hit.distance, Tolerance);
            }
        }

        [TestCase(1 << 0, true)]
        [TestCase(1 << 1, false)]
        [TestCase(0, false)]
        public void BoxCast_WithLayerMask(int layerMask, bool shouldHit)
        {
            RaycastHit2D hit = DebugPhysics2D.BoxCast(Vector2.zero, CastSize, 0f, Vector2.right, 20f, layerMask, m_Settings);

            Assert.AreEqual(shouldHit, hit.collider != null);
            if (shouldHit)
            {
                Assert.AreEqual(m_Collider, hit.collider);
                Assert.AreEqual(ExpectedHitDistance, hit.distance, Tolerance);
            }
        }

        [TestCase(1f, 4f)]
        [TestCase(2f, 3.5f)]
        [TestCase(4f, 2.5f)]
        public void BoxCast_DifferentWidths(float width, float expectedDistance)
        {
            RaycastHit2D hit = DebugPhysics2D.BoxCast(Vector2.zero, new Vector2(width, 2f), 0f, Vector2.right, 10f, m_Settings);

            Assert.AreEqual(m_Collider, hit.collider);
            Assert.AreEqual(expectedDistance, hit.distance, Tolerance);
        }

        [TestCase(0f, 3.5f)]
        [TestCase(90f, 4f)]
        [TestCase(180f, 3.5f)]
        [TestCase(270f, 4f)]
        public void BoxCast_RightAngleRotations(float angle, float expectedDistance)
        {
            Vector2 nonSquareSize = new Vector2(2f, 1f);
            RaycastHit2D hit = DebugPhysics2D.BoxCast(Vector2.zero, nonSquareSize, angle, Vector2.right, 10f, m_Settings);

            Assert.AreEqual(m_Collider, hit.collider);
            Assert.AreEqual(expectedDistance, hit.distance, Tolerance);
        }

        [TestCase(30f)]
        [TestCase(45f)]
        [TestCase(135f)]
        public void BoxCast_ArbitraryRotation_MatchesUnity(float angle)
        {
            Vector2 nonSquareSize = new Vector2(2f, 1f);
            RaycastHit2D expected = Physics2D.BoxCast(Vector2.zero, nonSquareSize, angle, Vector2.right, 10f);
            RaycastHit2D actual = DebugPhysics2D.BoxCast(Vector2.zero, nonSquareSize, angle, Vector2.right, 10f, m_Settings);

            Assert.AreEqual(m_Collider, expected.collider);
            AssertSameHit(expected, actual);
        }

        [Test]
        public void BoxCast_CentroidAndContactPoint()
        {
            RaycastHit2D hit = DebugPhysics2D.BoxCast(Vector2.zero, CastSize, 0f, Vector2.right, 10f, m_Settings);

            Assert.AreEqual(m_Collider, hit.collider);
            Assert.AreEqual(3.5f, hit.centroid.x, Tolerance);
            Assert.AreEqual(0f, hit.centroid.y, Tolerance);
            Assert.AreEqual(4.5f, hit.point.x, Tolerance);
        }

        [Test]
        public void BoxCast_NonNormalizedDirection()
        {
            RaycastHit2D hit = DebugPhysics2D.BoxCast(Vector2.zero, CastSize, 0f, new Vector2(10f, 0f), 10f, m_Settings);

            Assert.AreEqual(m_Collider, hit.collider);
            Assert.AreEqual(ExpectedHitDistance, hit.distance, Tolerance);
        }

        [Test]
        public void BoxCast_MovingUp()
        {
            m_Target.transform.position = new Vector3(0f, 5f, 0f);
            Physics2D.SyncTransforms();

            RaycastHit2D hit = DebugPhysics2D.BoxCast(Vector2.zero, CastSize, 0f, Vector2.up, 10f, m_Settings);

            Assert.AreEqual(m_Collider, hit.collider);
            Assert.AreEqual(ExpectedHitDistance, hit.distance, Tolerance);
        }

        [Test]
        public void BoxCast_OffsetOrigin()
        {
            RaycastHit2D hit = DebugPhysics2D.BoxCast(new Vector2(1f, 0f), CastSize, 0f, Vector2.right, 10f, m_Settings);

            Assert.AreEqual(m_Collider, hit.collider);
            Assert.AreEqual(2.5f, hit.distance, Tolerance);
        }

        [Test]
        public void BoxCastAll_MultipleHits()
        {
            AddSecondTarget();
            RaycastHit2D[] hits = DebugPhysics2D.BoxCastAll(Vector2.zero, CastSize, 0f, Vector2.right, m_Settings);

            Assert.AreEqual(2, hits.Length);
            Assert.AreEqual(m_Collider, hits[0].collider);
            Assert.AreEqual(m_SecondCollider, hits[1].collider);
            Assert.AreEqual(3.5f, hits[0].distance, Tolerance);
            Assert.AreEqual(8.5f, hits[1].distance, Tolerance);
        }

        [Test]
        public void BoxCastAll_NoHits()
        {
            RaycastHit2D[] hits = DebugPhysics2D.BoxCastAll(Vector2.zero, CastSize, 0f, Vector2.left, m_Settings);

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
        public void BoxCastAll_WithDistance(float distance, int expectedHits)
        {
            AddSecondTarget();
            RaycastHit2D[] hits = DebugPhysics2D.BoxCastAll(Vector2.zero, CastSize, 0f, Vector2.right, distance, m_Settings);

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
        public void BoxCastAll_WithLayerMask(int layerMask, int expectedHits)
        {
            AddSecondTarget(layer: 1);
            RaycastHit2D[] hits = DebugPhysics2D.BoxCastAll(Vector2.zero, CastSize, 0f, Vector2.right, 20f, layerMask, m_Settings);

            Assert.AreEqual(expectedHits, hits.Length);
            for (int i = 0; i < hits.Length; i++)
            {
                Assert.IsTrue(hits[i].collider == m_Collider || hits[i].collider == m_SecondCollider);
                Assert.IsTrue((layerMask & (1 << hits[i].collider.gameObject.layer)) != 0);
            }
            if (layerMask == (1 << 0)) Assert.AreEqual(m_Collider, hits[0].collider);
            if (layerMask == (1 << 1)) Assert.AreEqual(m_SecondCollider, hits[0].collider);
            if (expectedHits == 2)
            {
                Assert.AreEqual(m_Collider, hits[0].collider);
                Assert.AreEqual(m_SecondCollider, hits[1].collider);
            }
        }

        [Test]
        public void BoxCastAll_ArbitraryRotation_MatchesUnity()
        {
            AddSecondTarget();
            Vector2 size = new Vector2(2f, 1f);
            const float angle = 35f;

            RaycastHit2D[] expected = Physics2D.BoxCastAll(Vector2.zero, size, angle, Vector2.right, 20f);
            RaycastHit2D[] actual = DebugPhysics2D.BoxCastAll(Vector2.zero, size, angle, Vector2.right, 20f, m_Settings);

            Assert.AreEqual(2, expected.Length);
            Assert.AreEqual(expected.Length, actual.Length);
            for (int i = 0; i < actual.Length; i++) AssertSameHit(expected[i], actual[i]);
        }

        [Test]
        public void BoxCast_StartingInsideCollider_MatchesUnity()
        {
            m_Target.transform.position = Vector3.zero;
            Physics2D.SyncTransforms();

            RaycastHit2D expected = Physics2D.BoxCast(Vector2.zero, CastSize, 0f, Vector2.right, 5f);
            RaycastHit2D actual = DebugPhysics2D.BoxCast(Vector2.zero, CastSize, 0f, Vector2.right, 5f, m_Settings);
            AssertSameHit(expected, actual);
        }

        [TestCase(DrawMode.None)]
        [TestCase(DrawMode.ForOneFrame)]
        [TestCase(DrawMode.ForDuration)]
        [TestCase(DrawMode.Persistent)]
        public void BoxCast_WithDrawMode_DoesNotChangePhysics(DrawMode mode)
        {
            m_Settings.Mode = mode;
            m_Settings.Duration = 0.2f;

            RaycastHit2D hit = DebugPhysics2D.BoxCast(Vector2.zero, CastSize, 0f, Vector2.right, 10f, m_Settings);
            RaycastHit2D miss = DebugPhysics2D.BoxCast(Vector2.zero, CastSize, 0f, Vector2.left, 10f, m_Settings);

            Assert.AreEqual(m_Collider, hit.collider);
            Assert.AreEqual(ExpectedHitDistance, hit.distance, Tolerance);
            Assert.IsNull(miss.collider);
        }

        [TestCase(DrawMode.None)]
        [TestCase(DrawMode.ForOneFrame)]
        [TestCase(DrawMode.ForDuration)]
        [TestCase(DrawMode.Persistent)]
        public void BoxCastAll_WithDrawMode_DoesNotChangePhysics(DrawMode mode)
        {
            AddSecondTarget();
            m_Settings.Mode = mode;
            m_Settings.Duration = 0.2f;

            RaycastHit2D[] hits = DebugPhysics2D.BoxCastAll(Vector2.zero, CastSize, 0f, Vector2.right, 20f, m_Settings);
            RaycastHit2D[] misses = DebugPhysics2D.BoxCastAll(Vector2.zero, CastSize, 0f, Vector2.left, 20f, m_Settings);

            Assert.AreEqual(2, hits.Length);
            Assert.AreEqual(0, misses.Length);
            Assert.AreEqual(m_Collider, hits[0].collider);
            Assert.AreEqual(m_SecondCollider, hits[1].collider);
        }
    }
}
