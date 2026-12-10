using System.Runtime.CompilerServices;

[assembly: InternalsVisibleTo("Unity.XR.ARSubsystems.Runtime.Tests")]

#if UNITY_EDITOR
[assembly: InternalsVisibleTo("Unity.XR.ARSubsystems.Editor")]
[assembly: InternalsVisibleTo("Unity.XR.ARSubsystems.Editor.Tests")]
#endif
