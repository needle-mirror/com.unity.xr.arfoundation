---
uid: arfoundation-plane-geometry
---
# Plane geometry

Understand plane geometry.

AR Foundation exposes each detected plane's geometry data so you can raycast against it and render it accurately.

## Types of geometry

Each plane has geometry data that describes its shape. Depending on the platform, this is either a boundary polygon or a triangle mesh:

| **Type** | **Description** |
| :------- | :-------------- |
| Triangle mesh | Allows for cut-outs, which are holes within a detected plane such as a window in a wall. When a provider supplies a triangle mesh, raycasting and visualization correctly exclude cut-out regions. |
| Boundary polygon | Describes only the outer perimeter of a plane and can't represent cut-outs. |

A provider supplies one type of geometry for its planes. If a platform can supply both types, the provider supplies a triangle mesh, so that cut-outs are represented.

> [!NOTE]
> A cut-out is a hole within a detected plane's surface, such as a window in a wall. Only triangle mesh data can represent cut-outs. Because boundary polygon data describes only a plane's outer perimeter, it has no way to represent a cut-out.

### Plane data reference

A plane's [XRPlaneGeometry](xref:UnityEngine.XR.ARSubsystems.XRPlaneGeometry) contains geometry data. Which data is populated depends on the value of [XRPlaneSubsystemDescriptor.supportedGeometry](xref:UnityEngine.XR.ARSubsystems.XRPlaneSubsystemDescriptor.supportedGeometry). The following table lists the data and when it's available:

| Data | Geometry type | Type | Description |
| :--- | :------------ | :--- | :---------- |
| `boundaryVertices` | Boundary polygon | `ReadOnlySpan<Vector2>` | The vertices of the boundary polygon, in plane space. Populated only when `supportedGeometry` is `BoundaryVertices`, otherwise empty. |
| `meshVertices` | Triangle mesh | `ReadOnlySpan<Vector2>` | The vertices of the triangle mesh, in plane space. Populated only when `supportedGeometry` is `TriangleMesh`, otherwise empty. |
| `meshIndices` | Triangle mesh | `ReadOnlySpan<int>` | The triangle indices of the mesh. Every three consecutive values define one triangle. Populated only when `supportedGeometry` is `TriangleMesh`, otherwise empty. |

## Check for geometry support

To determine which geometry a platform provider supplies, check [XRPlaneSubsystemDescriptor.supportedGeometry](xref:UnityEngine.XR.ARSubsystems.XRPlaneSubsystemDescriptor.supportedGeometry). Refer to [Platform support](xref:arfoundation-plane-platform-support) for a list of which platforms support each geometry type.

## Get plane geometry

The following example shows how to get a plane's boundary vertices and mesh data:

[!code-cs[GetPlaneGeometry](../../../Tests/Runtime/CodeSamples/ARPlaneManagerSamples.cs#GetPlaneGeometry)]

> [!IMPORTANT]
> The data in `XRPlaneGeometry` is valid until the next call to `XRPlaneSubsystem.GetChanges` or `XRPlaneSubsystem.GetPlaneGeometry`, or until the end of the current frame, whichever comes first. If you need the data for longer, copy it.

You can also call [XRPlaneSubsystem.GetPlaneGeometry](xref:UnityEngine.XR.ARSubsystems.XRPlaneSubsystem.GetPlaneGeometry(UnityEngine.XR.ARSubsystems.TrackableId)) directly if you have a reference to the subsystem.

## Plane space coordinate convention

All geometry vertices are expressed as 2D coordinates in plane space, relative to the plane's [XRPlane.pose](xref:UnityEngine.XR.ARSubsystems.XRPlane.pose), with the x and z axes lying in the plane's surface and the y-axis pointing outward. Because vertices lie on the plane surface, the y component is always zero in 3D, and is omitted from the 2D representation.

## Raycast against plane geometry

AR Foundation supports two raycasting modes that test against a plane's geometry:

| TrackableType | Description |
| :------------ | :---------- |
| [PlaneWithinPolygon](xref:UnityEngine.XR.ARSubsystems.TrackableType.PlaneWithinPolygon) | Tests whether the ray hit position is inside the plane's boundary polygon. |
| [PlaneWithinMesh](xref:UnityEngine.XR.ARSubsystems.TrackableType.PlaneWithinMesh) | Tests whether the ray hit position is inside the plane's triangle mesh. Falls back to a boundary polygon test if the provider does not supply a native triangle mesh. |

### Choose the raycasting mode

Which mode to use depends on the type of geometry the provider supplies:

#### Providers that supply triangle mesh data

Use `PlaneWithinMesh` unless you specifically want raycasting to hit points inside cut-outs. `PlaneWithinMesh` is more precise for planes with cut-outs: it tests against individual mesh triangles, so a ray that lands in a cut-out doesn't register as a hit. `PlaneWithinPolygon` is also less efficient on these providers, because AR Foundation must synthesize a boundary polygon from the mesh to perform the polygon test.

#### Providers that supply boundary data

The two modes are equivalent. `PlaneWithinMesh` falls back to the same boundary polygon test that `PlaneWithinPolygon` performs.

You can check [XRPlaneSubsystemDescriptor.supportedGeometry](xref:UnityEngine.XR.ARSubsystems.XRPlaneSubsystemDescriptor.supportedGeometry) to find the `TrackableType` that best matches the geometry the provider supplies:

[!code-cs[RaycastPolygonOrMesh](../../../Tests/Runtime/CodeSamples/ARPlaneManagerSamples.cs#RaycastPolygonOrMesh)]

## Additional resources

* [Plane detection samples](xref:arfoundation-samples-plane-detection)
* [Raycasts samples](xref:arfoundation-samples-raycasts)
