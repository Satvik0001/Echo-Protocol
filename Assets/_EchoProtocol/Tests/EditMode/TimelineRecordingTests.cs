using NUnit.Framework;
using UnityEngine;

namespace EchoProtocol.Tests
{
    [TestFixture]
    public class TimelineRecordingTests
    {
        [Test]
        public void RecordedFrame_StoresValues()
        {
            var frame = new RecordedFrame(1.5f, new Vector3(1, 2, 3), Quaternion.identity, 1, 0);
            Assert.AreEqual(1.5f, frame.Timestamp, 0.001f);
            Assert.AreEqual(new Vector3(1, 2, 3), frame.Position);
            Assert.AreEqual(Quaternion.identity, frame.Rotation);
            Assert.AreEqual(1, frame.MoveState);
            Assert.AreEqual(0, frame.AnimState);
        }

        [Test]
        public void TimelineRecording_AddFrames_IncreasesCount()
        {
            var recording = new TimelineRecording();
            recording.AddFrame(new RecordedFrame(0f, Vector3.zero, Quaternion.identity, 0, 0));
            recording.AddFrame(new RecordedFrame(0.5f, Vector3.one, Quaternion.identity, 1, 0));
            Assert.AreEqual(2, recording.Frames.Count);
        }

        [Test]
        public void TimelineRecording_Finalize_MakesImmutable()
        {
            var recording = new TimelineRecording();
            recording.AddFrame(new RecordedFrame(0f, Vector3.zero, Quaternion.identity, 0, 0));
            recording.AddFrame(new RecordedFrame(1f, Vector3.one, Quaternion.identity, 1, 0));
            recording.Finalize(wasManualReset: false);

            Assert.IsTrue(recording.IsFinalized);
            Assert.IsFalse(recording.WasManualReset);
            Assert.AreEqual(1f, recording.Duration, 0.001f);

            // Should log warning and not add
            recording.AddFrame(new RecordedFrame(2f, Vector3.up, Quaternion.identity, 0, 0));
            Assert.AreEqual(2, recording.Frames.Count);
        }

        [Test]
        public void TimelineRecording_Finalize_ManualReset_SetsFlag()
        {
            var recording = new TimelineRecording();
            recording.AddFrame(new RecordedFrame(0f, Vector3.zero, Quaternion.identity, 0, 0));
            recording.Finalize(wasManualReset: true);
            Assert.IsTrue(recording.WasManualReset);
        }

        [Test]
        public void TimelineRecording_GetInterpolatedFrame_SingleFrame_ReturnsThatFrame()
        {
            var recording = new TimelineRecording();
            recording.AddFrame(new RecordedFrame(0f, Vector3.one, Quaternion.identity, 1, 0));
            recording.Finalize(false);

            var frame = recording.GetInterpolatedFrame(0.5f);
            Assert.AreEqual(Vector3.one, frame.Position);
        }

        [Test]
        public void TimelineRecording_GetInterpolatedFrame_Interpolates()
        {
            var recording = new TimelineRecording();
            recording.AddFrame(new RecordedFrame(0f, Vector3.zero, Quaternion.identity, 0, 0));
            recording.AddFrame(new RecordedFrame(1f, Vector3.one * 10f, Quaternion.identity, 1, 0));
            recording.Finalize(false);

            var frame = recording.GetInterpolatedFrame(0.5f);
            Assert.AreEqual(5f, frame.Position.x, 0.1f);
            Assert.AreEqual(5f, frame.Position.y, 0.1f);
            Assert.AreEqual(5f, frame.Position.z, 0.1f);
        }

        [Test]
        public void TimelineRecording_GetInterpolatedFrame_ClampsToEnd()
        {
            var recording = new TimelineRecording();
            recording.AddFrame(new RecordedFrame(0f, Vector3.zero, Quaternion.identity, 0, 0));
            recording.AddFrame(new RecordedFrame(1f, Vector3.one, Quaternion.identity, 1, 0));
            recording.Finalize(false);

            var frame = recording.GetInterpolatedFrame(99f);
            Assert.AreEqual(Vector3.one, frame.Position);
        }

        [Test]
        public void TimelineRecording_GetInterpolatedFrame_ClampsToStart()
        {
            var recording = new TimelineRecording();
            recording.AddFrame(new RecordedFrame(1f, Vector3.one, Quaternion.identity, 1, 0));
            recording.AddFrame(new RecordedFrame(2f, Vector3.one * 2f, Quaternion.identity, 1, 0));
            recording.Finalize(false);

            var frame = recording.GetInterpolatedFrame(0f);
            Assert.AreEqual(Vector3.one, frame.Position);
        }

        [Test]
        public void RecordedInteraction_StoresValues()
        {
            var interaction = new RecordedInteraction(2.5f, "test-guid-123", InteractionType.SwitchActivate);
            Assert.AreEqual(2.5f, interaction.Timestamp, 0.001f);
            Assert.AreEqual("test-guid-123", interaction.TargetId);
            Assert.AreEqual(InteractionType.SwitchActivate, interaction.Type);
        }

        [Test]
        public void TimelineRecording_AddInteraction_Works()
        {
            var recording = new TimelineRecording();
            recording.AddInteraction(new RecordedInteraction(1f, "id1", InteractionType.PressurePlateEnter));
            recording.AddInteraction(new RecordedInteraction(2f, "id2", InteractionType.SwitchActivate));
            Assert.AreEqual(2, recording.Interactions.Count);
        }

        [Test]
        public void TimelineRecording_Duration_MatchesLastFrameTimestamp()
        {
            var recording = new TimelineRecording();
            recording.AddFrame(new RecordedFrame(0f, Vector3.zero, Quaternion.identity, 0, 0));
            recording.AddFrame(new RecordedFrame(3.5f, Vector3.one, Quaternion.identity, 1, 0));
            recording.AddFrame(new RecordedFrame(7.2f, Vector3.up, Quaternion.identity, 0, 0));
            recording.Finalize(false);
            Assert.AreEqual(7.2f, recording.Duration, 0.001f);
        }

        [Test]
        public void TimelineRecording_EmptyRecording_DurationIsZero()
        {
            var recording = new TimelineRecording();
            recording.Finalize(false);
            Assert.AreEqual(0f, recording.Duration, 0.001f);
        }
    }
}
