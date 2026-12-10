using NUnit.Framework;
using System;
using System.Collections.Generic;
using Unity.Collections;
using Unity.Jobs;
using Unity.XR.CoreUtils;
#if UNITY_6000_5_OR_NEWER
using Unity.Scripting.LifecycleManagement;
#endif

namespace UnityEngine.XR.ARSubsystems.Tests
{
    public class XRPlaneSubsystemImpl : XRPlaneSubsystem
    {
        public class TestProvider : Provider
        {
            public TestProvider() { }

            public override void Start() { }
            public override void Stop() { }
            public override void Destroy() { }

            public override TrackableChanges<XRPlane> GetChanges(XRPlane defaultPlane, Allocator allocator)
            {
                return default;
            }

            public override PlaneDetectionMode requestedPlaneDetectionMode
            {
                get => PlaneDetectionMode.None;
                set { }
            }

            // Like the ARCore and ARKit providers, this schedules a job over the boundary array,
            // which throws if the array was allocated with Allocator.Temp.
            [Obsolete]
            public override void GetBoundary(TrackableId trackableId, Allocator allocator, ref NativeArray<Vector2> boundary)
            {
                NativeArrayUtils.EnsureExactSize(ref boundary, XRPlaneSubsystemTestFixture.k_Boundary.Length, allocator);
                boundary.CopyFrom(XRPlaneSubsystemTestFixture.k_Boundary);
                new NegateBoundaryJob { vertices = boundary }.Schedule().Complete();
            }

            struct NegateBoundaryJob : IJob
            {
                public NativeArray<Vector2> vertices;

                public void Execute()
                {
                    for (var i = 0; i < vertices.Length; i++)
                    {
                        vertices[i] = -vertices[i];
                    }
                }
            }
        }
    }

    [TestFixture]
    public class XRPlaneSubsystemTestFixture
    {
        internal static readonly Vector2[] k_Boundary = { new(0f, 0f), new(1f, 0f), new(1f, 1f) };

        [OneTimeSetUp]
        public void RegisterTestDescriptor()
        {
            XRPlaneSubsystemDescriptor.Register(new XRPlaneSubsystemDescriptor.Cinfo
            {
                id = "Test-Plane",
                providerType = typeof(XRPlaneSubsystemImpl.TestProvider),
                subsystemTypeOverride = typeof(XRPlaneSubsystemImpl)
            });
        }

#if UNITY_6000_5_OR_NEWER
        [NoAutoStaticsCleanup]
#endif
        static List<XRPlaneSubsystemDescriptor> s_Descs = new List<XRPlaneSubsystemDescriptor>();

        static XRPlaneSubsystem CreateTestPlaneSubsystem()
        {
            SubsystemManager.GetSubsystemDescriptors(s_Descs);
            foreach (var desc in s_Descs)
            {
                if (desc.id == "Test-Plane")
                    return desc.Create();
            }

            return s_Descs[0].Create();
        }

        [Test]
        public void RunningStateTests()
        {
            XRPlaneSubsystem subsystem = CreateTestPlaneSubsystem();

            // Initial state is not running
            Assert.That(subsystem.running == false);

            // After start subsystem is running
            subsystem.Start();
            Assert.That(subsystem.running == true);

            // After start subsystem is running
            subsystem.Stop();
            Assert.That(subsystem.running == false);
        }

        [Test]
        [Description("The default GetPlaneGeometry implementation works with a GetBoundary override that schedules a job over the boundary array, and returns the boundary that GetBoundary produced.")]
        public void GetPlaneGeometry_DefaultImplementation_SupportsJobBasedGetBoundary()
        {
            var subsystem = CreateTestPlaneSubsystem();
            try
            {
                Vector2[] boundaryVertices = null;
                Assert.DoesNotThrow(() => boundaryVertices = subsystem.GetPlaneGeometry(TrackableId.invalidId).boundaryVertices.ToArray());

                Assert.That(boundaryVertices, Has.Length.EqualTo(k_Boundary.Length));
                for (var i = 0; i < k_Boundary.Length; i++)
                {
                    Assert.That(boundaryVertices[i], Is.EqualTo(-k_Boundary[i]));
                }
            }
            finally
            {
                subsystem.Destroy();
            }
        }
    }
}
