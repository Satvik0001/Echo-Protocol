using System;

namespace EchoProtocol.Editor
{
    // Two arrangements of the last shift's D-A-E-F signal, rendered offline.
    // Events wrap into the beginning of the loop, including tape-delay tails.
    internal static class StationScore
    {
        private const int Rate = 44100;
        private const double Beat = 0.75;
        private const double Tau = 2.0 * Math.PI;

        internal static float[] Render(bool controlRoom)
        {
            var samples = new float[(int)(Rate * Beat * 64)];
            int[,] harmony =
            {
                { 38, 53, 57, 64 }, { 34, 53, 57, 62 },
                { 41, 52, 57, 60 }, { 36, 52, 55, 62 },
                { 38, 53, 57, 64 }, { 43, 53, 58, 62 },
                { 34, 53, 57, 60 }, { 33, 52, 55, 62 }
            };
            for (int phrase = 0; phrase < harmony.GetLength(0); phrase++)
            {
                double beat = phrase * 8;
                Bass(samples, beat, harmony[phrase, 0], controlRoom ? 4.8 : 2.1);
                for (int voice = 1; voice <= 3; voice++)
                    Reed(samples, beat + 0.09 * voice, harmony[phrase, voice],
                        controlRoom ? 6.3 : 4.4, controlRoom ? 0.030 : 0.020);

                if (!controlRoom)
                {
                    Bass(samples, beat + 4.02, harmony[phrase, 0] + 12, 1.0);
                    Knock(samples, beat + 1.52, 116, 0.042);
                    Knock(samples, beat + 3.76, 163, 0.023);
                    Knock(samples, beat + 5.53, 116, 0.031);
                    if (phrase % 2 == 1) Knock(samples, beat + 7.24, 201, 0.025);
                }
            }

            // Leave alternate phrases open for room tone and puzzle feedback.
            double[] entries = { 1.50, 3.00, 4.74, 6.02, 18.5, 20, 22.72,
                33.49, 35, 36.74, 38, 49.5, 51, 52.75, 55.05, 61.5 };
            int[] melody = { 62, 69, 64, 65, 62, 69, 67, 62, 69, 64, 65, 67, 65, 64, 60, 57 };
            for (int i = 0; i < entries.Length; i++)
            {
                double at = entries[i] + (controlRoom ? 0.0 : 0.5);
                double gain = (controlRoom ? 0.12 : 0.062) * (i % 4 == 2 ? 0.76 : 1);
                Keys(samples, at, melody[i], gain);
                Keys(samples, at + 0.67, melody[i], gain * 0.16);
            }
            return samples;
        }

        private static double Hertz(int note)
        {
            return 440.0 * Math.Pow(2.0, (note - 69) / 12.0);
        }

        private static void Mix(float[] buffer, double beat, double seconds, Func<double, double> voice)
        {
            int start = (int)Math.Round(beat * Beat * Rate);
            int count = (int)(seconds * Rate);
            for (int i = 0; i < count; i++)
            {
                double t = (double)i / Rate;
                double edges = Math.Min(1, t / 0.008) * Math.Min(1, (seconds - t) / 0.09);
                buffer[(start + i) % buffer.Length] += (float)(edges * voice(t));
            }
        }

        private static void Keys(float[] buffer, double beat, int note, double gain)
        {
            double angular = Tau * Hertz(note);
            Mix(buffer, beat, 3.2, t =>
            {
                double p = angular * t;
                double tine = Math.Sin(p + 1.1 * Math.Exp(-5.5 * t) * Math.Sin(2 * p));
                return gain * Math.Exp(-1.8 * t) * (0.83 * tine + 0.17 * Math.Sin(p * 1.003));
            });
        }

        private static void Reed(float[] buffer, double beat, int note, double seconds, double gain)
        {
            double angular = Tau * Hertz(note);
            Mix(buffer, beat, seconds, t =>
            {
                double p = angular * t + 0.09 * Math.Sin(t * 28 + note);
                double bellows = Math.Pow(Math.Sin(Math.PI * t / seconds), 1.2);
                return gain * bellows * (Math.Sin(p) + 0.22 * Math.Sin(3 * p) +
                    0.25 * Math.Sin(1.002 * p + 0.4));
            });
        }

        private static void Bass(float[] buffer, double beat, int note, double seconds)
        {
            double angular = Tau * Hertz(note);
            Mix(buffer, beat, seconds, t =>
            {
                double p = angular * t;
                double swell = (1 - Math.Exp(-12 * t)) * Math.Exp(-1.8 * t / seconds);
                return 0.105 * swell * (Math.Sin(p) + 0.30 * Math.Sin(2 * p));
            });
        }

        private static void Knock(float[] buffer, double beat, double hz, double gain)
        {
            Mix(buffer, beat, 0.38, t =>
            {
                double p = Tau * hz * t;
                return gain * (Math.Exp(-14 * t) * Math.Sin(p) +
                    0.48 * Math.Exp(-35 * t) * Math.Sin(2.71 * p) +
                    0.18 * Math.Exp(-63 * t) * Math.Sin(6.3 * p));
            });
        }
    }
}
