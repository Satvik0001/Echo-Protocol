using System.Reflection;
using NUnit.Framework;
using UnityEngine;

namespace EchoProtocol.Tests
{
    [TestFixture]
    public class CoreMechanicsTests
    {
        private GameObject _tempGo;

        [TearDown]
        public void TearDown()
        {
            if (_tempGo != null)
            {
                Object.DestroyImmediate(_tempGo);
                _tempGo = null;
            }
            ResettableRegistry.Clear();
        }

        [Test]
        public void LoopClock_StartPauseReset_UpdatesState()
        {
            _tempGo = new GameObject("TestClock");
            LoopClock clock = _tempGo.AddComponent<LoopClock>();

            Assert.IsFalse(clock.IsRunning);
            Assert.AreEqual(15f, clock.LoopDuration, 0.001f);
            Assert.AreEqual(15f, clock.RemainingTime, 0.001f);

            clock.StartClock();
            Assert.IsTrue(clock.IsRunning);

            clock.PauseClock();
            Assert.IsFalse(clock.IsRunning);

            clock.RestartClock();
            Assert.IsTrue(clock.IsRunning);
            Assert.AreEqual(0f, clock.ElapsedTime, 0.001f);

            clock.ResetClock();
            Assert.IsFalse(clock.IsRunning);
        }

        [Test]
        public void ObjectIdentifier_GenerateNewGuid_ProducesDistinctNonEmptyIds()
        {
            _tempGo = new GameObject("TestObjId");
            ObjectIdentifier a = _tempGo.AddComponent<ObjectIdentifier>();
            GameObject other = new GameObject("TestObjId2");
            ObjectIdentifier b = other.AddComponent<ObjectIdentifier>();

            try
            {
                a.GenerateNewGuid();
                b.GenerateNewGuid();

                Assert.IsFalse(string.IsNullOrEmpty(a.Guid));
                Assert.IsFalse(string.IsNullOrEmpty(b.Guid));
                Assert.AreNotEqual(a.Guid, b.Guid);
            }
            finally
            {
                Object.DestroyImmediate(other);
            }
        }

        [Test]
        public void TimelineRecording_ManyFrames_InterpolatesAccuratelyAndHoldsAfterEnd()
        {
            var recording = new TimelineRecording();
            for (int i = 0; i <= 30; i++)
            {
                float t = i * 0.5f;
                recording.AddFrame(new RecordedFrame(t, new Vector3(t * 2f, 0f, t), Quaternion.identity, 1, 1));
            }
            recording.Finalize(wasManualReset: true);

            Assert.AreEqual(15f, recording.Duration, 0.001f);

            RecordedFrame mid = recording.GetInterpolatedFrame(5.25f);
            Assert.AreEqual(10.5f, mid.Position.x, 0.05f);
            Assert.AreEqual(5.25f, mid.Position.z, 0.05f);

            RecordedFrame endHold = recording.GetInterpolatedFrame(20f);
            Assert.AreEqual(30f, endHold.Position.x, 0.001f);
        }

        [Test]
        public void ExitPortal_WithNoSources_IsReadyByDefault()
        {
            _tempGo = new GameObject("TestPortal");
            _tempGo.AddComponent<SphereCollider>();
            ExitPortal portal = _tempGo.AddComponent<ExitPortal>();

            // EditMode does not dispatch runtime lifecycle messages for this component.
            typeof(ExitPortal).GetMethod("OnEnable", BindingFlags.Instance | BindingFlags.NonPublic)
                .Invoke(portal, null);

            Assert.IsTrue(portal.IsActive);
            Assert.IsFalse(portal.HasTriggered);
        }

        [Test]
        public void TimedSwitch_CanInteract_TrueInitially()
        {
            _tempGo = new GameObject("TestSwitch");
            _tempGo.AddComponent<BoxCollider>();
            TimedSwitch sw = _tempGo.AddComponent<TimedSwitch>();

            Assert.IsFalse(sw.IsActive);
            Assert.IsTrue(sw.CanInteract(_tempGo));
        }

