using UnityEngine;

namespace EchoesBelow.Audio
{
    /// <summary>
    /// Generates original royalty-free underwater audio clips procedurally via AudioClip.Create
    /// so the project has zero unlicensed audio dependencies.
    /// </summary>
    public static class ProceduralUnderwaterAudio
    {
        private const int SampleRate = 44100;

        public static AudioClip CreateOceanAmbience(float durationSeconds = 8f)
        {
            int samples = Mathf.CeilToInt(SampleRate * durationSeconds);
            float[] data = new float[samples];
            float last = 0f;
            var rng = new System.Random(42);

            for (int i = 0; i < samples; i++)
            {
                float t = (float)i / SampleRate;
                float white = (float)(rng.NextDouble() * 2.0 - 1.0);
                // Smooth brown-noise low-pass for deep ocean pressure rumble
                last = (last + 0.025f * white) / 1.025f;
                float sub = Mathf.Sin(t * 2f * Mathf.PI * 38f) * 0.08f;
                float swell = 0.72f + 0.28f * Mathf.Sin(t * 2f * Mathf.PI / durationSeconds);
                data[i] = Mathf.Clamp((last * 2.2f + sub) * swell * 0.55f, -1f, 1f);
            }

            var clip = AudioClip.Create("EB_OceanAmbience", samples, 1, SampleRate, false);
            clip.SetData(data, 0);
            return clip;
        }

        public static AudioClip CreateSonarPing()
        {
            float duration = 1.15f;
            int samples = Mathf.CeilToInt(SampleRate * duration);
            float[] data = new float[samples];

            for (int i = 0; i < samples; i++)
            {
                float t = (float)i / SampleRate;
                float env = Mathf.Exp(-t * 3.8f);
                float tone = Mathf.Sin(2f * Mathf.PI * Mathf.Lerp(1180f, 920f, t) * t);
                float harmonic = Mathf.Sin(2f * Mathf.PI * 1760f * t) * 0.22f;
                data[i] = (tone + harmonic) * env * 0.45f;
            }

            var clip = AudioClip.Create("EB_SonarPing", samples, 1, SampleRate, false);
            clip.SetData(data, 0);
            return clip;
        }

        public static AudioClip CreateCollectChime()
        {
            float duration = 0.55f;
            int samples = Mathf.CeilToInt(SampleRate * duration);
            float[] data = new float[samples];

            for (int i = 0; i < samples; i++)
            {
                float t = (float)i / SampleRate;
                float freq = t < 0.14f ? 587.33f : 880f;
                float env = Mathf.Exp(-(t < 0.14f ? t : t - 0.14f) * 6.5f);
                data[i] = Mathf.Sin(2f * Mathf.PI * freq * t) * env * 0.35f;
            }

            var clip = AudioClip.Create("EB_CollectChime", samples, 1, SampleRate, false);
            clip.SetData(data, 0);
            return clip;
        }

        public static AudioClip CreatePowerOnRumble()
        {
            float duration = 1.6f;
            int samples = Mathf.CeilToInt(SampleRate * duration);
            float[] data = new float[samples];

            for (int i = 0; i < samples; i++)
            {
                float t = (float)i / SampleRate;
                float env = Mathf.Sin(Mathf.Clamp01(t / duration) * Mathf.PI);
                float freq = Mathf.Lerp(55f, 165f, t / duration);
                data[i] = (Mathf.Sin(2f * Mathf.PI * freq * t) * 0.6f + Mathf.Sin(2f * Mathf.PI * freq * 2f * t) * 0.2f) * env * 0.45f;
            }

            var clip = AudioClip.Create("EB_PowerOn", samples, 1, SampleRate, false);
            clip.SetData(data, 0);
            return clip;
        }

        public static AudioClip CreateLowOxygenPulse()
        {
            float duration = 0.35f;
            int samples = Mathf.CeilToInt(SampleRate * duration);
            float[] data = new float[samples];

            for (int i = 0; i < samples; i++)
            {
                float t = (float)i / SampleRate;
                float env = Mathf.Exp(-t * 9f);
                data[i] = Mathf.Sin(2f * Mathf.PI * 190f * t) * env * 0.4f;
            }

            var clip = AudioClip.Create("EB_LowO2", samples, 1, SampleRate, false);
            clip.SetData(data, 0);
            return clip;
        }

        public static AudioClip CreateDiscoveryChord()
        {
            float duration = 2.1f;
            int samples = Mathf.CeilToInt(SampleRate * duration);
            float[] data = new float[samples];
            float[] freqs = { 261.63f, 329.63f, 392.0f, 523.25f };

            for (int i = 0; i < samples; i++)
            {
                float t = (float)i / SampleRate;
                float env = Mathf.Clamp01(t / 0.15f) * Mathf.Exp(-t * 1.4f);
                float sum = 0f;
                for (int f = 0; f < freqs.Length; f++)
                {
                    sum += Mathf.Sin(2f * Mathf.PI * freqs[f] * t);
                }
                data[i] = (sum / freqs.Length) * env * 0.45f;
            }

            var clip = AudioClip.Create("EB_Discovery", samples, 1, SampleRate, false);
            clip.SetData(data, 0);
            return clip;
        }
    }
}
