using System;
using NUnit.Framework;
using Unity.Collections;
using UnityEngine.Rendering;
using UnityEngine.TestTools;

namespace UnityEngine.XR.ARSubsystems.Tests
{
    class XRPlaneGeometryTests
    {
        // XRPlaneGeometry is a ref struct and cannot be captured by a lambda,
        // so we use a static helper to test the null-mesh exception.
        static void CallTryUpdateMeshWithNull()
        {
            var geometry = new XRPlaneGeometry(default, default, default);
            geometry.TryUpdateMesh(null);
        }

        [Test]
        [Description("Passing a null mesh to TryUpdateMesh throws ArgumentNullException.")]
        public void TryUpdateMesh_NullMesh_ThrowsArgumentNullException()
        {
            Assert.Throws<ArgumentNullException>(CallTryUpdateMeshWithNull);
        }

        [Test]
        [Description("Geometry with no boundary or mesh data makes TryUpdateMesh return false and leaves a previously populated mesh unchanged.")]
        public void TryUpdateMesh_EmptyGeometry_ReturnsFalseAndLeavesMeshUnchanged()
        {
            var meshVertices = new NativeArray<Vector2>(
                new[] { new Vector2(0f, 0f), new Vector2(1f, 0f), new Vector2(0f, 1f) }, Allocator.Temp);
            var meshIndices = new NativeArray<int>(new[] { 0, 1, 2 }, Allocator.Temp);
            var mesh = new Mesh();
            try
            {
                Assert.That(new XRPlaneGeometry(default, meshVertices, meshIndices).TryUpdateMesh(mesh), Is.True);

                Assert.That(new XRPlaneGeometry(default, default, default).TryUpdateMesh(mesh), Is.False);
                Assert.That(mesh.vertexCount, Is.EqualTo(3));
                Assert.That(mesh.triangles, Is.EqualTo(new[] { 0, 1, 2 }));
            }
            finally
            {
                Object.DestroyImmediate(mesh);
                meshVertices.Dispose();
                meshIndices.Dispose();
            }
        }

        [Test]
        [Description("Mesh vertices from a single-triangle geometry are mapped from plane-space (x, y) to (x, 0, y) in the XZ plane.")]
        public void TryUpdateMesh_SingleTriangle_SetsCorrectVertices()
        {
            var meshVertices = new NativeArray<Vector2>(3, Allocator.Temp);
            var meshIndices = new NativeArray<int>(3, Allocator.Temp);
            var mesh = new Mesh();
            try
            {
                meshVertices[0] = new Vector2(0f, 0f);
                meshVertices[1] = new Vector2(1f, 0f);
                meshVertices[2] = new Vector2(0f, 1f);
                meshIndices[0] = 0;
                meshIndices[1] = 1;
                meshIndices[2] = 2;

                var geometry = new XRPlaneGeometry(default, meshVertices, meshIndices);
                geometry.TryUpdateMesh(mesh);

                var vertices = mesh.vertices;
                Assert.That(vertices[0], Is.EqualTo(new Vector3(0f, 0f, 0f)));
                Assert.That(vertices[1], Is.EqualTo(new Vector3(1f, 0f, 0f)));
                Assert.That(vertices[2], Is.EqualTo(new Vector3(0f, 0f, 1f)));
            }
            finally
            {
                Object.DestroyImmediate(mesh);
            }
        }

        [Test]
        [Description("The triangle indices of a single-triangle geometry are copied to the mesh unchanged.")]
        public void TryUpdateMesh_SingleTriangle_SetsCorrectIndices()
        {
            var meshVertices = new NativeArray<Vector2>(3, Allocator.Temp);
            var meshIndices = new NativeArray<int>(3, Allocator.Temp);
            var mesh = new Mesh();
            try
            {
                meshVertices[0] = new Vector2(0f, 0f);
                meshVertices[1] = new Vector2(1f, 0f);
                meshVertices[2] = new Vector2(0f, 1f);
                meshIndices[0] = 0;
                meshIndices[1] = 1;
                meshIndices[2] = 2;

                var geometry = new XRPlaneGeometry(default, meshVertices, meshIndices);
                geometry.TryUpdateMesh(mesh);

                Assert.That(mesh.triangles, Is.EqualTo(new[] { 0, 1, 2 }));
            }
            finally
            {
                Object.DestroyImmediate(mesh);
            }
        }

