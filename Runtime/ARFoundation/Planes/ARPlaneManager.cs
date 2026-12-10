using System;
using System.Collections.Generic;
using Unity.Collections;
using UnityEngine.XR.ARSubsystems;
using Unity.XR.CoreUtils;

namespace UnityEngine.XR.ARFoundation
{
    /// <summary>
    /// A [trackable manager](xref:arfoundation-managers#trackables-and-trackable-managers) that detects and tracks
    /// flat surfaces in the physical environment. Add this component to your XR Origin GameObject to enable plane
    /// detection in your app.
    /// </summary>
    /// <remarks>
    /// Related information: <a href="xref:arfoundation-plane-arplanemanager">AR Plane Manager component</a>
    /// </remarks>
    [DefaultExecutionOrder(ARUpdateOrder.k_PlaneManager)]
    [DisallowMultipleComponent]
    [RequireComponent(typeof(XROrigin))]
    [AddComponentMenu("XR/AR Foundation/AR Plane Manager")]
    [HelpUrl("features/plane-detection/arplanemanager")]
    [Icon(Constants.arvrIconPath)]
    public sealed class ARPlaneManager : ARTrackableManager<
        XRPlaneSubsystem,
        XRPlaneSubsystemDescriptor,
        XRPlaneSubsystem.Provider,
        XRPlane,
        ARPlane>, IRaycaster
    {
        [SerializeField]
        [Tooltip(
            "If not null, this prefab is instantiated for each detected plane. " +
            "If the prefab does not contain an AR Plane component, ARPlaneManager will add one.")]
        GameObject m_PlanePrefab;

        /// <summary>
        /// Get or set the prefab to instantiate for each detected plane. Can be <see langword="null"/>.
        /// </summary>
        public GameObject planePrefab
        {
            get => m_PlanePrefab;
            set => m_PlanePrefab = value;
        }

        [SerializeField, PlaneDetectionModeMask]
        [Tooltip("The types of planes to detect.")]
        PlaneDetectionMode m_DetectionMode = (PlaneDetectionMode)(-1);

        /// <summary>
        /// Get or set the requested plane detection mode.
        /// </summary>
        public PlaneDetectionMode requestedDetectionMode
        {
            get => subsystem?.requestedPlaneDetectionMode ?? m_DetectionMode;
            set
            {
                m_DetectionMode = value;
                if (enabled && subsystem != null)
                {
                    subsystem.requestedPlaneDetectionMode = value;
                }
            }
        }

        /// <summary>
        /// Get the current plane detection mode in use by the subsystem.
        /// </summary>
        public PlaneDetectionMode currentDetectionMode => subsystem?.currentPlaneDetectionMode ?? PlaneDetectionMode.None;

        /// <summary>
        /// Invoked when planes have changed (been added, updated, or removed).
        /// </summary>
        [Obsolete("planesChanged has been deprecated in AR Foundation version 6.0. Use trackablesChanged instead.", true)]
#pragma warning disable CS0067
        public event Action<ARPlanesChangedEventArgs> planesChanged;
#pragma warning restore CS0067

        /// <summary>
        /// Attempt to retrieve an existing <see cref="ARPlane"/> by <paramref name="trackableId"/>.
        /// </summary>
        /// <param name="trackableId">The <see cref="TrackableId"/> of the plane to retrieve.</param>
        /// <returns>The <see cref="ARPlane"/> with <paramref name="trackableId"/>, or <c>null</c> if it does not exist.</returns>
        public ARPlane GetPlane(TrackableId trackableId)
            => m_Trackables.TryGetValue(trackableId, out ARPlane plane) ? plane : null;

        /// <summary>
        /// Performs a raycast against all currently tracked planes.
        /// </summary>
        /// <remarks>
        /// When <paramref name="trackableTypeMask"/> includes <see cref="TrackableType.PlaneWithinMesh"/>,
        /// each plane's triangle mesh is tested, which correctly excludes cut-out regions but may be
        /// slower than <see cref="TrackableType.PlaneWithinPolygon"/> for planes with many triangles.
        /// On platforms whose provider does not supply a native triangle mesh,
        /// <see cref="TrackableType.PlaneWithinMesh"/> falls back to the boundary polygon test.
        /// </remarks>
        /// <param name="ray">The ray, in session space, to cast.</param>
        /// <param name="trackableTypeMask">A mask of raycast types to perform.</param>
        /// <param name="allocator">The <c>Allocator</c> to use when creating the returned <c>NativeArray</c>.</param>
        /// <returns>
        /// A new <c>NativeArray</c> of raycast results allocated with <paramref name="allocator"/>.
        /// The caller owns the memory and is responsible for calling <c>Dispose</c> on the <c>NativeArray</c>.
        /// </returns>
        public NativeArray<XRRaycastHit> Raycast(Ray ray, TrackableType trackableTypeMask, Allocator allocator)
        {
            // No plane types requested; early out.
            if (!trackableTypeMask.IsPlane())
                return new NativeArray<XRRaycastHit>(0, allocator);

            var trackableCollection = trackables;
            var trackablesParent = origin.TrackablesParent;
            var worldSpaceRay = trackablesParent.TransformRay(ray);
            var trackablesParentRotationInverse = Quaternion.Inverse(trackablesParent.rotation);

            // Allocate a buffer that is at least large enough to contain a hit against every plane
            var hitBuffer = new NativeArray<XRRaycastHit>(trackableCollection.count, Allocator.Temp);
            try
            {
                int count = 0;
                foreach (var plane in trackableCollection)
                {
                    TrackableType trackableTypes = TrackableType.None;

                    var t = plane.transform;
                    var planePosition = t.position;
                    var planeRotation = t.rotation;

                    var normal = planeRotation * Vector3.up;
                    var infinitePlane = new Plane(normal, planePosition);
                    if (!infinitePlane.Raycast(worldSpaceRay, out var distance))
                        continue;

                    var worldHitPosition = worldSpaceRay.origin + worldSpaceRay.direction * distance;

                    if ((trackableTypeMask & TrackableType.PlaneWithinInfinity) != TrackableType.None)
                        trackableTypes |= TrackableType.PlaneWithinInfinity;

                    // To test the rest, we need the intersection point in plane space
                    var hitPositionPlaneSpace3d = Quaternion.Inverse(planeRotation) * (worldHitPosition - planePosition);
                    var hitPositionPlaneSpace = new Vector2(hitPositionPlaneSpace3d.x, hitPositionPlaneSpace3d.z);

                    const TrackableType estimatedOrWithinBounds = TrackableType.PlaneWithinBounds | TrackableType.PlaneEstimated;
                    if ((trackableTypeMask & estimatedOrWithinBounds) != TrackableType.None)
                    {
                        var differenceFromCenter = hitPositionPlaneSpace - plane.centerInPlaneSpace;
                        if (Mathf.Abs(differenceFromCenter.x) <= plane.extents.x &&
                            Mathf.Abs(differenceFromCenter.y) <= plane.extents.y)
                        {
                            trackableTypes |= (estimatedOrWithinBounds & trackableTypeMask);
                        }
                    }

                    var geometryFetched = false;
                    var geometry = default(XRPlaneGeometry);

                    if ((trackableTypeMask & TrackableType.PlaneWithinPolygon) != TrackableType.None)
                    {
                        geometry = subsystem.GetPlaneGeometry(plane.trackableId);
                        geometryFetched = true;

                        if (!geometry.boundaryVertices.IsEmpty)
                        {
                            if (WindingNumber(hitPositionPlaneSpace, geometry.boundaryVertices) != 0)
                                trackableTypes |= TrackableType.PlaneWithinPolygon;
                        }
                        else if (PlaneGeometryUtils.CombineTrianglesIntoPolygon(geometry.meshVertices, geometry.meshIndices, out var syntheticBoundary))
                        {
                            if (WindingNumber(hitPositionPlaneSpace, syntheticBoundary.AsReadOnlySpan()) != 0)
                                trackableTypes |= TrackableType.PlaneWithinPolygon;
                            syntheticBoundary.Dispose();
                        }
                    }

                    if ((trackableTypeMask & TrackableType.PlaneWithinMesh) != TrackableType.None)
                    {
                        if (!geometryFetched)
                            geometry = subsystem.GetPlaneGeometry(plane.trackableId);

                        // Fall back to PlaneWithinPolygon math if no mesh is available
                        var withinMesh = geometry.meshIndices.IsEmpty
                            ? WindingNumber(hitPositionPlaneSpace, geometry.boundaryVertices) != 0
                            : IsPointInMesh(hitPositionPlaneSpace, geometry.meshVertices, geometry.meshIndices);

                        if (withinMesh)
                            trackableTypes |= TrackableType.PlaneWithinMesh;
                    }

                    if (trackableTypes != TrackableType.None)
                    {
                        var sessionHitPosition = trackablesParent.InverseTransformPoint(worldHitPosition);
                        var sessionRotation = trackablesParentRotationInverse * planeRotation;
                        hitBuffer[count++] = new XRRaycastHit(
                            plane.trackableId,
                            new Pose(sessionHitPosition, sessionRotation),
                            distance,
                            trackableTypes);
                    }
                }

                // Finally, copy to return value
                var hitResults = new NativeArray<XRRaycastHit>(count, allocator);
                NativeArray<XRRaycastHit>.Copy(hitBuffer, hitResults, count);
                return hitResults;
            }
            finally
            {
                hitBuffer.Dispose();
            }
        }

        static float GetCrossDirection(Vector2 a, Vector2 b)
        {
            return a.x * b.y - a.y * b.x;
        }

        // See http://geomalgorithms.com/a03-_inclusion.html
        static int WindingNumber(
            Vector2 positionInPlaneSpace,
            ReadOnlySpan<Vector2> boundaryInPlaneSpace)
        {
            int windingNumber = 0;
            Vector2 point = positionInPlaneSpace;
            for (int i = 0; i < boundaryInPlaneSpace.Length; ++i)
            {
                int j = (i + 1) % boundaryInPlaneSpace.Length;
                Vector2 vi = boundaryInPlaneSpace[i];
                Vector2 vj = boundaryInPlaneSpace[j];

                if (vi.y <= point.y)
                {
                    if (vj.y > point.y)                                     // an upward crossing
                    {
                        if (GetCrossDirection(vj - vi, point - vi) < 0f)    // P left of edge
                            ++windingNumber;
                    }
                    // have  a valid up intersect
                }
                else
                {                                                           // y > P.y (no test needed)
                    if (vj.y <= point.y)                                    // a downward crossing
                    {
                        if (GetCrossDirection(vj - vi, point - vi) > 0f)    // P right of edge
                            --windingNumber;
                    }
                    // have  a valid down intersect
                }
            }

            return windingNumber;
        }

        internal static bool IsPointInMesh(Vector2 point, ReadOnlySpan<Vector2> vertices, ReadOnlySpan<int> indices)
        {
            for (var i = 0; i < indices.Length; i += 3)
            {
                if (IsPointInTriangle(point, vertices[indices[i]], vertices[indices[i + 1]], vertices[indices[i + 2]]))
                    return true;
            }

            return false;
        }

        internal static bool IsPointInTriangle(Vector2 p, Vector2 a, Vector2 b, Vector2 c)
        {
            // Zero-area triangles have no interior.
            if (GetCrossDirection(b - a, c - a) == 0f)
                return false;

            var crossAB = GetCrossDirection(b - a, p - a);
            var crossBC = GetCrossDirection(c - b, p - b);
            var crossCA = GetCrossDirection(a - c, p - c);
            var hasNeg = crossAB < 0 || crossBC < 0 || crossCA < 0;
            var hasPos = crossAB > 0 || crossBC > 0 || crossCA > 0;
            return !(hasNeg && hasPos);
        }

        /// <summary>
        /// Get the prefab to instantiate for each detected plane. Can be <see langword="null"/>.
        /// </summary>
        /// <returns>The Prefab which will be instantiated for each <see cref="ARPlane"/>.</returns>
        protected override GameObject GetPrefab() => m_PlanePrefab;

        /// <summary>
        /// Invoked just before `Start`ing the plane subsystem. Used to set the subsystem's
        /// `requestedPlaneDetectionMode`.
        /// </summary>
        protected override void OnBeforeStart()
        {
            subsystem.requestedPlaneDetectionMode = m_DetectionMode;
        }

        /// <summary>
        /// Invoked just after each <see cref="ARPlane"/> is updated.
        /// </summary>
        /// <param name="plane">The <see cref="ARPlane"/> being updated.</param>
        /// <param name="sessionRelativeData">The new data associated with the plane. All spatial
        /// data is in session-relative space.</param>
        protected override void OnAfterSetSessionRelativeData(
            ARPlane plane,
            XRPlane sessionRelativeData)
        {
            plane.subsumedBy = m_Trackables.GetValueOrDefault(sessionRelativeData.subsumedById);
            plane.UpdateGeometryAndRaiseChangedEvent(subsystem);
        }

        /// <summary>
        /// Invoked when the base class detects trackable changes.
        /// </summary>
        /// <param name="added">The list of added <see cref="ARPlane"/>s.</param>
        /// <param name="updated">The list of updated <see cref="ARPlane"/>s.</param>
        /// <param name="removed">The list of removed <see cref="ARPlane"/>s.</param>
        [Obsolete("OnTrackablesChanged() has been deprecated in AR Foundation version 6.0.", true)]
        protected override void OnTrackablesChanged(List<ARPlane> added, List<ARPlane> updated, List<ARPlane> removed)
        { }

        /// <summary>
        /// The name to be used for the instantiated GameObject whenever a new plane is detected.
        /// </summary>
        protected override string gameObjectName => "ARPlane";

        /// <summary>
        /// Invoked when Unity enables this `MonoBehaviour`. Used to register with the <see cref="ARRaycastManager"/>.
        /// </summary>
        protected override void OnEnable()
        {
            base.OnEnable();

            // Always register as a raycaster in case subsystem is created in the future.
            FallbackRaycastRegistry.RegisterRaycaster(this);
        }

        /// <summary>
        /// Invoked when this component is disabled. Used to unregister with the <see cref="ARRaycastManager"/>.
        /// </summary>
        protected override void OnDisable()
        {
            base.OnDisable();

            FallbackRaycastRegistry.UnregisterRaycaster(this);
        }

#if UNITY_EDITOR
        void OnValidate()
        {
             requestedDetectionMode = m_DetectionMode;
        }
#endif // UNITY_EDITOR
    }
}