        [Test]
        public void LoopClock_SetLoopDuration_ClampsMinimumAndUpdatesRemaining()
        {
            _tempGo = new GameObject("TestClockDuration");
            LoopClock clock = _tempGo.AddComponent<LoopClock>();

            clock.SetLoopDuration(25f);
            Assert.AreEqual(25f, clock.LoopDuration, 0.001f);
            Assert.AreEqual(25f, clock.RemainingTime, 0.001f);

            clock.SetLoopDuration(-5f);
            Assert.AreEqual(0.1f, clock.LoopDuration, 0.001f);
        }

        [Test]
        public void ResettableRegistry_DestroyedUnityObject_IsPrunedWithoutThrowing()
        {
            var portalGo = new GameObject("TempPortal");
            portalGo.AddComponent<SphereCollider>();
            ExitPortal portal = portalGo.AddComponent<ExitPortal>();
            ResettableRegistry.Register(portal);
            Assert.AreEqual(1, ResettableRegistry.Count);

            Object.DestroyImmediate(portalGo);

            Assert.DoesNotThrow(() => ResettableRegistry.ResetAll());
            Assert.AreEqual(0, ResettableRegistry.Count);
        }

        [Test]
        public void EchoBudget_ExpiryFreesSlotsAndOnlyNewRoutesReplay()
        {
            EchoManager manager = CreateEchoManager(out LoopClock clock);
            var recordings = new TimelineRecording[5];
            for (int i = 0; i < recordings.Length; i++)
            {
                recordings[i] = CreateEchoRecording();
                manager.StoreRecording(recordings[i]);
            }

            manager.SpawnRecordedEchoes();
            Assert.AreEqual(5, manager.ActiveEchoCount);
            Assert.AreEqual(0, manager.EchoesRemaining);

            manager.StoreRecording(CreateEchoRecording());
            CollectionAssert.AreEqual(recordings, manager.Recordings);

            SetClockElapsed(clock, EchoManager.EchoLifetime - 0.01f);
            manager.FlushAllEchoInteractions();
            Assert.AreEqual(5, manager.ActiveEchoCount);

            SetClockElapsed(clock, EchoManager.EchoLifetime);
            manager.FlushAllEchoInteractions();
            Assert.AreEqual(0, manager.ActiveEchoCount);

            Assert.AreEqual(5, manager.EchoesRemaining);
            Assert.IsEmpty(manager.Recordings);
            var replacement = CreateEchoRecording();
            manager.StoreRecording(replacement);
            CollectionAssert.AreEqual(new[] { replacement }, manager.Recordings);
            Assert.AreEqual(6, manager.EchoesCreated);

            clock.ResetClock();
            manager.SpawnRecordedEchoes();
            Assert.AreEqual(1, manager.ActiveEchoCount);
            Assert.AreEqual(4, manager.EchoesRemaining);

            var loopManager = _tempGo.AddComponent<TimeLoopManager>();
            SetPrivateField(loopManager, "_echoManager", manager);
            loopManager.RestartLevel();
            Assert.AreEqual(0, manager.ActiveEchoCount);
            Assert.AreEqual(0, manager.EchoesCreated);
            Assert.AreEqual(5, manager.EchoesRemaining);
        }

