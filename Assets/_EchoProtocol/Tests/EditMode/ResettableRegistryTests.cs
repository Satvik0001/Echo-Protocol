using NUnit.Framework;

namespace EchoProtocol.Tests
{
    [TestFixture]
    public class ResettableRegistryTests
    {
        private class MockResettable : IResettable
        {
            public int CaptureCount;
            public int ResetCount;
            public void CaptureInitialState() => CaptureCount++;
            public void ResetToInitialState() => ResetCount++;
        }

        [SetUp]
        public void SetUp()
        {
            ResettableRegistry.Clear();
        }

        [TearDown]
        public void TearDown()
        {
            ResettableRegistry.Clear();
        }

        [Test]
        public void Register_AddsToRegistry()
        {
            var mock = new MockResettable();
            ResettableRegistry.Register(mock);
            Assert.AreEqual(1, ResettableRegistry.Count);
        }

        [Test]
        public void Unregister_RemovesFromRegistry()
        {
            var mock = new MockResettable();
            ResettableRegistry.Register(mock);
            ResettableRegistry.Unregister(mock);
            Assert.AreEqual(0, ResettableRegistry.Count);
        }

        [Test]
        public void ResetAll_CallsResetOnAll()
        {
            var a = new MockResettable();
            var b = new MockResettable();
            ResettableRegistry.Register(a);
            ResettableRegistry.Register(b);

            ResettableRegistry.ResetAll();

            Assert.AreEqual(1, a.ResetCount);
            Assert.AreEqual(1, b.ResetCount);
        }

        [Test]
        public void CaptureAll_CallsCaptureOnAll()
        {
            var a = new MockResettable();
            var b = new MockResettable();
            ResettableRegistry.Register(a);
            ResettableRegistry.Register(b);

            ResettableRegistry.CaptureAll();

            Assert.AreEqual(1, a.CaptureCount);
            Assert.AreEqual(1, b.CaptureCount);
        }

        [Test]
        public void Register_Duplicate_NoDuplicate()
        {
            var mock = new MockResettable();
            ResettableRegistry.Register(mock);
            ResettableRegistry.Register(mock);
            Assert.AreEqual(1, ResettableRegistry.Count);
        }

        [Test]
        public void Register_Null_DoesNotCrash()
        {
            ResettableRegistry.Register(null);
            Assert.AreEqual(0, ResettableRegistry.Count);
        }

        [Test]
        public void Unregister_Null_DoesNotCrash()
        {
            ResettableRegistry.Unregister(null);
            Assert.AreEqual(0, ResettableRegistry.Count);
        }

        [Test]
        public void Clear_EmptiesRegistry()
        {
            ResettableRegistry.Register(new MockResettable());
            ResettableRegistry.Register(new MockResettable());
            ResettableRegistry.Clear();
            Assert.AreEqual(0, ResettableRegistry.Count);
        }
    }
}