        [Test]
        [Description("A mesh with more vertices than 16-bit indices can address is switched to 32-bit indices, and indices above 65,535 are kept intact.")]
        public void TryUpdateMesh_MoreThan65535Vertices_UsesUInt32IndexFormat()
        {
            const int vertexCount = ushort.MaxValue + 4;
            var meshVertices = new NativeArray<Vector2>(vertexCount, Allocator.Temp);
            var meshIndices = new NativeArray<int>(3, Allocator.Temp);
            var mesh = new Mesh();
            try
            {
                // One triangle made from the last three vertices, all of which need more than 16 bits to index
                meshVertices[vertexCount - 3] = new Vector2(0f, 0f);
                meshVertices[vertexCount - 2] = new Vector2(1f, 0f);
                meshVertices[vertexCount - 1] = new Vector2(0f, 1f);
                meshIndices[0] = vertexCount - 3;
                meshIndices[1] = vertexCount - 2;
                meshIndices[2] = vertexCount - 1;

                var geometry = new XRPlaneGeometry(default, meshVertices, meshIndices);
                Assert.That(geometry.TryUpdateMesh(mesh), Is.True);

                Assert.That(mesh.indexFormat, Is.EqualTo(IndexFormat.UInt32));
                Assert.That(mesh.vertexCount, Is.EqualTo(vertexCount));
                Assert.That(mesh.triangles, Is.EqualTo(new[] { vertexCount - 3, vertexCount - 2, vertexCount - 1 }));
            }
            finally
            {
                Object.DestroyImmediate(mesh);
            }
        }

        [Test]
        [Description("A mesh small enough for 16-bit indices keeps the default UInt16 index format.")]
        public void TryUpdateMesh_SmallMesh_KeepsUInt16IndexFormat()
        {
            var meshVertices = new NativeArray<Vector2>(3, Allocator.Temp);
            var meshIndices = new NativeArray<int>(3, Allocator.Temp);
            var mesh = new Mesh();
            try
            {
                meshVertices[1] = new Vector2(1f, 0f);
                meshVertices[2] = new Vector2(0f, 1f);
                meshIndices[1] = 1;
                meshIndices[2] = 2;

                var geometry = new XRPlaneGeometry(default, meshVertices, meshIndices);
                geometry.TryUpdateMesh(mesh);

                Assert.That(mesh.indexFormat, Is.EqualTo(IndexFormat.UInt16));
            }
            finally
            {
                Object.DestroyImmediate(mesh);
            }
        }

        [Test]
        [Description("Every normal of the generated mesh points straight up, perpendicular to the plane.")]
        public void TryUpdateMesh_SingleTriangle_SetsCorrectNormals()
        {
            var meshVertices = new NativeArray<Vector2>(3, Allocator.Temp);
            var meshIndices = new NativeArray<int>(3, Allocator.Temp);
            var mesh = new Mesh();
            try
            {
                meshVertices[0] = new Vector2(0f, 0f);
                meshVertices[1] = new Vector2(1f, 0f);
                meshVertices[2] = new Vector2(0f, 1f);
                meshIndices[0] = 0;
                meshIndices[1] = 1;
                meshIndices[2] = 2;

                var geometry = new XRPlaneGeometry(default, meshVertices, meshIndices);
                geometry.TryUpdateMesh(mesh);

                foreach (var normal in mesh.normals)
                    Assert.That(normal, Is.EqualTo(Vector3.up));
            }
            finally
            {
                Object.DestroyImmediate(mesh);
            }
        }

        [Test]
        [Description("The generated mesh's UVs equal the plane-space vertex positions.")]
        public void TryUpdateMesh_SingleTriangle_SetsCorrectUVs()
        {
            var meshVertices = new NativeArray<Vector2>(3, Allocator.Temp);
            var meshIndices = new NativeArray<int>(3, Allocator.Temp);
            var mesh = new Mesh();
            try
            {
                meshVertices[0] = new Vector2(0f, 0f);
                meshVertices[1] = new Vector2(1f, 0f);
                meshVertices[2] = new Vector2(0f, 1f);
                meshIndices[0] = 0;
                meshIndices[1] = 1;
                meshIndices[2] = 2;

                var geometry = new XRPlaneGeometry(default, meshVertices, meshIndices);
                geometry.TryUpdateMesh(mesh);

                var uvs = mesh.uv;
                Assert.That(uvs[0], Is.EqualTo(new Vector2(0f, 0f)));
                Assert.That(uvs[1], Is.EqualTo(new Vector2(1f, 0f)));
                Assert.That(uvs[2], Is.EqualTo(new Vector2(0f, 1f)));
            }
            finally
            {
                Object.DestroyImmediate(mesh);
            }
        }

