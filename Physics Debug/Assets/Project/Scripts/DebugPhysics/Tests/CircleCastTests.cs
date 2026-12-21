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

        [Test]
        public void CircleCast_NoHit()
        {
            RaycastHit2D hit = DebugPhysics2D.CircleCast(Vector2.zero, 1f, Vector2.left, m_Settings);
            Assert.IsNull(hit.collider);
        }

        [TestCase(1f, false)]
        [TestCase(4f, true)]
        [TestCase(5f, true)]
        [TestCase(10f, true)]
        [TestCase(1000f, true)]
        [TestCase(3.49f, false)]
        [TestCase(3.51f, true)]
        [TestCase(float.PositiveInfinity, true)]
        public void CircelCast_WithDistance(float distance, bool shouldHit)
        {
            RaycastHit2D hit = DebugPhysics2D.CircleCast(Vector2.zero, 1f, Vector2.right, distance, m_Settings);

            Assert.AreEqual(shouldHit, hit.collider != null);

            if (shouldHit)
            {
                Assert.AreEqual(m_Collider, hit.collider);
                Assert.AreEqual(3.5f, hit.distance, 0.01f);
            }
        }

        [TestCase(1 << 0, true)]
        [TestCase(1 << 1, false)]
        [TestCase(0, false)]
        public void CircleCast_WithLayerMask(int layerMask, bool shouldHit)
        {
            m_Target.layer = 0;

            RaycastHit2D hit = DebugPhysics2D.CircleCast(Vector2.zero, 1f, Vector2.right, 20, layerMask, m_Settings);

            Assert.AreEqual(shouldHit, hit.collider != null);

            if (shouldHit)
            {
                Assert.AreEqual(m_Collider, hit.collider);
                Assert.AreEqual(3.5f, hit.distance, 0.01f);
            }
        }

        [Test]
        public void CircleCast_MultipleHits()
        {
            GameObject secondTarget = new GameObject("Second Target");

            try
            {
                secondTarget.transform.position = new Vector3(10f, 0f, 0f);

                BoxCollider2D secondCollider =
                    secondTarget.AddComponent<BoxCollider2D>();

                secondCollider.size = Vector2.one;

                Physics2D.SyncTransforms();

                RaycastHit2D[] hits = DebugPhysics2D.CircleCastAll(Vector2.zero, 1f, Vector2.right, m_Settings);

                Assert.AreEqual(2, hits.Length);

                Assert.AreEqual(m_Collider, hits[0].collider);
                Assert.AreEqual(secondCollider, hits[1].collider);

                Assert.AreEqual(3.5f, hits[0].distance, 0.01f);
                Assert.AreEqual(8.5f, hits[1].distance, 0.01f);
            }
            finally
            {
                Object.DestroyImmediate(secondTarget);
            }
        }

        [Test]
        public void CircleCastAll_NoHits()
        {
            RaycastHit2D[] hits = DebugPhysics2D.CircleCastAll(Vector2.zero, 1f, Vector2.left, m_Settings);


            Assert.IsNotNull(hits);
            Assert.AreEqual(0, hits.Length);
        }

        [TestCase(1f, 0)]
        [TestCase(5f, 1)]
        [TestCase(float.PositiveInfinity, 1)]
        public void CircleCastAll_WithDistance(float distance, int expectedHits)
        {
            RaycastHit2D[] hits = DebugPhysics2D.CircleCastAll(Vector2.zero, 1f, Vector2.right, distance, m_Settings);

            Assert.AreEqual(expectedHits, hits.Length);

            if (expectedHits > 0)
            {
                Assert.AreEqual(m_Collider, hits[0].collider);
            }
        }

        [TestCase(1 << 0, 1)]
        [TestCase(1 << 1, 0)]
        [TestCase(0, 0)]
        public void CirclecastAll_WithLayerMask(int layerMask, int expectedHits)
        {
            m_Target.layer = 0;

            RaycastHit2D[] hits = DebugPhysics2D.CircleCastAll(Vector2.zero, 1f, Vector2.right, 10f, layerMask, m_Settings);

            Assert.AreEqual(expectedHits, hits.Length);

            if (expectedHits > 0)
            {
                Assert.AreEqual(m_Collider, hits[0].collider);
            }
        }

        [TestCase(DrawMode.None)]
        [TestCase(DrawMode.ForOneFrame)]
        [TestCase(DrawMode.ForDuration)]
        [TestCase(DrawMode.Persistent)]
        public void CircleC_WithDrawMode(DrawMode mode)
        {
            m_Settings.Mode = mode;
            m_Settings.Duration = 2f;

            RaycastHit2D hit = DebugPhysics2D.CircleCast(Vector2.zero, 1f, Vector2.right, 10f, m_Settings);

            Assert.AreEqual(m_Collider, hit.collider);
            Assert.AreEqual(3.5f, hit.distance, 0.01f);

            RaycastHit2D miss = DebugPhysics2D.CircleCast(Vector2.zero, 1f, Vector2.left, 10f, m_Settings);

            Assert.IsNull(miss.collider);
        }




    }
}