using System;
using System.Collections.Generic;
using Unity.Collections;
#if UNITY_6000_5_OR_NEWER
using Unity.Scripting.LifecycleManagement;
#endif

namespace UnityEngine.XR.ARFoundation
{
    static class PlaneGeometryUtils
    {
        readonly struct Triangle : IEquatable<Triangle>
        {
            internal readonly int index0;
            internal readonly int index1;
            internal readonly int index2;

            internal Triangle(int index0, int index1, int index2)
            {
                this.index0 = index0;
                this.index1 = index1;
                this.index2 = index2;
            }

            public bool Equals(Triangle other)
                => index0 == other.index0 && index1 == other.index1 && index2 == other.index2;

            public override bool Equals(object obj)
                => obj is Triangle other && Equals(other);

            public override int GetHashCode()
                => HashCode.Combine(index0, index1, index2);
        }

        // Reused across calls to avoid per-frame allocation.
#if UNITY_6000_5_OR_NEWER
        [NoAutoStaticsCleanup]
#endif
        static readonly List<int> s_PolygonIndices = new();

#if UNITY_6000_5_OR_NEWER
        [NoAutoStaticsCleanup]
#endif
        static readonly List<int> s_InstancesOfVertex = new();

#if UNITY_6000_5_OR_NEWER
        [NoAutoStaticsCleanup]
#endif
        static readonly HashSet<Triangle> s_RemainingTriangles = new();

        /// <summary>
        /// Combines a triangle mesh into a single boundary polygon by iteratively merging
        /// triangles that share an edge with the current polygon.
        /// </summary>
        /// <remarks>
        /// This algorithm assumes that:
        /// <list type="bullet">
        /// <item><description>All vertices are edge vertices.</description></item>
        /// <item><description>No two touching triangle edges are collinear.</description></item>
        /// <item><description>The triangles are coplanar and form a polygon on the plane.</description></item>
        /// </list>
        /// </remarks>
        /// <param name="meshVertices">The mesh vertices, in plane space.</param>
        /// <param name="meshIndices">The triangle indices of the mesh.</param>
        /// <param name="boundary">
        /// When this method returns <see langword="true"/>, a new <see cref="NativeArray{T}"/> containing
        /// the boundary polygon vertices, allocated with <see cref="Allocator.Temp"/>.
        /// The caller is responsible for disposing it.
        /// </param>
        /// <returns><see langword="true"/> if a polygon was produced; otherwise <see langword="false"/>.</returns>
        internal static bool CombineTrianglesIntoPolygon(
            ReadOnlySpan<Vector2> meshVertices,
            ReadOnlySpan<int> meshIndices,
            out NativeArray<Vector2> boundary)
        {
            s_PolygonIndices.Clear();

            if (meshIndices.Length < 3)
            {
                boundary = default;
                return false;
            }

            // Start with the first triangle as the base polygon
            s_PolygonIndices.Add(meshIndices[0]);
            s_PolygonIndices.Add(meshIndices[1]);
            s_PolygonIndices.Add(meshIndices[2]);

            s_RemainingTriangles.Clear();
            for (var i = 3; i < meshIndices.Length - 2; i += 3)
                s_RemainingTriangles.Add(new Triangle(meshIndices[i], meshIndices[i + 1], meshIndices[i + 2]));

            // Combine the triangles into a single bounded plane
            while (s_RemainingTriangles.Count > 0)
            {
                var merged = false;
                foreach (var triangle in s_RemainingTriangles)
                {
                    if (CombineIfSharesAnEdge(meshVertices, s_PolygonIndices, s_RemainingTriangles, triangle))
                    {
                        merged = true;
                        break;
                    }
                }

                // No triangle shares an edge with the current polygon — cut-out triangles remain
                if (!merged)
                    break;
            }

            boundary = new NativeArray<Vector2>(s_PolygonIndices.Count, Allocator.Temp);
            for (var i = 0; i < s_PolygonIndices.Count; i++)
            {
                boundary[i] = meshVertices[s_PolygonIndices[i]];
            }

            return true;
        }

