using UnityEngine;

public enum BestieSfx { Click, Hit, Swing, Ability, Dodge, Hurt, Victory, Defeat }

// AudioManager: non ci sono file audio nel progetto, quindi suoni e musica sono sintetizzati da codice all'avvio.
// Tre canali con volume separato: musica, effetti, voce (annunci di vittoria/sconfitta, finche' non ci saranno voci vere).
public class BestieAudio : MonoBehaviour
{
    public static BestieAudio Instance;
    private const int Rate = 22050;
    private const float TwoPi = 6.2832f;

    private AudioSource music, sfx, voice;
    private AudioClip[] clips;
    private AudioClip menuMusic, battleMusic;
    private readonly float[] lastPlayed = new float[8];
    private bool battleNow;

    private void Awake()
    {
        Instance = this;
        music = gameObject.AddComponent<AudioSource>(); music.loop = true; music.playOnAwake = false;
        sfx = gameObject.AddComponent<AudioSource>(); sfx.playOnAwake = false;
        voice = gameObject.AddComponent<AudioSource>(); voice.playOnAwake = false;
        Generate();
        Refresh();
    }

    public void Refresh()
    {
        BestieSettings s = BestieSettings.Instance;
        if (s == null || music == null) return;
        music.volume = s.VolMusic;
        sfx.volume = s.VolSfx;
        voice.volume = s.VolVoice;
    }

    public void PlayMusic(bool battle)
    {
        AudioClip c = battle ? battleMusic : menuMusic;
        if (music.clip == c && music.isPlaying) return;
        battleNow = battle;
        music.clip = c;
        music.Play();
    }

    public void PlaySfx(BestieSfx s)
    {
        int i = (int)s;
        if (clips == null || Time.unscaledTime - lastPlayed[i] < 0.05f) return;
        lastPlayed[i] = Time.unscaledTime;
        if (s == BestieSfx.Victory || s == BestieSfx.Defeat) voice.PlayOneShot(clips[i]);
        else sfx.PlayOneShot(clips[i]);
    }

    public static void Sfx(BestieSfx s) { if (Instance != null) Instance.PlaySfx(s); }

    private static AudioClip Make(string name, float seconds, System.Func<float, float> f)
    {
        int n = Mathf.Max(1, (int)(seconds * Rate));
        float[] d = new float[n];
        for (int i = 0; i < n; i++) d[i] = Mathf.Clamp(f(i / (float)Rate), -1f, 1f);
        AudioClip c = AudioClip.Create(name, n, 1, Rate, false);
        c.SetData(d, 0);
        return c;
    }

    private void Generate()
    {
        System.Random rng = new System.Random(7);
        System.Func<float> noise = () => (float)(rng.NextDouble() * 2.0 - 1.0);
        clips = new AudioClip[8];
        clips[(int)BestieSfx.Click] = Make("click", 0.09f, t => Mathf.Sin(TwoPi * 900f * t) * Mathf.Exp(-t * 45f) * 0.5f);
        clips[(int)BestieSfx.Hit] = Make("hit", 0.2f, t => (noise() * 0.6f + Mathf.Sin(TwoPi * 140f * t)) * Mathf.Exp(-t * 16f) * 0.6f);
        clips[(int)BestieSfx.Swing] = Make("swing", 0.16f, t => noise() * Mathf.Sin(3.1416f * t / 0.16f) * 0.3f);
        clips[(int)BestieSfx.Ability] = Make("ability", 0.45f, t => Mathf.Sin(TwoPi * (280f + 900f * t) * t) * Mathf.Exp(-t * 4f) * 0.5f);
        clips[(int)BestieSfx.Dodge] = Make("dodge", 0.2f, t => noise() * Mathf.Exp(-t * 14f) * 0.35f);
        clips[(int)BestieSfx.Hurt] = Make("hurt", 0.3f, t => Mathf.Sin(TwoPi * 110f * t + 3f * Mathf.Sin(TwoPi * 28f * t)) * Mathf.Exp(-t * 8f) * 0.7f);
        float[] up = { 523.25f, 659.25f, 783.99f, 1046.5f };
        float[] down = { 392f, 329.6f, 293.7f, 246.9f };
        clips[(int)BestieSfx.Victory] = Make("victory", 1.0f, t => { int k = Mathf.Min(3, (int)(t / 0.2f)); float lt = t - k * 0.2f; return Mathf.Sin(TwoPi * up[k] * t) * Mathf.Exp(-lt * 5f) * 0.5f; });
        clips[(int)BestieSfx.Defeat] = Make("defeat", 1.0f, t => { int k = Mathf.Min(3, (int)(t / 0.25f)); float lt = t - k * 0.25f; return Mathf.Sin(TwoPi * down[k] * t) * Mathf.Exp(-lt * 4f) * 0.5f; });

        // Musica: 8 s di ambiente (frequenze con cicli interi: il loop non ha scatti).
        menuMusic = Make("music_menu", 8f, t =>
        {
            float lfo = 0.6f + 0.4f * Mathf.Sin(TwoPi * 0.125f * t);
            float v = Mathf.Sin(TwoPi * 110f * t) + 0.6f * Mathf.Sin(TwoPi * 165f * t) + 0.4f * Mathf.Sin(TwoPi * 220f * t) + 0.25f * Mathf.Sin(TwoPi * 262f * t);
            float chime = Mathf.Sin(TwoPi * 880f * t) * Mathf.Exp(-(t % 4f) * 2.5f) * 0.18f;
            return v * 0.18f * lfo + chime;
        });
        // Battaglia: 10 s a 96 BPM (16 battiti esatti).
        battleMusic = Make("music_battle", 10f, t =>
        {
            const float beat = 0.625f;
            float bt = t % beat;
            float kick = Mathf.Sin(TwoPi * 55f * bt) * Mathf.Exp(-bt * 14f) * 0.7f;
            float half = beat * 0.5f;
            float hat = (((int)(t / half)) % 2 == 1) ? noise() * Mathf.Exp(-(t % half) * 40f) * 0.12f : 0f;
            float pad = (Mathf.Sin(TwoPi * 110f * t) + 0.5f * Mathf.Sin(TwoPi * 131f * t) + 0.5f * Mathf.Sin(TwoPi * 165f * t)) * 0.10f;
            return kick + hat + pad;
        });
    }
}
