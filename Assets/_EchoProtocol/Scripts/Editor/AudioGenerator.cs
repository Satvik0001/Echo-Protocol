#if UNITY_EDITOR
using System;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace EchoProtocol.Editor
{
    /// <summary>
    /// Renders the station score and puzzle feedback into standalone WAV assets.
    /// </summary>
    public static class AudioGenerator
    {
        public const string SfxFolder = "Assets/_EchoProtocol/Audio/SFX";
        public const string MusicFolder = "Assets/_EchoProtocol/Audio/Music";
        private const int SampleRate = 44100;

        [MenuItem("Tools/Echo Protocol/Generate Audio Clips", priority = 105)]
        public static void GenerateAudioMenu()
        {
            GenerateAllAudio(forceOverwrite: false);
        }

        [MenuItem("Tools/Echo Protocol/Regenerate Audio Clips (Overwrite)", priority = 106)]
        public static void RegenerateAudioMenu()
        {
            GenerateAllAudio(forceOverwrite: true);
        }

        /// <summary>
        /// Creates all SFX and music WAV files. Existing files are preserved unless forceOverwrite is true.
        /// </summary>
        public static void GenerateAllAudio(bool forceOverwrite = false)
        {
            AssetGenerator.EnsureFolderExists("Assets/_EchoProtocol/Audio");
            AssetGenerator.EnsureFolderExists(SfxFolder);
            AssetGenerator.EnsureFolderExists(MusicFolder);

            int created = 0;

            created += WriteIfNeeded($"{SfxFolder}/sfx_plate_activate.wav", forceOverwrite, GeneratePlateActivate) ? 1 : 0;
            created += WriteIfNeeded($"{SfxFolder}/sfx_switch_click.wav", forceOverwrite, GenerateSwitchClick) ? 1 : 0;
            created += WriteIfNeeded($"{SfxFolder}/sfx_door_open.wav", forceOverwrite, GenerateDoorOpen) ? 1 : 0;
            created += WriteIfNeeded($"{SfxFolder}/sfx_reset_whoosh.wav", forceOverwrite, GenerateResetWhoosh) ? 1 : 0;
            created += WriteIfNeeded($"{SfxFolder}/sfx_warning_beep.wav", forceOverwrite, GenerateWarningBeep) ? 1 : 0;
            created += WriteIfNeeded($"{SfxFolder}/sfx_laser_reset.wav", forceOverwrite, GenerateLaserReset) ? 1 : 0;
            created += WriteIfNeeded($"{SfxFolder}/sfx_level_complete.wav", forceOverwrite, GenerateLevelComplete) ? 1 : 0;

            created += WriteIfNeeded($"{MusicFolder}/mus_ambient_lab.wav", forceOverwrite, () => StationScore.Render(true)) ? 1 : 0;
            created += WriteIfNeeded($"{MusicFolder}/mus_gameplay_loop.wav", forceOverwrite, () => StationScore.Render(false)) ? 1 : 0;

            AssetDatabase.Refresh();
            Debug.Log($"[AudioGenerator] Completed. Generated {created} audio clip(s).");
        }

        private static bool WriteIfNeeded(string assetPath, bool forceOverwrite, Func<float[]> synthFunc)
        {
            if (!forceOverwrite && File.Exists(assetPath))
                return false;

            float[] samples = synthFunc();
            WriteWavMono16(assetPath, samples, SampleRate);
            return true;
        }

        private static float[] GeneratePlateActivate()
        {
            float duration = 0.24f;
            int count = (int)(SampleRate * duration);
            float[] buf = new float[count];
            for (int i = 0; i < count; i++)
            {
                float t = i / (float)SampleRate;
                float env = SmoothEnvelope(t, duration, 0.01f, 0.16f);
                float tone1 = Mathf.Sin(2f * Mathf.PI * 523.25f * t); // C5
                float tone2 = t > 0.05f ? Mathf.Sin(2f * Mathf.PI * 783.99f * (t - 0.05f)) * 0.7f : 0f; // G5
                buf[i] = (tone1 * 0.45f + tone2 * 0.45f) * env * 0.45f;
            }
            return buf;
        }

        private static float[] GenerateSwitchClick()
        {
            float duration = 0.18f;
            int count = (int)(SampleRate * duration);
            float[] buf = new float[count];
            for (int i = 0; i < count; i++)
            {
                float t = i / (float)SampleRate;
                float click = t < 0.02f ? (1f - t / 0.02f) * Mathf.Sin(2f * Mathf.PI * 1400f * t) * 0.6f : 0f;
                float ping = Mathf.Sin(2f * Mathf.PI * 659.25f * t) * Mathf.Exp(-t * 18f) * 0.5f;
                buf[i] = (click + ping) * 0.5f;
            }
            return buf;
        }

        private static float[] GenerateDoorOpen()
        {
            float duration = 0.45f;
            int count = (int)(SampleRate * duration);
            float[] buf = new float[count];
            float phase = 0f;
            for (int i = 0; i < count; i++)
            {
                float t = i / (float)SampleRate;
                float p = t / duration;
                float freq = Mathf.Lerp(150f, 300f, p);
                phase += 2f * Mathf.PI * freq / SampleRate;
                float env = SmoothEnvelope(t, duration, 0.04f, 0.15f);
                float body = Mathf.Sin(phase) * 0.6f + Mathf.Sin(phase * 2f) * 0.2f;
                buf[i] = body * env * 0.4f;
            }
            return buf;
        }

        private static float[] GenerateResetWhoosh()
        {
            float duration = 0.55f;
            int count = (int)(SampleRate * duration);
            float[] buf = new float[count];
            float phase = 0f;
            System.Random rng = new System.Random(42);
            float lpNoise = 0f;
            for (int i = 0; i < count; i++)
            {
                float t = i / (float)SampleRate;
                float p = t / duration;
                float freq = Mathf.Lerp(720f, 180f, p * p);
                phase += 2f * Mathf.PI * freq / SampleRate;

                float white = (float)(rng.NextDouble() * 2.0 - 1.0);
                lpNoise = Mathf.Lerp(lpNoise, white, 0.08f);

                float env = SmoothEnvelope(t, duration, 0.04f, 0.28f);
                float shimmer = Mathf.Sin(phase) * 0.45f + Mathf.Sin(phase * 1.5f) * 0.25f;
                buf[i] = (shimmer + lpNoise * 0.25f) * env * 0.45f;
            }
            return buf;
        }

        private static float[] GenerateWarningBeep()
        {
            float duration = 0.14f;
            int count = (int)(SampleRate * duration);
            float[] buf = new float[count];
            for (int i = 0; i < count; i++)
            {
                float t = i / (float)SampleRate;
                float env = SmoothEnvelope(t, duration, 0.008f, 0.06f);
                float sig = Mathf.Sin(2f * Mathf.PI * 880f * t) * 0.7f + Mathf.Sin(2f * Mathf.PI * 440f * t) * 0.3f;
                buf[i] = sig * env * 0.35f;
            }
            return buf;
        }

        private static float[] GenerateLaserReset()
        {
            float duration = 0.32f;
            int count = (int)(SampleRate * duration);
            float[] buf = new float[count];
            float phase = 0f;
            for (int i = 0; i < count; i++)
            {
                float t = i / (float)SampleRate;
                float p = t / duration;
                float freq = Mathf.Lerp(920f, 120f, Mathf.Sqrt(p));
                phase += 2f * Mathf.PI * freq / SampleRate;
                float env = Mathf.Exp(-t * 9f);
                float buzz = Mathf.Clamp(Mathf.Sin(phase) * 1.6f, -1f, 1f);
                buf[i] = buzz * env * 0.4f;
            }
            return buf;
        }

        private static float[] GenerateLevelComplete()
        {
            float duration = 0.90f;
            int count = (int)(SampleRate * duration);
            float[] buf = new float[count];
            float[] notes = { 523.25f, 659.25f, 783.99f, 1174.66f }; // C5, E5, G5, D6
            float step = 0.11f;
            for (int i = 0; i < count; i++)
            {
                float t = i / (float)SampleRate;
                float mix = 0f;
                for (int n = 0; n < notes.Length; n++)
                {
                    float dt = t - n * step;
                    if (dt < 0f) continue;
                    float env = Mathf.Exp(-dt * 4.5f) * Mathf.Clamp01(dt / 0.01f);
                    mix += (Mathf.Sin(2f * Mathf.PI * notes[n] * dt) * 0.75f +
                            Mathf.Sin(2f * Mathf.PI * notes[n] * 2f * dt) * 0.25f) * env;
                }
                buf[i] = Mathf.Clamp(mix * 0.22f, -0.9f, 0.9f);
            }
            return buf;
        }

        private static float SmoothEnvelope(float t, float duration, float attack, float release)
        {
            float a = attack > 0f ? Mathf.Clamp01(t / attack) : 1f;
            float r = release > 0f ? Mathf.Clamp01((duration - t) / release) : 1f;
            return a * r;
        }

        private static void WriteWavMono16(string filePath, float[] samples, int sampleRate)
        {
            using (var fs = new FileStream(filePath, FileMode.Create, FileAccess.Write))
            using (var bw = new BinaryWriter(fs))
            {
                int dataSize = samples.Length * 2;
                bw.Write(new[] { 'R', 'I', 'F', 'F' });
                bw.Write(36 + dataSize);
                bw.Write(new[] { 'W', 'A', 'V', 'E' });
                bw.Write(new[] { 'f', 'm', 't', ' ' });
                bw.Write(16);
                bw.Write((short)1);
                bw.Write((short)1);
                bw.Write(sampleRate);
                bw.Write(sampleRate * 2);
                bw.Write((short)2);
                bw.Write((short)16);
                bw.Write(new[] { 'd', 'a', 't', 'a' });
                bw.Write(dataSize);

                for (int i = 0; i < samples.Length; i++)
                {
                    short val = (short)(Mathf.Clamp(samples[i], -1f, 1f) * 32767f);
                    bw.Write(val);
                }
            }
        }
    }
}
#endif
