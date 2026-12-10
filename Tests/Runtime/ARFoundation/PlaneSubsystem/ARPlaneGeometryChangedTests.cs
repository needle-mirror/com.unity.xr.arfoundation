using NUnit.Framework;
using Unity.Collections;
using Unity.XR.CoreUtils;
using UnityEngine.XR.ARSubsystems;

namespace UnityEngine.XR.ARFoundation.Tests
{
    class ARPlaneGeometryChangedTests
    {
        // A 3x3 square outer boundary.
        static readonly Vector2[] k_Boundary =
        {
            new(0, 0),
            new(3, 0),
            new(3, 3),
            new(0, 3),
        };

        // The same 3x3 square with a 1x1 cut-out in the middle. It has a different vertex count and order
        // from k_Boundary, as with Meta room mesh planes that supply both a boundary and a mesh.
        static readonly Vector2[] k_MeshVertices =
        {
            new(0, 0), // 0 — outer
            new(3, 0), // 1 — outer
            new(3, 3), // 2 — outer
            new(0, 3), // 3 — outer
            new(1, 1), // 4 — inner
            new(2, 1), // 5 — inner
            new(2, 2), // 6 — inner
            new(1, 2), // 7 — inner
        };

        static readonly int[] k_MeshIndices =
        {
            0, 1, 5,  0, 5, 4, // bottom strip
            1, 2, 6,  1, 6, 5, // right strip
            2, 3, 7,  2, 7, 6, // top strip
            3, 0, 4,  3, 4, 7, // left strip
        };

        // Larger than the default vertexChangedThreshold of 1 cm.
        const float k_VertexOffset = 0.1f;

        ARPlane m_Plane;
        int m_GeometryChangedCount;

        [SetUp]
        public void SetUp()
        {
            m_Plane = new GameObject("Plane").AddComponent<ARPlane>();
            m_Plane.geometryChanged += _ => m_GeometryChangedCount++;
            m_GeometryChangedCount = 0;
        }

        [TearDown]
        public void TearDown()
        {
            UnityObjectUtils.Destroy(m_Plane.gameObject);
            TrackableSpawner.ResetInstance();
        }

        static readonly Vector2[] k_NoVertices = { };
        static readonly int[] k_NoIndices = { };

        [Test]
        [Description("When a plane reports both boundary and mesh geometry and neither changes, geometryChanged is raised only for the first update.")]
        public void DetectGeometryChanges_BoundaryAndMeshUnchanged_RaisesOnlyOnce()
        {
            DetectChanges(k_Boundary, k_MeshVertices, k_MeshIndices);
            DetectChanges(k_Boundary, k_MeshVertices, k_MeshIndices);
            DetectChanges(k_Boundary, k_MeshVertices, k_MeshIndices);

            Assert.That(m_GeometryChangedCount, Is.EqualTo(1));
        }

        [Test]
        [Description("When a plane reports both boundary and mesh geometry and only a boundary vertex moves, geometryChanged is raised again.")]
        public void DetectGeometryChanges_OnlyBoundaryChanged_Raises()
        {
            DetectChanges(k_Boundary, k_MeshVertices, k_MeshIndices);
            DetectChanges(WithFirstVertexMoved(k_Boundary), k_MeshVertices, k_MeshIndices);

            Assert.That(m_GeometryChangedCount, Is.EqualTo(2));
        }

        [Test]
        [Description("When a plane reports both boundary and mesh geometry and only a mesh vertex moves, geometryChanged is raised again.")]
        public void DetectGeometryChanges_OnlyMeshChanged_Raises()
        {
            DetectChanges(k_Boundary, k_MeshVertices, k_MeshIndices);
            DetectChanges(k_Boundary, WithFirstVertexMoved(k_MeshVertices), k_MeshIndices);

            Assert.That(m_GeometryChangedCount, Is.EqualTo(2));
        }

        [Test]
        [Description("When a boundary-only plane's boundary goes from populated to empty, geometryChanged is raised again.")]
        public void DetectGeometryChanges_BoundaryBecomesEmpty_Raises()
        {
            DetectChanges(k_Boundary, k_NoVertices, k_NoIndices);
            DetectChanges(k_NoVertices, k_NoVertices, k_NoIndices);

            Assert.That(m_GeometryChangedCount, Is.EqualTo(2));
        }

        [Test]
        [Description("When a plane's mesh goes from populated to empty while its boundary stays the same, geometryChanged is raised again.")]
        public void DetectGeometryChanges_MeshBecomesEmpty_Raises()
        {
            DetectChanges(k_Boundary, k_MeshVertices, k_MeshIndices);
            DetectChanges(k_Boundary, k_NoVertices, k_NoIndices);

            Assert.That(m_GeometryChangedCount, Is.EqualTo(2));
        }

        [Test]
        [Description("When a plane has no geometry and still has none on later updates, geometryChanged is never raised.")]
        public void DetectGeometryChanges_AlwaysEmpty_NeverRaises()
        {
            DetectChanges(k_NoVertices, k_NoVertices, k_NoIndices);
            DetectChanges(k_NoVertices, k_NoVertices, k_NoIndices);

            Assert.That(m_GeometryChangedCount, Is.EqualTo(0));
        }

        [Test]
        [Description("A change detected before a handler subscribes is still delivered to that handler, because geometryChanged is raised later, from the plane's Update.")]
        public void DetectGeometryChanges_HandlerAddedBeforeRaise_ReceivesChange()
        {
            using var boundaryArray = new NativeArray<Vector2>(k_Boundary, Allocator.Temp);
            m_Plane.DetectGeometryChanges(new XRPlaneGeometry(boundaryArray, default, default));

            var lateHandlerCount = 0;
            m_Plane.geometryChanged += _ => lateHandlerCount++;
            m_Plane.RaisePendingChangedEvents();

            Assert.That(lateHandlerCount, Is.EqualTo(1));
        }

        void DetectChanges(Vector2[] boundary, Vector2[] meshVertices, int[] meshIndices)
        {
            using var boundaryArray = new NativeArray<Vector2>(boundary, Allocator.Temp);
            using var meshVerticesArray = new NativeArray<Vector2>(meshVertices, Allocator.Temp);
            using var meshIndicesArray = new NativeArray<int>(meshIndices, Allocator.Temp);

            m_Plane.DetectGeometryChanges(
                new XRPlaneGeometry(boundaryArray, meshVerticesArray, meshIndicesArray));
            m_Plane.RaisePendingChangedEvents();
        }

        static Vector2[] WithFirstVertexMoved(Vector2[] vertices)
        {
            var moved = (Vector2[])vertices.Clone();
            moved[0] += new Vector2(k_VertexOffset, 0f);
            return moved;
        }
    }
}
