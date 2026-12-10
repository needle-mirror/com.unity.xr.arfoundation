using NUnit.Framework;

namespace UnityEngine.XR.ARFoundation.Tests
{
    class ARPlaneManagerRaycastTests
    {
        // Shared test triangle: right triangle at origin with legs of length 1.
        static readonly Vector2 s_VertexA = new(0, 0);
        static readonly Vector2 s_VertexB = new(1, 0);
        static readonly Vector2 s_VertexC = new(0, 1);

        [Test]
        [Description("The centroid of a right triangle is reported as inside the triangle.")]
        public void IsPointInTriangle_Centroid_ReturnsTrue()
        {
            var centroid = new Vector2(1f / 3f, 1f / 3f);
            Assert.That(ARPlaneManager.IsPointInTriangle(centroid, s_VertexA, s_VertexB, s_VertexC), Is.True);
        }

        [Test]
        [Description("A point just beyond the hypotenuse of a right triangle is reported as outside it.")]
        public void IsPointInTriangle_PointOutside_ReturnsFalse()
        {
            // (0.6, 0.6): x + y > 1, so it's beyond the hypotenuse
            var point = new Vector2(0.6f, 0.6f);
            Assert.That(ARPlaneManager.IsPointInTriangle(point, s_VertexA, s_VertexB, s_VertexC), Is.False);
        }

        [Test]
        [Description("A point exactly on one of the triangle's vertices counts as inside, so vertices are inclusive.")]
        public void IsPointInTriangle_PointAtVertex_ReturnsTrue()
        {
            Assert.That(ARPlaneManager.IsPointInTriangle(s_VertexA, s_VertexA, s_VertexB, s_VertexC), Is.True);
        }

        [Test]
        [Description("The midpoint of the hypotenuse counts as inside, so edges are inclusive.")]
        public void IsPointInTriangle_PointOnEdge_ReturnsTrue()
        {
            // Midpoint of hypotenuse BC
            var midpoint = new Vector2(0.5f, 0.5f);
            Assert.That(ARPlaneManager.IsPointInTriangle(midpoint, s_VertexA, s_VertexB, s_VertexC), Is.True);
        }

        [Test]
        [Description("A point just past the triangle's leg on the negative-x side is reported as outside it.")]
        public void IsPointInTriangle_PointBeyondNegativeAxis_ReturnsFalse()
        {
            var point = new Vector2(-0.1f, 0.5f);
            Assert.That(ARPlaneManager.IsPointInTriangle(point, s_VertexA, s_VertexB, s_VertexC), Is.False);
        }

        [Test]
        [Description("A triangle whose three vertices are the same point has no area, so no point is inside it.")]
        public void IsPointInTriangle_CoincidentVertices_ReturnsFalse()
        {
            var vertex = new Vector2(0.5f, 0.5f);
            Assert.That(ARPlaneManager.IsPointInTriangle(new Vector2(10f, -10f), vertex, vertex, vertex), Is.False);
        }

        [Test]
        [Description("A triangle whose vertices lie on one line has no area, so a point on that line beyond the segment is not inside it.")]
        public void IsPointInTriangle_CollinearVertices_ReturnsFalse()
        {
            var a = new Vector2(0f, 0f);
            var b = new Vector2(1f, 0f);
            var c = new Vector2(2f, 0f);
            Assert.That(ARPlaneManager.IsPointInTriangle(new Vector2(5f, 0f), a, b, c), Is.False);
        }

        [Test]
        [Description("A mesh with vertices but no triangle indices contains no points, so the test point is reported as outside.")]
        public void IsPointInMesh_EmptyIndices_ReturnsFalse()
        {
            Vector2[] vertices = { s_VertexA, s_VertexB, s_VertexC };
            int[] indices = { };

            Assert.That(ARPlaneManager.IsPointInMesh(new Vector2(0.1f, 0.1f), vertices, indices), Is.False);
        }

        [Test]
        [Description("For a mesh of one triangle, the triangle's centroid is reported as inside the mesh.")]
        public void IsPointInMesh_SingleTriangle_PointInside_ReturnsTrue()
        {
            Vector2[] vertices = { s_VertexA, s_VertexB, s_VertexC };
            int[] indices = { 0, 1, 2 };
            var centroid = new Vector2(1f / 3f, 1f / 3f);

            Assert.That(ARPlaneManager.IsPointInMesh(centroid, vertices, indices), Is.True);
        }