        [Test]
        [Description("A clockwise three-vertex boundary triangulates successfully into a single triangle (three indices).")]
        public void TryTriangulate_Triangle_Succeeds()
        {
            var boundary = new NativeArray<Vector2>(3, Allocator.Temp);
            boundary[0] = new Vector2(0, 0);
            boundary[1] = new Vector2(0, 1);
            boundary[2] = new Vector2(1, 1);

            var success = XRPlaneGeometry.TryTriangulate(boundary, out var meshIndices);

            Assert.That(success, Is.True);
            Assert.That(meshIndices.Length, Is.EqualTo(3));
        }

        [Test]
        [Description("A clockwise square boundary triangulates successfully into two triangles (six indices).")]
        public void TryTriangulate_Square_ProducesTwoTriangles()
        {
            var boundary = new NativeArray<Vector2>(4, Allocator.Temp);
            boundary[0] = new Vector2(0, 0);
            boundary[1] = new Vector2(0, 1);
            boundary[2] = new Vector2(1, 1);
            boundary[3] = new Vector2(1, 0);

            var success = XRPlaneGeometry.TryTriangulate(boundary, out var meshIndices);

            Assert.That(success, Is.True);
            Assert.That(meshIndices.Length, Is.EqualTo(6));
        }

        [Test]
        [Description("A clockwise concave L-shaped boundary, which has a reflex vertex, triangulates into four triangles whose total area equals the polygon's area.")]
        public void TryTriangulate_ConcaveLShape_CoversPolygonArea()
        {
            // An L made of a 1 x 3 column and a 2 x 1 foot: area 5, with a reflex vertex at (1, 1).
            var boundary = new NativeArray<Vector2>(
                new[]
                {
                    new Vector2(0, 0),
                    new Vector2(0, 3),
                    new Vector2(1, 3),
                    new Vector2(1, 1),
                    new Vector2(3, 1),
                    new Vector2(3, 0),
                },
                Allocator.Temp);

            var success = XRPlaneGeometry.TryTriangulate(boundary, out var meshIndices);

            Assert.That(success, Is.True);
            Assert.That(meshIndices.Length, Is.EqualTo(12));

            var totalArea = 0f;
            for (var i = 0; i < meshIndices.Length; i += 3)
            {
                var a = boundary[meshIndices[i]];
                var ab = boundary[meshIndices[i + 1]] - a;
                var ac = boundary[meshIndices[i + 2]] - a;
                totalArea += Mathf.Abs(ab.x * ac.y - ab.y * ac.x) * 0.5f;
            }

            // Triangles that spilled outside the L would add up to more than its area.
            Assert.That(totalArea, Is.EqualTo(5f).Within(1e-5f));
        }

        [Test]
        [Description("A boundary with fewer than three vertices cannot form a polygon, so triangulation returns false.")]
        public void TryTriangulate_FewerThanThreeVertices_ReturnsFalse()
        {
            var boundary = new NativeArray<Vector2>(2, Allocator.Temp);
            boundary[0] = new Vector2(0, 0);
            boundary[1] = new Vector2(1, 0);

            var success = XRPlaneGeometry.TryTriangulate(boundary, out _);

            Assert.That(success, Is.False);
        }

        [Test]
        [Description("TryTriangulate expects clockwise winding. With counter-clockwise input, no ears are found, so it logs a not-a-simple-polygon error and returns false.")]
        public void TryTriangulate_CounterClockwiseWinding_ReturnsFalse()
        {
            // TryTriangulate assumes clockwise winding order. Counter-clockwise input causes all
            // vertices to appear reflex, so no ears can be found and triangulation fails.
            var boundary = new NativeArray<Vector2>(3, Allocator.Temp);
            boundary[0] = new Vector2(0, 0);
            boundary[1] = new Vector2(1, 0);
            boundary[2] = new Vector2(0, 1);

            LogAssert.Expect(LogType.Error, "Cannot triangulate mesh for a plane because its vertices do not form a simple polygon");

            var success = XRPlaneGeometry.TryTriangulate(boundary, out _);

            Assert.That(success, Is.False);
        }