        [Test]
        public void EchoExpiry_ReleasesPlateAndDiscardsInteractionsAtOrAfterCutoff()
        {
            EchoManager manager = CreateEchoManager(out LoopClock clock);
            var plateObject = new GameObject("Plate");
            plateObject.transform.SetParent(_tempGo.transform);
            plateObject.AddComponent<BoxCollider>();
            var plate = plateObject.AddComponent<PressurePlate>();

            var beforeCutoff = CreateTimedSwitch("Before cutoff", clock);
            var atCutoff = CreateTimedSwitch("At cutoff", clock);
            var afterCutoff = CreateTimedSwitch("After cutoff", clock);

            var recording = new TimelineRecording();
            recording.AddFrame(new RecordedFrame(0f, Vector3.zero, Quaternion.identity, 0, 0));
            recording.AddFrame(new RecordedFrame(15f, Vector3.zero, Quaternion.identity, 0, 0));
            recording.AddInteraction(new RecordedInteraction(EchoManager.EchoLifetime - 0.1f, beforeCutoff.Id.Guid, InteractionType.SwitchActivate));
            recording.AddInteraction(new RecordedInteraction(EchoManager.EchoLifetime, atCutoff.Id.Guid, InteractionType.SwitchActivate));
            recording.AddInteraction(new RecordedInteraction(EchoManager.EchoLifetime + 1f, afterCutoff.Id.Guid, InteractionType.SwitchActivate));
            recording.Finalize(false);
            manager.StoreRecording(recording);
            manager.SpawnRecordedEchoes();

            var echo = _tempGo.transform.Find("Echo_1").GetComponent<Collider>();
            typeof(PressurePlate).GetMethod("OnTriggerEnter", BindingFlags.Instance | BindingFlags.NonPublic)
                .Invoke(plate, new object[] { echo });
            Assert.IsTrue(plate.IsActive);

            SetClockElapsed(clock, 15f);
            manager.FlushAllEchoInteractions();
            Assert.IsFalse(plate.IsActive);
            Assert.IsTrue(beforeCutoff.Switch.IsActive);
            Assert.IsFalse(atCutoff.Switch.IsActive);
            Assert.IsFalse(afterCutoff.Switch.IsActive);
            Assert.AreEqual(0, manager.ActiveEchoCount);
            Assert.AreEqual(5, manager.EchoesRemaining);
        }

        private EchoManager CreateEchoManager(out LoopClock clock)
        {
            _tempGo = new GameObject("EchoTestSystems");
            clock = _tempGo.AddComponent<LoopClock>();
            var manager = _tempGo.AddComponent<EchoManager>();
            var prefab = new GameObject("EchoTemplate");
            prefab.transform.SetParent(_tempGo.transform);
            prefab.tag = "Echo";
            prefab.AddComponent<BoxCollider>();
            prefab.AddComponent<EchoReplayController>();

            SetPrivateField(manager, "_loopClock", clock);
            SetPrivateField(manager, "_echoPrefab", prefab);
            return manager;
        }

        private (TimedSwitch Switch, ObjectIdentifier Id) CreateTimedSwitch(string name, LoopClock clock)
        {
            var switchObject = new GameObject(name);
            switchObject.transform.SetParent(_tempGo.transform);
            switchObject.AddComponent<BoxCollider>();
            var timedSwitch = switchObject.AddComponent<TimedSwitch>();
            var id = switchObject.AddComponent<ObjectIdentifier>();
            id.GenerateNewGuid();
            SetPrivateField(timedSwitch, "_loopClock", clock);
            return (timedSwitch, id);
        }

        private static TimelineRecording CreateEchoRecording()
        {
            var recording = new TimelineRecording();
            recording.AddFrame(new RecordedFrame(0f, Vector3.zero, Quaternion.identity, 0, 0));
            recording.Finalize(true);
            return recording;
        }

        private static void SetClockElapsed(LoopClock clock, float elapsed)
        {
            SetPrivateField(clock, "_elapsed", elapsed);
        }

        private static void SetPrivateField<T>(T component, string name, object value)
        {
            typeof(T).GetField(name, BindingFlags.Instance | BindingFlags.NonPublic).SetValue(component, value);
        }

        [Test]
        public void GameManager_PauseAndResume_UpdatesStateAndTimeScale()
        {
            _tempGo = new GameObject("TestGameManager");
            GameManager gm = _tempGo.AddComponent<GameManager>();
            float prevScale = Time.timeScale;

            try
            {
                gm.SetState(GameState.Gameplay);
                Assert.AreEqual(GameState.Gameplay, gm.CurrentState);
                Assert.AreEqual(1f, Time.timeScale, 0.001f);

                gm.PauseGame();
                Assert.AreEqual(GameState.Paused, gm.CurrentState);
                Assert.AreEqual(0f, Time.timeScale, 0.001f);

                gm.ResumeGame();
                Assert.AreEqual(GameState.Gameplay, gm.CurrentState);
                Assert.AreEqual(1f, Time.timeScale, 0.001f);
            }
            finally
            {
                Time.timeScale = prevScale;
            }
        }
    }
}
