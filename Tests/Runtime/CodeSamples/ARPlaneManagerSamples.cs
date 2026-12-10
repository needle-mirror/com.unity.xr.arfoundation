using System.Collections.Generic;
using UnityEngine.XR.ARSubsystems;

namespace UnityEngine.XR.ARFoundation.Tests
{
    class ARPlaneManagerSamples
    {
        #region DescriptorChecks
        void CheckForOptionalFeatureSupport()
        {
            // This is inefficient. You should re-use a saved reference instead.
            var manager = Object.FindAnyObjectByType<ARPlaneManager>();

            // Use manager.descriptor to determine which optional features
            // are supported on the device. For example:

            if (manager.descriptor.supportsClassification)
            {
                // Classification is supported.
            }
        }
        #endregion

        #region GetPlaneGeometry
        void GetPlaneGeometry(ARPlane plane)
        {
            var geometry = plane.GetGeometry();

            // Log boundary vertices if available
            if (!geometry.boundaryVertices.IsEmpty)
            {
                Debug.Log($"Boundary vertex count: {geometry.boundaryVertices.Length}");
                foreach (var vertex in geometry.boundaryVertices)
                {
                    Debug.Log($"Boundary vertex: {vertex}");
                }
            }

            // Log mesh data, if a native triangle mesh is available
            if (!geometry.meshIndices.IsEmpty)
            {
                Debug.Log($"Mesh vertex count: {geometry.meshVertices.Length}");
                Debug.Log($"Mesh triangle count: {geometry.meshIndices.Length / 3}");
            }
        }
        #endregion
    }

    class RaycastPlaneWithinMeshSamples
    {
        #region RaycastPolygonOrMesh
        void RaycastPolygonOrMesh(
            ARPlaneManager planeManager,
            ARRaycastManager raycastManager,
            List<ARRaycastHit> hits,
            Vector2 screenPoint)
        {
            var supportedGeometry = planeManager.descriptor.supportedGeometry;
            if (supportedGeometry == PlaneGeometryType.TriangleMesh)
            {
                if (raycastManager.Raycast(
                    screenPoint, hits, TrackableType.PlaneWithinMesh))
                {
                    // Raycast hit a plane at a point inside its triangle mesh
                }
            }
            else if (supportedGeometry == PlaneGeometryType.BoundaryVertices)
            {
                if (raycastManager.Raycast(
                    screenPoint, hits, TrackableType.PlaneWithinPolygon))
                {
                    // Raycast hit a plane at a point inside its boundary polygon
                }
            }
        }
        #endregion
    }
}
