---
uid: arfoundation-changelog
---
# Changelog

All notable changes to this package will be documented in this file.

The format is based on [Keep a Changelog](http://keepachangelog.com/en/1.0.0/)
and this project adheres to [Semantic Versioning](http://semver.org/spec/v2.0.0.html).

## [7.0.0-pre.2] - 2026-12-10

### Added

- Added [XRPlaneGeometry](xref:UnityEngine.XR.ARSubsystems.XRPlaneGeometry), a new `readonly ref struct` that exposes a plane's boundary vertices and triangle mesh as `ReadOnlySpan<T>`. Triangle mesh data supports planes with cut-outs.
- Added [XRPlaneGeometry.TryUpdateMesh](xref:UnityEngine.XR.ARSubsystems.XRPlaneGeometry.TryUpdateMesh(UnityEngine.Mesh)) to populate a `Mesh` from an `XRPlaneGeometry`.
- Added [XRPlaneSubsystem.GetPlaneGeometry](xref:UnityEngine.XR.ARSubsystems.XRPlaneSubsystem.GetPlaneGeometry(UnityEngine.XR.ARSubsystems.TrackableId)), a new method that retrieves the boundary vertices and triangle mesh for a plane in a single call. The default provider implementation populates only boundary vertices; platform providers can override it to supply triangle mesh data in addition to boundary data or by itself.
- Added [ARPlane.GetGeometry](xref:UnityEngine.XR.ARFoundation.ARPlane.GetGeometry), which retrieves the current frame's [XRPlaneGeometry](xref:UnityEngine.XR.ARSubsystems.XRPlaneGeometry) for this plane.
- Added [XRPlaneSubsystemDescriptor.supportedGeometry](xref:UnityEngine.XR.ARSubsystems.XRPlaneSubsystemDescriptor.supportedGeometry), which returns a [PlaneGeometryType](xref:UnityEngine.XR.ARSubsystems.PlaneGeometryType) indicating whether a provider supplies boundary vertices or a triangle mesh for its planes.
- Added [ARPlane.geometryChanged](xref:UnityEngine.XR.ARFoundation.ARPlane.geometryChanged), an event invoked when any vertex in the plane's geometry changes by more than [vertexChangedThreshold](xref:UnityEngine.XR.ARFoundation.ARPlane.vertexChangedThreshold), or when the indices change by any amount.
- Added [TrackableType.PlaneWithinMesh](xref:UnityEngine.XR.ARSubsystems.TrackableType.PlaneWithinMesh), a new trackable type for raycasting against a plane's triangle mesh. Supports planes with cut-outs.
- Added [TrackableType.PlaneWithinMesh](xref:UnityEngine.XR.ARSubsystems.TrackableType.PlaneWithinMesh) support to [ARPlaneManager.Raycast](xref:UnityEngine.XR.ARFoundation.ARPlaneManager.Raycast(UnityEngine.Ray,UnityEngine.XR.ARSubsystems.TrackableType,Unity.Collections.Allocator)). On platforms that do not supply a native triangle mesh, raycasting against `PlaneWithinMesh` falls back to the boundary polygon test.

### Changed

- Changed [ARPlaneMeshVisualizer](xref:UnityEngine.XR.ARFoundation.ARPlaneMeshVisualizer) to visualize a plane's triangle mesh instead of its boundary polygon if triangle mesh data is available. On platforms that support planes with cut-outs, the visualized mesh will correctly exclude cut-out regions.

### Deprecated

#### ARFoundation

- Deprecated the following APIs in favor of [XRPlaneGeometry](xref:UnityEngine.XR.ARSubsystems.XRPlaneGeometry) and the new plane geometry APIs:
  - [XRPlaneSubsystem.GetBoundary](xref:UnityEngine.XR.ARSubsystems.XRPlaneSubsystem.GetBoundary*) — use [XRPlaneSubsystem.GetPlaneGeometry](xref:UnityEngine.XR.ARSubsystems.XRPlaneSubsystem.GetPlaneGeometry(UnityEngine.XR.ARSubsystems.TrackableId)) instead.
  - [XRPlaneSubsystem.Provider.GetBoundary](xref:UnityEngine.XR.ARSubsystems.XRPlaneSubsystem.Provider.GetBoundary*) (override [XRPlaneSubsystem.Provider.GetPlaneGeometry](xref:UnityEngine.XR.ARSubsystems.XRPlaneSubsystem.Provider.GetPlaneGeometry(UnityEngine.XR.ARSubsystems.TrackableId)) instead).
  - [ARPlane.boundary](xref:UnityEngine.XR.ARFoundation.ARPlane.boundary) — use [ARPlane.GetGeometry](xref:UnityEngine.XR.ARFoundation.ARPlane.GetGeometry) instead.
  - [ARPlane.boundaryChanged](xref:UnityEngine.XR.ARFoundation.ARPlane.boundaryChanged) — use [ARPlane.geometryChanged](xref:UnityEngine.XR.ARFoundation.ARPlane.geometryChanged) instead.
  - [ARPlaneMeshGenerator](xref:UnityEngine.XR.ARFoundation.ARPlaneMeshGenerator) — use [XRPlaneGeometry.TryUpdateMesh](xref:UnityEngine.XR.ARSubsystems.XRPlaneGeometry.TryUpdateMesh(UnityEngine.Mesh)) instead.
  - [XRPlaneSubsystemDescriptor.supportsBoundaryVertices](xref:UnityEngine.XR.ARSubsystems.XRPlaneSubsystemDescriptor.supportsBoundaryVertices) — use [XRPlaneSubsystemDescriptor.supportedGeometry](xref:UnityEngine.XR.ARSubsystems.XRPlaneSubsystemDescriptor.supportedGeometry) instead.

### Fixed

- Fixed `Result<T>` so that it no longer throws a `NullReferenceException` when you call `ToString()` while its `value` is `null`.
- Fixed shader compilation errors on Unity 7000.1 or newer by removing the fixed-function `Lighting` and `Fog` commands, which have no effect in programmable shaders and are no longer supported.

## [7.0.0-pre.1] - 2026-11-14

### Changed

- Changed the minimum Unity version from 6000.0 to 7000.0.
- Changed the minimum dependency version of uGUI from 2.0.0 to 7.0.0.
- Renamed `BoundedPlane` to [XRPlane](xref:UnityEngine.XR.ARSubsystems.XRPlane). `BoundedPlane` is obsolete. Provider plug-ins must now override [XRPlaneSubsystem.Provider.GetChanges(XRPlane, Allocator)](xref:UnityEngine.XR.ARSubsystems.XRPlaneSubsystem.Provider.GetChanges(UnityEngine.XR.ARSubsystems.XRPlane,Unity.Collections.Allocator)). Refer to [Upgrade to AR Foundation 7.0](xref:arfoundation-upgrade-guide-7-0) for required actions.
- Renamed `BoundedPlaneBuilder` to [XRPlaneBuilder](xref:UnityEngine.XR.ARSubsystems.XRPlaneBuilder). `BoundedPlaneBuilder` is obsolete. Refer to [Upgrade to AR Foundation 7.0](xref:arfoundation-upgrade-guide-7-0) for required actions.
- Renamed `BoundedPlaneBuilder.FromBoundedPlane` to [XRPlaneBuilder.FromPlane](xref:UnityEngine.XR.ARSubsystems.XRPlaneBuilder.FromPlane(UnityEngine.XR.ARSubsystems.XRPlane)). `BoundedPlaneBuilder.FromBoundedPlane` is obsolete. Refer to [Upgrade to AR Foundation 7.0](xref:arfoundation-upgrade-guide-7-0) for required actions.
- Renamed the `ARSession` component to [ARSessionManager](xref:UnityEngine.XR.ARFoundation.ARSessionManager). `ARSession` is obsolete. Refer to [Upgrade to AR Foundation 7.0](xref:arfoundation-upgrade-guide-7-0) for required actions.
- Changed the sample descriptions in the Package Manager to use one short summary followed by a list of each sample's dependencies, matching the other XR packages.

### Deprecated

#### ARSubsystems

- The following APIs, which were previously deprecated with a warning, now produce compile errors when referenced. Refer to the [upgrade guide](xref:arfoundation-upgrade-guide-7-0) for more information.
  - [`LightEstimationMode`](xref:UnityEngine.XR.ARSubsystems.LightEstimationMode). Use the `Feature` flags enum instead.
  - [`ShaderKeywords`](xref:UnityEngine.XR.ARSubsystems.ShaderKeywords). Use `XRShaderKeywords` instead.
  - [`XRCameraFrame`](xref:UnityEngine.XR.ARSubsystems.XRCameraFrame) properties `timestampNs`, `averageBrightness`, `averageColorTemperature`, `colorCorrection`, `projectionMatrix`, `displayMatrix`, `averageIntensityInLumens`, `exposureDuration`, `exposureOffset`, `mainLightIntensityLumens`, `mainLightColor`, `mainLightDirection`, `ambientSphericalHarmonics`, `cameraGrain`, and `noiseIntensity`, and their `has` properties `hasTimestamp`, `hasAverageBrightness`, `hasAverageColorTemperature`, `hasColorCorrection`, `hasProjectionMatrix`, `hasDisplayMatrix`, `hasAverageIntensityInLumens`, `hasExposureDuration`, `hasExposureOffset`, `hasMainLightIntensityLumens`, `hasMainLightColor`, `hasMainLightDirection`, `hasAmbientSphericalHarmonics`, `hasCameraGrain`, and `hasNoiseIntensity`. Use the `TryGet` method with the matching name instead, such as `TryGetAverageBrightness`. For `timestampNs` and `hasTimestamp`, use `TryGetTimestamp`.
  - [`XRCameraSubsystem`](xref:UnityEngine.XR.ARSubsystems.XRCameraSubsystem) and [`XROcclusionSubsystem`](xref:UnityEngine.XR.ARSubsystems.XROcclusionSubsystem) methods `GetMaterialKeywords` and `GetShaderKeywords`. Use `GetShaderKeywords2` instead.
  - [`XRTextureDescriptor`](xref:UnityEngine.XR.ARSubsystems.XRTextureDescriptor) property `dimension` and the constructor that takes a `TextureDimension`. Use `textureType` and the constructor that takes an `XRTextureType` instead.
  - [`XRImageTrackingSubsystem.CreateRuntimeLibrary`](xref:UnityEngine.XR.ARSubsystems.XRImageTrackingSubsystem.CreateRuntimeLibrary*). Use `TryCreateRuntimeLibraryAsync` instead.
  - [`PlaneClassification`](xref:UnityEngine.XR.ARSubsystems.PlaneClassification), `PlaneClassificationExtensions`, and the [`XRPlane`](xref:UnityEngine.XR.ARSubsystems.XRPlane) property and constructor that use it. Use `PlaneClassifications` and `XRPlane.classifications` instead.
  - [`XRPlaneSubsystem.CreateOrResizeNativeArrayIfNecessary`](xref:UnityEngine.XR.ARSubsystems.XRPlaneSubsystem.CreateOrResizeNativeArrayIfNecessary*). Use `NativeArrayUtils` from XR Core Utils instead.
  - [`TrackableType`](xref:UnityEngine.XR.ARSubsystems.TrackableType) values `Planes` and `All`. Use `TrackableTypeExtensions.allPlaneTypes` or `TrackableTypeExtensions.IsPlane`, and `AllTypes`, instead.
  - Session availability and install APIs [`SessionAvailability`](xref:UnityEngine.XR.ARSubsystems.SessionAvailability), `SessionAvailabilityExtensions`, `XRSessionSubsystem.GetAvailabilityAsync`, `XRSessionSubsystem.InstallAsync`, and `supportsInstall` on `XRSessionSubsystemDescriptor` and its `Cinfo`. Use `TryStartAsync` with `XRSubsystemStartOptions.InstallSoftwareIfNeeded` instead.
  - [`SessionInstallationStatus`](xref:UnityEngine.XR.ARSubsystems.SessionInstallationStatus). Use the `XRResultStatus` from a platform-specific `TryInstallAsync` method instead.
  - [`XRAnchorSubsystemDescriptor.Cinfo`](xref:UnityEngine.XR.ARSubsystems.XRAnchorSubsystemDescriptor.Cinfo) properties `supportsTrackableAttachments`, `supportsSaveAnchor`, `supportsLoadAnchor`, `supportsEraseAnchor`, and `supportsGetSavedAnchorIds`. Use `supportsTrackableAttachmentsDelegate`, `supportsSaveAnchorDelegate`, `supportsLoadAnchorDelegate`, `supportsEraseAnchorDelegate`, and `supportsGetSavedAnchorIdsDelegate` instead.
  - [`XRPlaneSubsystemDescriptor.Cinfo`](xref:UnityEngine.XR.ARSubsystems.XRPlaneSubsystemDescriptor.Cinfo) properties `supportsBoundaryVertices` and `supportsClassification`. Use `supportsBoundaryVerticesDelegate` and `supportsClassificationDelegate` instead.
  - [`XRRaycastSubsystemDescriptor.Cinfo.supportedTrackableTypes`](xref:UnityEngine.XR.ARSubsystems.XRRaycastSubsystemDescriptor.Cinfo.supportedTrackableTypes). Use `supportedTrackableTypesDelegate` instead.
  - [`XRAnchorSubsystemDescriptor.Create`](xref:UnityEngine.XR.ARSubsystems.XRAnchorSubsystemDescriptor.Create*), `XRImageTrackingSubsystemDescriptor.Create`, `XRPlaneSubsystemDescriptor.Create`, `XRPointCloudSubsystemDescriptor.RegisterDescriptor`, `XRRaycastSubsystemDescriptor.RegisterDescriptor`, and `XRSessionSubsystemDescriptor.RegisterDescriptor`. Use each descriptor's `Register(Cinfo)` method instead.
  - [`XRCameraSubsystemCinfo`](xref:UnityEngine.XR.ARSubsystems.XRCameraSubsystemCinfo), `XREnvironmentProbeSubsystemCinfo`, `FaceSubsystemParams`, `XRHumanBodySubsystemCinfo`, and `XROcclusionSubsystemCinfo` structs, and the methods that take them: `XRCameraSubsystem.Register`, `XREnvironmentProbeSubsystem.Register`, `XRFaceSubsystemDescriptor.Create`, `XRHumanBodySubsystem.Register`, and `XROcclusionSubsystem.Register`. Use each descriptor's nested `Cinfo` struct and `Register(Cinfo)` method instead.
  - `Capabilities` types on [`XRObjectTrackingSubsystemDescriptor`](xref:UnityEngine.XR.ARSubsystems.XRObjectTrackingSubsystemDescriptor) and [`XRParticipantSubsystemDescriptor`](xref:UnityEngine.XR.ARSubsystems.XRParticipantSubsystemDescriptor), their `capabilities` properties, and the `Register` methods that take them. Use each descriptor's `Cinfo` struct and `Register(Cinfo)` method instead.
- Deprecated [`ARRenderingUtils.useLegacyRenderPipeline`](xref:UnityEngine.XR.ARSubsystems.ARRenderingUtils.useLegacyRenderPipeline), which now produces a compile error when referenced. The Built-in Render Pipeline is not supported in Unity 7000.0, and AR Foundation no longer uses this property. To check whether a Scriptable Render Pipeline is active, use [GraphicsSettings.currentRenderPipeline](https://docs.unity3d.com/ScriptReference/Rendering.GraphicsSettings-currentRenderPipeline.html) instead. Refer to the [upgrade guide](xref:arfoundation-upgrade-guide-7-0) for more information.

#### ARFoundation

- Deprecated the [ARCameraBackground](xref:UnityEngine.XR.ARFoundation.ARCameraBackground) members `legacyCameraEvents`, `ConfigureLegacyCommandBuffer`, and `OnCameraRenderingModeChanged`, which now produce compile errors when referenced. AR Foundation no longer calls or invokes them because the Built-in Render Pipeline is not supported in Unity 7000.0. Refer to the [upgrade guide](xref:arfoundation-upgrade-guide-7-0) for more information.
- The following APIs, which were previously deprecated with a warning, now produce compile errors when referenced. Refer to the [upgrade guide](xref:arfoundation-upgrade-guide-7-0) for more information.
  - Per-type trackable manager events `anchorsChanged`, `environmentProbesChanged`, `facesChanged`, `humanBodiesChanged`, `participantsChanged`, `planesChanged`, `pointCloudsChanged`, `trackedImagesChanged`, and `trackedObjectsChanged`, and their event argument types `ARAnchorsChangedEventArgs`, `AREnvironmentProbesChangedEvent`, `ARFacesChangedEventArgs`, `ARHumanBodiesChangedEventArgs`, `ARParticipantsChangedEventArgs`, `ARPlanesChangedEventArgs`, `ARPointCloudChangedEventArgs`, `ARTrackedImagesChangedEventArgs`, and `ARTrackedObjectsChangedEventArgs`. Use `trackablesChanged` and `ARTrackablesChangedEventArgs<TTrackable>` instead.
  - [`ARTrackableManager.OnTrackablesChanged`](xref:UnityEngine.XR.ARFoundation.ARTrackableManager`5.OnTrackablesChanged*) and its override on `ARPointCloudManager`.
  - [`ARMeshManager.meshesChanged`](xref:UnityEngine.XR.ARFoundation.ARMeshManager.meshesChanged). Use `meshInfosChanged` instead.
  - [`ARCameraFrameEventArgs`](xref:UnityEngine.XR.ARFoundation.ARCameraFrameEventArgs) and [`AROcclusionFrameEventArgs`](xref:UnityEngine.XR.ARFoundation.AROcclusionFrameEventArgs) properties `enabledMaterialKeywords`, `disabledMaterialKeywords`, `enabledShaderKeywords`, and `disabledShaderKeywords`. Use `shaderKeywords` instead.
  - [`AROcclusionFrameEventArgs`](xref:UnityEngine.XR.ARFoundation.AROcclusionFrameEventArgs) properties `textures` and `propertyNameIds`. Use `externalTextures` instead.
  - [`AROcclusionManager`](xref:UnityEngine.XR.ARFoundation.AROcclusionManager) properties `environmentDepthTexture` and `environmentDepthConfidenceTexture`. Use `TryGetEnvironmentDepthTexture` and `TryGetEnvironmentDepthConfidenceTexture` instead.
  - [`LightEstimationExtensions`](xref:UnityEngine.XR.ARFoundation.LightEstimationExtensions) methods `ToLightEstimation(LightEstimationMode)` and `ToLightEstimationMode(LightEstimation)`.
  - [`ARPlaneMeshGenerators`](xref:UnityEngine.XR.ARFoundation.ARPlaneMeshGenerators). Use `ARPlaneMeshGenerator` instead.
  - [`ARPlane.classification`](xref:UnityEngine.XR.ARFoundation.ARPlane.classification). Use `classifications` instead.
  - [`ARRaycastHit`](xref:UnityEngine.XR.ARFoundation.ARRaycastHit) constructor without an `ARTrackable` parameter. Use `ARRaycastHit(XRRaycastHit, float, Transform, ARTrackable)` instead.
  - [`ARSessionState`](xref:UnityEngine.XR.ARFoundation.ARSessionState) values `CheckingAvailability`, `NeedsInstall`, and `Installing`. Use `TryStartAsync` with `XRSubsystemStartOptions.InstallSoftwareIfNeeded` instead.
  - [`ARSessionOrigin`](xref:UnityEngine.XR.ARFoundation.ARSessionOrigin). Use `XROrigin` instead.
  - [`ARPoseDriver`](xref:UnityEngine.XR.ARFoundation.ARPoseDriver). Use the Input System `TrackedPoseDriver` component instead.
  - [`ARTrackedImageManager`](xref:UnityEngine.XR.ARFoundation.ARTrackedImageManager) `referenceLibrary` setter and method `CreateRuntimeLibrary`. Use `TrySetReferenceLibraryAsync` or `TrySetReferenceLibrary`, and `TryCreateRuntimeLibraryAsync`, instead.
  - [`MutableRuntimeReferenceImageLibraryExtensions.ScheduleAddImageJob`](xref:UnityEngine.XR.ARFoundation.MutableRuntimeReferenceImageLibraryExtensions.ScheduleAddImageJob*). Use `ScheduleAddImageWithValidationJob` instead.
  - [`ARDebugMenu`](xref:UnityEngine.XR.ARFoundation.ARDebugMenu), `DebugSlider`, and [`ToolButton`](xref:UnityEngine.XR.ARFoundation.ToolButton). For a debug visualizer, import the **Debug Visualizers** sample from the Package Manager window instead. `DebugSlider` and `ToolButton` have no replacement.

#### Simulation

- The following APIs, which were previously deprecated with a warning, now produce compile errors when referenced. Refer to the [upgrade guide](xref:arfoundation-upgrade-guide-7-0) for more information.
  - [`SimulationBuildProcessor`](xref:UnityEditor.XR.Simulation.SimulationBuildProcessor). This class was never used and has no replacement.
  - [`XRSimulationSettings`](xref:UnityEditor.XR.Simulation.XRSimulationSettings)

#### Visual Scripting

- The following APIs, which were previously deprecated with a warning, now produce compile errors when referenced. Refer to the [upgrade guide](xref:arfoundation-upgrade-guide-7-0) for more information.
  - [`AnchorsChangedEventUnit`](xref:UnityEngine.XR.ARFoundation.VisualScripting.AnchorsChangedEventUnit), `EnvironmentProbesChangedEventUnit`, `FacesChangedEventUnit`, `HumanBodiesChangedEventUnit`, `ParticipantsChangedEventUnit`, `PlanesChangedEventUnit`, `PointCloudsChangedEventUnit`, `TrackedImagesChangedEventUnit`, `TrackedObjectsChangedEventUnit`, and their base class `TrackablesChangedEventUnit`.
  - [`AnchorsChangedEventUnitDescriptor`](xref:UnityEditor.XR.ARFoundation.VisualScripting.AnchorsChangedEventUnitDescriptor), `EnvironmentProbesChangedEventUnitDescriptor`, `FacesChangedEventUnitDescriptor`, `HumanBodiesChangedEventUnitDescriptor`, `ParticipantsChangedEventUnitDescriptor`, `PlanesChangedEventUnitDescriptor`, `PointCloudsChangedEventUnitDescriptor`, `TrackedImagesChangedEventUnitDescriptor`, `TrackedObjectsChangedEventUnitDescriptor`, and their base class `TrackablesChangedEventUnitDescriptor`.
  - [`ARAnchorManagerListener`](xref:UnityEngine.XR.ARFoundation.VisualScripting.ARAnchorManagerListener), `AREnvironmentProbeManagerListener`, `ARFaceManagerListener`, `ARHumanBodyManagerListener`, `ARParticipantManagerListener`, `ARPlaneManagerListener`, `ARPointCloudManagerListener`, `ARTrackedImageManagerListener`, `ARTrackedObjectManagerListener`, and their base class `TrackableManagerListener`.
  - [`SessionStateSwitchUnit`](xref:UnityEngine.XR.ARFoundation.VisualScripting.SessionStateSwitchUnit) and [`SessionStateSwitchUnitDescriptor`](xref:UnityEditor.XR.ARFoundation.VisualScripting.SessionStateSwitchUnitDescriptor). Use [`ARSessionStateSwitchUnit`](xref:UnityEngine.XR.ARFoundation.VisualScripting.ARSessionStateSwitchUnit) and [`ARSessionStateSwitchUnitDescriptor`](xref:UnityEditor.XR.ARFoundation.VisualScripting.ARSessionStateSwitchUnitDescriptor) instead.

### Removed

- Removed `XRDepthSubsystem` and `XRDepthSubsystemDescriptor`. Use [`XRPointCloudSubsystem`](xref:UnityEngine.XR.ARSubsystems.XRPointCloudSubsystem) and [`XRPointCloudSubsystemDescriptor`](xref:UnityEngine.XR.ARSubsystems.XRPointCloudSubsystemDescriptor) instead. Refer to the [upgrade guide](xref:arfoundation-upgrade-guide-7-0) for more information.
- Removed `ARBackgroundRendererFeature.Execute`, `ARBackgroundRendererFeature.Configure`, and `ARCommandBufferSupportRendererFeature.Execute`. Use the [Render Graph](https://docs.unity3d.com/Packages/com.unity.render-pipelines.universal@latest?subfolder=/manual/render-graph.html) system instead.
- Removed `SimulationCameraTextureReadbackPass.OnCameraSetup` and `SimulationCameraTextureReadbackPass.Execute`. Use the [Render Graph](https://docs.unity3d.com/Packages/com.unity.render-pipelines.universal@latest?subfolder=/manual/render-graph.html) system instead.
- Removed the `Simulation/Legacy/Room X-Ray`, `Simulation/Legacy/Standard`, and `Hidden/Simulation/Legacy/Synthetic` shaders. These were Built-in Render Pipeline fallbacks for the XR Simulation shaders, and the Built-in Render Pipeline is not supported in Unity 7000.0. The `Simulation/Legacy/Room X-Ray` surface shader also failed to compile in Unity 7000.0, which logged shader errors whenever the package was loaded.
- Removed Built-in Render Pipeline support for [ARCameraBackground](xref:UnityEngine.XR.ARFoundation.ARCameraBackground) background rendering and XR Simulation camera texture readback. The Built-in Render Pipeline is not supported in Unity 7000.0. Use the Universal Render Pipeline with the [ARBackgroundRendererFeature](xref:UnityEngine.XR.ARFoundation.ARBackgroundRendererFeature) instead. Refer to the [upgrade guide](xref:arfoundation-upgrade-guide-7-0) for more information.

### Fixed

- Fixed deprecation warnings about `OnPreRender` and `OnPostRender` being found on `XREnvironmentViewCamera` by subscribing to `RenderPipelineManager.beginCameraRendering` and `RenderPipelineManager.endCameraRendering` instead.
- Fixed `CS0618` compiler warnings about the obsolete `Camera.onPreRender` and `Camera.onPostRender` in `ARCameraManager` in projects without the Universal Render Pipeline (URP). `ARCameraManager` now always subscribes to `RenderPipelineManager.beginCameraRendering` and `RenderPipelineManager.endCameraRendering`.
- Fixed a `CS0618` compiler warning about the obsolete `ImageEffectAllowedInSceneView` attribute on `XREnvironmentViewCamera`. The attribute still copies the XR Simulation environment view camera component to the Scene view camera, so the warning is suppressed until it is replaced.

## [6.7.1] - 2026-10-27

### Fixed

- Fixed the macOS XR Simulation native plug-in (`XRSimulationSubsystem.bundle`) not being code signed, which caused it to fail notarization.

## [6.7.0] - 2026-10-16

### Fixed

- Fixed a compiler error when this package is imported into the Unity 7 alpha, due to the deprecation of `IProcessSceneWithReport`.
- Fixed issues in the Visual Scripting assembly related to the `AutoStaticsCleanupAttribute`, as required by Unity versions 6000.7.0b1 and newer.
- Fixed a deprecation warning in Visual Scripting in `SessionStateSwitchUnit` by disabling the warning.

## [6.7.0-pre.1] - 2026-09-18

### Added

- Added the following APIs to implement OpenXR support for image tracking:
  - [XRImageTrackingSubsystem.TryCreateRuntimeLibraryAsync](xref:UnityEngine.XR.ARSubsystems.XRImageTrackingSubsystem.TryCreateRuntimeLibraryAsync(UnityEngine.XR.ARSubsystems.XRReferenceImageLibrary,System.Threading.CancellationToken)), an asynchronous method for creating runtime reference image libraries. This supports providers whose runtime library creation completes asynchronously.
  - [ARTrackedImageManager.TrySetReferenceLibraryAsync](xref:UnityEngine.XR.ARFoundation.ARTrackedImageManager.TrySetReferenceLibraryAsync(UnityEngine.XR.ARSubsystems.XRReferenceImageLibrary,System.Threading.CancellationToken)) and [TrySetReferenceLibrary](xref:UnityEngine.XR.ARFoundation.ARTrackedImageManager.TrySetReferenceLibrary(UnityEngine.XR.ARSubsystems.RuntimeReferenceImageLibrary)), which create or assign a reference image library on the manager.
  - [XRImageTrackingSubsystemDescriptor.supportsRuntimeLibrary](xref:UnityEngine.XR.ARSubsystems.XRImageTrackingSubsystemDescriptor.supportsRuntimeLibrary) (and the corresponding `Cinfo.supportsRuntimeLibraryDelegate`), which a provider sets to report whether it supports image libraries that can be instantiated at runtime.
- Added the following APIs for authoring reference images and reference image libraries:
  - [XRReferenceImageBuilder](xref:UnityEngine.XR.ARSubsystems.XRReferenceImageBuilder) for constructing [XRReferenceImage](xref:UnityEngine.XR.ARSubsystems.XRReferenceImage) instances in code, which enables you to assemble reference image libraries at runtime.
  - The [MovingImageType](xref:UnityEngine.XR.ARSubsystems.MovingImageType) enum and corresponding `movingImageType` support on [XRReferenceImage](xref:UnityEngine.XR.ARSubsystems.XRReferenceImage), [XRReferenceImageLibrary](xref:UnityEngine.XR.ARSubsystems.XRReferenceImageLibrary), and [XRReferenceImageBuilder](xref:UnityEngine.XR.ARSubsystems.XRReferenceImageBuilder), so you can mark a reference image as static or dynamic.
- Added `XRSubsystemStartOptions.InstallSoftwareIfNeeded`, a start option that requests a subsystem check whether required software is installed on the device and attempts to install it, if needed, before starting.
- Added `TrackableTypeExtensions`, a new static class with an `IsPlane` extension method that tests whether a `TrackableType` value includes any plane sub-type, and an `allPlaneTypes` property that returns the combined mask of all plane sub-types.
- Added `XRResultStatus.StatusCode.LimitReached` as a new error code that AR Foundation methods can return.
- Added `XRPlaneSubsystemDescriptor.supportsPlaneSubsumption`, to allow a platform to indicate whether it will perform plane subsumption.

### Deprecated

- Deprecated and replaced the following APIs, as necessary to implement OpenXR support for image tracking:
  - `XRImageTrackingSubsystem.CreateRuntimeLibrary` with [TryCreateRuntimeLibraryAsync](xref:UnityEngine.XR.ARSubsystems.XRImageTrackingSubsystem.TryCreateRuntimeLibraryAsync(UnityEngine.XR.ARSubsystems.XRReferenceImageLibrary,System.Threading.CancellationToken))
  - `ARTrackedImageManager.referenceLibrary` setter with [TrySetReferenceLibraryAsync](xref:UnityEngine.XR.ARFoundation.ARTrackedImageManager.TrySetReferenceLibraryAsync(UnityEngine.XR.ARSubsystems.XRReferenceImageLibrary,System.Threading.CancellationToken)) or [TrySetReferenceLibrary](xref:UnityEngine.XR.ARFoundation.ARTrackedImageManager.TrySetReferenceLibrary(UnityEngine.XR.ARSubsystems.RuntimeReferenceImageLibrary))
  - `ARTrackedImageManager.CreateRuntimeLibrary` with [TryCreateRuntimeLibraryAsync](xref:UnityEngine.XR.ARFoundation.ARTrackedImageManager.TryCreateRuntimeLibraryAsync(UnityEngine.XR.ARSubsystems.XRReferenceImageLibrary,System.Threading.CancellationToken))
- Deprecated the following APIs. Pass [XRSubsystemStartOptions.InstallSoftwareIfNeeded](xref:UnityEngine.XR.ARSubsystems.XRSubsystemStartOptions.InstallSoftwareIfNeeded) to [TryStartAsync](xref:UnityEngine.XR.ARSubsystems.XRSubsystem`3.TryStartAsync*) instead:
  - `ARSession.CheckAvailability` and `ARSession.Install`
  - `ARSessionState.CheckingAvailability`, `ARSessionState.NeedsInstall`, and `ARSessionState.Installing`
  - `XRSessionSubsystem.GetAvailabilityAsync`, `XRSessionSubsystem.InstallAsync`, and corresponding `XRSessionSubsystem.Provider` methods
  - `XRSessionSubsystemDescriptor.supportsInstall` and `Cinfo.supportsInstall`
- Deprecated the following APIs. Use [XRResultStatus](xref:UnityEngine.XR.ARSubsystems.XRResultStatus) instead:
  - `SessionAvailability` enum and `SessionAvailabilityExtensions` class
  - `SessionInstallationStatus` enum
- Deprecated `TrackableType.Planes` and replaced with `TrackableTypeExtensions.IsPlane` and `TrackableTypeExtensions.allPlaneTypes`.

### Fixed

- Fixed a `NullReferenceException` that occurred if you opened the Editor with both AR Foundation 6.6.0 or newer and XR Plug-in Management 4.7.0 or newer installed.
- Fixed the `GizmoSolidColor` shader so that it compiles with DXC, as required by DirectX 12.
- Fixed `ARCameraBackground` so that its static initialization no longer throws on CoreCLR.
- Fixed AR Foundation types that unintentionally rendered Gizmos to the Scene view to no longer render Gizmos.
- Fixed issues related to the `AutoStaticsCleanupAttribute`, as required by Unity versions 6000.7.0b1 and newer.
- Fixed `ARDebugMenu` so that it gracefully stops setup when no `ARSession` or `XROrigin` is found in the scene. ([UUM-144301](https://issuetracker.unity.com/issues/6627/ar-debug-menu-throws-failed-to-find-arsession-and-nullreferenceexception-errors-when-entering-play-mode))
- Fixed [ARPlaneMeshVisualizer](xref:UnityEngine.XR.ARFoundation.ARPlaneMeshVisualizer) documentation to describe the correct visibility condition for the mesh and line renderers of a subsumed plane.

## [6.6.0] - 2026-07-09

### Changed

- Changed the pre-release API `XRSubsystem.TryStartAsync` to make the `CancellationToken` input parameter required instead of optional.

## [6.6.0-pre.2] - 2026-06-04

### Added

- Added `XRAnchorSubsystemDescriptor.Cinfo.supportsTrackableAttachmentsDelegate`, a `Func<bool>` delegate that allows providers to evaluate trackable attachment support dynamically at runtime.

### Deprecated

- Deprecated `XRAnchorSubsystemDescriptor.Cinfo.supportsTrackableAttachments`. Use `supportsTrackableAttachmentsDelegate` instead.

### Fixed

- Fixed `AREnvironmentProbe` so that the underlying `ReflectionProbe` stays disabled until a valid environment cubemap is delivered. ([UUM-135468](https://issuetracker.unity3d.com/issues/ar-environment-probe-reflections-are-rendered-black-when-built-to-device))

## [6.6.0-pre.1] - 2026-05-20

### Added

- Added a new [XRSubsystem](xref:UnityEngine.XR.ARSubsystems.XRSubsystem`3) base class that enables providers to incorporate permissions and asynchronous resource creation into their `Start` implementation.
- Added a `ToString` override for `ARMarker`.
- Added support for Apple visionOS to the Build AssetBundles window (**Assets** > **AR Foundation** > **Build AssetBundles**).
- Added [XRCameraSubsystem.requiresPremultipliedBackgroundColor](xref:UnityEngine.XR.ARSubsystems.XRCameraSubsystem.requiresPremultipliedBackgroundColor) to support runtimes that require premultiplying the background color with the background color alpha.
- Added `XRRaycastSubsystemDescriptor.Cinfo.supportedTrackableTypesDelegate`, which allows a raycast provider to determine at runtime which trackable types it supports.

### Changed

- Changed `SubsystemLifecycleManager.Start` logic to be compatible with the new `XRSubsystem` base class.
- Reverted a previous change to `SubsystemLifecycleManager.OnEnable`, which allowed the manager component to poll for subsystems that weren't synchronously available. With the addition of `XRSubsystem`, all providers are now expected to create subsystems synchronously during `XRLoader.Initialize`.
- Changed the minimum dependency version of XR Core Utils from 2.6.0-pre.2 to 2.6.0.
- Changed diagnostic gates that previously used the deprecated `DEVELOPMENT_BUILD` script define to use `UNITY_ENABLE_CHECKS` on Unity 6.6 or newer (where the new Managed Code Variant Player Setting controls diagnostic compilation), with a runtime `Debug.isDebugBuild` fallback on older Unity versions. There is no public API change; on Unity 6.6+ the trackable-change validators and AR Foundation diagnostic warnings now compile in for Player builds with the Debug or Checked Managed Code Variant.

### Deprecated

- Deprecated `XRPlaneSubsystem.CreateOrResizeNativeArrayIfNecessary<T>` and `XRPlaneSubsystem.Provider.CreateOrResizeNativeArrayIfNecessary<T>`. Use [NativeArrayUtils](xref:Unity.XR.CoreUtils.NativeArrayUtils) instead.
- Deprecated `XRRaycastSubsystemDescriptor.Cinfo.supportedTrackableTypes`. Use `XRRaycastSubsystemDescriptor.Cinfo.supportedTrackableTypesDelegate` instead.

### Removed

- Removed unnecessary color attachment in "Copy Simulation Camera" pass.

### Fixed

- Fixed `ARCameraManager` so that the camera's background color is pre-multiplied by its alpha before clearing the framebuffer on platforms that require premultiplied alpha compositing. This prevents non-black background colors from tinting the passthrough image when alpha is zero.
- Fixed `ARTrackableManager` so that it only destroys trackables upon removal if `ARTrackable.destroyOnRemoval` is true.
- Fixed `ARTrackableManager` so that `ARAnchor.pending` is set to false when the anchor is added. ([UUM-136565](https://issuetracker.unity3d.com/issues/aranchor-dot-pending-never-resolves-when-adding-an-anchor-via-tryaddanchorasync-in-editor-play-mode-with-xr-simulation))
- Fixed a bug where a duplicate `ARAnchor` GameObject is no longer created for anchors that were added by the user creating the component at runtime.
- Fixed `SimulatedTrackedImage` so that modifying a duplicated component's image reference doesn't visually change the original component's image. ([UUM-135143](https://issuetracker.unity3d.com/issues/ar-foundation-simulated-tracked-image-component-image-property-does-not-get-updated-in-prefab-mode-after-duplication))
- Fixed XR Simulation internal logic so that the Editor no longer unexpectedly quits when unloading and reloading an AR scene without deinitializing the XR Loader. ([UUM-137252](https://issuetracker.unity3d.com/issues/crash-on-asyncgpureadbackbuffer-validatetexture-when-re-entering-the-ar-scene)).
- Fixed the custom Editor for XR Simulation shaders so that changes to color values are applied correctly in Unity 6.3 or newer.
- Fixed RenderGraph releasing depth texture from `SimulationCameraTextureReadbackPass` before the pass is finished, resolving occlusion issues and z-fighting in XR Simulation Environments.
- Fixed usages of APIs in Unity 6.4 that have been deprecated in that Editor version.
- Fixed missing RenderGraph depth texture read access in `ARBackgroundRendererFeature`.
- Fixed inconsistent Render Pass names, including mismatch between Frame Debugger and Render Graph Viewer.
- Fixed `ARSession` so that camera torch mode is available on supported iOS devices the first time that this component is started.
- Fixed the `SimulationURPLit` shader so that it no longer reports a missing shader keyword when analyzed via Project Auditor.

## [6.5.0] - 2026-03-26

No changes

## [6.5.0-pre.3] - 2026-03-16

### Added

- Added `BoundedPlaneBuilder.FromBoundedPlane`, which enables you to initialize all fields of a `BoundedPlaneBuilder` from a given plane.

### Changed

- Changed [ARPlaneManager](xref:arfoundation-plane-arplanemanager) to always register itself as a [fallback raycaster](xref:arfoundation-raycasts-raycastmanager#fallback-ray-casts) even if its subsystem isn't available on the frame that the component is enabled. This change allows raycasts to succeed if a subsystem is created later.

### Deprecated

- Deprecated `SimulationBuildProcessor`. This class had no effect.

### Fixed

- Fixed a possible `MissingReferenceException` in an internal script when opening a scene if another scene was previously unloaded within the same frame.
- Fixed build processing logic so that your app no longer logs `The referenced script on this Behaviour (Game Object '<null>') is missing!` when it launches.
- Fixed `AROcclusionManager` so that it no longer throws a `NullReferenceException` after disabling itself if your target device doesn't support occlusion.
- Fixed `ARPlaneMeshGenerator` so that degenerate vertex boundary geometry will not cause the application to stop responding.
- Fixed `ARRaycastManager` so that raycast hits are calculated correctly if you previously moved the XR Origin. ([UUM-138221](https://issuetracker.unity3d.com/issues/using-movecameratoworldlocation-will-make-offset-planes-from-the-ar-plane-manager))

## [6.5.0-pre.2] - 2026-02-04

### Changed

- macOS binaries are now code signed.

## [6.5.0-pre.1] - 2026-01-26

### Added

- Added `BoundedPlaneBuilder.WithPose` overload that takes an OpenXR `XrPosef` if your app uses OpenXR Plug-in 1.16.0 or newer.
- Added `XRAnchorBuilder.FromAnchor`, which enables you to initialize all fields of an `XRAnchorBuilder` from a given anchor.
- Added `XRResultStatus.StatusCode.NotFound` and `XRResultStatus.StatusCode.NotTracking` as a new possible error codes for AR Foundation operations.
- Added an implicit operator to convert from `XrUuid` to `SerializableGuid` if your project uses OpenXR Plug-in 1.16.0 or newer.
- Added an `IEquatable<XrUuid>` implementation to `SerializableGuid` if your project uses OpenXR Plug-in 1.16.0 or newer.
- Added `XRResultStatus.HasNativeStatusCode` as a convenience method to determine whether a native status code is present.

### Deprecated

- Deprecated and replaced the following properties of [XRPlaneSubsystemDescriptor.Cinfo](xref:UnityEngine.XR.ARSubsystems.XRPlaneSubsystemDescriptor.Cinfo) to allow providers to determine at runtime whether AR Foundation plane APIs are supported:
  - `supportsBoundaryVertices` to `supportsBoundaryVerticesDelegate`
  - `supportsClassification` to `supportsClassificationDelegate`

### Fixed

- Fixed `InvalidOperationException`s which occurred in XR Simulation sessions when images were added to the reference image library during the active session.
- Fixed the editor for `XRReferenceObjectLibrary` so that the remove button renders correctly in all Unity versions. ([ARFB-673](https://issuetracker.unity3d.com/issues/remove-reference-object-button-is-unclear-for-xr-reference-object-library-in-inspector-window))
- Fixed usages of the implicit operator to convert a GameObject's Entity ID to `int`, as this operator is deprecated in Unity 6.5.
- Fixed `XRAnchorSubsystemDescriptor.Cinfo` so that it still considers deprecated field values when computing equality or its hash code.
- Fixed `ARAnchorManager` so that if its subsystem fails to create an anchor, it doesn't try to create an `ARAnchor` object with invalid data.
- Fixed `ARDebugMenu` so that it matches the state of the slider buttons and visualizers for plane and anchors when enabled.

## [6.4.0] - 2025-12-03

### Added

- Added `XRMarkerSubsystemDescriptor.Cinfo` properties for `id`, `providerType`, and `subsystemTypeOverride` that are needed during subsystem registration.
- Added [XRBoundingBoxBuilder](xref:UnityEngine.XR.ARSubsystems.XRBoundingBoxBuilder), [BoundedPlaneBuilder](xref:UnityEngine.XR.ARSubsystems.BoundedPlaneBuilder), and [XRMarkerBuilder](xref:UnityEngine.XR.ARSubsystems.XRMarkerBuilder) which provide fluent APIs for constructing `XRBoundingBox`, `BoundedPlane`, and `XRMarker` instances, respectively.
- Added `XRMarkerBuilder.WithPose` overload that takes an OpenXR `XrPosef` representing the session space pose and converts it to a Unity world space pose to build the marker with.
- Added `XRMarkerBuilder.FromMarker` to create a copy of an existing `XRMarker`.
- Added `InnerWallFace` semantic label to [PlaneClassifications](xref:UnityEngine.XR.ARSubsystems.PlaneClassifications).
- Added support for the `IEquatable<XRResultStatus>` and `IEquatable<Result<T>>` interfaces to [Result\<T\>](xref:UnityEngine.XR.ARSubsystems.Result`1).
- Added a `ToString` override to [XRResultStatus](xref:UnityEngine.XR.ARSubsystems.XRResultStatus).
- Added a `ToString` override to [Result\<T\>](xref:UnityEngine.XR.ARSubsystems.Result`1).
- Added an implicit conversion operator from [SerializableGuid](xref:UnityEngine.XR.ARSubsystems.SerializableGuid) to [XrUuid](https://docs.unity3d.com/Packages/com.unity.xr.openxr@1.16/api/UnityEngine.XR.OpenXR.NativeTypes.XrUuid.html) if your project contains OpenXR Plug-in 1.16.0 or newer.

### Changed

- Changed pre-release property types `ARMarker.markerId` and `XRMarker.markerId` from `int` to `uint`.
- Changed the type of [XRBoundingBox](xref:UnityEngine.XR.ARSubsystems.XRBoundingBox) from `struct` to `readonly struct`.
- Changed the pre-release methods `XRMarkerSubsystem.TryGetStringData` and `XRMarkerSubsystem.TryGetBytesData` to now take the marker's `TrackableId` as a new argument when querying for a marker's encoded data.
- Changed `SubsystemLifecycleManager.OnEnable` to poll for a number of seconds until a subsytem is created before it disables itself, allowing subsystems to be created asynchronously and still connect with their managers.

### Deprecated

- Deprecated and replaced the following properties of [XRAnchorSubsystemDescriptor.Cinfo](xref:UnityEngine.XR.ARSubsystems.XRAnchorSubsystemDescriptor.Cinfo) to allow providers to determine at runtime whether AR Foundation persistent anchor APIs are supported::
  - `supportsSaveAnchor` to `supportsSaveAnchorDelegate`
  - `supportsLoadAnchor` to `supportsLoadAnchorDelegate`
  - `supportsEraseAnchor` to `supportsEraseAnchorDelegate`
  - `supportsGetSavedAnchorIds` to `supportsGetSavedAnchorIdsDelegate`

### Fixed

- Fixed an issue with the XR Simulation provider where creating new sessions through loading new scenes would throw exceptions and fail to start those new sessions.
- Fixed an issue where disabling the AROcclusionManager could cause some objects to become incorrectly occluded for ARCore and ARKit apps.
- Fixed [ARRaycastManager](xref:UnityEngine.XR.ARFoundation.ARRaycastManager) so that fallback raycasts can still be invoked if the AR Raycast Manager component is created at runtime.
- Fixed internal code so that if trackables of different types share the same `TrackableId`, their GameObjects are spawned correctly with no exceptions logged to the console. ([ARFB-665](https://issuetracker.unity3d.com/product/unity/issues/guid/ARFB-665)).
- Fixed `LoaderUtility` so that it correctly initializes or deinitializes the OpenXR Loader when you call `Initialize` or `Deinitialize`, respectfully.
- Fixed the following methods of [XRBoundingBox](xref:UnityEngine.XR.ARSubsystems.XRBoundingBox):
  - `ToString` now lists the struct members in the order they appear in the stuct
  - `Equals` now correctly considers a bounding box's `parentId` when comparing for equality
  - `GetHashCode` now correctly considers a bounding box's `parentId` when generating a hash code.
- Fixed pre-release `XRMarker` API documentation to indicate that its pose is in Unity world space and not in OpenXR session space.
- Fixed `ARTrackableManager` so that it calls `OnAfterSetSessionRelativeData` for added trackables.
- Fixed `SimulatedTrackedImage` and `SimulatedBoundingBox` so that they no longer use APIs which are deprecated in Unity 6.4 or newer.

## [6.4.0-pre.1] - 2025-10-07

### Added

- Added a new virtual [Raycast](xref:UnityEngine.XR.ARSubsystems.XRRaycastSubsystem.Provider.Raycast(UnityEngine.XR.ARSubsystems.XRRaycastHit,UnityEngine.Ray,UnityEngine.XR.ARSubsystems.TrackableType,Unity.Collections.Allocator,System.Single)) function to XRRaycastSubsystem that takes a float maxDistance argument, that will only return ray cast hits within that distance.
- Added the [XRMarkerSubsystem](xref:UnityEngine.XR.ARSubsystems.XRMarkerSubsystem) APIs that providers can implement to support tracking QR codes and other marker types. Manual documentation to follow in a subsequent pre-release version of this package.
- Added [ARMarkerManager](xref:UnityEngine.XR.ARFoundation.ARMarkerManager) that uses the `XRMarkerSubsystem` to bring marker data into Unity via [ARMarkerManager](xref:UnityEngine.XR.ARFoundation.ARMarkerManager) and [ARMarker](xref:UnityEngine.XR.ARFoundation.ARMarker). Refer to [marker documentation](xref:arfoundation-markers-armarker) to learn more.
- Added [TryGetSubmeshClassifications](xref:UnityEngine.XR.ARFoundation.ARMeshManager.TryGetSubmeshClassifications) to access mesh component semantic classifications on supported platforms, using the new [XRMeshSubsystem](xref:UnityEngine.XR.XRMeshSubsystem) with submesh classification pipeline.

### Deprecated

- [ARMeshManager.meshesChanged](xref:UnityEngine.XR.ARFoundation.ARMeshManager.meshesChanged) is deprecated; use [meshInfosChanged](xref:UnityEngine.XR.ARFoundation.ARMeshManager.meshInfosChanged) instead, which contains the same information plus additional information (e.g. TrackableId)

- In Unity 6000.4 and newer Editor versions, all methods that depend on URP Compatibility Mode have been changed from `Obsolete(false)` to `Obsolete(true)`. URP Compatibility Mode is removed in Unity 6000.4, so these APIs are no longer supported in Unity 6000.4 or newer. The following methods are affected:
  - `ARBackgroundRendererFeature.Execute`
  - `ARBackgroundRendererFeature.Configure`
  - `ARCommandBufferSupportRendererFeature.Execute`

## [6.3.0] - 2025-09-29

### Added

- Added a static property `XRResultStatus.unqualifiedSuccess`.

### Fixed

- Fixed the XR Environment view so that it no longer sets the title of the Scene view to null if you launch the Editor with the XR Environment overlay open. ([ARFB-592](https://issuetracker.unity3d.com/issues/installing-ar-foundation-package-corrupts-scene-view-tab-text))
- Fixed the XR Environment overlay so that it no longer causes "Unable to load the Icon" errors in the Console when AR Foundation is first installed to a project. ([ARFB-593](https://issuetracker.unity3d.com/issues/unable-to-load-the-icon-errors-are-thrown-in-the-console-after-installing-ar-foundation-package))

## [6.3.0-pre.2] - 2025-09-23

### Added

- Added a constructor to `Result<T>` that enables more convenient construction of successful results.
- Added a `parentId` property to `ARTrackable` with a public getter.
- Added conversion operators between `XRResultStatus` and the new `OpenXRResultStatus` type introduced in OpenXR Plug-in 1.16.0-pre.1.
- Added a new enum member `XRResultStatus.StatusCode.Unsupported`.
- Added a constructor to `XRAnchor` that allows you to initialize all the struct fields.
- Added [XRAnchorBuilder](xref:UnityEngine.XR.ARSubsystems.XRAnchorBuilder), which provides a fluent API for constructing `XRAnchor` instances.
- Added a constructor to `TrackableChanges<T>` that allows you construct an instance given `IEnumerable<T>` input collections.

### Changed

- Changed how trackable GameObjects are spawned to support parent-child hierarchies of any depth, allowing trackable GameObjects to have other trackable GameObjects as their parent.

### Fixed

- Fixed an internal utility that could incorrectly cache references to destroyed subsystems, which in turn could cause bugs if you deinitialized and re-initialized the `SimulationLoader`.
- Fixed child trackable GameObjects so that their position is not adjusted when their parent is changed.
- Fixed `XRAnchor.Equals` so that it considers the anchor's `parentId` when comparing for equality.

## [6.3.0-pre.1] - 2025-08-01

### Added

- Added new values to the [BoundingBoxClassifications](xref:UnityEngine.XR.ARSubsystems.BoundingBoxClassifications) enum: `Keyboard`, `Mouse`, and `Laptop`.
- Added constructors and `defaultValue` properties to `XRSaveAnchorResult`, `XRLoadAnchorResult`, and `XREraseAnchorResult` structs.
- Added [ARFaceManager.TryGetBlendShapes](xref:UnityEngine.XR.ARFoundation.ARFaceManager.TryGetBlendShapes*), which provides information about the facial expression of a tracked face.
  - Added the struct `XRFaceBlendShape`, which provides information about the degree of articulation of a specific facial feature.

### Changed

- Changed [ARRaycastManager](xref:arfoundation-raycasts-raycastmanager) to always support physics-based ray casts as a fallback implementation, even if the provider doesn't implement the `XRRaycastSubsystem`. For more information, refer to [Fallback ray casts](xref:arfoundation-raycasts-raycastmanager#fallback-ray-casts).

### Deprecated

- Deprecated everything associated with URP Compatibility Mode, as URP Compatibility Mode is now hidden by default in Unity 6.3. Refer to [Render Graph Updates in Unity 6.3](https://discussions.unity.com/t/render-graph-updates-in-unity-6-3/1668122) (Unity Discussions) for more information. The following methods are deprecated:
  * `ARBackgroundRendererFeature.Execute`
  * `ARBackgroundRendererFeature.Configure`
  * `ARCommandBufferSupportRendererFeature.Execute`

### Fixed

- Fixed a typo in `Feature.ToStringList`.

## [6.2.0] - 2025-06-23

### Fixed

- Fixed texture management so that if you disable the AR Occlusion Manager component while your app is running on a Meta Quest device, this no longer causes your app to unexpectedly quit when you later deinitialize the XR Loader. This bug fix requires that you upgrade your OpenXR Plug-in version to 1.15.0-pre.1 or newer.
- Fixed the XR Simulation native plugins so that they no longer throw `DllNotFoundException` on Windows ARM64 systems.

## [6.2.0-pre.4] - 2025-05-05

### Added

- Added `parentId` field to all trackable struct types: `XRAnchor`, `XRBoundingBox`, `XREnvironmentProbe`, `XRFace`, `XRHumanBody`, `XRTrackedImage`, `XRTrackedObject`, `XRParticipant`, `BoundedPlane`, `XRPointCloud`, and `XRRaycast`. Providers can use this field to indicate scene hierarchy information.
- Changed the Transform hierarchy of trackable GameObjects spawned by AR Foundation manager components to reflect the scene hierarchy reported by the provider.

## [6.2.0-pre.3] - 2025-04-30

No changes

## [6.2.0-pre.2] - 2025-04-22

### Added

- Added constructors and `defaultValue` properties to `XRSaveAnchorResult`, `XRLoadAnchorResult`, and `XREraseAnchorResult` structs.

### Changed

- Changed default **Occlusion Sources** value on the AR Shader Occlusion component from `None` to `EnvironmentDepth`.

## [6.2.0-pre.1] - 2025-04-12

### Added

- Added support for depth preprocessing, when depth data is provided in a linear format.
- Added occlusion sources flags mask and hands mesh source of occlusion.
- Added `SerializableGuid.AsByteNativeArray` to convert a `SerializableGuid` to a `NativeArray<byte>`.

### Changed

- Changed the occlusion to be based on the mask of the occlusion sources.

### Fixed

- Fixed the `Cinfo.Equals` method in `XRAnchorSubsystemDescriptor` so that it correctly checks all values of the struct for equality.
- Fixed the `Cinfo.GetHashCode` method in `XRAnchorSubsystemDescriptor` so that it correctly includes all values of the struct in the hash calculation.
- Fixed `SoftOcclusionPreprocessing.shader` so that it no longer logs a warning when included in an Android build.
- Fixed `SimulationImageTrackingSubsystem` behavior to not throw an exception when stopping and restarting the subsystem through the enabling and disabling of the `ARTrackedImageManager` ([ARFB-554](https://issuetracker.unity3d.com/product/unity/issues/guid/ARFB-554)).

## [6.1.0] - 2025-02-19

### Added

- Added `ValidationFailure` as an option to [XRResultStatus.StatusCode](xref:UnityEngine.XR.ARSubsystems.XRResultStatus.StatusCode).
- Added support for soft occlusion. Refer to the [AR Foundation Samples](https://github.com/Unity-Technologies/arfoundation-samples/tree/main) GitHub repository for example usage in the `MetaOcclusion` scene.
  - Added a soft occlusion preprocessing shader at `Assets/Shaders/SoftOcclusionPreprocessing.shader`.
  - Added [ARShaderOcclusion.softOcclusionShaderKeyword](xref:UnityEngine.XR.ARFoundation.ARShaderOcclusion.softOcclusionShaderKeyword), [ARShaderOcclusion.ndcLinearConversionParametersPropertyId](xref:UnityEngine.XR.ARFoundation.ARShaderOcclusion.ndcLinearConversionParametersPropertyId), and [AROcclusionShaderMode.SoftOcclusion](xref:UnityEngine.XR.ARFoundation.AROcclusionShaderMode.SoftOcclusion).

### Changed

- Changed the behavior of `XRAnchorSubsystem` so that if you call `GetChanges` while the subsystem is stopped, it will no longer throw an `InvalidOperationException`. It is valid to call `GetChanges` while the subsystem is stopped to retrieve information about anchors that were in the middle of an asynchronous operation at the moment when the subsystem was stopped.
- Changed the following subsytems so that they validate correct life cycle behavior of trackables when your app is built as a Development Build or run in the Editor: `XREnvironmentProbeSubsystem`, `XRHumanBodySubsystem`, `XRPointCloudSubsystem`, `XRRaycastSubsystem`. All other tracking subsystems already perform validation in this way, so this change makes them all consistent.

### Removed

- Removed the pre-release API `ARShaderOcclusion.environmentDepthNearFarPlanePropertyId` and replaced it with `ARShaderOcclusion.ndcLinearConversionParametersPropertyId`.

### Fixed

- Fixed `XRFaceSubsystem` so that it no longer creates duplicate profiler markers for its `GetChanges` implementation.
- Fixed the AR Environment Probe Manager component so that it can no longer throw an `InvalidOperationException` when you unload a scene containing one or more environment probes. ([ARFB-521](https://issuetracker.unity3d.com/product/unity/issues/guid/ARFB-521))
- Fixed the `ARAnchor` component so that if it fails to add itself as an anchor with the anchor subsystem, the component disables itself instead of deactivating its GameObject.

## [6.1.0-pre.5] - 2025-01-27

### Fixed

- Fixed the `SimulationEnvironmentProbeSubsystem` so that [automatic placement](xref:arfoundation-environment-probes#automatic-placement) of environment probes can be enabled or disabled, as is possible on other AR platforms.
- Fixed the AR Environment Probe Manager component so that it can no longer throw an `ArgumentNullException` when you unload a scene containing one or more environment probes.

## [6.1.0-pre.4] - 2024-12-26

### Added

- Added camera torch mode support to XR Simulation.
- Added APIs for batch save, load, and erase of persistent anchors. Refer to [Persistent anchors](xref:arfoundation-anchors-persistent) for more information.
- Added [XROcclusionSubsystem.TryGetSwapchainTextureDescriptors](xref:UnityEngine.XR.ARSubsystems.XROcclusionSubsystem.TryGetSwapchainTextureDescriptors*), which allows AR Foundation to make optimizations for occlusion providers that store textures in fixed-length swapchains.
- Added overrides for `object.ToString` to the following types for an improved debugging experience:
  - [ARExternalTexture](xref:UnityEngine.XR.ARFoundation.ARExternalTexture)
  - [XRFov](xref:UnityEngine.XR.ARSubsystems.XRFov)
  - [XRNearFarPlanes](xref:UnityEngine.XR.ARSubsystems.XRNearFarPlanes)
- Added a constructor to [XRTextureDescriptor](xref:UnityEngine.XR.ARSubsystems.XRTextureDescriptor) that allows you to create an instance with only the property name ID field set.
- Added a new struct [XRShaderKeywords](xref:UnityEngine.XR.ARSubsystems.XRShaderKeywords) to replace the `ShaderKeywords` struct. `ShaderKeywords` was introduced to make shader keywords read-only, but its collection enumerators perform boxing operations. `XRShaderKeywords` does not allocate memory on the heap when enumerated.
  - Added support for the `XRShaderKeywords` struct to the XR Simulation camera and occlusion providers.
- Added a new value to [XRResultStatus](xref:UnityEngine.XR.ARSubsystems.XRResultStatus): `ProviderNotStarted`.
- Added a new enum [AROcclusionShaderMode](xref:UnityEngine.XR.ARFoundation.AROcclusionShaderMode) and property [ARShaderOcclusion.occlusionShaderMode](xref:UnityEngine.XR.ARFoundation.ARShaderOcclusion.occlusionShaderMode) to enable or disable hard occlusion.
- Added the following properties to the AR Shader Occlusion component:
  - `hardOcclusionShaderKeyword`
  - `environmentDepthProjectionMatricesPropertyId`
  - `environmentDepthNearFarPlanesPropertyId`
- Added two new values to the [XRTextureType](xref:UnityEngine.XR.ARSubsystems.XRTextureType) enum: `ColorRenderTextureRef` and `DepthRenderTextureRef`, and updated the `IsRenderTexture` extension method to include these types.

### Changed

- Changed the [AR Occlusion Manager component](xref:arfoundation-occlusion-manager) to add `[RequireComponent(typeof(Camera))]`. Previously, it was logically required that this component was on the same GameObject as your XR Origin's Camera, but this wasn't as clearly enforced.
- Changed the timing of `AROcclusionManager.frameReceived` so that this event is now invoked during `Application.onBeforeRender` instead of `MonoBehaviour.Update`. This change is required for compatibility with head-mounted-display (HMD) providers, and may result in improved precision of occlusion frames.
- Changed the [AR Shader Occlusion component](xref:arfoundation-shader-occlusion) to construct view-projection matrices using poses reported by `AROcclusionFrameEventArgs` instead of getting the XR camera's `WorldToCameraMatrix`.
- Changed the default implementation of the pre-release API `XROcclusionSubsystem.TryGetFrame` to return `true`. As an additive API in AR Foundation 6.1, this method must succeed for providers that don't override it.
- Renamed the pre-release type `ARGpuTexture` to `ARExternalTexture`, and added support for the `IEquatable<ARExternalTexture>` interface.
- Changed the XR Simulation Environments version imported by the XR Environment Overlay from 2.0.1 to 2.1.1
- Changed the dependency version of XR Core Utilities from 2.4.0 to 2.5.1.

### Deprecated

- Deprecated and replaced the following APIs:
  - `ShaderKeywords` to `XRShaderKeywords`
  - `XRCameraSubsystem.GetShaderKeywords` to `XRCameraSubsystem.GetShaderKeywords2`
  - `XRCameraSubsystem.Provider.GetShaderKeywords` to `XRCameraSubsystem.Provider.GetShaderKeywords2`
  - `XROcclusionSubsystem.GetShaderKeywords` to `XROcclusionSubsystem.GetShaderKeywords2`
  - `XROcclusionSubsystem.Provider.GetShaderKeywords` to `XROcclusinSubsystem.Provider.GetShaderKeywords2`
  - `ARCameraFrameEventArgs.disabledShaderKeywords` to `ARCameraFrameEventArgs.shaderKeywords`
  - `ARCameraFrameEventArgs.enabledShaderKeywords` to `ARCameraFrameEventArgs.shaderKeywords`
  - `AROcclusionFrameEventArgs.disabledShaderKeywords` to `AROcclusionFrameEventArgs.shaderKeywords`
  - `AROcclusionFrameEventArgs.enabledShaderKeywords` to `AROcclusionFrameEventArgs.shaderKeywords`

### Removed

- Removed the pre-release APIs `AROcclusionFrameEventArgs.depthViewProjectionMatricesPropertyId` and `XROcclusionSubsystem.depthViewProjectionMatricesId`. The AR Shader Occlusion component now owns this property ID and does not allow providers to override it.

### Fixed

- Fixed the AR Occlusion Manager component so that it correctly allows the `textureType` property of occlusion textures to be `XRTextureType.None` without making debug assertions. This is the expected texture type for the initial frames before occlusion data is available on some providers.
- Fixed the AR Occlusion Manager component so that it does not invoke the `frameReceived` event if it has not yet created texture resources necessary to use the occlusion data for the frame.
- Fixed the AR Occlusion Manager component so that it does not invoke a `frameReceived` event with default data in its `OnDisable` implementation.
- Fixed the AR Occlusion Manager component so that it can re-use RenderTextures for providers that use fixed-length swapchains instead of attempting to create new RenderTextures every frame.
- Fixed the AR Shader Occlusion component so that it correctly calculates view-projection matrices when the far clip plane is at an infinite distance.

## [6.1.0-pre.3] - 2024-11-14

### Added

- Added `StatusCode.ProviderUninitialized` as an error code to represent an uninitialized state. Methods that return [XRResultStatus](xref:UnityEngine.XR.ARSubsystems.XRResultStatus) can use this more specific error code instead of `StatusCode.UnknownError` when the provider is uninitialized.
- Added [SupportedUtils](xref:UnityEngine.XR.ARSubsystems.SupportedUtils) for easier conversion between the types `Supported` and `bool`.
- Added an API that allows you to turn on the device's camera torch (flash). Refer to [Camera torch mode (flash)](xref:arfoundation-camera-torch-mode) for more information
- Added support for stereo occlusion, enabling HMD providers to implement the XR occlusion subsystem:
  - Added [XRTextureType](xref:UnityEngine.XR.ARSubsystems.XRTextureType) enum with extension methods to convert from [TextureDimension](xref:UnityEngine.Rendering.TextureDimension).
  - Added [XRTextureDescriptor.textureType](xref:UnityEngine.XR.ARSubsystems.XRTextureDescriptor.textureType) property to get a texture descriptor's type.
  - Added the following structs to represent data used for occlusion: [XRFov](xref:UnityEngine.XR.ARSubsystems.XRFov), [XRNearFarPlanes](xref:UnityEngine.XR.ARSubsystems.XRNearFarPlanes), [XROcclusionFrame](xref:UnityEngine.XR.ARSubsystems.XROcclusionFrame), and `ARGpuTexture`.
  - Added the following members to [XROcclusionSubsystem](xref:UnityEngine.XR.ARSubsystems.XROcclusionSubsystem): `depthViewProjectionMatricesPropertyId` and `TryGetFrame(Allocator, out XROcclusionFrame)`.
  - Added more data to [AROcclusionFrameEventArgs](xref:UnityEngine.XR.ARFoundation.AROcclusionFrameEventArgs).
  - Added the [ARShaderOcclusion](xref:arfoundation-shader-occlusion) component to write depth textures to global shader memory.

### Changed

- Changed the type of `XRResultStatus` from `struct` to `readonly struct`.
- Changed the Simulation Environment to be visibile in the scene hierarchy.
- Updated the [Anchors platform support](xref:arfoundation-anchors-platform-support) documentation to reflect that the Google ARCore XR Plug-in now supports persistent anchor APIs.

### Deprecated

- Deprecated and replaced the following APIs:
  - `XRTextureDescriptor.dimension` to `XRTextureDescriptor.textureType`
  - `XRTextureDescriptor` constructor with `dimension` parameter to `XRTextureType` parameter.
  - `AROcclusionFrameEventArgs.propertyNameIds` to `AROcclusionFrameEventArgs.gpuTextures`.
  - `AROcclusionFrameEventArgs.textures` to `AROcclusionFrameEventArgs.gpuTextures`.
  - `AROcclusionManager.environmentDepthConfidenceTexture` to `AROcclusionManager.TryGetEnvironmentDepthConfidenceTexture`.
  - `AROcclusionManager.environmentDepthTexture` to `AROcclusionManager.TryGetEnvironmentDepthTexture`.

### Fixed

- Fixed XR Simulation occlusion on Apple silicon Macs so that occlusion now renders correctly regardless of whether URP Render Graph is enabled or disabled. (The previous fix for this issue in 6.1.0-pre.1 was later determined to be insufficient.)
- Fixed the XR Simulation point clouds implementation so that it no longer logs an error when the AR Point Cloud Manager component is disabled and then re-enabled. ([ARFB-487](https://issuetracker.unity3d.com/product/unity/issues/guid/ARFB-487))

## [6.1.0-pre.2] - 2024-10-09

### Added

- Added enum `ARDebugMenu.DebugMenuRenderMode` and property `ARDebugMenu.debugMenuMode` that allows you to specify the render mode of the menu's canvas.

## [6.1.0-pre.1] - 2024-08-24

### Added

- Added an **XR/AR Foundation** section to the **Component** menu to make it easier to add AR Foundation components to a GameObject.
- Added a project validation rule to validate **Script Compilation During Play** setting for XR simulation.
- Added support for simulated bounding box detection to XR Environment via the [SimulatedBoundingBox](xref:UnityEngine.XR.Simulation.SimulatedBoundingBox) component.
- Added three new APIs to the `XRSessionSubsystem` and provider class which can be extended by AR session providers to handle Universal Render Pipeline rendering events signaled by the `ARCommandBufferSupportRendererFeature` when it is included in the renderer features list for the `Universal Renderer` asset.
  - [XRSessionSubsystem.requiresCommandBuffer](xref:UnityEngine.XR.ARSubsystems.XRSessionSubsystem.requiresCommandBuffer*)
  - [XRSessionSubsystem.OnCommandBufferSupportEnabled](xref:UnityEngine.XR.ARSubsystems.XRSessionSubsystem.OnCommandBufferSupportEnabled*)
  - [XRSessionSubsystem.OnCommandBufferExecute](xref:UnityEngine.XR.ARSubsystems.XRSessionSubsystem.OnCommandBufferExecute*)
- Added a new `ARCommandBufferSupportRendererFeature` which calls the newly exposed `XRSessionSubsystem` APIs for integration into **Universal Render Pipeline** command buffer execution.
- Changed documentation for Universal Render Pipeline setup to indicate that the `ARCommandBufferSupportRendererFeature` is required when using the Vulkan Graphics API.
- Added support for EXIF data in [SimulationCameraSubsystem](xref:UnityEngine.XR.Simulation.SimulationCameraSubsystem) via the [SimulatedExifData](xref:UnityEngine.XR.Simulation.SimulatedExifData) component.

### Changed

- Updated documentation to reflect that the Apple visionOS XR Plug-in now supports AR Foundation 6.
- Changed: Removed a 1mm depth offset from `DepthCopy.shader`. To avoid z-fighting issues with other shaders, use the [Offset](https://docs.unity3d.com/Manual/SL-Offset.html) command instead.
- Changed [BoundingBoxClassifications](xref:UnityEngine.XR.ARSubsystems.BoundingBoxClassifications) to add additional labels provided by Apple RoomPlan.

### Fixed

- Fixed an issue where the Build AssetBundles window (**Assets** > **AR Foundation** > **Build AssetBundles**) threw a `NullReferenceException` if no AssetBundles were built.
- Fixed XR Simulation components so they now behave correctly if you disable the **Reload Domain** option in [Configurable Enter Play Mode](https://docs.unity3d.com/Manual/ConfigurableEnterPlayMode.html) settings.
- Fixed the native XR Simulation Input provider so that it now explicitly sets **Device** mode as its only supported [Tracking Origin Mode](xref:Unity.XR.CoreUtils.XROrigin.TrackingOriginMode). The [XR Origin component](xref:xr-core-utils-xr-origin-reference) will always use **Device** mode as its Tracking Origin Mode and apply the [XROrigin.CameraYOffset](xref:Unity.XR.CoreUtils.XROrigin.CameraYOffset) value.
- Fixed the `SimulationSessionSubsystem` so it doesn't log an error if you call `ARSession.Reset` before the session is initialized.
- Fixed the `SimulationRaycastSubsystem` to correctly state via `XRRaycastSubsystemDescriptor.supportedTrackableTypes` that casting rays against planes is supported in XR Simulation.
- Fixed `SimulatedAnchor` and `SimulatedLight` so it is no longer possible for these components to log a non-deterministic error when you unload an XR Simulation environment.
- Fixed XR Simulation occlusion on Apple silicon Macs so that occlusion now renders correctly regardless of whether URP Render Graph is enabled or disabled.

## [6.0.1] - 2024-04-01

### Added

- Added AR Foundation API definitions for persistent anchors. Provider plug-ins can implement these methods, which allow you to save anchors during an AR session and re-load them during subsequent sessions:
  - [ARAnchorManager.TrySaveAnchorAsync](xref:UnityEngine.XR.ARFoundation.ARAnchorManager.TrySaveAnchorAsync*)
  - [ARAnchorManager.TryLoadAnchorAsync](xref:UnityEngine.XR.ARFoundation.ARAnchorManager.TryLoadAnchorAsync*)
  - [ARAnchorManager.TryEraseAnchorAsync](xref:UnityEngine.XR.ARFoundation.ARAnchorManager.TryEraseAnchorAsync*)
  - [ARAnchorManager.TryGetSavedAnchorIdsAsync](xref:UnityEngine.XR.ARFoundation.ARAnchorManager.TryGetSavedAnchorIdsAsync*)
- Added an implicit conversion operator between [TrackableId](xref:UnityEngine.XR.ARSubsystems.TrackableId) and [SerializableGuid](xref:UnityEngine.XR.ARSubsystems.SerializableGuid).
- Added a constructor to [SerializableGuid](xref:UnityEngine.XR.ARSubsystems.SerializableGuid) allowing the creation of `SerializableGuid`s with a `System.Guid`.
- Added [ARAnchorManager.TryRemoveAnchor](xref:UnityEngine.XR.ARFoundation.ARAnchorManager.TryRemoveAnchor*) API for removing anchors. You can either use this new method or disable the `ARAnchor` component to remove an anchor.
- Added XR Simulation's `SimulationCameraPoseProvider` as a public component.

### Changed

- Changed documentation to indicate that Meshing is now a supported feature in the Unity OpenXR: Meta provider plug-in.
- Changed the behavior of `ARMeshManager` to recalculate normals on a mesh if normals were requested and the provider did not calculate them.
- Changed the minimum Unity version from 2023.3 to 6000.0, reflecting the new version number of Unity 6. Refer to the official [Unity 6 New Naming Convention](https://forum.unity.com/threads/unity-6-new-naming-convention.1558592/) announcement for more information.

### Fixed

- Fixed [issue ARFB-421](https://issuetracker.unity3d.com/product/unity/issues/guid/ARFB-421) which caused `ARMeshManager` to crash the Editor in XR Simulation when its **Normals** property was not enabled.
- Fixed [issue ARFB-380](https://issuetracker.unity3d.com/issues/android-elements-of-ui-toolkit-arent-displayed-when-ar-foundation-camera-facing-direction-is-set-to-user) where UI toolkit elements disappeared after one frame when running an XR scene with a user-facing camera on Android devices.
- Fixed an issue where disabling the `AROcclusionManager` component in XR Simulation would not stop the simulation background shader from sampling the depth texture.
- Fixed an issue where XR Simulation camera pose data could leak between multiple AR sessions.
- Corrected a previous fix for an issue where the tvOS build target would have compile errors in `Simulation.InputLayoutLoader`.
- Fixed an issue where XR Simulation's `CameraTextureProvider` component could throw a `MissingReferenceException` when an AR scene is unloaded.

## [6.0.0-pre.8] - 2024-03-19

### Changed

- Rebuilt simulation plugin for linux on Ubuntu 20.04 (glibc-2.31).

### Fixed

- Fixed an issue where the AR Debug Menu script would not spawn a Point Cloud prefab.

## [6.0.0-pre.7] - 2024-03-11

### Added

- Added an API for provider plug-ins to implement the detection and tracking of 3D bounding boxes. Refer to [Bounding box detection](xref:arfoundation-bounding-box-detection) for more information.
- Added support for the Universal Render Pipeline Render Graph introduced in URP 17.

### Changed

- Changed [XRResultStatus](xref:UnityEngine.XR.ARSubsystems.XRResultStatus) to more easily allow for a wide range of platforms to use the type:
  - Renamed the `value` property to `nativeStatusCode`.
  - Added a cross-platform `statusCode` property and corresponding constructors.
  - Removed the implicit conversion operators between `int` and `XRResultStatus`. Use a constructor instead.

### Fixed

- Fixed an issue where destroying and recreating the `SimulationSessionSubsystem` could result in the creation of a `SimulationMeshSubsystem` instance, even if the `XRLoader` did not initially create it.
- Fixed an issue where the tvOS build target would have compile errors in `Simulation.InputLayoutLoader`.

## [6.0.0-pre.6] - 2024-02-08

### Added

- Added [XRResultStatus](xref:UnityEngine.XR.ARSubsystems.XRResultStatus), a new way for AR Foundation to provide status information for completed operations. Provider plug-ins can add extension methods to this type to give users access to platform-specific error codes and success codes.

### Changed

- Changed `SimulationPlaneSubsystem` to respect the currently set `PlaneDetectionMode`, detecting updates only from planes that match the current mode.
- Upgraded `com.unity.xr.core-utils` dependency version from `2.2.3` to `2.3.0`.
- Changed [ARTrackablesChangedEventArgs\<TTrackable\>](xref:UnityEngine.XR.ARFoundation.ARTrackablesChangedEventArgs`1):
  - `added`, `updated`, and `removed` now return [ReadOnlyList](xref:Unity.XR.CoreUtils.Collections.ReadOnlyList`1) instead of `IReadOnlyCollection`, removing an unnecessary heap allocation when each collection is enumerated.
  - `removed` now uses `KeyValuePair<TrackableId, TTrackable>` instead of `TTrackable`, allowing `ARTrackableManager` to send notifications of removed trackables even if you already destroyed them (for example, by destroying an `ARAnchor`).
- Changed [Result\<T\>](xref:UnityEngine.XR.ARSubsystems.Result`1):
  - Removed `bool TryGetResult(out T)` and the constructor that took `(bool, T)` as parameters.
  - Added `status`, `value`, and a constructor that takes `(XRResultStatus, T)` as parameters.
- Updated Universal Render Pipeline documentation to reflect recent changes to URP concepts and setup.
- Changed minimum Unity Editor version to `2023.3`.

### Fixed

- Fixed an issue where calling `ARSession.Reset` could cause XR Simulation plane detection to fail to discover planes for a period of time before resuming.
- Fixed an issue where the `SimulationEnvironmentProbeSubsystem` could destroy environment probe GameObjects when they were removed, even if their **Destroy on Removal** property was set to false.
- Fixed an issue where `EditorAnalytics` would throw obsolete warnings during project import in Unity 2023.2 or newer.
- Fixed an issue in XR Simulation where a command buffer for the Built-in Render Pipeline was added to a camera even when URP was active.

## [6.0.0-pre.5] - 2023-12-14

### Added

- Added new API to make it possible for XR Simulation to identify images even if **Keep Texture at Runtime** is disabled in the reference image library:
  - Added [SimulatedTrackedImage.imageAssetGuid](xref:UnityEngine.XR.Simulation.SimulatedTrackedImage.imageAssetGuid)
- Added an editor window in **Assets** > **AR Foundation** > **Build AssetBundles** that you can use to build AssetBundles containing [XRReferenceImageLibrary](xref:UnityEngine.XR.ARSubsystems.XRReferenceImageLibrary) objects.
- Added new versions of these Visual Scripting nodes, based on the new `ARTrackableManager.trackablesChanged` event:
  - `OnAnchorsChanged`
  - `OnEnvironmentProbesChanged`
  - `OnFacesChanged`
  - `OnHumanBodiesChanged`
  - `OnParticipantsChanged`
  - `OnPlanesChanged`
  - `OnPointCloudsChanged`
  - `OnTrackedImagesChanged`
  - `OnTrackedObjectsChanged`
- Added new API [ARPlaneMeshGenerator.TryGenerateMesh](xref:UnityEngine.XR.ARFoundation.ARPlaneMeshGenerator.TryGenerateMesh*) to support generating meshes of simple polygons, i.e. concave and convex polygons.
- Added documentation:
  - Added [Display matrix format and derivation](xref:arfoundation-display-matrix-format-and-derivation) manual page.
  - Added [Custom background shaders](xref:arfoundation-custom-background-shaders) manual page.
- Added [SimulatedTrackedImage](xref:arfoundation-simulation-environments#simulated-tracked-image-component) as a public class. This class has been present since AR Foundation 5.0, but previously was not public.
- Added settings in the XR Simulation Preferences window for configuring navigation `InputAction`s and navigation speed.
- Added `NotAxisAligned` [PlaneDetectionMode](xref:UnityEngine.XR.ARSubsystems.PlaneDetectionMode).

### Changed

- Changed the [Use reference image libraries with AssetBundles](xref:arfoundation-image-tracking-assetbundles) section of the Image tracking documentation to mention that `ARBuildProcessor.PreprocessBuild` must be called before building AssetBundles.
- Changed the location of the **Refresh XR Environment List** menu item from **Assets** to **Assets** > **AR Foundation**.
- Changed the materials "Debug Face" and "Debug Plane" to be compatible with URP by changing them to the 'Simulation/StandardLit' shader instead of the unity standard shader.
- Changed the XR Simulation Environments version imported by the XR Environment Overlay from 1.0.0 to 2.0.1.
- Changed the [Plane detection](xref:arfoundation-plane-detection) documentation to contain more information and better organization.
- Changed the `SimulatedLight` component to disallow multiple copies of the component on the same GameObject, which would result in incorrect light estimation.
- Changed XR Simulation navigation controls to be bound to configurable `InputAction`s instead of hard-coded to WASD keys.

### Deprecated

- Deprecated [ARPlaneMeshGenerators](xref:UnityEngine.XR.ARFoundation.ARPlaneMeshGenerators).

### Removed

- Removed semantic labels from [PlaneClassifications](xref:UnityEngine.XR.ARSubsystems.PlaneClassifications) that describe 3D volumes.
- Removed the "Version History" documentation section, which contained upgrade guides for previous versions of AR Foundation. To access upgrade guides for previous AR Foundation versions, refer to the respective documentation versions.
- Removed **Enable Navigation** setting from XR Simulation Preferences window. Navigation controls can now be disabled by clearing the **Navigation Input Action References** settings in the same window.

### Fixed

- Fixed an issue in XR Simulation where a warning was logged stating that saving had no effect because of a missing FilePathAttribute.
- Fixed an issue in XR Simulation where if the AR Occlusion Manager component was disabled at the start of a scene, occlusion would not work correctly if you later enabled the component.
- Fixed an issue where the [ARTrackableManager.trackablesChanged](xref:UnityEngine.XR.ARFoundation.ARTrackableManager`5.trackablesChanged) event was initialized to `null`.
- Fixed an issue where `SimulatedAnchor` components could incorrectly affect XR Simulation when used in scenes other than the XR simulation environment.
- Fixed an issue where disabling and re-enabling the [ARDebugMenu](xref:arfoundation-debug-menu) component would cause the origin toggle to become unresponsive.

## [6.0.0-pre.4] - 2023-10-18

### Added

- Added `UnityEvent` [trackablesChanged](xref:UnityEngine.XR.ARFoundation.ARTrackableManager`5.trackablesChanged) to `ARTrackableManager`.
- Added struct [ARTrackablesChangedEventArgs](xref:UnityEngine.XR.ARFoundation.ARTrackablesChangedEventArgs`1) for the `trackablesChanged` event argument.
- Added support for lighting estimation in [SimulationCameraSubsystem](xref:UnityEngine.XR.Simulation.SimulationCameraSubsystem).
- Added 'InvisibleWallFace' semantic label to [PlaneClassifications](xref:UnityEngine.XR.ARSubsystems.PlaneClassifications).

### Changed

- Changed the [SimulatedTrackedImage](xref:UnityEngine.XR.Simulation.SimulatedTrackedImage) component to render a textured mesh of its image, allowing you to see the image in the Scene view and Game view without requiring additional GameObjects.
  - Removed now-unnecessary Quad GameObjects from the DefaultSimulationEnvironment.
- Changed the behavior of `SimulationSessionSubsystem.sessionId` to now return a non-empty unique value when the subsystem is running.

### Deprecated

- Deprecated and replaced the following APIs:
  - `XRCameraSubsystem.GetMaterialKeywords` to `XRCameraSubsystem.GetShaderKeywords`
  - `XROcclusionSubsystem.GetMaterialKeywords` to `XROcclusionSubsystem.GetShaderKeywords`
  - `ARCameraFrameEventArgs.enabledMaterialKeywords` to `ARCameraFrameEventArgs.enabledShaderKeywords`
  - `ARCameraFrameEventArgs.disabledMaterialKeywords` to `ARCameraFrameEventArgs.disabledShaderKeywords`
  - `AROcclusionFrameEventArgs.enabledMaterialKeywords` to `AROcclusionFrameEventArgs.enabledShaderKeywords`
  - `AROcclusionFrameEventArgs.disabledMaterialKeywords` to `AROcclusionFrameEventArgs.disabledShaderKeywords`
- Deprecated the following APIs:
  - [ARAnchorManager.anchorsChanged](xref:UnityEngine.XR.ARFoundation.ARAnchorManager.anchorsChanged)
  - [ARAnchorManager.OnTrackablesChanged](xref:UnityEngine.XR.ARFoundation.ARAnchorManager.OnTrackablesChanged*)
  - [AREnvironmentProbeManager.environmenProbesChanged](xref:UnityEngine.XR.ARFoundation.AREnvironmentProbeManager.environmentProbesChanged)
  - [AREnvironmentProbeManager.OnTrackablesChanged](xref:UnityEngine.XR.ARFoundation.AREnvironmentProbeManager.OnTrackablesChanged*)
  - [ARFaceManager.facesChanged](xref:UnityEngine.XR.ARFoundation.ARFaceManager.facesChanged)
  - [ARFaceManager.OnTrackablesChanged](xref:UnityEngine.XR.ARFoundation.ARFaceManager.OnTrackablesChanged*)
  - [ARHumanBodyManager.humanBodiesChanged](xref:UnityEngine.XR.ARFoundation.ARHumanBodyManager.humanBodiesChanged)
  - [ARHumanBodyManager.OnTrackablesChanged](xref:UnityEngine.XR.ARFoundation.ARHumanBodyManager.OnTrackablesChanged*)
  - [ARParticipantManager.participantsChanged](xref:UnityEngine.XR.ARFoundation.ARParticipantManager.participantsChanged)
  - [ARParticipantManager.OnTrackablesChanged](xref:UnityEngine.XR.ARFoundation.ARParticipantManager.OnTrackablesChanged*)
  - [ARPlaneManager.planesChanged](xref:UnityEngine.XR.ARFoundation.ARPlaneManager.planesChanged)
  - [ARPlaneManager.OnTrackablesChanged](xref:UnityEngine.XR.ARFoundation.ARPlaneManager.OnTrackablesChanged*)
  - [ARPointCloudManager.pointCloudsChanged](xref:UnityEngine.XR.ARFoundation.ARPointCloudManager.pointCloudsChanged)
  - [ARPointCloudManager.OnTrackablesChanged](xref:UnityEngine.XR.ARFoundation.ARPointCloudManager.OnTrackablesChanged*)
  - [ARTrackedImageManager.trackedImagesChanged](xref:UnityEngine.XR.ARFoundation.ARTrackedImageManager.trackedImagesChanged)
  - [ARTrackedImageManager.OnTrackablesChanged](xref:UnityEngine.XR.ARFoundation.ARTrackedImageManager.OnTrackablesChanged*)
  - [ARTrackedObjectManager.trackedObjectsChanged](xref:UnityEngine.XR.ARFoundation.ARTrackedObjectManager.trackedObjectsChanged)
  - [ARTrackedObjectManager.OnTrackablesChanged](xref:UnityEngine.XR.ARFoundation.ARTrackedObjectManager.OnTrackablesChanged*)
  - [ARTrackableManager.OnTrackablesChanged](xref:UnityEngine.XR.ARFoundation.ARTrackableManager`5.OnTrackablesChanged*)
- Deprecated the following structs:
  - [ARAnchorsChangedEventArgs](xref:UnityEngine.XR.ARFoundation.ARAnchorsChangedEventArgs)
  - [AREnvironmentProbesChangedEvent](xref:UnityEngine.XR.ARFoundation.AREnvironmentProbesChangedEvent)
  - [ARFacesChangedEventArgs](xref:UnityEngine.XR.ARFoundation.ARFacesChangedEventArgs)
  - [ARHumanBodiesChangedEventArgs](xref:UnityEngine.XR.ARFoundation.ARHumanBodiesChangedEventArgs)
  - [ARParticipantsChangedEventArgs](xref:UnityEngine.XR.ARFoundation.ARParticipantsChangedEventArgs)
  - [ARPlanesChangedEventArgs](xref:UnityEngine.XR.ARFoundation.ARPlanesChangedEventArgs)
  - [ARPointCloudChangedEventArgs](xref:UnityEngine.XR.ARFoundation.ARPointCloudChangedEventArgs)
  - [ARTrackedImagesChangedEventArgs](xref:UnityEngine.XR.ARFoundation.ARTrackedImagesChangedEventArgs)
  - [ARTrackedObjectsChangedEventArgs](xref:UnityEngine.XR.ARFoundation.ARTrackedObjectsChangedEventArgs)
- Deprecated the following Visual Scripting nodes:
  - `OnAnchorsChanged`
  - `OnEnvironmentProbesChanged`
  - `OnFacesChanged`
  - `OnHumanBodiesChanged`
  - `OnParticipantsChanged`
  - `OnPlanesChanged`
  - `OnPointCloudsChanged`
  - `OnTrackedImagesChanged`
  - `OnTrackedObjectsChanged`
- Deprecated and replaced the following APIs:
  - `XRCameraFrame.timestampNs` to `XRCameraFrame.TryGetTimestamp`
  - `XRCameraFrame.hasTimestamp` to `XRCameraFrame.TryGetTimestamp`
  - `XRCameraFrame.averageBrightness` to `XRCameraFrame.TryGetAverageBrightness`
  - `XRCameraFrame.hasAverageBrightness` to `XRCameraFrame.TryGetAverageBrightness`
  - `XRCameraFrame.averageColorTemperature` to `XRCameraFrame.TryGetAverageColorTemperature`
  - `XRCameraFrame.hasAverageColorTemperature` to `XRCameraFrame.TryGetAverageColorTemperature`
  - `XRCameraFrame.colorCorrection` to `XRCameraFrame.TryGetColorCorrection`
  - `XRCameraFrame.hasColorCorrection` to `XRCameraFrame.TryGetColorCorrection`
  - `XRCameraFrame.projectionMatrix` to `XRCameraFrame.TryGetProjectionMatrix`
  - `XRCameraFrame.hasProjectionMatrix` to `XRCameraFrame.TryGetProjectionMatrix`
  - `XRCameraFrame.displayMatrix` to `XRCameraFrame.TryGetDisplayMatrix`
  - `XRCameraFrame.hasDisplayMatrix` to `XRCameraFrame.TryGetDisplayMatrix`
  - `XRCameraFrame.averageIntensityInLumens` to `XRCameraFrame.TryGetAverageIntensityInLumens`
  - `XRCameraFrame.hasAverageIntensityInLumens` to `XRCameraFrame.TryGetAverageIntensityInLumens`
  - `XRCameraFrame.exposureDuration` to `XRCameraFrame.TryGetExposureDuration`
  - `XRCameraFrame.hasExposureDuration` to `XRCameraFrame.TryGetExposureDuration`
  - `XRCameraFrame.exposureOffset` to `XRCameraFrame.TryGetExposureOffset`
  - `XRCameraFrame.hasExposureOffset` to `XRCameraFrame.TryGetExposureOffset`
  - `XRCameraFrame.mainLightIntensityLumens` to `XRCameraFrame.TryGetMainLightIntensityLumens`
  - `XRCameraFrame.hasMainLightIntensityLumens` to `XRCameraFrame.TryGetMainLightIntensityLumens`
  - `XRCameraFrame.mainLightColor` to `XRCameraFrame.TryGetMainLightColor`
  - `XRCameraFrame.hasMainLightColor` to `XRCameraFrame.TryGetMainLightColor`
  - `XRCameraFrame.mainLightDirection` to `XRCameraFrame.TryGetMainLightDirection`
  - `XRCameraFrame.hasMainLightDirection` to `XRCameraFrame.TryGetMainLightDirection`
  - `XRCameraFrame.ambientSphericalHarmonics` to `XRCameraFrame.TryGetAmbientSphericalHarmonics`
  - `XRCameraFrame.hasAmbientSphericalHarmonics` to `XRCameraFrame.TryGetAmbientSphericalHarmonics`
  - `XRCameraFrame.cameraGrain` to `XRCameraFrame.TryGetCameraGrain`
  - `XRCameraFrame.hasCameraGrain` to `XRCameraFrame.TryGetCameraGrain`
  - `XRCameraFrame.noiseIntensity` to `XRCameraFrame.TryGetNoiseIntensity`
  - `XRCameraFrame.hasNoiseIntensity` to `XRCameraFrame.TryGetNoiseIntensity`

### Removed

- Removed an assembly reference from `Unity.XR.ARSubsystems.Editor.asmdef` to an internal assembly that does not exist anymore.

### Fixed

- Fixed an issue where disabling and re-enabling the [ARDebugMenu](xref:arfoundation-debug-menu) component would create duplicate trackable visualizers and cause UI buttons to become unresponsive.

## [6.0.0-pre.3] - 2023-09-11

### Added

- Added [XRObjectTrackingSubsystemDescriptor.Register(XRObjectTrackingSubsystemDescriptor.Cinfo)](xref:UnityEngine.XR.ARSubsystems.XRObjectTrackingSubsystemDescriptor.Register(UnityEngine.XR.ARSubsystems.XRObjectTrackingSubsystemDescriptor.Cinfo)) to replace the deprecated register methods present in `XRObjectTrackingSubsystem`
- Added [XRParticipantSubsystemDescriptor.Register(XRParticipantSubsystemDescriptor.Cinfo)](xref:UnityEngine.XR.ARSubsystems.XRParticipantSubsystemDescriptor.Register*) to replace the deprecated register methods present in `XRParticipantSubsystem`
- Added support for asynchronous anchor creation. Refer to [Create an anchor](xref:arfoundation-anchors-aranchormanager#create-an-anchor) for more information.
- Added support for Image Stabilization, which helps stabilize shaky video from the camera.
- Added support for Occlusion to XR Simulation.
- Added support for planes to have multiple semantic labels via the [PlaneClassifications](xref:UnityEngine.XR.ARSubsystems.PlaneClassifications) flags enum, [ARPlane.classifications](xref:UnityEngine.XR.ARFoundation.ARPlane.classifications), and [BoundedPlane.classifications](xref:UnityEngine.XR.ARSubsystems.BoundedPlane.classifications).
- Added the following subsystem descriptor registration methods for consistency with other subsystem descriptors:
  - [XRCameraSubsystemDescriptor.Register](xref:UnityEngine.XR.ARSubsystems.XRCameraSubsystemDescriptor.Register*)
  - [XREnvironmentProbeSubsystemDescriptor.Register](xref:UnityEngine.XR.ARSubsystems.XREnvironmentProbeSubsystemDescriptor.Register*)
  - [XRHumanBodySubsystemDescriptor.Register](xref:UnityEngine.XR.ARSubsystems.XRHumanBodySubsystemDescriptor.Register*)
  - [XROcclusionSubsystemDescriptor.Register](xref:UnityEngine.XR.ARSubsystems.XROcclusionSubsystemDescriptor.Register*)
- Added [XRCameraSubsystem.GetShaderKeywords](xref:UnityEngine.XR.ARSubsystems.XRCameraSubsystem.GetShaderKeywords) and [XROcclusionSubsystem.GetShaderKeywords](xref:UnityEngine.XR.ARSubsystems.XROcclusionSubsystem.GetShaderKeywords). Both return a new read-only [ShaderKeywords](xref:UnityEngine.XR.ARSubsystems.ShaderKeywords) struct.

### Changed

- Changed [ScheduleAddImageWithValidationJob](xref:UnityEngine.XR.ARFoundation.MutableRuntimeReferenceImageLibraryExtensions.ScheduleAddImageWithValidationJob*) to check if the `ARSession.state` has reached the ready state before scheduling the add image operation.
- Changed `ARTrackable` to now implement the `ITrackable` interface, enabling generic API designs when dealing with trackables.
- Changed `XRPlaneSubsystem.Provider.requestedPlaneDetectionMode` to `abstract` from `virtual`.
- Changed `Promise<T>.OnKeepWaiting()` to `virtual` instead of `abstract`.
- Changed `SubsystemLifecycleManager.GetActiveSubsystemInstance()` to `protected static` from `protected`, as it does not use any instance members of the `SubsystemLifecycleManager` class.
- Changed the life cycle behavior of [ARAnchor](xref:UnityEngine.XR.ARFoundation.ARAnchor) in the event that adding the anchor to the `XRAnchorSubsystem` failed. Instead of retrying the add operation every frame, the `ARAnchor` component now disables itself after the first failed attempt.

### Deprecated

- Deprecated the following APIs:
  - [PlaneClassification](xref:UnityEngine.XR.ARSubsystems.PlaneClassification)
  - [ARPlane.classification](xref:UnityEngine.XR.ARFoundation.ARPlane.classification)
  - `BoundedPlane` constructor
  - [BoundedPlane.classification](xref:UnityEngine.XR.ARSubsystems.BoundedPlane.classification)
- Deprecated the structs `XRObjectTrackingSubsystemDescriptor.Capabilities` and `XRParticipantSubsystemDescriptor.Capabilities`.
- Deprecated the `XRObjectTrackingSubsystemDescriptor.Register` and `XRParticipantSubsystemDescriptor.Register` methods that use the now-deprecated `Capabilities` struct.
- Deprecated and replaced the following APIs for consistency with other subsystems:
  - `XRCameraSubsystemCinfo` to `XRCameraSubsystemDescriptor.Cinfo`
  - `FaceSubsystemParams` to `XRFaceSubsystemDescriptor.Cinfo`
  - `XRHumanBodySubsystemCinfo` to `XRHumanBodySubsystemDescriptor.Cinfo`
  - `XREnvironmentProbeSubsystemCinfo` to `XREnvironmentProbeSubsystemDescriptor.Cinfo`
  - `XROcclusionSubsystemCinfo` to `XROcclusionSubsystemDescriptor.Cinfo`
  - `XRAnchorSubsystemDescriptor.Create` to `XRAnchorSubsystemDescriptor.Register`
  - `XRFaceSubsystemDescriptor.Create` to `XRFaceSubsystemDescriptor.Register`
  - `XRImageTrackingSubsystemDescriptor.Create` to `XRImageTrackingSubsystemDescriptor.Register`
  - `XRPlaneSubsystemDescriptor.Create` to `XRPlaneSubsystemDescriptor.Register`
  - `XRPointCloudSubsystemDescriptor.RegisterDescriptor` to `XRPointCloudSubsystemDescriptor.Register`
  - `XRRaycastSubsystemDescriptor.RegisterDescriptor` to `XRRaycastSubsystemDescriptor.Register`
  - `XRSessionSubsystemDescriptor.RegisterDescriptor` to `XRSessionSubsystemDescriptor.Register`
  - `XRCameraSubsystem.Register` to `XRCameraSubsystemDescriptor.Register`
  - `XREnvironmentProbeSubsystem.Register` to `XREnvironmentProbeSubsystemDescriptor.Register`
  - `XRHumanBodySubsystem.Register` to `XRHumanBodySubsystemDescriptor.Register`
  - `XROcclusionSubsystem.Register` to `XROcclusionSubsystemDescriptor.Register`

### Removed

- Removed the `Description` attribute from values of several enums, as the attribute was unused:
  - `XRCameraFrameProperties`
  - `AREnvironmentProbePlacementType`
  - `CameraFocusMode`
  - `LightEstimationMode`
  - `EnvironmentDepthMode`
  - `HumanSegmentationDepthMode`
  - `HumanSegmentationStencilMode`
  - `OcclusionPreferenceMode`
- Removed the following deprecated APIs:
  - `ARAnchorManager.AddAnchor` method
  - `ARAnchorManager.RemoveAnchor` method
  - `ARCamerManager.focusMode` property
  - `ARCamerManager.lightEstimationMode` property
  - `ARCamerManager.TryGetLatestImage` method
  - `AREnvironmentProbeManager.automaticPlacement` property
  - `AREnvironmentProbeManager.environmentTextureHDR` property
  - `AREnvironmentProbeManager.AddEnvironmentProbe` method
  - `AREnvironmentProbeManager.RemoveEnvironmentProbe` method
  - `ARFaceManager.maximumFaceCount` property
  - `ARHumanBodyManager.humanBodyPose2DEstimationEnabled` property
  - `ARHumanBodyManager.humanBodyPose3DEstimationEnabled` property
  - `ARHumanBodyManager.humanBodyPose3DScaleEstimationEnabled` property
  - `AROcclusionManager.humanSegmentationStencilMode` property
  - `AROcclusionManager.humanSegmentationDepthMode` property
  - `ARPlaneManager.detectionMode` property
  - `ARSession.matchFrameRate` property
  - `ARTrackableManager.sessionOrigin` property
  - `ARTrackedImageManager.maxNumberOfMovingImages` property
  - `MutableRuntimeReferenceImageLibrary.ScheduleAddImageJob` method
  - `XRAnchorSubsystemDescriptor.Cinfo.subsystemImplementationType` property
  - `XRCameraSubsystem.TryGetLatestImage` method
  - `XRCameraSubsystemCinfo.implementationType` property
  - `XREnvironmentProbeSubsystemCinfo.implmentationType` property
  - `FaceSubsystemParams.subsystemImplementationType` property
  - `XRHumanBodySubsystemCinfo.implementationType` property
  - `XRImageTrackingSubsystem.Cinfo.subsystemImplementationType` property
  - `XROcclusionSubsystemCinfo.implementationType` property
  - `XROcclusionSubsystemCinfo.supportsHumanSegmentationStencilImage` property
  - `XROcclusionSubsystemCinfo.supportsHumanSegmentationDepthImage` property
  - `XROcclusionSubsystemCinfo.queryForSupportsEnvironmentDepthImage` property
  - `XROcclusionSubsystemCinfo.queryForSupportsEnvironmentDepthConfidenceImage` property
  - `XROcclusionSubsystemDescriptor.supportsHumanSegmentationStencilImage` property
  - `XROcclusionSubsystemDescriptor.supportsHumanSegmentationDepthImage` property
  - `XROcclusionSubsystemDescriptor.supportsEnvironmentDepthImage` property
  - `XROcclusionSubsystemDescriptor.supportsEnvironmentDepthConfidenceImage` property
  - `XRPlaneSubsystemDescriptor.Cinfo.subsystemImplementationType` property
  - `XRPointCloudSubsystemDescriptor.Cinfo.implementationType` property
  - `XRRaycastSubsystemDescriptor.Cinfo.subsystemImplementationType` property
  - `XRReferenceObjectLibrary.indexOf` method
  - `XRSessionSubsystem.subsystemImplementationType` property
  - `XRSubsystem` class
- Removed the image file `/Editor/Icons/ARVR@4x.png` as it was unused.

### Fixed

- Fixed [ScheduleAddImageJob](xref:UnityEngine.XR.ARFoundation.MutableRuntimeReferenceImageLibraryExtensions.ScheduleAddImageJob*) and [ScheduleAddImageWithValidationJob](xref:UnityEngine.XR.ARFoundation.MutableRuntimeReferenceImageLibraryExtensions.ScheduleAddImageWithValidationJob*) documentation to describe the correct exceptions thrown if `library` is null.
- Fixed an issue in XR Simulation where disabling and re-enabling the AR Plane Manager component would cause duplicate planes to be detected where planes had already been detected previously.

## [5.1.0-pre.10] - 2023-07-21

### Changed

- Entering XR Simulation without an `XR Origin` in the scene now logs an error to the console rather than throwing an exception.

### Fixed

- Fixed an issue where `SimulationAnchorImpl` would incorrectly fail to start and log a warning when using the `ARAnchorManager` in XR Simulation.
- Fixed issue [ARFB-307](https://issuetracker.unity3d.com/issues/ios-arcamerabackground-retains-depth-texture-when-switching-to-a-scene-with-no-occlusion) where occlusion was persisting after the `AROcclusionManager` was disabled.
- Fixed an issue in `SimulationEditorUtilities` where uninstalling an XR package while its loader is active causes `NullReferenceException` in the Unity Editor.
- Fixed an issue where `SimulationEnvironmentAssetsManager` could cause errors on fresh project import by trying to create a new settings assets when the project already has one.
- Fixed an issue where `SimulationEditorUtilities` could result in an `NullReferenceException` when checking whether simulation loader is enabled or not.

## [5.1.0-pre.9] - 2023-07-06

### Fixed

- Fixed an issue where shader compilation for the `SimulationURPRoomXRay` and `SimulationURPSynthetic` shaders could fail if Universal RP is not installed.

## [5.1.0-pre.8] - 2023-06-09

### Fixed

- Fixed issue where `SimulationPlaneSubsystem` could throw a `NullReferenceException` when `XRPlaneSubsystem.GetChanges` is called.
- Fixed issue [ARFB-271](https://issuetracker.unity3d.com/issues/ar-simulation-error-on-arsession-dot-reset-simulationprovider-dot-createvoxelgrids) where `SimulationPlaneSubsystem` could throw a `NullReferenceException` when `ArSession.Reset` is called.

- Fixed an issue in `SimulationMeshingProvider` where mesh data updates were not properly marked as no longer dirty. This caused the subsystem to unnecessarily update meshes every frame.

## [5.1.0-pre.6] - 2023-05-23

### Added

- Added a set of custom visual scripting nodes designed to help you use AR Foundation in visual scripting projects. Refer to [Visual Scripting](xref:arfoundation-visual-scripting) to learn more about how to set up an AR Foundation visual scripting project.
- Added support for the [Anchors](xref:arfoundation-anchors) feature in XR Simulation. You can now add and remove anchors in Play mode, add a [Simulated Anchor component](xref:arfoundation-simulation-environments#simulated-anchor-component) to XR Simulation environments, and adjust anchor discovery settings in [XR Simulation project settings](xref:arfoundation-simulation-project-settings).
- Added enum value `Other` to [PlaneClassification](xref:UnityEngine.XR.ARSubsystems.PlaneClassification).
- Added the ability for camera subsystem providers to include [EXIF](https://en.wikipedia.org/wiki/Exif) data with the `XRCameraFrame`.

### Changed

- If XR Simulation is enabled in your project, it will now automatically attempt to set its Environment Layer name to "XR Simulation". XR Simulation uses Layer 30 as its default Environment Layer, but you can change this setting by going to **Edit** > **Project Settings** > **XR Plug-in Management** > **XR Simulation**.

## [5.1.0-pre.4] - 2023-04-11

### Deprecated

- Deprecated the `UnityEngine.XR.ARSubsystems.LightEstimationMode` enum and related extension methods. This functionality was replaced by the [Feature](xref:UnityEngine.XR.ARSubsystems.Feature) flags enum in AR Foundation 3.1, and `LightEstimationMode` has since been unused.

### Fixed

- Fixed an issue where `UnityEditor.XR.Simulation.SimulationEditorUtilities` could incorrectly throw a `NullReferenceException` when you opened the Editor if no XR Plug-in was enabled for the standalone build target.
- Fixed an issue for the XR Simulation camera where looking down or up would incorrectly affect the direction of movement in some cases.
- Fixed an [issue](https://issuetracker.unity3d.com/issues/opengl-xrsimulation-does-not-show-scene-gameobjects-when-using-opengl-graphics-api) for the XR Simulation background where the depth value would be incorrect for graphics APIs using non reversed depth buffer.

## [5.1.0-pre.3] - 2023-02-06

### Added

- Added a public constructor for [XRCpuImage](xref:UnityEngine.XR.ARSubsystems.XRCpuImage).
- Added support for XRCpuImage API to XR Simulation.
- Added additional enumeration values to [XRCpuImage.Format](xref:UnityEngine.XR.ARSubsystems.XRCpuImage.Format) for `RGB` image formats.
- Added [XRCpuImageFormatExtensions.ToXRCpuImageFormat](xref:UnityEngine.XR.ARSubsystems.XRCpuImageFormatExtensions.ToXRCpuImageFormat(UnityEngine.TextureFormat)) extension method for converting [UnityEngine.TextureFormat](xref:UnityEngine.TextureFormat) to [XRCpuImage.Format](xref:UnityEngine.XR.ARSubsystems.XRCpuImage.Format).
- Added support for the [Environment Probes](xref:arfoundation-environment-probes) feature in XR Simulation. You can now add and remove environment probes in Play mode, add a [Simulated Environment Probe component](xref:arfoundation-simulation-environments#simulated-environment-probe-component) to XR Simulation environments, and adjust environment probe discovery settings in [XR Simulation project settings](xref:arfoundation-simulation-project-settings).
- Added [ARSession.Reset](xref:UnityEngine.XR.ARFoundation.ARSession.Reset) support to relevant subsystems in XR Simulation.

### Changed

- Downloads version 1.0.0 of simulation environments package rather than 1.0.0-pre.2.
- Added the `StructLayout(LayoutKind.Sequential)` attribute to [XRCpuImage.Plane.Cinfo](xref:UnityEngine.XR.ARSubsystems.XRCpuImage.Plane.Cinfo) to ensure layout compatibility when marshalling the struct.
- Changed [XRReferenceImage.ToString](xref:UnityEngine.XR.ARSubsystems.XRReferenceImage.ToString) to include the reference image name in the generated string, in addition to previously included fields.
- Changed the Editor behavior of XR Simulation Runtime Settings to add input validation and standardize naming conventions for similar settings across simulation subsystem providers.
- Changed default values of XR Simulation Runtime Settings to improve plane detection performance. If your project already includes AR Foundation, you can accept the new default values by deleting the Asset at `Assets/XR/Resources/XRSimulationRuntimeSettings.asset` and restarting the Editor.
- Added support for mutable runtime reference image libraries to XR Simulation.

### Removed

- Removed a warning that was previously logged when your AR Foundation project build contained a scene with an `XROrigin` but not an `ARCameraBackground` or `ARCameraManager`. There are valid reasons to set up a scene this way, such as building for OpenXR, so the warning was not helpful.

### Fixed

- Fixed an issue where AR content would not render in the Game view in XR Simulation when using [XRCameraBackgroundRenderingMode.AfterOpaques](xref:UnityEngine.XR.ARSubsystems.XRCameraBackgroundRenderingMode).
- Fixed an issue where some XR Simulation subsystem providers could break if you destroyed and immediately re-instantiated the Simulation Session Subsystem.

## [5.1.0-pre.2] - 2022-11-01

### Changed

- Downloads version 1.0.0 of simulation environments package rather than 1.0.0-pre.2.

### Fixed

- Fixed various issues with the **GameObject** > **XR** menu:
    - Fixed an issue where attempting to create an AR Debug Menu would fail.
    - Fixed issues where the AR Default Plane and AR Default Face were created with a missing Material.
    - Fixed issues where AR Session, AR Debug Menu, and AR default trackables were always created at the root of the scene hieararchy and did not become selected after creation. These menu items now use the currently selected GameObject in the scene as the parent.
    - Fixed issues where some create operations could not be undone.
- Fixed an issue in simulation where pausing and resuming the session would freeze the camera background.
- Fixed [issue ARFB-125](https://issuetracker.unity3d.com/issues/plane-discovery-fails-in-ar-sim-upon-re-entry-into-simplear-via-menu) in simulation where plane and pointcloud discovery would stop working after loading a new scene.

## [5.1.0-pre.1] - 2022-10-06

### Added

- Added button to the AR Environment Overlay that when toggled on, the Scene View changes to an AR Environment View and displays the current simulation environment. When toggled off, the Scene View displays the active editing context.
- Added Camera Configuration Menu to the [ARDebugMenu](xref:arfoundation-debug-menu).
- Added a custom Editor for the `SimulationEnvironment` component that displays serializable `Pose.rotation` properties as `Vector3` Euler angles rather than `Quaternion`.

### Changed

- Simulation environment is now instantiated as a prefab instance in edit mode, so that changes made to the prefab are reflected in the XR Environment view.

### Fixed

- Fixed an issue where the shaders "Simulation/Standard Lit" and "Simulation/URP/Lit" needed to be manually re-imported after converting a project to URP.
- Fixed truncation of property labels for XR Simulation settings in Project Settings window.

## [5.0.2] - 2022-09-11

### Changed

- Renamed AR Environment toolbar and view to XR Environment.
- Removed "experimental" from name of XR Simulation plugin in XR Management.
- Fixed handling of scale and offset of XR Origin in simulation.

### Fixed

- Fixed [an issue](https://issuetracker.unity3d.com/issues/ar-camera-feed-jitters-and-shakes-with-mutithreaded-rendering-when-running-on-ios-16) where rendered frames comes out of order on iOS 16 when the app is built with multi-threaded rendering enabled in Unity.
- Fixed an issue where both `ARRaycastManager` and `ARPointCloudManager` could attempt to copy invalid `NativeArray<T>`s when using the raycast fallback API.
- Fixed an issue where `MaterialInspector` would throw obsolete warnings in URP projects using Unity 2022 or later.
- Fixed an issue where the shaders "Simulation/Standard Lit" and "Simulation/URP/Lit" would throw errors if included in a build using the built-in render pipeline.
- Fixed an issue in `SimulationPointCloudSubsystem` where the identifiers for points in a point cloud would not increment with new environment scans.
- Fixed an issue where the obsolete `ARSessionOrigin.camera` property shows a warning during the build.
- Fixed an [issue](https://issuetracker.unity3d.com/issues/simulation-hangs-on-arm-macs-with-silicon-editor-build) where XR Simulation would hang on Apple Silicon Macs.

## [5.0.0-pre.13] - 2022-06-28

### Changed

- Removed error message for when XR Simulation Environments package sample is not found upon installing sample environments, and replaced it with a warning instructing how to import the sample.
- Use version 1.0.0-pre.2 of *XR Simulation Environments* package installed through the AR Environment toolbar. This version adds documentation and an explicit dependency on AR Foundation.
- Moved `XRCameraBackgroundRenderingMode` and `XRSupportedCameraBackgroundRenderingMode` enums to the UnityEngine.XR.ARSubsystems namespace.
- Temporary scenes generated for XR Environment Simulation now have a uniquely generated hash appended to their names to prevent loading errors when restarting a simulated AR Session.

### Fixed

- Fixed an issue where `ARBackgroundRendererFeature` would overwrite rendered geometry when rendering in `AfterOpaques` mode while Occlusion was enabled.
- Fixed an issue where the DefaultSimulationEnvironment would not render correctly when using the Universal Render Pipeline.
- Fixed error in the AR Environment Overlay if the XR General Settings asset was not created before opening the overlay.
- Fixed binding error in the AR Environment Overlay when enabling/disabling multiple Plug-in Providers in XR Plug-in Management.
- Fixed issue in [Simulation Raycast Subsystem](xref:UnityEngine.XR.Simulation.SimulationRaycastSubsystem) where empty arrays were causing out of bounds exceptions.
- Fixed simulation material inspectors so values correctly update from the inspector to the material.
- Fixed hard crash from simulation mesh subsystem upon quickly entering and exiting play mode.
- Fixed simulated image tracking subsystem checking for occlusion of images from the camera.
- Fixed error loading AR Environment icon when AR Foundation is first added to a project.
- Fixed crash in `RenderSettings` that was preventing the `SimulationRenderSettings` from being used in the AR Environment View in Unity 2022.1+.

## [5.0.0-pre.12] - 2022-05-19

### Added

- Added automatic refresh of AR environment list upon importing or deleting a prefab with the `SimulationEnvironment` component.
- Added analytics to anonymously collect usage data of some AR Foundation features. These analytics are captured only in the Unity Editor and not added to the player builds. See [Unity manual on Editor Analytics](https://docs.unity3d.com/Manual/EditorAnalytics.html) for more details.
- Added support for changing the Camera Background rendering order so that the background can be rendered either `BeforeOpaques` or `AfterOpaques` by setting the `ARCameraManager.requestedRenderingMode` in the editor or at runtime and then checking `ARCameraManager.currentRenderingMode` at runtime for the real rendering mode. See migration guide for more information.
- Added support for changing the Camera Background rendering order in simulation so that the background can be rendered either `BeforeOpaques` or `AfterOpaques` by setting the `SimulationCameraSubsystem.requestedRenderingMode`.
- Added support for the following subsystems in simulation.
  - Point cloud subsystem
  - Plane subsystem
  - Image tracking subsystem
  - Raycast subystem
  - Mesh subsystem
  - Camera subsystem
- Added AR Environment Toolbar Overlay for Scene view. The toolbar supports selecting the active Simulation environment, installing sample Simulation environments, refreshing the list of environments, creating a new environment, duplicating the active environment, and opening the active environment for editing.
- AR Environment Toolbar Overlay will change the Scene View to an AR Environment View, where you can preview the environment that will be used for Simulation.
- Added manager to enable X-Ray visualization of simulation environments and options to the Simulation Runtime Settings for enabling or disabling the X-Ray Visuals.
- Added a **GameObject** &gt; **XR** &gt; **XR Origin (Mobile AR)** menu item, giving users a one-click option to create an [XR Origin](xref:Unity.XR.CoreUtils.XROrigin) which is fully configured for mobile AR.
- Added `SimulatedMeshClassification` and `SimulatedBoundedPlane` components to default environment prefab to support mesh and plane subsystems in simulation.
- Added support for `ARBackgroundRenderer` in simulation.
- Added public constructors for `XRTextureDescriptor` and `XRCameraFrame`.
- Added point cloud visualization to the [ARDebugMenu](xref:arfoundation-debug-menu).
- Added `SimulationPreferences` to user preferences in **Edit > Preferences > XR Simulation**.
- Project wide simulation parameters can be modified in **Edit > Project Settings > XR Plug-in Management > XR Simulation**.

### Changed

- Moved menu item for refreshing the AR environment list from the AR Environment toolbar to the Assets menu.
- `ARBackgroundRendererFeature` contains an abstract base class for custom render passes to use when defining an ARBackgroundRendererFeature custom pass and defines 2 custom render passes. A `BeforeOpaques` pass and an `AfterOpaques` pass.
- Moved `UnitySubsystemsManifest.json` from Editor to Runtime since the integrated subsystems for simulation are in the Runtime assembly.
- Removed `#if UNITY_EDITOR` guards from `ARBackgroundRendererFeature` so that the render feature can now be used in the editor.
- Changed render settings in default simulation environment so that it uses trilight ambient mode and brighter ambient colors.
- Updated simulation input subsystem to use `HandheldARInputDevice` instead of `XR HMD`.
- The unused Post Processing settings field is now hidden in the inspector for `SimulationEnvironment`.

### Deprecated

- Deprecated the depth subsystem abstraction, `XRDepthSubsystem` and `XRDepthSubsystemDescriptor`, in favor of `XRPointCloudSubsystem` and `XRPointCloudSubsystemDescriptor` respectively. This is just a rename of the subsystem without any significant changes to the APIs. Unity's API Updater should automatically convert any deprecated depth subsystem API references to the point cloud subsystem APIs when the project is loaded into the Editor again. See migration guide for more details.
  - `XRDepthSubsystem` renamed to `XRPointCloudSubsystem`
  - `XRDepthSubsystemDescriptor` renamed to `XRPointCloudSubsystemDescriptor`

### Fixed

- Fixed error loading AR Environment view icon on first domain load.
- Fixed issue with simulated image tracking using the wrong vector for checking image direction.
- Fixed a bug when the vertex count in `SimulationMeshSubsystem` could overflow beyond the limit of 16-bit indexing for large simulation environments. The index format now always uses 32-bit indexing to avoid the issue.
- Fixed `MissingReferenceException` accessing camera when stopping simulation session subsystem.
- Fixed error importing sample environments after downloading environments package through AR Environment toolbar.
- Fixed navigation keys working in simulation even when right mouse button wasn't pressed.
- Fixed an issue in simulation where the camera starts at the `XROrigin` instead of the simulation environment's specified starting pose.
- Fixed [issue 960](https://github.com/Unity-Technologies/arfoundation-samples/issues/960) where `ARPointCloudManager.Append` could incorrectly throw an `ArgumentException`. For developers with custom implementations of `XRRaycastSubsystem.Provider` which do not support raycasting with an arbitrary ray, fallback raycasts including hits from point clouds will now correctly return all values.
- Fixed [issue 963](https://github.com/Unity-Technologies/arfoundation-samples/issues/963) where `ARRaycastManager.RaycastFallback` would sometimes return incomplete results. Developers with custom implementations of `XRRaycastSubsystem.Provider` which do not support raycasting with an arbitrary ray will now see correct results from `ARRaycastManager.Raycast(Ray, TrackableType, Allocator)`.
- Fixed graphics library error caused when binding a Unity texture object to a native texture object when their mipmap settings do not match.
- Fixed an issue where recompiling scripts during Play Mode could cause memory leaks if `ARPlaneManager` or `ARPointCloudManager` were present in the scene. XR Simulation does not support script recompilation while playing, but now if a recompilation occurs in Play Mode, AR Foundation will not leak any memory.

## [5.0.0-pre.9] - 2022-03-01

### Added

- Simulation loads an environment prefab from Simulation Settings.
- Added support for a new [OcclusionPreferenceMode.NoOcclusion](xref:UnityEngine.XR.ARSubsystems.OcclusionPreferenceMode) mode that, when set, disables occlusion rendering on the camera background when using [ARCameraBackground](xref:UnityEngine.XR.ARFoundation.ARCameraBackground) and [AROcclusionManager](xref:UnityEngine.XR.ARFoundation.AROcclusionManager).
- Added simulation setting to turn the navigation off.
- Added anchor visualization to the [ARDebugMenu](xref:arfoundation-debug-menu).

### Changed

- Changed the string "People Occlusion" to "Human Occlusion" in [Feature](xref:UnityEngine.XR.ARSubsystems.Feature) so that it matches the documentation.

### Fixed

- Fixed [issue 1392753](https://issuetracker.unity3d.com/issues/flickering-slash-frozen-textures-when-ar-occlusion-manager-is-disabled) where occlusion texture would remain frozen instead of being cleared when the occlusion manager is disabled.
- Fixed issue where sliders would slide even when not `interactable` in the [ARDebugMenu](xref:arfoundation-debug-menu).

## [5.0.0-pre.8] - 2022-02-09

### Added

- Added a configuration menu to the [ARDebugMenu](xref:arfoundation-debug-menu) that will help in visualizing the currently active [Configuration](xref:UnityEngine.XR.ARSubsystems.Configuration) for the session and other available configurations for the current device.
- Work in progress: AR Simulation in XR Plug-in Management; initial support for camera movement and simulation environment.

## [5.0.0-pre.7] - 2021-12-10

### Fixed

- Fixed [issue 1353859](https://issuetracker.unity3d.com/issues/ar-each-time-an-arface-is-added-three-new-gameobjects-are-created-in-the-scene-and-never-destroyed): During face tracking, each `ARFace` may create three additional GameObjects to represent the left eye, right eye, and fixation point. Previously, this would also incorrectly create three additional, superfluous GameObjects at the origin. These additional GameObjects are no longer created.

## [5.0.0-pre.6] - 2021-11-17

### Deprecated

- `ARSessionOrigin` is now deprecated. Use [XROrigin](xref:Unity.XR.CoreUtils.XROrigin) from the XR Core Utilities package instead.
- `ARPoseDriver` is now deprecated. Use [TrackedPoseDriver](https://docs.unity3d.com/Packages/com.unity.inputsystem@1.1/api/UnityEngine.InputSystem.XR.TrackedPoseDriver.html) from the Input System package instead.

## [5.0.0-pre.5] - 2021-10-28

### Added

- Added [ARDebugMenu](xref:UnityEngine.XR.ARFoundation.ARDebugMenu) that will help in visualizing the location of the [XROrigin](xref:Unity.XR.CoreUtils.XROrigin), the current FPS, tracking state, and some trackables. See the [manual entry for AR Debug Menu](xref:arfoundation-debug-menu) for more information.
- Added support for new [XRMeshSubsystem](xref:UnityEngine.XR.XRMeshSubsystem) interface available in 2021.2, which allows providers to specify a separate transform for each mesh.

### Changed

- The AR Subsystems package (`com.unity.xr.arsubsystems`) has been combined with this package (`com.unity.xr.arfoundation`). The AR Subsystems package has been deprecated, and you should not use or depend on it.
- The minimum Unity version for this package is now 2021.2.

### Deprecated

- Deprecated the `XRSubsystem`. If you implement a custom subsystem by extending `XRSubsystem` then update it to use [SubsystemWithProvider](xref:UnityEngine.SubsystemsImplementation.SubsystemWithProvider) instead. This is the new Subsystem base class in Unity core. See the migration guide for details.

### Removed

- Removed deprecated APIs:
  - `UnityEditor.XR.ARSubsystems.InternalBridge` - this was used to get a texture's original source dimensions. There is now a built-in function [TextureImporter.GetSourceTextureWidthAndHeight](xref:UnityEditor.TextureImporter.GetSourceTextureWidthAndHeight(System.Int32&,System.Int32&)) that provides the same functionality.
  - "AR Reference Point" APIs were deprecated and renamed to "AR Anchor" several releases ago. In this release, the following classes have been removed:
    - `ARReferencePoint`
    - `ARReferencePointManager`
    - `ARReferencePointsChangedEventArgs`
    - `XRReferencePoint`
    - `XRReferencePointSubsystem`
    - `XRReferencePointSubsystemDescriptor`
- Removed conditional dependency on the deprecated Lightweight Render Pipeline (LWRP) package. Any dependency on LWRP package should be replaced with URP package.

### Fixed

- [ARMeshManager](xref:UnityEngine.XR.ARFoundation.ARMeshManager) no longer throws `ArgumentNullException`s ("Value cannot be null") when exiting play mode in the editor.
- Fixed [issue 1346735](https://issuetracker.unity3d.com/issues/arfoundation-error-cs0246-is-thrown-when-particle-system-built-in-package-is-removed): Removing the built-in particle system module results in a compilation error due to a hard dependency. Now the dependency is explicitly defined in the package which ensures that the built-in particle system module is enabled in the project.
- Fixed an issue where the built-in UI module and the UGUI package can be removed which results in a compilation error due to hard dependencies. Now the dependencies are explicitly defined in the package which ensures that the UI built-in module and the UGUI package are enabled in the project.
- Fixed [issue 878](https://github.com/Unity-Technologies/arfoundation-samples/issues/878) where `XROcclusionSubsystem` would use `Provider.environmentDepthCpuImageApi` instead of `Provider.environmentDepthConfidenceCpuImageApi` when acquiring the Environment Depth Confidence CPU Image. This did not affect the provider implementations of Google ARCore and Apple ARKit packages because these providers use singleton `XRCpuImage.Api` for all CPU image types. However, it could be an issue for a custom AR provider that uses different instances of `XRCpuImage.Api` for different CPU image types.

## [4.2.0] - 2021-08-11

No changes

## [4.2.0-pre.12] - 2021-07-08

### Added

- Added support for new [XRMeshSubsystem](xref:UnityEngine.XR.XRMeshSubsystem) interface available in 2021.2, which allows providers to specify a separate transform for each mesh.
- Added methods to get the [raw](xref:UnityEngine.XR.ARFoundation.AROcclusionManager.TryAcquireRawEnvironmentDepthCpuImage(UnityEngine.XR.ARSubsystems.XRCpuImage@)) and [smoothed](xref:UnityEngine.XR.ARFoundation.AROcclusionManager.TryAcquireSmoothedEnvironmentDepthCpuImage(UnityEngine.XR.ARSubsystems.XRCpuImage@)) depth images independently.
- Added a [depthSensorSupported](xref:UnityEngine.XR.ARSubsystems.XRCameraConfiguration.depthSensorSupported) flag to the `XRCameraConfiguration` to indicate whether or not a depth sensor is supported by the camera configuration.

### Fixed

- Fixed a `NullReferenceException` when accessing mesh information from an [ARFace](xref:UnityEngine.XR.ARFoundation.ARFace) in the Editor. The exception was thrown from ``Unity.Collections.NativeArray`1[T].CheckElementReadAccess``.

## [4.2.0-pre.10] - 2021-06-28

No changes

## [4.2.0-pre.9] - 2021-05-27

No changes

## [4.2.0-pre.8] - 2021-05-20

### Changed

- [Environment depth temporal smoothing](xref:UnityEngine.XR.ARFoundation.AROcclusionManager.environmentDepthTemporalSmoothingRequested) now defaults to true, which is more consistent with the behavior prior to the introduction of this option.

## [4.2.0-pre.7] - 2021-05-13

### Added

- Add support for temporal smoothing of the environment depth image. See [AROcclusionManager.environmentDepthTemporalSmoothingRequested](xref:UnityEngine.XR.ARFoundation.AROcclusionManager.environmentDepthTemporalSmoothingRequested).

### Fixed

- Fixed incorrect validation in [ARMeshManager](xref:UnityEngine.XR.ARFoundation.ARMeshManager) which prevented its use in a prefab.

## [4.2.0-pre.5] - 2021-04-07

### Fixed

- Fixed [warning messages regarding cameraDepthTarget when using URP rendering](https://issuetracker.unity3d.com/issues/urp-ar-foundation-warning-message-regarding-cameradepthtarget-with-urp-slash-ar-foundation-projects) issue.
- Fixed [camera background doesn't work when stacking cameras with URP rendering](https://issuetracker.unity3d.com/issues/arfoundation-arkit-ios-urp-arbackgroundrenderreature-doesnt-work-correctly-when-stacking-overlay-cameras) issue.
- Fixed [enabling depth texture causes the camera to render black](https://issuetracker.unity3d.com/issues/ios-ar-foundation-urp-enabling-depth-texture-causes-the-camera-to-render-black) issue.
- Fixed an issue which caused [black reflections on iOS when using AREnvironmentProbeManager](https://github.com/Unity-Technologies/arfoundation-samples/issues/749).

## [4.2.0-pre.4] - 2021-03-19

### Fixed

- Clarified documentation for [ARCameraManager.TryGetInstrincis](xref:UnityEngine.XR.ARFoundation.ARCameraManager.TryGetIntrinsics(UnityEngine.XR.ARSubsystems.XRCameraIntrinsics@)).

## [4.2.0-pre.3] - 2021-03-15

No changes

## [4.2.0-pre.2] - 2021-03-03

### Added

- Added options to the [ARPlaneMeshVisualizer component](xref:UnityEngine.XR.ARFoundation.ARPlaneMeshVisualizer) to control when MeshRenderer and LineRenderer components should be enabled. See
  - [ARPlaneMeshVisualizer.trackingStateVisibilityThreshold](xref:UnityEngine.XR.ARFoundation.ARPlaneMeshVisualizer.trackingStateVisibilityThreshold)
  - [ARPlaneMeshVisualizer.hideSubsumed](xref:UnityEngine.XR.ARFoundation.ARPlaneMeshVisualizer.hideSubsumed)

### Changed

- Added description for occlusion on the main AR Foundation manual page, and edit the human segmentations description.
- The [ARSession](xref:UnityEngine.XR.ARFoundation.ARSession) optionally sets the application's `vSyncCount` and `targetFrameRate` (see [matchFrameRateRequested](xref:UnityEngine.XR.ARFoundation.ARSession.matchFrameRateRequested)). In earlier versions, the original values were not restored when the ARSession was disabled. The behavior has changed so that the original values are restored when the ARSession disabled if the frame rate was set while the ARSession was enabled.
- Updated [XR Plug-in Management](https://docs.unity3d.com/Packages/com.unity.xr.management@4.0) dependency to 4.0.
- The minimum Unity version for this package is now 2020.3.

### Fixed

- Added missing icon to the [AROcclusionManager](xref:UnityEngine.XR.ARFoundation.AROcclusionManager).
- Replaced uses of [PostProcessScene](xref:UnityEditor.Callbacks.PostProcessSceneAttribute) attribute with [IProcessSceneWithReport](xref:UnityEditor.Build.IProcessSceneWithReport) callback mechanism. This prevents scene hashes from changing when adding the AR Foundation package.
- Added `MODULE_URP_10_OR_NEWER` and updated use of obsolete `ScriptableRenderer.cameraDepth` API to fix issues related to API upgrades that occur in builds with URP 10.0 and above

## [4.1.3] - 2021-01-05

### Changed

- The [ARCameraBackground](xref:UnityEngine.XR.ARFoundation.ARCameraBackground) component now sets the camera's [field of view](xref:UnityEngine.Camera.fieldOfView). Because the `ARCameraBackground` already overrides the camera's [projection matrix](xref:UnityEngine.Camera.projectionMatrix), this has no effect on ARFoundation. However, any code that reads the camera's [fieldOfView](xref:UnityEngine.Camera.fieldOfView) property will now read the correct value.
- Minor documentation formatting fixes.
- Update the inspector for the ARSession component to include a help box describing the function of the [Match Frame Rate](xref:UnityEngine.XR.ARFoundation.ARSession.matchFrameRateRequested) option.

## [4.1.1] - 2020-11-11

### Changed

- Released package for Unity 2021.1

## [4.1.0-preview.13] - 2020-11-09

### Fixed

- Remove fix made in 4.1.0-preview.10 for URP 10+ rendering. URP 10 now has a proper fix for this issue.

## [4.1.0-preview.12] - 2020-11-02

### Fixed

- Trackable managers no longer attempt to query subsystems for trackable changes when the subsystems are stopped. This fixes the console error that will occur with MagicLeap:
<pre>
InvalidOperationException: Can't call "GetChanges" without "Start"ing the anchor subsystem!
</pre>

## [4.1.0-preview.11] - 2020-10-22

### Added

- Added a new extension method [ScheduleAddImageWithValidationJob](xref:UnityEngine.XR.ARFoundation.MutableRuntimeReferenceImageLibraryExtensions.ScheduleAddImageWithValidationJob(UnityEngine.XR.ARSubsystems.MutableRuntimeReferenceImageLibrary,UnityEngine.Texture2D,System.String,System.Nullable{System.Single},Unity.Jobs.JobHandle)) for the [MutableRuntimeReferenceImageLibrary](xref:UnityEngine.XR.ARSubsystems.MutableRuntimeReferenceImageLibrary) which adds new reference images to a reference library only after validating that the new reference image is suitable for image tracking. The new method returns a new type [AddReferenceImageJobState](xref:UnityEngine.XR.ARSubsystems.AddReferenceImageJobState) which you can use to determine whether the image was successfully added.

### Changed

- **Anchors:** Previously, [ARAnchors](xref:UnityEngine.XR.ARFoundation.ARAnchor) were added and removed by calling `AddAnchor` and `RemoveAnchor`, respectively. Now, you can add an anchor by simply adding an `ARAnchor` component to any GameObject, e.g., by calling [AddComponent](xref:UnityEngine.GameObject.AddComponent(System.Type)). The GameObject may exist anywhere in your scene hierarchy; it need not be under the [ARSessionOrigin](xref:UnityEngine.XR.ARFoundation.ARSessionOrigin). Similarly, remove an anchor by [destroying](xref:UnityEngine.Object.Destroy(UnityEngine.Object)) the `ARAnchor` component (or its GameObject). See the [manual entry for anchors](xref:arfoundation-anchors) for more details.
- **Environment Probes:** Previously, [environment probes](xref:UnityEngine.XR.ARFoundation.AREnvironmentProbe) were added and removed by calling `AddEnvironmentProbe` and `RemoveEnvironmentProbe`, respectively. Now, you can add an anchor by simply adding an `AREnvironmentProbe` component to any GameObject, e.g., by calling [AddComponent](xref:UnityEngine.GameObject.AddComponent(System.Type)). The GameObject may exist anywhere in your scene hierarchy; it need not be under the [ARSessionOrigin](xref:UnityEngine.XR.ARFoundation.ARSessionOrigin). Similarly, remove an environment probe by [destroying](xref:UnityEngine.Object.Destroy(UnityEngine.Object)) the `AREnvironmentProbe` component (or its GameObject). See the [manual entry for environment probes](xref:arfoundation-environment-probes) for more details.

### Fixed

- Fixed in an incorrect `Debug.Assert` regarding a texture descriptor changing from `None` to something other than `None`. A typical error message (only seen in Development Builds) was
<pre>
Texture descriptor dimension should not change from None to Tex2D.
</pre>
- Fix a null reference exception in the occlusion manager when setting the environment depth mode or occlusion preference mode when the device does not support the occlusion subsystem.

## [4.1.0-preview.10] - 2020-10-12

### Changed

- Changed internal uses of [Debug.Assert](xref:UnityEngine.Debug.Assert(System.Boolean,System.Object)) to a custom version that does not allocate the message string unless the assert fails. This reduces per-frame GC allocations when `UNITY_ASSERTIONS` are enabled (typically in development builds).
- Update [XR Plug-in Management](https://docs.unity3d.com/Packages/com.unity.xr.management@3.2) to 3.2.16.

### Fixed

- Minor documentation fixes.
- Fix an issue with background rendering with URP 10+ rendering with a Final Blit pass.

## [4.1.0-preview.9] - 2020-09-25

### Added

- Added new sections in the manual documentation for image tracking and anchors.
- Added a [trackable](xref:UnityEngine.XR.ARFoundation.ARRaycastHit.trackable) property to the [ARRaycastHit](xref:UnityEngine.XR.ARFoundation.ARRaycastHit) which will refer to the [ARTrackable](xref:UnityEngine.XR.ARFoundation.ARTrackable) hit by the raycast, or `null` if no trackable was hit.

### Fixed

- Fix several documentation links.
- Fix [AROcclusionManager](xref:UnityEngine.XR.ARFoundation.AROcclusionManager)'s handling of depth when non-unit scale is applied.

## [4.1.0-preview.7] - 2020-08-26

### Changed

- Added a warning when an `ARSession` is used in a scene (or scenes), but no providers are selected in [XR Plug-in Management](https://docs.unity3d.com/Packages/com.unity.xr.management@3.2) for the current build platform.

### Fixed

- Updated "Copying the Camera Texture to a Render Texture when accessing the camera image on the GPU" documentation to use a '[Command Buffer](xref:UnityEngine.Rendering.CommandBuffer)' instead of a `Graphics.Blit()` to fix an issue where blit would not work on certain devices.
- Fixed a `NullReferenceException` which would happen if you invoked [`ARSession.CheckAvailability()`](xref:UnityEngine.XR.ARFoundation.ARSession.CheckAvailability) when the ARSession's GameObject was disabled and had never been enabled.

## [4.1.0-preview.6] - 2020-07-27

No changes

## [4.1.0-preview.5] - 2020-07-16

### Changed

- Updated "Configuring the AR Camera background using a Scriptable Render Pipeline" documentation for further clarity on setup steps.
- Added documentation for the `ARMeshManager`.

### Fixed

- The choice of whether to use the legacy or Universal render pipeline was based on an incorrect GraphicsSettings parameter (`renderPipelineAsset` instead of `currentRenderPipeline`). This meant that certain quality settings may not have been respected properly.
- Fixed a bug where it was possible for the ARSession component to set the [Application.targetFrameRate](xref:UnityEngine.Application.targetFrameRate) even when [`matchFrameRateRequested`](xref:UnityEngine.XR.ARFoundation.ARSession.matchFrameRateRequested) was `false`.

## [4.1.0-preview.3] - 2020-07-09

### Changed

- Update [XR Plug-in Management](https://docs.unity3d.com/Packages/com.unity.xr.management@3.2) to 3.2.13.

### Fixed

- Minor documentation fixes.

## [4.1.0-preview.2] - 2020-06-24

### Changed

- Updating the documentation for new package versions.

## [4.1.0-preview.1] - 2020-06-23

### Added

- Add support for environment depth through the AROcclusionManager/XROcclusionSubsystem.

### Changed

- Minimum Unity version for this package is now 2019.4.

## [4.0.2] - 2020-05-29

### Added

- The `ARCameraManager` now invokes `XRCameraSubsystem.OnBeforeBackgroundRender` immediately before rendering the camera background.
- Added a helper utility, `LoaderUtility`, for interacting with `XR Management` and added a section to the migration guide explaining how to use it.

### Changed

- Changed `XRCameraImage` to `XRCpuImage` along with APIs that used this type (e.g., `ARCameraManager.TryGetLatestImage`). See the migration guide for more details.
- The `ARMeshManager` no longer creates and destroys an [`XRMeshSubsystem`](https://docs.unity3d.com/ScriptReference/XR.XRMeshSubsystem.html). Instead, it relies on [XR Management](https://docs.unity3d.com/Packages/com.unity.xr.management@3.2/manual/index.html) to create and destroy the subsystem. The `ARMeshManager` still starts and stops it.

### Fixed

- Fixed a bug which could throw an `ArgumentNullException`, typically on application shutdown:
    ```
    ArgumentNullException: Value cannot be null.
    Parameter name: _unity_self
    ```

## [4.0.0-preview.3] - 2020-05-04

### Added

- Add support for tracked raycasts. A tracked raycast is repeated and updated automatically. See [ARRaycastManager.AddRaycast](xref:UnityEngine.XR.ARFoundation.ARRaycastManager.AddRaycast*).
- `ARCameraFrameReceivedEventArgs` now provides a camera grain texture along with an associated intensity value which can be used to add image noise characteristics to virtual content. The usage of these properties may vary by platform, so please consult the documentation of the specific provider plug-in when using this feature.

### Changed

- Updating dependency on com.unity.xr.management to 3.2.10.

### Fixed

- Fixed all broken or missing scripting API documentation.

## [4.0.0-preview.1] - 2020-02-26

### Added

- Improved performance of face mesh updates by using the [new mesh APIs in 2019.3 which accept NativeArrays](xref:UnityEngine.Mesh.SetVertices(Unity.Collections.NativeArray`1<T>,System.Int32,System.Int32)). This avoids a copy of the `NativeArray` to `List`.

### Changed

- See the Migration Guide.
- AR Foundation now relies on [XR Management](https://docs.unity3d.com/Packages/com.unity.xr.management@3.2/manual/index.html) to initialize subsystems. If your project's configuration does not enable an XR Loader appropriate for your target platforms then the underlying subsystems AR Foundation depends on will not be available. Previously AR Foundation would attempt to initialize subsystems itself in the absence of a valid XR Management configuration.

## [3.1.3] - 2020-04-13

### Fixed

- The documentation for the `ARFace` scripting API for accessing left eye, right eye, and fixation point incorrectly referred to a nullable value type, when in fact the returned type is a [Transform](xref:UnityEngine.Transform). This has been fixed.
- Eliminating shader compiler errors that started with Unity 2020.1 and that originate from the Apple ARKit package.

## [3.1.0-preview.8] - 2020-03-12

No changes

## [3.1.0-preview.7] - 2020-03-03

### Fixed

- Patched a memory leak by destroying the camera textures when the camera manager is disabled.

## [3.1.0-preview.6] - 2020-01-21

### Fixed

- Fixed memory leak when accessing the `humanStencilTexture` and `humanDepthTexture` properties of the `AROcclusionManager`.

## [3.1.0-preview.4] - 2020-01-16

### Added

- Updated documentation.

## [3.1.0-preview.3] - 2019-12-20

### Added

- Added support for HDR light estimation to ARCameraManager.
- Added script updater support for facilitating the rename of Reference Points to Anchors

### Fixed

- Fix `HelpURL`s on `MonoBehaviour`s to point to the 3.1 version of the documentation.
- Added `FormerlySerializedAs` to `ARAnchorManager.m_AnchorPrefab` field to preserve any prefab specified when it was the `ARReferencePointManager`.
- Fixed issue that broke the camera background rendering when URP post-processing was enabled on the AR camera.

## [3.1.0-preview.1] - 2019-11-21

### Added

- Added the new [AROcclusionManager](https://docs.unity3d.com/Packages/com.unity.xr.arfoundation@3.1/api/UnityEngine.XR.ARFoundation.AROcclusionManager.html) with human segmentation functionality (on some iOS hardware).

## [3.0.1] - 2019-11-18

### Changed

- Renaming the concept of `Reference Points` to `Anchors`. The Unity script updater should convert any references to `ARReferencePointManager`, `ARReferencePoint`, and `ARReferencePointsChangedEventArgs` the next time the project is loaded into the Editor.

### Fixed

- Removed references to LWRP from the documentation.

## [3.0.0-preview.6] - 2019-11-14

### Changed

- The following virtual methods on the `ARCameraBackground` have been removed:
  - `ConfigureLegacyRenderPipelineBackgroundRendering`
  - `TeardownLegacyRenderPipelineBackgroundRendering`

  Previously, `ConfigureLegacyRenderPipelineBackgroundRendering` configured a `CommandBuffer` and added the command buffer to the camera. If you had overriden this method previously, you can override the `legacyCameraEvents` property to specify the camera events which use the CommandBuffer, and `ConfigureLegacyCommandBuffer(CommandBuffer)` to configure the command buffer. There is no need to override `TeardownLegacyRenderPipelineBackgroundRendering` anymore because the `ARCameraBackground` remembers which `CameraEvent`s the buffer was added to so it can remove them later.

### Fixed

- Fixed an issue which could cause the background camera texture to stop functioning correctly on certain devices running OpenGLES3.
- Previously, when using LWRP or UniversalRP, the requested culling mode was ignored. This resulted in an incorrect culling mode when using the front facing camera with ARCore (e.g., during face detection). This has been fixed.

## [3.0.0-preview.4] - 2019-10-22

### Added

- Querying the [`ARCameraManager`'s `focusMode`](https://docs.unity3d.com/Packages/com.unity.xr.arfoundation@3.1/api/UnityEngine.XR.ARFoundation.ARCameraManager.html#UnityEngine_XR_ARFoundation_ARCameraManager_focusMode) will return the actual camera focus value rather than a cached value.
- Added `classification` property on `ARPlane` which may return contextual information about planes. See [PlaneClassification](https://docs.unity3d.com/Packages/com.unity.xr.arsubsystems@3.1/api/UnityEngine.XR.ARSubsystems.PlaneClassification.html) for the list of all possible classifications.
- Added `supportsClassification` property to [XRPlaneSubsystemDescriptor](https://docs.unity3d.com/Packages/com.unity.xr.arsubsystems@3.1/api/UnityEngine.XR.ARSubsystems.XRPlaneSubsystemDescriptor.html).
- Add getter for the current AR frame rate to the `ARSession`. See [`ARSession.frameRate`](https://docs.unity3d.com/Packages/com.unity.xr.arfoundation@3.1/api/UnityEngine.XR.ARFoundation.ARSession.html#UnityEngine_XR_ARFoundation_ARSession_frameRate).
- [`ARFace.supportedFaceCount`](https://docs.unity3d.com/Packages/com.unity.xr.arfoundation@3.1/api/UnityEngine.XR.ARFoundation.ARFaceManager.html#UnityEngine_XR_ARFoundation_ARFaceManager_supportedFaceCount) would throw if face tracking was not supported. Now it returns 0.

### Fixed

- Fixed an issue with the `ARSessionOrigin` which could produce incorrect behavior with non-identity transforms.
- [`ARPlane.center`](https://docs.unity3d.com/Packages/com.unity.xr.arfoundation@3.1/api/UnityEngine.XR.ARFoundation.ARPlane.html#UnityEngine_XR_ARFoundation_ARPlane_center) was computed incorrectly (though the result was close to the correct answer). This has been fixed.

## [3.0.0-preview.3] - 2019-09-26

### Added

- If ["match frame rate"](https://docs.unity3d.com/Packages/com.unity.xr.arfoundation@3.1/api/UnityEngine.XR.ARFoundation.ARSession.html#UnityEngine_XR_ARFoundation_ARSession_matchFrameRate) is enabled, the `ARSession` now checks for changes to the recommended frame rate each frame.

### Changed

- Some properties on `ARPointCloud` changed from `NativeArray`s to nullable `NativeSlice`s. See the migration guide for more details.
- The `ARFaceManager.supported` property has been removed. If face tracking is not supported, the manager's subsystem will be null. This was done for consistency as no other manager has this property. If a manager's subsystem is null after enabling the manager, that generally means the subsystem is not supported.

### Fixed

- Fixed a typo in Face Tracking documentation which incorrectly referred to planes instead of faces. Also updated the screenshot of the ARFaceManager to reflect the "Maximum Face Count" field.

## [3.0.0-preview.2] - 2019-09-05

### Added

- Converted dependency on Legacy Input Helpers package to optional dependency.  ARFoundation will continue to support the use of [TrackedPoseDriver](https://docs.unity3d.com/2018.3/Documentation/ScriptReference/SpatialTracking.TrackedPoseDriver.html) and the `UnityEngine.SpatialTracking` namespace but there is no longer a dependency on that package.  ARFoundation can instead use the `ARTrackedPoseDriver` self-contained component to surface the device's pose.

### Fixed

- Fix issue where having the camera clearFlags property set to Skybox would break background rendering.
- Fix issue where screen would flash green before the first camera frame was received.

## [3.0.0-preview.1] - 2019-08-21

### Added

- Added support for eye tracking.
- Added support for [XRParticipantSubsystem](https://docs.unity3d.com/Packages/com.unity.xr.arsubsystems@3.1/manual/participant-subsystem.html), which can track other users in a multi-user collaborative session.
- Added support for exposure duration
- Added support for exposure offset
- Add support for Lightweight Render Pipeline and Universal Render Pipeline.
- Add support for height scale estimatation for the 3D human body subsystem.

### Added

- Update the Legacy Input Helpers package to 1.3.7. This has no impact on existing functionality in ARFoundation, but should help with compatibility when using other packages.
- Add `IEquatable` to `TrackableCollection`.
- Previously, the `ARTrackedImageManager` and `ARTrackedObjectManager` would throw an exception if enabled without a valid reference library. These managers no longer throw; now, they disable themselves. This makes it possible to add one of these managers at runtime, since Unity will automatically invoke `OnEnable` before you have a chance to set a valid reference library. If you create one of these managers at runtime, you will need to set a valid reference library and then re-enable it.

### Fixed

- Fixed the issue where native providers were not being reinstantiated after being destroyed when loading/reloading a new scene.

## [2.2.0-preview.3] - 2019-07-16

### Added

- Added support for [XR Management](https://docs.unity3d.com/Packages/com.unity.xr.management@2.0/manual/index.html).
- Add support for `ARSession.notTrackingReason`.
- Add an option to synchronize the Unity frame with the AR session's update. See `ARSession.matchFrameRate`.
- Add an `ARMeshManager` to interface with the [`XRMeshSubsystem`](https://docs.unity3d.com/ScriptReference/Experimental.XR.XRMeshSubsystem.html). This is useful for XR Plug-ins that can generate meshes at runtime.

### Changed

- Previously, a trackable manager's changed event (e.g., `ARPlaneSubsystem.planesChanged`) was invoked every frame even if nothing had changed. Now, it is only invoked on frames when a change has occurred.

## [2.2.0-preview.2] - 2019-06-05

### Added

- Adding support for ARKit 3 functionality: Human pose estimation, human segmentation images, session collaboration, multiple face tracking, and tracking a face (with front camera) while in world tracking (with rear camera).

## [2.1.0-preview.4] - 2019-06-03

### Added

- Added a convenience method `ARTrackableManager.SetTrackablesActive(bool)` which will call `SetActive` on each trackable's `GameObject`. This is useful, for example, to disable all `ARPlane`s after disabling the `ARPlaneManager`.
- Fix NativeArray handling when `ENABLE_UNITY_COLLECTIONS_CHECKS` is set. This fixes an issue when running ARFoundation in the Editor. This is not set in the Player, so it is not an issue when running on device.

## [2.1.0-preview.3] - 2019-05-22

### Fixed

- Fix documentation links.

## [2.1.0-preview.2] - 2019-05-07

### Added

- Add support for image tracking (`XRImageTrackingSubsystem`).
- Add support for environment probes (`XREnvironmentProbeSubsystem`).
- Add support for face tracking (`XRFaceSubsystem`).
- Add support for object tracking (`XRObjectTrackingSubsystem`).

## [2.0.1] - 2019-03-05

### Changed

- See the Migration Guide.

### Fixed

- Add dependency on Legacy Input Helpers, which were moved from Unity to a package in 2019.1.

## [1.0.0-preview.22] - 2018-12-13

### Fixed

- Fix package dependency

## [1.0.0-preview.21] - 2018-12-13

### Added

- Added Face Tracking support:  `ARFaceManager`, `ARFace`, `ARFaceMeshVisualizer` and related scripts. See documentation for usage.

### Added

- Plane detection modes: Add ability to selectively enable detection for horizontal, vertical, or both types of planes. The `ARPlaneManager` includes a new setting, which defaults to both.
- Add support for setting the camera focus mode. Added a new component, `ARCameraOptions`, which lets you set the focus mode.

### Changed

- The light estimation option, which was previously on the `ARSession` component, has been moved to the new `ARCameraOptions` component.

## [1.0.0-preview.20] - 2018-11-06

### Added

- Support reference points reported without a corresponding `TryAddReferencePoint` call. This handles reference points that are added by some other means, e.g., loaded from a serialized session.

## [1.0.0-preview.19] - 2018-10-10

### Added

- Added support for `XRCameraExtensions` API to get the raw camera image data on the CPU. See the [manual documentation](https://docs.unity3d.com/Packages/com.unity.xr.arfoundation@1.0/manual/cpu-camera-image.html) for more information.

## [1.0.0-preview.18] - 2018-09-13

### Added

- Added `ARPlane.normal` to get the `ARPlane`'s normal in world space.

### Added

- Added LWRP support by allowing `ARCameraBackground` to use a background renderer that overrides the default functionality.  This works in conjunction with some *LWRPSupport* files (see [arfoundation-samples](https://github.com/Unity-Technologies/arfoundation-samples)) that will live in your LWRP project.

### Changed

- The `ARPlaneManager`, `ARPointCloudManager`, and `ARReferencePointManager` all instantiate either prefabs that you specify or `GameObject`s with at least an `ARPlane`, `ARPointCloud`, or `ARReferencePoint`, respectively, on them. The instantiated `GameObject`'s layer was set to match the `ARSessionOrigin`, overwriting the layer specified in the prefab. This has been changed so that if a prefab is specified, no changes to the layer are made. If no prefab is specified, then a new `GameObject` is created, and its layer will match that of the `ARSessionOrigin`'s `GameObject`.

### Fixed

- The `ARPlaneMeshVisualizer` did not disable its visible components (`MeshRenderer` and `LineRenderer`) when disabled. This has been fixed.

## [1.0.0-preview.17] - 2018-08-02

### Fixed

- Add `FormerlySerializedAs` attribute to serialized field changes to `ARCameraBackground`.

## [1.0.0-preview.16] - 2018-07-26

### Changed

- Removed static constructor from `ARSubsystemManager`. This allows access to the manager without forcing the creation of the subsystems, making the initialization more flexible.
- The API for overriding the material has been refactored. Previously, a custom material could be set with the `ARCameraBackground.material` setter, but this might be overwritten later if the option to override was disabled.
- Rename: `overrideMaterial` is now `useCustomMaterial`
- New member: `customMaterial`
- The following properties are now private:
  - `material` setter (getter is still public)
  - `backgroundRenderer`
- Use the `ARCameraBackground.material` getter to get the currently active material.

### Fixed

- `ARPlane.vertexChangedThreshold` is no longer allowed to be negative.
- The `ARCameraBackground` component did not reset the projection matrix on disable, leading to stretching or other distortion. This has been fixed.
- The `ARCameraBackground` component did not properly handle an overriden material. This has been fixed (see API Changes below).
- The `ARPlaneMeshGenerators` was meant to generate a triangle fan about the center of the plane. However, indices were instead generated as a fan about one of the bounary points. The visual result is similar, but can lead to long thin triangles. This has been fixed to use the plane's center point as intended.
- Update for compatibility with 2018.3
- If the `ARPlaneMeshVisualizer` has a `LineRenderer` on it, then it will be scaled to match the `ARPlane`'s scale, making the visual width invariant under differing `ARSessionOrigin` scales.
- When the `ARPointCloudManager` instantiated a point cloud prefab, it did not change its transform. If it was not identity, then feature points would appear in unexpected places. It now instantiates the point cloud prefab with identity transform.
- The menu item "GameObject > XR > AR Default Point Cloud" created a `GameObject` which used a particle system whose "Scaling Mode" was set to "Local". If used as the `ARPointCloudManager`'s point cloud prefab, this would produce odd results when the `ARSessionOrigin` was scaled. The correct setting is "Hierarchy", and the utility now creates a particle system with the correct setting.

## [1.0.0-preview.14] - 2018-07-17

### Added

- Added `ARSession.Reset()` to destroy the current AR Session and establish a new one. This destroys all trackables, such as planes.
- Added an `ARSubsystemManager.sessionDestroyed` event. The `ARPlaneManager`, `ARPointCloudManager`, and `ARReferencePointManager` subscribe to this event, and they remove their trackables when the `ARSession` is destroyed.

### Fixed

- Fixed a bug in the `ARCameraBackground` which would not render the camera texture properly if the `ARSession` had been destroyed and then recreated or if the `ARCameraBackground` had been disabled and then re-enabled.
- `ARSubsystemManager.systemState`'s setter was not private, allowing user code to change the system state. The setter is now private.
- `ARPlane.trackingState` returned a cached value, which was incorrect if the `ARSession` was no longer active.

## [1.0.0-preview.13] - 2018-07-03

### Added

- Added a getter on the `ARPointCloudManager` for the instantiated `ARPointCloud`.
- Added UVs to the `Mesh` generated by the `ARPlaneMeshVisualizer`.
- Added a `meshUpdated` event to the `ARPlaneMeshVisualizer`, which lets you customize the generated `Mesh`.
- Added AR Icons.

### Changed

- Refactored out plane mesh generation functionality into a new static class `ARPlaneMeshGenerators`.

### Fixed

- Fixed a bug where point clouds did not stop rendering when disabled.

## [1.0.0-preview.12] - 2018-06-14

### Added

- Add color correction value to `LightEstimationData`.
- Add availability and AR install support

### Changed

- Improve lifecycle reporting: remove public members `ARSubsystemManager.availability` and `ARSubsystemManager.trackingState`. Combine with `ARSubsystemManager.systemState` and the public event `ARSubsystemManager.systemStateChanged`.
- Docs improvements
- Move `ParticleSystem` to the top of the `ARDebugPointCloudVisualizer`
- Update documentation: ARSession image and written description.
- Rename `ARBackgroundRenderer` to `ARCameraBackground`
- Unify `ARSessionState` & `ARSystemState` enums
- Change dependency to `ARExtension` 1.0.0-preview.2
- Significant rework to startup lifecycle & asynchronous availability check
- Rename ARUtilities to ARFoundation
- This package is now called `ARFoundation`.
- `ARSessionOrigin` no longer requires its `Camera` to be a child of itself.

### Removed

- Remove "timeout" from AR Session
- Removed `ARPlaceOnPlane`, `ARMakeAppearOnPlane`, `ARPlaneMeshVisualizer`, and `ARPointCloudParticleVisualizer` as these were deemed sample content.
- Removed setup wizard.
- Renamed `ARRig` to `ARSessionOrigin`.

<hr>
\* *Apple and ARKit are trademarks of Apple Inc., registered in the U.S. and other countries and regions.*

