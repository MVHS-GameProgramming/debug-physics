using NUnit.Framework;
using UnityEngine;

namespace DebugPhysics.Tests
{
    public class LinecastTests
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
        public void Linecast_SingleHit()
        {
            RaycastHit2D hit = DebugPhysics2D.Linecast(
                Vector2.zero,
                new Vector2(5, 0),
                m_Settings
            );

            Assert.AreEqual(m_Collider, hit.collider);
            Assert.AreEqual(4.5f, hit.distance, 0.001f);
        }

        [Test]
        public void Linecast_NoHit()
        {
            RaycastHit2D hit = DebugPhysics2D.Linecast(
                Vector2.zero,
                new Vector2(-5, 0),
                m_Settings
            );

            Assert.IsNull(hit.collider);
        }

        [TestCase(1 << 0, true)]
        [TestCase(1 << 1, false)]
        [TestCase(0, false)]
        public void Linecast_WithLayerMask(int layerMask, bool shouldHit)
        {
            m_Target.layer = 0;

            RaycastHit2D hit = DebugPhysics2D.Linecast(
                Vector2.zero,
                new Vector2(5, 0),
                layerMask,
                m_Settings
            );

            Assert.AreEqual(shouldHit, hit.collider != null);

            if (shouldHit)
            {
                Assert.AreEqual(m_Collider, hit.collider);
                Assert.AreEqual(4.5f, hit.distance, 0.001f);
            }
        }

        [Test]
        public void LinecastAll_MultipleHits()
        {
            GameObject secondTarget = new GameObject("Second Target");

            try
            {
                secondTarget.transform.position = new Vector3(10f, 0f, 0f);

                BoxCollider2D secondCollider =
                    secondTarget.AddComponent<BoxCollider2D>();

                secondCollider.size = Vector2.one;

                Physics2D.SyncTransforms();

                RaycastHit2D[] hits = DebugPhysics2D.LinecastAll(
                    Vector2.zero,
                    new Vector2(15, 0),
                    m_Settings
                );

                Assert.AreEqual(2, hits.Length);

                Assert.AreEqual(m_Collider, hits[0].collider);
                Assert.AreEqual(secondCollider, hits[1].collider);

                Assert.AreEqual(4.5f, hits[0].distance, 0.001f);
                Assert.AreEqual(9.5f, hits[1].distance, 0.001f);
            }
            finally
            {
                Object.DestroyImmediate(secondTarget);
            }
        }

        [Test]
        public void LinecastAll_NoHits()
        {
            RaycastHit2D[] hits = DebugPhysics2D.LinecastAll(
                Vector2.zero,
                new Vector2(2, 0),
                m_Settings
            );

            Assert.IsNotNull(hits);
            Assert.AreEqual(0, hits.Length);
        }

        [TestCase(1 << 0, 1)]
        [TestCase(1 << 1, 0)]
        [TestCase(0, 0)]
        public void LinecastAll_WithLayerMask(int layerMask, int expectedHits)
        {
            m_Target.layer = 0;

            RaycastHit2D[] hits = DebugPhysics2D.LinecastAll(
                Vector2.zero,
                new Vector2(10, 0),
                layerMask,
                m_Settings
            );

            Assert.AreEqual(expectedHits, hits.Length);

            if (expectedHits > 0)
            {
                Assert.AreEqual(m_Collider, hits[0].collider);
            }
        }

        [TestCase(4f, false)]
        [TestCase(6f, true)]
        public void Linecast_NonZeroStart(float endX, bool shouldHit)
        {
            RaycastHit2D hit = DebugPhysics2D.Linecast(
                new Vector2(2f, 0f),
                new Vector2(endX, 0f),
                m_Settings
            );

            Assert.AreEqual(shouldHit, hit.collider != null);

            if (shouldHit)
            {
                Assert.AreEqual(m_Collider, hit.collider);
                Assert.AreEqual(2.5f, hit.distance, 0.001f);
            }
        }


    }
}

