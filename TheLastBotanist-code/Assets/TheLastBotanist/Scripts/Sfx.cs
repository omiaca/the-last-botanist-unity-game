using UnityEngine;

namespace TheLastBotanist
{
    /// <summary>Прості звукові ефекти, згенеровані кодом (без аудіофайлів).</summary>
    public class Sfx : MonoBehaviour
    {
        AudioSource source;
        AudioClip pickup, water, plant, grow, unlock, click, warn;
        const int Rate = 44100;

        void Awake()
        {
            source = gameObject.AddComponent<AudioSource>();
            source.playOnAwake = false;
            pickup = Tones("pickup", new[] { 660f, 880f }, 0.07f, 0.35f);
            plant = Tones("plant", new[] { 330f, 262f }, 0.08f, 0.35f);
            grow = Tones("grow", new[] { 523f, 659f, 784f }, 0.09f, 0.3f);
            unlock = Tones("unlock", new[] { 392f, 523f, 659f, 784f, 1046f }, 0.11f, 0.3f);
            click = Tones("click", new[] { 900f }, 0.03f, 0.2f);
            warn = Tones("warn", new[] { 300f, 220f }, 0.12f, 0.3f);
            water = Splash();
        }

        static AudioClip Tones(string name, float[] freqs, float noteLen, float volume)
        {
            int per = Mathf.CeilToInt(noteLen * Rate);
            var data = new float[per * freqs.Length];
            for (int n = 0; n < freqs.Length; n++)
            {
                for (int i = 0; i < per; i++)
                {
                    float t = (float)i / Rate;
                    float env = 1f - (float)i / per;
                    float wave = Mathf.Sign(Mathf.Sin(2f * Mathf.PI * freqs[n] * t)) * 0.5f + Mathf.Sin(2f * Mathf.PI * freqs[n] * t) * 0.5f;
                    data[n * per + i] = wave * env * volume;
                }
            }
            var clip = AudioClip.Create(name, data.Length, 1, Rate, false);
            clip.SetData(data, 0);
            return clip;
        }

        static AudioClip Splash()
        {
            int len = (int)(0.35f * Rate);
            var data = new float[len];
            var rng = new System.Random(3);
            float lp = 0f;
            for (int i = 0; i < len; i++)
            {
                float env = Mathf.Pow(1f - (float)i / len, 2f);
                float noise = (float)rng.NextDouble() * 2f - 1f;
                lp = Mathf.Lerp(lp, noise, 0.15f);
                data[i] = lp * env * 0.5f;
            }
            var clip = AudioClip.Create("water", len, 1, Rate, false);
            clip.SetData(data, 0);
            return clip;
        }

        void Play(AudioClip c)
        {
            var gm = GameManager.Instance;
            float vol = gm != null ? gm.Volume : 0.7f;
            if (c != null && vol > 0f) source.PlayOneShot(c, vol);
        }

        public void Pickup() => Play(pickup);
        public void Water() => Play(water);
        public void PlantSeed() => Play(plant);
        public void Grow() => Play(grow);
        public void Unlock() => Play(unlock);
        public void Click() => Play(click);
        public void Warn() => Play(warn);
    }
}
