using UnityEngine;

namespace DiscoverHumanBody.Audio
{
    /// <summary>
    /// Generates small audio clips at runtime. Used as a guaranteed fallback so the app is
    /// never silent when an authored clip is missing from Resources.
    /// </summary>
    public static class ProceduralAudio
    {
        const int SampleRate = 44100;

        public static AudioClip Synthesise(SfxId id)
        {
            switch (id)
            {
                case SfxId.Button:
                    return Build("sfx_button", 0.08f, t => Sine(880f, t) * Envelope(t, 0.08f, 4f) * 0.18f);
                case SfxId.TargetFound:
                    return Build("sfx_target_found", 0.55f, t => Arpeggio(t, new[] { 523.25f, 659.25f, 783.99f }, 0.16f) * 0.22f);
                case SfxId.TargetLost:
                    return Build("sfx_target_lost", 0.35f, t => Arpeggio(t, new[] { 440f, 349.23f }, 0.14f) * 0.16f);
                case SfxId.OrganSelect:
                    return Build("sfx_organ_select", 0.22f, t => (Sine(660f, t) + Sine(990f, t) * 0.35f) * Envelope(t, 0.22f, 3f) * 0.16f);
                case SfxId.Correct:
                    return Build("sfx_correct", 0.5f, t => Arpeggio(t, new[] { 659.25f, 830.61f, 987.77f }, 0.14f) * 0.2f);
                case SfxId.Incorrect:
                    return Build("sfx_incorrect", 0.4f, t => Arpeggio(t, new[] { 311.13f, 246.94f }, 0.18f) * 0.2f);
                case SfxId.PanelOpen:
                    return Build("sfx_panel_open", 0.15f, t => Sine(1200f, t) * Envelope(t, 0.15f, 6f) * 0.09f);
                case SfxId.PanelClose:
                    return Build("sfx_panel_close", 0.15f, t => Sine(700f, t) * Envelope(t, 0.15f, 6f) * 0.09f);
            }
            return null;
        }

        /// <summary>45 second calm ambient pad loop (I - IV - vi - V in A minor-ish), generated once.</summary>
        public static AudioClip AmbientBed()
        {
            const float length = 32f;
            int samples = Mathf.RoundToInt(SampleRate * length);
            var data = new float[samples];
            float[] roots = { 110f, 146.83f, 130.81f, 98f };
            const float chord = length / 4f;

            for (int i = 0; i < samples; i++)
            {
                float t = i / (float)SampleRate;
                int chordIndex = Mathf.Clamp(Mathf.FloorToInt(t / chord), 0, roots.Length - 1);
                float root = roots[chordIndex];
                // Soft additive pad: root, fifth, octave, with slow detuned shimmer.
                float s = Sine(root, t) * 0.5f
                        + Sine(root * 1.5f, t) * 0.26f
                        + Sine(root * 2f, t) * 0.18f
                        + Sine(root * 2.0f + 0.4f, t) * 0.1f
                        + Sine(root * 0.5f, t) * 0.22f;
                // Slow amplitude breathing
                s *= 0.55f + 0.35f * Mathf.Sin(t * 0.4f);
                // Global fade in/out for a seamless loop
                float loopFade = Mathf.Clamp01(t / 1.5f) * Mathf.Clamp01((length - t) / 1.5f);
                data[i] = s * 0.16f * loopFade;
            }

            var clip = AudioClip.Create("procedural_ambient", samples, 1, SampleRate, false);
            clip.SetData(data, 0);
            return clip;
        }

        static float Sine(float freq, float t) => Mathf.Sin(2f * Mathf.PI * freq * t);

        static float Envelope(float t, float length, float decay) => Mathf.Clamp01(1f - t / length) * Mathf.Exp(-decay * t);

        static float Arpeggio(float t, float[] notes, float step)
        {
            int index = Mathf.Min(Mathf.FloorToInt(t / step), notes.Length - 1);
            float local = t - index * step;
            return Sine(notes[index], t) * Mathf.Exp(-6f * local) * Mathf.Clamp01(1f - t / (step * notes.Length));
        }

        static AudioClip Build(string name, float length, System.Func<float, float> sample)
        {
            int samples = Mathf.Max(16, Mathf.RoundToInt(SampleRate * length));
            var data = new float[samples];
            for (int i = 0; i < samples; i++)
                data[i] = Mathf.Clamp(sample(i / (float)SampleRate), -1f, 1f);
            var clip = AudioClip.Create(name, samples, 1, SampleRate, false);
            clip.SetData(data, 0);
            return clip;
        }
    }
}