        [Test]
        [Description("A boundary whose vertices all coincide is degenerate, so triangulation logs a not-a-simple-polygon error and returns false.")]
        public void TryTriangulate_DegeneratePolygon_ReturnsFalse()
        {
            var boundary = new NativeArray<Vector2>(3, Allocator.Temp);
            boundary[0] = new Vector2(0, 0);
            boundary[1] = new Vector2(0, 0);
            boundary[2] = new Vector2(0, 0);

            LogAssert.Expect(LogType.Error, "Cannot triangulate mesh for a plane because its vertices do not form a simple polygon");

            var success = XRPlaneGeometry.TryTriangulate(boundary, out _);

            Assert.That(success, Is.False);
        }

        [Test]
        [Description("Ear clipping adds no new vertices, so every triangle index it produces is a valid index into the original boundary array.")]
        public void TryTriangulate_IndicesReferToBoundaryVertices()
        {
            // Ear-clipping does not introduce new vertices, so all indices must be valid
            // positions within the original boundary array.
            var boundary = new NativeArray<Vector2>(3, Allocator.Temp);
            boundary[0] = new Vector2(0, 0);
            boundary[1] = new Vector2(0, 1);
            boundary[2] = new Vector2(1, 1);

            var success = XRPlaneGeometry.TryTriangulate(boundary, out var meshIndices);

            Assert.That(success, Is.True);
            foreach (var index in meshIndices)
                Assert.That(index, Is.InRange(0, boundary.Length - 1));
        }

        [Test]
        [Description("When geometry has boundary vertices but no mesh indices, TryUpdateMesh falls back to triangulating the boundary, producing a three-vertex, one-triangle mesh.")]
        public void TryUpdateMesh_BoundaryOnlyGeometry_TriangulatesFallback()
        {
            // When meshIndices is empty, TryUpdateMesh should triangulate boundaryVertices.
            var boundaryVertices = new NativeArray<Vector2>(3, Allocator.Temp);
            boundaryVertices[0] = new Vector2(0, 0);
            boundaryVertices[1] = new Vector2(0, 1);
            boundaryVertices[2] = new Vector2(1, 1);

            var geometry = new XRPlaneGeometry(boundaryVertices, default, default);
            var mesh = new Mesh();
            try
            {
                geometry.TryUpdateMesh(mesh);
                Assert.That(mesh.vertexCount, Is.EqualTo(3));
                Assert.That(mesh.triangles.Length, Is.EqualTo(3));
            }
            finally
            {
                Object.DestroyImmediate(mesh);
            }
        }

        [Test]
        [Description("An index count that isn't a multiple of three makes TryUpdateMesh return false and leaves the mesh unchanged.")]
        public void TryUpdateMesh_IndexCountNotMultipleOfThree_ReturnsFalseAndLeavesMeshUnchanged()
        {
            AssertInvalidIndicesLeaveMeshUnchanged(new[] { 0, 1, 2, 0 });
        }

        [Test]
        [Description("An index past the end of the vertex array makes TryUpdateMesh return false and leaves the mesh unchanged.")]
        public void TryUpdateMesh_IndexOutOfRange_ReturnsFalseAndLeavesMeshUnchanged()
        {
            AssertInvalidIndicesLeaveMeshUnchanged(new[] { 0, 1, 3 });
        }

        [Test]
        [Description("A negative index makes TryUpdateMesh return false and leaves the mesh unchanged.")]
        public void TryUpdateMesh_NegativeIndex_ReturnsFalseAndLeavesMeshUnchanged()
        {
            AssertInvalidIndicesLeaveMeshUnchanged(new[] { 0, -1, 2 });
        }

        static void AssertInvalidIndicesLeaveMeshUnchanged(int[] invalidIndices)
        {
            var meshVertices = new NativeArray<Vector2>(
                new[] { new Vector2(0f, 0f), new Vector2(1f, 0f), new Vector2(0f, 1f) }, Allocator.Temp);
            var validIndices = new NativeArray<int>(new[] { 0, 1, 2 }, Allocator.Temp);
            var badIndices = new NativeArray<int>(invalidIndices, Allocator.Temp);
            var mesh = new Mesh();
            try
            {
                Assert.That(new XRPlaneGeometry(default, meshVertices, validIndices).TryUpdateMesh(mesh), Is.True);

                Assert.That(new XRPlaneGeometry(default, meshVertices, badIndices).TryUpdateMesh(mesh), Is.False);
                Assert.That(mesh.vertexCount, Is.EqualTo(3));
                Assert.That(mesh.triangles, Is.EqualTo(new[] { 0, 1, 2 }));
            }
            finally
            {
                Object.DestroyImmediate(mesh);
                meshVertices.Dispose();
                validIndices.Dispose();
                badIndices.Dispose();
            }
        }
    }
}