        [Test]
        [Description("For a mesh of one triangle, a point beyond its hypotenuse is reported as outside the mesh.")]
        public void IsPointInMesh_SingleTriangle_PointOutside_ReturnsFalse()
        {
            Vector2[] vertices = { s_VertexA, s_VertexB, s_VertexC };
            int[] indices = { 0, 1, 2 };

            Assert.That(ARPlaneManager.IsPointInMesh(new Vector2(0.6f, 0.6f), vertices, indices), Is.False);
        }

        [Test]
        [Description("For a unit square split into two triangles, a point inside only the first triangle is reported as inside the mesh.")]
        public void IsPointInMesh_TwoTriangles_PointInFirstTriangle_ReturnsTrue()
        {
            // Unit square: two triangles sharing the diagonal (0,0)-(1,1)
            Vector2[] vertices =
            {
                new(0, 0), // 0
                new(1, 0), // 1
                new(1, 1), // 2
                new(0, 1), // 3
            };
            int[] indices = { 0, 1, 2, 0, 2, 3 };

            // Near (1,0) — inside the first triangle only
            Assert.That(ARPlaneManager.IsPointInMesh(new Vector2(0.9f, 0.1f), vertices, indices), Is.True);
        }

        [Test]
        [Description("For a unit square split into two triangles, a point inside only the second triangle is reported as inside the mesh, so every triangle is checked, not just the first.")]
        public void IsPointInMesh_TwoTriangles_PointInSecondTriangle_ReturnsTrue()
        {
            Vector2[] vertices =
            {
                new(0, 0), // 0
                new(1, 0), // 1
                new(1, 1), // 2
                new(0, 1), // 3
            };
            int[] indices = { 0, 1, 2, 0, 2, 3 };

            // Near (0,1) — inside the second triangle only
            Assert.That(ARPlaneManager.IsPointInMesh(new Vector2(0.1f, 0.9f), vertices, indices), Is.True);
        }

        [Test]
        [Description("For a unit square split into two triangles, a point outside the square is reported as outside the mesh.")]
        public void IsPointInMesh_TwoTriangles_PointOutside_ReturnsFalse()
        {
            Vector2[] vertices =
            {
                new(0, 0), // 0
                new(1, 0), // 1
                new(1, 1), // 2
                new(0, 1), // 3
            };
            int[] indices = { 0, 1, 2, 0, 2, 3 };

            Assert.That(ARPlaneManager.IsPointInMesh(new Vector2(1.5f, 0.5f), vertices, indices), Is.False);
        }

        [Test]
        [Description("For a 3x3 square mesh with a 1x1 hole in the middle, a point at the center of the hole is reported as outside the mesh, so raycasts pass through cutouts.")]
        public void IsPointInMesh_MeshWithCutout_PointInCutout_ReturnsFalse()
        {
            // A 3x3 square with a 1x1 hole in the centre, triangulated as eight triangles.
            // Outer corners: (0,0), (3,0), (3,3), (0,3)
            // Inner (hole) corners: (1,1), (2,1), (2,2), (1,2)
            Vector2[] vertices =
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
            int[] indices =
            {
                0, 1, 5,  0, 5, 4, // bottom strip
                1, 2, 6,  1, 6, 5, // right strip
                2, 3, 7,  2, 7, 6, // top strip
                3, 0, 4,  3, 4, 7, // left strip
            };

            // Center of hole
            Assert.That(ARPlaneManager.IsPointInMesh(new Vector2(1.5f, 1.5f), vertices, indices), Is.False);
        }

        [Test]
        [Description("For a 3x3 square mesh with a 1x1 hole in the middle, a point in the solid region near an outer corner is reported as inside the mesh.")]
        public void IsPointInMesh_MeshWithCutout_PointInSolidRegion_ReturnsTrue()
        {
            Vector2[] vertices =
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
            int[] indices =
            {
                0, 1, 5,  0, 5, 4, // bottom strip
                1, 2, 6,  1, 6, 5, // right strip
                2, 3, 7,  2, 7, 6, // top strip
                3, 0, 4,  3, 4, 7, // left strip
            };

            // Corner of the outer square, clearly in the solid region
            Assert.That(ARPlaneManager.IsPointInMesh(new Vector2(0.5f, 0.5f), vertices, indices), Is.True);
        }
    }
}