        static bool CombineIfSharesAnEdge(
            ReadOnlySpan<Vector2> vertices,
            List<int> polygonIndices,
            HashSet<Triangle> remainingTriangles,
            Triangle triangle)
        {
            int i;
            for (i = 0; i < polygonIndices.Count - 1; i++)
            {
                if (TryCombineTriangleWithPolygonEdge(vertices, polygonIndices, i, i + 1, remainingTriangles, triangle))
                    return true;
            }

            // Check the last → first edge
            return TryCombineTriangleWithPolygonEdge(vertices, polygonIndices, i, 0, remainingTriangles, triangle);
        }

        static bool TryCombineTriangleWithPolygonEdge(
            ReadOnlySpan<Vector2> vertices,
            List<int> polygonIndices,
            int polygonEdgeV1,
            int polygonEdgeV2,
            HashSet<Triangle> remainingTriangles,
            Triangle triangle)
        {
            bool found = false;
            int vertexToSplice = 0;

            if (polygonIndices[polygonEdgeV1] == triangle.index1 && polygonIndices[polygonEdgeV2] == triangle.index0)
            {
                found = true;
                vertexToSplice = triangle.index2;
            }
            else if (polygonIndices[polygonEdgeV1] == triangle.index2 && polygonIndices[polygonEdgeV2] == triangle.index1)
            {
                found = true;
                vertexToSplice = triangle.index0;
            }
            else if (polygonIndices[polygonEdgeV1] == triangle.index0 && polygonIndices[polygonEdgeV2] == triangle.index2)
            {
                found = true;
                vertexToSplice = triangle.index1;
            }

            if (found)
            {
                polygonIndices.Insert(polygonEdgeV2, vertexToSplice);
                HandleRepeatedVertices(vertices, vertexToSplice, polygonIndices);
                remainingTriangles.Remove(triangle);
            }

            return found;
        }

        static void HandleRepeatedVertices(ReadOnlySpan<Vector2> vertices, int newVertex, List<int> polygonIndices)
        {
            s_InstancesOfVertex.Clear();
            for (var i = 0; i < polygonIndices.Count; i++)
            {
                if (polygonIndices[i] == newVertex)
                    s_InstancesOfVertex.Add(i);
            }

            if (s_InstancesOfVertex.Count == 2)
                RemoveSmallerLoop(vertices, s_InstancesOfVertex[0], s_InstancesOfVertex[1], polygonIndices);
        }

        static void RemoveSmallerLoop(
            ReadOnlySpan<Vector2> vertices,
            int firstInstance,
            int secondInstance,
            List<int> polygonIndices)
        {
            float maxDistLoop1 = 0f, maxDistLoop2 = 0f;
            var sharedVertex = vertices[polygonIndices[firstInstance]];

            // Measure loop 1: first → second
            for (var i = firstInstance; i != secondInstance; i++)
            {
                maxDistLoop1 = Mathf.Max(maxDistLoop1, Vector2.Distance(sharedVertex, vertices[polygonIndices[i]]));
            }

            // Measure loop 2: second → first (with wraparound)
            var j = secondInstance;
            while (j != firstInstance)
            {
                maxDistLoop2 = Mathf.Max(maxDistLoop2, Vector2.Distance(sharedVertex, vertices[polygonIndices[j]]));
                j++;
                if (j == polygonIndices.Count)
                    j = 0;
            }

            if (maxDistLoop1 < maxDistLoop2)
                polygonIndices.RemoveRange(firstInstance, secondInstance - firstInstance);
            else
            {
                polygonIndices.RemoveRange(secondInstance, polygonIndices.Count - secondInstance);
                polygonIndices.RemoveRange(0, firstInstance);
            }
        }
    }
}
