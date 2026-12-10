using System;
using Unity.Collections;
using UnityEngine.SubsystemsImplementation;

namespace UnityEngine.XR.ARSubsystems
{
    /// <summary>
    /// This subsystem provides information regarding the detection of planes (that is, flat surfaces) in the real-world
    /// environment.
    /// </summary>
    /// <remarks>
    /// This is a base class with an abstract provider type to be implemented by provider plug-in packages.
    /// This class itself does not implement plane detection.
    /// </remarks>
    public class XRPlaneSubsystem
        : TrackingSubsystem<XRPlane, XRPlaneSubsystem, XRPlaneSubsystemDescriptor, XRPlaneSubsystem.Provider>
    {
#if !UNITY_6000_6_OR_NEWER || UNITY_ENABLE_CHECKS
#if UNITY_6000_6_OR_NEWER
        ValidationUtility<XRPlane> m_ValidationUtility = new();
#else
        ValidationUtility<XRPlane> m_ValidationUtility = Debug.isDebugBuild ? new ValidationUtility<XRPlane>() : null;
#endif
#endif

        /// <summary>
        /// Do not invoke this constructor directly.
        /// </summary>
        /// <remarks>
        /// If you are implementing your own custom subsystem [Lifecycle management](xref:xr-plug-in-management-provider#lifecycle-management),
        /// use the [SubsystemManager](xref:UnityEngine.SubsystemManager)
        /// to enumerate the available <see cref="XRPlaneSubsystemDescriptor"/>s, then call
        /// <see cref="XRPlaneSubsystemDescriptor.Register">XRPlaneSubsystemDescriptor.Register()</see> on the desired descriptor.
        /// </remarks>
        public XRPlaneSubsystem() { }

        /// <summary>
        /// Get or set the requested <see cref="PlaneDetectionMode"/> to enable different modes of detection.
        /// </summary>
        /// <exception cref="System.NotSupportedException">Thrown if <see cref="requestedPlaneDetectionMode"/> is set to
        /// something other than <see cref="PlaneDetectionMode.None"/> when plane detection is not supported.</exception>
        public PlaneDetectionMode requestedPlaneDetectionMode
        {
            get => provider.requestedPlaneDetectionMode;
            set => provider.requestedPlaneDetectionMode = value;
        }

        /// <summary>
        /// Get the current <see cref="PlaneDetectionMode"/> in use by the provider.
        /// </summary>
        public PlaneDetectionMode currentPlaneDetectionMode => provider.currentPlaneDetectionMode;

        /// <summary>
        /// Gets a <see cref="TrackableChanges{T}"/> struct containing any changes to detected planes since the last
        /// time you called this method. You are responsible to <see cref="TrackableChanges{T}.Dispose"/> the returned
        /// <c>TrackableChanges</c> instance.
        /// </summary>
        /// <param name="allocator">An <c>Allocator</c> to use for the returned <c>NativeArray</c>s.</param>
        /// <returns>The <see cref="TrackableChanges{T}"/>.</returns>
        /// <remarks>
        /// The <see cref="TrackableChanges{T}"/> struct returned by this method contains separate
        /// <see cref="NativeArray{T}"/> objects for the added, updated, and removed planes. These arrays are created
        /// using the <see cref="Allocator"/> type specified by <paramref name="allocator"/>.
        /// </remarks>
        public override TrackableChanges<XRPlane> GetChanges(Allocator allocator)
        {
            var changes = provider.GetChanges(XRPlane.defaultValue, allocator);
#if !UNITY_6000_6_OR_NEWER || UNITY_ENABLE_CHECKS
#if !UNITY_6000_6_OR_NEWER
            if (m_ValidationUtility != null)
#endif
            {
                m_ValidationUtility.ValidateAndDisposeIfThrown(changes);
            }
#endif
            return changes;
        }

        /// <summary>
        /// Gets the boundary vertices of a given <see cref="XRPlane"/> based on its <see cref="XRPlane.trackableId"/>.
        /// </summary>
        /// <param name="trackableId">The <see cref="TrackableId"/> of an <see cref="XRPlane"/>.</param>
        /// <param name="allocator">An <see cref="Allocator"/> to use if <paramref name="boundary"/> needs to be created.
        ///   <see cref="Allocator.Temp"/> is not supported. Use <see cref="Allocator.TempJob"/> if you need temporary memory.</param>
        /// <param name="boundary">The boundary vertices will be stored here. If the given array is the same length as
        ///   the number of vertices, it is overwritten with the new data. Otherwise, it is disposed and recreated with
        ///   the correct length.</param>
        [Obsolete("GetBoundary has been deprecated in AR Foundation version 7.0. Use GetPlaneGeometry instead.", false)]
        public void GetBoundary(
            TrackableId trackableId,
            Allocator allocator,
            ref NativeArray<Vector2> boundary)
        {
            switch (allocator)
            {
                case Allocator.Temp:
                    throw new InvalidOperationException("Allocator.Temp is not supported. Use Allocator.TempJob if you wish to use a temporary allocator.");
                case Allocator.None:
                    throw new InvalidOperationException("Allocator.None is not a valid allocator.");
                default:
                    provider.GetBoundary(trackableId, allocator, ref boundary);
                    break;
            }
        }

        /// <summary>
        /// Gets the <see cref="XRPlaneGeometry"/> for the plane with the given <see cref="TrackableId"/>.
        /// </summary>
        /// <param name="trackableId">The <see cref="TrackableId"/> of a <see cref="XRPlane"/>.</param>
        /// <returns>The <see cref="XRPlaneGeometry"/> for the given plane. The returned geometry is valid until the
        /// next call to <see cref="GetChanges"/> or <c>GetPlaneGeometry</c>, or until the end of the current frame,
        /// whichever comes first.</returns>
        public XRPlaneGeometry GetPlaneGeometry(TrackableId trackableId)
            => provider.GetPlaneGeometry(trackableId);

        /// <summary>
        /// Creates or resizes the <paramref name="array"/> if necessary. If <paramref name="array"/> has been allocated
        /// and its length is equal to <paramref name="length"/>, then this method does nothing. If its length is
        /// different, then it is first disposed before being assigned to a new <c>NativeArray</c>.
        /// </summary>
        /// <param name="length">The length that <paramref name="array"/> will have after this method returns.</param>
        /// <param name="allocator">If allocation is necessary, this allocator will be used to create the new <c>NativeArray</c>.</param>
        /// <param name="array">The array to create or resize.</param>
        /// <typeparam name="T">The type of elements held by the <paramref name="array"/>.</typeparam>
        [Obsolete("CreateOrResizeNativeArrayIfNecessary is deprecated in AR Foundation 6.6. Use XR Core Utils NativeArrayUtils instead.", true)]
        protected static void CreateOrResizeNativeArrayIfNecessary<T>(
            int length, Allocator allocator, ref NativeArray<T> array) where T : struct
        { }

        /// <summary>
        /// The provider API for <see cref="XRPlaneSubsystem"/>-derived classes to implement.
        /// </summary>
        public abstract class Provider : SubsystemProvider<XRPlaneSubsystem>
        {
            /// <summary>
            /// Creates or resizes the <paramref name="array"/> if necessary. If <paramref name="array"/>
            /// has been allocated and its length is equal to <paramref name="length"/>, then this method
            /// does nothing. If its length is different, then it is first disposed before being assigned
            /// to a new <c>NativeArray</c>.
            /// </summary>
            /// <param name="length">The length that <paramref name="array"/> will have after this method returns.</param>
            /// <param name="allocator">If allocation is necessary, this allocator will be used to create the new <c>NativeArray</c>.</param>
            /// <param name="array">The array to create or resize.</param>
            /// <typeparam name="T">The type of elements held by the <paramref name="array"/>.</typeparam>
            [Obsolete("CreateOrResizeNativeArrayIfNecessary is deprecated in AR Foundation 6.6. Use XR Core Utils NativeArrayUtils instead.", true)]
            protected static void CreateOrResizeNativeArrayIfNecessary<T>(
                int length, Allocator allocator, ref NativeArray<T> array) where T : struct
            { }

            /// <summary>
            /// Gets the boundary vertices of a given <see cref="XRPlane"/> based on its <see cref="XRPlane.trackableId"/>.
            /// </summary>
            /// <param name="trackableId">The <see cref="TrackableId"/> of an <see cref="XRPlane"/>.</param>
            /// <param name="allocator">An <see cref="Allocator"/> to use if <paramref name="boundary"/> needs to be created.
            ///   <see cref="Allocator.Temp"/> is not supported. Use <see cref="Allocator.TempJob"/> if you need temporary memory.</param>
            /// <param name="boundary">The boundary vertices will be stored here. If the given array is the same length as
            ///   the number of vertices, it is overwritten with the new data. Otherwise, it is disposed and recreated with
            ///   the correct length.</param>
            /// <remarks>
            /// See <see cref="CreateOrResizeNativeArrayIfNecessary{T}"/> for a helper method implementation.
            /// </remarks>
            [Obsolete("GetBoundary has been deprecated in AR Foundation version 7.0. Override GetPlaneGeometry instead.", false)]
            public virtual void GetBoundary(
                TrackableId trackableId, Allocator allocator, ref NativeArray<Vector2> boundary)
            {
                throw new NotSupportedException("Boundary vertices are not supported.");
            }

            /// <summary>
            /// Gets the <see cref="XRPlaneGeometry"/> for the plane with the given <see cref="TrackableId"/>.
            /// </summary>
            /// <param name="trackableId">The <see cref="TrackableId"/> of a <see cref="XRPlane"/>.</param>
            /// <returns>The <see cref="XRPlaneGeometry"/> for the given plane. The default implementation
            ///   returns an <see cref="XRPlaneGeometry"/> with only <see cref="XRPlaneGeometry.boundaryVertices"/>
            ///   populated. Override this method to also provide <see cref="XRPlaneGeometry.meshVertices"/>
            ///   and <see cref="XRPlaneGeometry.meshIndices"/> if your platform supports native triangle meshes.</returns>
            /// <remarks>
            /// The default implementation calls <see cref="GetBoundary"/> to populate the boundary vertices.
            /// </remarks>
            public virtual XRPlaneGeometry GetPlaneGeometry(TrackableId trackableId)
            {
                var jobBoundary = default(NativeArray<Vector2>);
                try
                {
                    // Use TempJob, not Temp. Some providers run jobs on this array, and jobs can't use Temp memory.
#pragma warning disable CS0618 // Supports providers that only override the deprecated GetBoundary
                    GetBoundary(trackableId, Allocator.TempJob, ref jobBoundary);
#pragma warning restore CS0618
                    if (!jobBoundary.IsCreated)
                        return default;

                    // Copy to Temp memory, which Unity frees at the end of the frame, so the caller doesn't need to.
                    var boundary = new NativeArray<Vector2>(jobBoundary, Allocator.Temp);
                    return new XRPlaneGeometry(boundary, default, default);
                }
                finally
                {
                    if (jobBoundary.IsCreated)
                        jobBoundary.Dispose();
                }
            }

            /// <summary>
            /// Gets a <see cref="TrackableChanges{T}"/> struct containing any changes to detected planes since the last
            /// time you called this method. You are responsible to <see cref="TrackableChanges{T}.Dispose"/> the returned
            /// <c>TrackableChanges</c> instance.
            /// </summary>
            /// <param name="defaultPlane">The default plane. You should use this to initialize the returned
            ///   <see cref="TrackableChanges{T}"/> instance by passing it to the constructor
            ///   <see cref="TrackableChanges{T}(int,int,int,Allocator,T)"/>.
            /// </param>
            /// <param name="allocator">An <c>Allocator</c> to use when allocating the returned <c>NativeArray</c>s.</param>
            /// <returns>The changes to planes since the last call to this method.</returns>
            public abstract TrackableChanges<XRPlane> GetChanges(XRPlane defaultPlane, Allocator allocator);

            /// <summary>
            /// Get or set the requested <see cref="PlaneDetectionMode"/>.
            /// </summary>
            public abstract PlaneDetectionMode requestedPlaneDetectionMode { get; set; }

            /// <summary>
            /// Get the current plane detection mode in use by the provider.
            /// </summary>
            public virtual PlaneDetectionMode currentPlaneDetectionMode => PlaneDetectionMode.None;
        }
    }
}
