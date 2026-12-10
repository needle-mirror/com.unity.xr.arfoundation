using NUnit.Framework;
using UnityEngine;
using UnityEngine.XR.ARSubsystems;

namespace UnityEditor.XR.ARSubsystems.Tests
{
    class ResultTests
    {
        [Test]
        public void ToString_HandlesNullValue()
        {
            var r = new Result<MonoBehaviour>(new(0), null);
            Assert.DoesNotThrow(() => Debug.Log(r.ToString()));
        }
    }
}
