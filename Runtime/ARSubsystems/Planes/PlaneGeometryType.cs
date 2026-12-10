namespace UnityEngine.XR.ARSubsystems
{
    /// <summary>
    /// The type of plane geometry that a provider implementation supplies.
    /// </summary>
    /// <seealso cref="XRPlaneSubsystemDescriptor.supportedGeometry"/>
    public enum PlaneGeometryType
    {
        /// <summary>
        /// The provider's plane geometry type is unknown.
        /// </summary>
        Unknown = 0,

        /// <summary>
        /// The provider supplies a boundary polygon for its planes.
        /// </summary>
        BoundaryVertices = 1,

        /// <summary>
        /// The provider supplies a triangle mesh for its planes.
        /// </summary>
        TriangleMesh = 2,
    }
}
