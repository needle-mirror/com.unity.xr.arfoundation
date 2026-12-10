---
uid: arfoundation-whats-new
---
# What's new in version 7.0

This release includes the following significant changes:

## Breaking changes

AR Foundation 7.0 contains breaking changes:

- `XRDepthSubsystem` and `XRDepthSubsystemDescriptor` are removed. Use `XRPointCloudSubsystem` and `XRPointCloudSubsystemDescriptor` instead.
- APIs deprecated in earlier versions are now obsolete and produce compile errors, including the per-type trackables changed events, the session availability and install APIs, `ARSessionOrigin`, the AR Debug Menu, and the Visual Scripting event nodes deprecated in AR Foundation 6.0.
- `BoundedPlane` and its related APIs are renamed to use the `XR` prefix, consistent with other AR Foundation trackable types.
- The `ARSession` component is renamed to `ARSessionManager`, consistent with other AR Foundation managers.

To upgrade your project, refer to [Upgrade to AR Foundation 7.0](xref:arfoundation-upgrade-guide-7-0).

## New features

### 2D planes with cut-outs

AR Foundation now supports planes with cut-outs via new APIs for accessing plane geometry, visualizing triangle meshes, and raycasting against plane surfaces with correct cut-out exclusion. Refer to [Plane geometry](xref:arfoundation-plane-geometry) for more information.

## Deprecations

- Deprecated `XRPlaneSubsystem.GetBoundary`, `XRPlaneSubsystem.Provider.GetBoundary`, `ARPlane.boundary`, `ARPlane.boundaryChanged`, `ARPlaneMeshGenerator`, and `XRPlaneSubsystemDescriptor.supportsBoundaryVertices` as part of the transition to the new plane geometry APIs introduced in this release.

For a full list of changes in this version including backwards-compatible bugfixes, refer to the package [changelog](xref:arfoundation-changelog).
