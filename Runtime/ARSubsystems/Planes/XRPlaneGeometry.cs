using System;
using System.Collections.Generic;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using UnityEngine.Rendering;
#if UNITY_6000_5_OR_NEWER
using Unity.Scripting.LifecycleManagement;
#endif

namespace UnityEngine.XR.ARSubsystems
{
    /// <summary>
    /// A read-only view of a plane's geometry, as either a boundary polygon or a triangle mesh.
    /// This data is valid until the next call to <see cref="XRPlaneSubsystem.GetChanges"/> or
    /// <see cref="XRPlaneSubsystem.GetPlaneGeometry"/>, or until the end of the current frame, whichever comes first.
    /// </summary>
    /// <remarks>
    /// The spans might point directly into provider-owned memory. Copy the data if you need to keep it longer.
    ///
    /// All vertices are expressed in 2D plane space, that is, relative to the plane's
    /// <see cref="XRPlane.pose"/>. To convert a vertex to 3D world space, use
    /// <c>plane.transform.TransformPoint(new Vector3(v.x, 0f, v.y))</c>.
    /// </remarks>
    /// <seealso cref="XRPlaneSubsystem.GetPlaneGeometry"/>
    public readonly ref struct XRPlaneGeometry
    {
#if UNITY_6000_5_OR_NEWER
        [NoAutoStaticsCleanup]
#endif
        static readonly LinkedList<int> s_EarClipUnusedVertices = new();

#if UNITY_6000_5_OR_NEWER
        [NoAutoStaticsCleanup]
#endif
        static readonly HashSet<int> s_EarClipReflexVertices = new();

        /// <summary>
        /// The boundary vertices of the plane, in plane space, forming a simple polygon.
        /// </summary>
        public ReadOnlySpan<Vector2> boundaryVertices { get; }

        /// <summary>
        /// The vertices of the mesh.
        /// </summary>
        /// <remarks>
        /// Index into this span using values from <see cref="meshIndices"/>.
        /// </remarks>
        public ReadOnlySpan<Vector2> meshVertices { get; }

        /// <summary>
        /// The triangle indices of the mesh. Every three consecutive values define one triangle,
        /// referring to positions in <see cref="meshVertices"/>.
        /// </summary>
        /// <remarks>
        /// The length of this span is always a multiple of three.
        /// </remarks>
        public ReadOnlySpan<int> meshIndices { get; }

        /// <summary>
        /// Constructs an <see cref="XRPlaneGeometry"/> from the given <see cref="NativeArray{T}"/>s.
        /// </summary>
        /// <param name="boundaryVertices">The boundary vertices, in plane space.</param>
        /// <param name="meshVertices">The mesh vertices, in plane space.</param>
        /// <param name="meshIndices">The triangle indices of the mesh.</param>
        public unsafe XRPlaneGeometry(
            NativeArray<Vector2> boundaryVertices,
            NativeArray<Vector2> meshVertices,
            NativeArray<int> meshIndices)
        {
            this.boundaryVertices = boundaryVertices.IsCreated
                ? new ReadOnlySpan<Vector2>(boundaryVertices.GetUnsafeReadOnlyPtr(), boundaryVertices.Length)
                : default;

            this.meshVertices = meshVertices.IsCreated
                ? new ReadOnlySpan<Vector2>(meshVertices.GetUnsafeReadOnlyPtr(), meshVertices.Length)
                : default;

            this.meshIndices = meshIndices.IsCreated
                ? new ReadOnlySpan<int>(meshIndices.GetUnsafeReadOnlyPtr(), meshIndices.Length)
                : default;
        }

        /// <summary>
        /// Updates a <see cref="Mesh"/> with the geometry data from this <see cref="XRPlaneGeometry"/>.
        /// The mesh is cleared and repopulated; vertices, triangle indices, normals, and UVs are all set.
        /// </summary>
        /// <param name="mesh">The mesh to update.</param>
        /// <returns>
        /// Returns `true` if the mesh was successfully updated; `false` if the geometry is degenerate and
        /// the mesh could not be triangulated, or if the mesh indices are invalid. When `false` is returned,
        /// <paramref name="mesh"/> is unchanged.
        /// </returns>
        public bool TryUpdateMesh(Mesh mesh)
        {
            if (mesh == null)
                throw new ArgumentNullException(nameof(mesh));

            // Use native mesh data if available, otherwise triangulate the boundary.
            var vertices2d = meshIndices.IsEmpty ? boundaryVertices : meshVertices;
            var vertexCount = vertices2d.Length;

            if (!meshIndices.IsEmpty && !AreMeshIndicesValid(meshIndices, vertexCount))
                return false;

            var vertices = new NativeArray<Vector3>(vertexCount, Allocator.Temp);
            var normals = new NativeArray<Vector3>(vertexCount, Allocator.Temp);
            var uvs = new NativeArray<Vector2>(vertexCount, Allocator.Temp);

            for (var i = 0; i < vertexCount; i++)
            {
                var vertex = vertices2d[i];
                vertices[i] = new Vector3(vertex.x, 0f, vertex.y);
                normals[i] = Vector3.up;
                uvs[i] = vertex;
            }

            NativeArray<int> indices;
            if (meshIndices.IsEmpty)
            {
                if (!TryTriangulate(boundaryVertices, out indices))
                    return false;
            }
            else
            {
                indices = new NativeArray<int>(meshIndices.Length, Allocator.Temp);
                for (var i = 0; i < meshIndices.Length; i++)
                {
                    indices[i] = meshIndices[i];
                }
            }

            mesh.Clear();

            // Must be set before assigning vertices and indices. Only switch when needed, to respect the caller's format.
            if (vertexCount > ushort.MaxValue)
                mesh.indexFormat = IndexFormat.UInt32;

            mesh.SetVertices(vertices);
            mesh.SetIndices(indices, MeshTopology.Triangles, 0, true);
            mesh.SetNormals(normals);
            mesh.SetUVs(0, uvs);
            return true;
        }

        static bool AreMeshIndicesValid(ReadOnlySpan<int> indices, int vertexCount)
        {
            if (indices.Length % 3 != 0)
                return false;

            foreach (var index in indices)
            {
                // The uint cast also rejects negative indices.
                if ((uint)index >= (uint)vertexCount)
                    return false;
            }

            return true;
        }

        /// <summary>
        /// Triangulates a polygon boundary using the ear-clipping algorithm.
        /// </summary>
        /// <param name="boundaryVertices">The boundary vertices of the polygon, in plane space.</param>
        /// <param name="meshIndices">Populated with the triangle indices of the mesh. The indices refer to
        ///   positions in <paramref name="boundaryVertices"/>, since ear-clipping does not introduce new vertices.</param>
        /// <returns><see langword="true"/> if triangulation succeeded; <see langword="false"/> if the polygon is degenerate.</returns>
        internal static bool TryTriangulate(
            ReadOnlySpan<Vector2> boundaryVertices,
            out NativeArray<int> meshIndices)
        {
            var n = boundaryVertices.Length;
            if (n < 3)
            {
                meshIndices = default;
                return false;
            }

            // A simple polygon with n vertices produces n - 2 triangles.
            meshIndices = new NativeArray<int>((n - 2) * 3, Allocator.Temp);

            s_EarClipUnusedVertices.Clear();
            s_EarClipReflexVertices.Clear();

            for (var i = 0; i < n; i++)
            {
                s_EarClipUnusedVertices.AddLast(i);

                var prev = (i == 0 ? n : i) - 1;
                var next = (i + 1) % n;

                if (IsReflexVertex(boundaryVertices[i], boundaryVertices[next], boundaryVertices[prev]))
                    s_EarClipReflexVertices.Add(i);
            }

            return TryClipEars(boundaryVertices, meshIndices);
        }

        static bool TryClipEars(ReadOnlySpan<Vector2> vertices, NativeArray<int> indices)
        {
            var currentNode = s_EarClipUnusedVertices.Last;
            var iterationsSinceLastRemoval = 0;
            var indexCount = 0;

            while (s_EarClipUnusedVertices.Count > 2)
            {
                if (iterationsSinceLastRemoval >= s_EarClipUnusedVertices.Count)
                {
                    Debug.LogError("Cannot triangulate mesh for a plane because its vertices do not form a simple polygon");
                    return false;
                }

                currentNode = GetNextEarClipNode(currentNode);
                var nextNode = GetNextEarClipNode(currentNode);
                var prevNode = GetPrevEarClipNode(currentNode);

                if (s_EarClipReflexVertices.Contains(currentNode.Value))
                {
                    iterationsSinceLastRemoval++;
                    continue;
                }

                if (IsAnyReflexVertexInTriangle(vertices, currentNode.Value, nextNode.Value, prevNode.Value))
                {
                    iterationsSinceLastRemoval++;
                    continue;
                }

                indices[indexCount++] = currentNode.Value;
                indices[indexCount++] = nextNode.Value;
                indices[indexCount++] = prevNode.Value;

                s_EarClipUnusedVertices.Remove(currentNode);
                UpdateReflexVertex(vertices, nextNode);
                UpdateReflexVertex(vertices, prevNode);

                iterationsSinceLastRemoval = 0;
            }

            return true;
        }

        static bool IsAnyReflexVertexInTriangle(ReadOnlySpan<Vector2> vertices, int current, int next, int prev)
        {
            foreach (var index in s_EarClipReflexVertices)
            {
                if (index == next || index == prev)
                    continue;

                var sideA = vertices[next] - vertices[current];
                var sideB = vertices[prev] - vertices[next];
                var sideC = vertices[current] - vertices[prev];

                var toA = vertices[index] - vertices[current];
                var toB = vertices[index] - vertices[next];
                var toC = vertices[index] - vertices[prev];

                var detA = Determinant(sideA, toA);
                var detB = Determinant(sideB, toB);
                var detC = Determinant(sideC, toC);

                if (detA < 0 == detB < 0 && detA < 0 == detC < 0)
                    return true;
            }

            return false;
        }

        static void UpdateReflexVertex(ReadOnlySpan<Vector2> vertices, LinkedListNode<int> node)
        {
            if (!s_EarClipReflexVertices.Contains(node.Value))
                return;

            var next = GetNextEarClipNode(node).Value;
            var prev = GetPrevEarClipNode(node).Value;

            if (!IsReflexVertex(vertices[node.Value], vertices[next], vertices[prev]))
                s_EarClipReflexVertices.Remove(node.Value);
        }

        static bool IsReflexVertex(Vector2 vertex, Vector2 next, Vector2 prev)
        {
            return Determinant(next - vertex, prev - vertex) >= 0;
        }

        static LinkedListNode<int> GetNextEarClipNode(LinkedListNode<int> node)
            => node.Next ?? s_EarClipUnusedVertices.First;

        static LinkedListNode<int> GetPrevEarClipNode(LinkedListNode<int> node)
            => node.Previous ?? s_EarClipUnusedVertices.Last;

        static float Determinant(Vector2 a, Vector2 b)
            => a.x * b.y - a.y * b.x;
    }
}
