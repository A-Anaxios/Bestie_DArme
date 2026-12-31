using UnityEngine;

public enum BestieColorblind { Off = 0, Protanopia = 1, Deuteranopia = 2, Tritanopia = 3 }

// SettingsManager: tutte le preferenze, salvate con PlayerPrefs e applicate subito (audio, grafica, FPS, controlli...).
public class BestieSettings : MonoBehaviour
{
    public static BestieSettings Instance;

    public const int KeyAttack = 0, KeyDodge = 1, KeyAbility1 = 2, KeyAbility2 = 3, KeyAbility3 = 4, KeyPause = 5, KeyCount = 6;
    public static readonly KeyCode[] DefaultKeys = { KeyCode.J, KeyCode.Space, KeyCode.Alpha1, KeyCode.Alpha2, KeyCode.Alpha3, KeyCode.Escape };
    public static readonly int[] FpsValues = { 30, 60, 90, 120 };
    public static readonly float[] ResolutionScales = { 0.5f, 0.75f, 1f };
    public static readonly float[] TextScales = { 0.85f, 1f, 1.2f, 1.4f };

    // Audio
    public float VolMaster = 0.8f, VolMusic = 0.6f, VolSfx = 0.8f, VolVoice = 0.8f;
    // Grafica
    public int Quality = 1;                 // 0 bassa, 1 media, 2 alta
    public bool Shadows, Particles = true;
    public float ViewDistance = 1f;         // zoom della camera (area di arena visibile)
    public int ResolutionIndex = 2;         // 0 = 50%, 1 = 75%, 2 = 100%
    // Prestazioni
    public int FpsIndex = 1;
    public bool PowerSaver;
    // Controlli
    public float ButtonScale = 1f, StickSensitivity = 1f, OffsetX, OffsetY;
    public bool LeftHanded;
    public readonly KeyCode[] Keys = new KeyCode[KeyCount];
    // Gameplay
    public bool Vibration = true, AimAssist = true, DamageNumbers = true, EnemyBars = true, ShowCooldowns = true, Hints = true;
    // Accessibilita'
    public int TextSize = 1;
    public bool HighContrast;
    public BestieColorblind Colorblind = BestieColorblind.Off;

    public int Version;                     // incrementato a ogni modifica: la UI ricostruisce gli stili
    private float appliedResScale = -1f;
    private float lastVibrate;

    public bool ParticlesOn { get { return Particles && !PowerSaver; } }
    public bool ShadowsOn { get { return Shadows && !PowerSaver; } }
    public float TextScale { get { return TextScales[Mathf.Clamp(TextSize, 0, TextScales.Length - 1)]; } }
    public int EffectiveFps { get { return PowerSaver ? 30 : FpsValues[Mathf.Clamp(FpsIndex, 0, FpsValues.Length - 1)]; } }

    public static Color FriendColor
    {
        get
        {
            BestieColorblind c = Instance != null ? Instance.Colorblind : BestieColorblind.Off;
            if (c == BestieColorblind.Protanopia || c == BestieColorblind.Deuteranopia) return new Color(0.20f, 0.55f, 1f);
            if (c == BestieColorblind.Tritanopia) return new Color(0.20f, 0.85f, 0.40f);
            return new Color(0.25f, 0.82f, 0.36f);
        }
    }

    public static Color EnemyColor
    {
        get
        {
            BestieColorblind c = Instance != null ? Instance.Colorblind : BestieColorblind.Off;
            if (c == BestieColorblind.Protanopia || c == BestieColorblind.Deuteranopia) return new Color(1f, 0.65f, 0.10f);
            if (c == BestieColorblind.Tritanopia) return new Color(0.95f, 0.20f, 0.60f);
            return new Color(0.86f, 0.24f, 0.20f);
        }
    }

    private void Awake()
    {
        Instance = this;
        Load();
        BestieLoc.Current = (BestieLang)Mathf.Clamp(BestieSave.GetInt("lang", DefaultLanguage()), 0, 3);
        Apply();
    }

    private static int DefaultLanguage()
    {
        switch (Application.systemLanguage)
        {
            case SystemLanguage.German: return (int)BestieLang.De;
            case SystemLanguage.Spanish: return (int)BestieLang.Es;
            case SystemLanguage.English: return (int)BestieLang.En;
            default: return (int)BestieLang.It;
        }
    }

    public void Load()
    {
        VolMaster = BestieSave.GetFloat("vol_master", 0.8f);
        VolMusic = BestieSave.GetFloat("vol_music", 0.6f);
        VolSfx = BestieSave.GetFloat("vol_sfx", 0.8f);
        VolVoice = BestieSave.GetFloat("vol_voice", 0.8f);
        Quality = BestieSave.GetInt("quality", 1);
        Shadows = BestieSave.GetBool("shadows", false);
        Particles = BestieSave.GetBool("particles", true);
        ViewDistance = BestieSave.GetFloat("view", 1f);
        ResolutionIndex = Mathf.Clamp(BestieSave.GetInt("resolution", 2), 0, 2);
        FpsIndex = Mathf.Clamp(BestieSave.GetInt("fps", 1), 0, 3);
        PowerSaver = BestieSave.GetBool("powersaver", false);
        ButtonScale = BestieSave.GetFloat("btn_scale", 1f);
        StickSensitivity = BestieSave.GetFloat("stick", 1f);
        OffsetX = BestieSave.GetFloat("off_x", 0f);
        OffsetY = BestieSave.GetFloat("off_y", 0f);
        LeftHanded = BestieSave.GetBool("lefthanded", false);
        for (int i = 0; i < KeyCount; i++) Keys[i] = (KeyCode)BestieSave.GetInt("key_" + i, (int)DefaultKeys[i]);
        Vibration = BestieSave.GetBool("vibration", true);
        AimAssist = BestieSave.GetBool("aimassist", true);
        DamageNumbers = BestieSave.GetBool("dmgnum", true);
        EnemyBars = BestieSave.GetBool("enemybars", true);
        ShowCooldowns = BestieSave.GetBool("cooldowns", true);
        Hints = BestieSave.GetBool("hints", true);
        TextSize = Mathf.Clamp(BestieSave.GetInt("textsize", 1), 0, 3);
        HighContrast = BestieSave.GetBool("contrast", false);
        Colorblind = (BestieColorblind)Mathf.Clamp(BestieSave.GetInt("colorblind", 0), 0, 3);
    }

    public void Save()
    {
        BestieSave.SetFloat("vol_master", VolMaster); BestieSave.SetFloat("vol_music", VolMusic);
        BestieSave.SetFloat("vol_sfx", VolSfx); BestieSave.SetFloat("vol_voice", VolVoice);
        BestieSave.SetInt("quality", Quality); BestieSave.SetBool("shadows", Shadows); BestieSave.SetBool("particles", Particles);
        BestieSave.SetFloat("view", ViewDistance); BestieSave.SetInt("resolution", ResolutionIndex);
        BestieSave.SetInt("fps", FpsIndex); BestieSave.SetBool("powersaver", PowerSaver);
        BestieSave.SetFloat("btn_scale", ButtonScale); BestieSave.SetFloat("stick", StickSensitivity);
        BestieSave.SetFloat("off_x", OffsetX); BestieSave.SetFloat("off_y", OffsetY); BestieSave.SetBool("lefthanded", LeftHanded);
        for (int i = 0; i < KeyCount; i++) BestieSave.SetInt("key_" + i, (int)Keys[i]);
        BestieSave.SetBool("vibration", Vibration); BestieSave.SetBool("aimassist", AimAssist); BestieSave.SetBool("dmgnum", DamageNumbers);
        BestieSave.SetBool("enemybars", EnemyBars); BestieSave.SetBool("cooldowns", ShowCooldowns); BestieSave.SetBool("hints", Hints);
        BestieSave.SetInt("textsize", TextSize); BestieSave.SetBool("contrast", HighContrast); BestieSave.SetInt("colorblind", (int)Colorblind);
        BestieSave.SetInt("lang", (int)BestieLoc.Current);
        BestieSave.Flush();
    }

    // Da chiamare dopo ogni modifica dalla schermata Opzioni: applica, salva e fa ricostruire la UI.
    public void Changed()
    {
        Version++;
        Apply();
        Save();
    }

    public void ResetKeys()
    {
        for (int i = 0; i < KeyCount; i++) Keys[i] = DefaultKeys[i];
        Changed();
    }

    public bool FpsSupported(int index)
    {
        int v = FpsValues[Mathf.Clamp(index, 0, FpsValues.Length - 1)];
        if (v <= 60) return true;
        float hz = (float)Screen.currentResolution.refreshRateRatio.value;
        if (hz < 1f) hz = 60f;
        return v <= hz + 1f;
    }

    public void Apply()
    {
        AudioListener.volume = VolMaster;
        BestieAudio a = BestieAudio.Instance;
        if (a != null) a.Refresh();

        int levels = Mathf.Max(1, QualitySettings.names.Length);
        int level = Quality <= 0 ? 0 : (Quality == 1 ? levels / 2 : levels - 1);
        QualitySettings.SetQualityLevel(level, true);
        QualitySettings.shadows = ShadowsOn ? ShadowQuality.HardOnly : ShadowQuality.Disable;
        QualitySettings.shadowDistance = 40f;

        Application.targetFrameRate = EffectiveFps;

        float scale = ResolutionScales[Mathf.Clamp(ResolutionIndex, 0, 2)];
        if (PowerSaver) scale = Mathf.Min(scale, 0.75f);
        if (Application.isMobilePlatform && !Mathf.Approximately(scale, appliedResScale))
        {
            appliedResScale = scale;
            int w = Display.main.systemWidth, h = Display.main.systemHeight;
            if (w > 0 && h > 0) Screen.SetResolution(Mathf.RoundToInt(w * scale), Mathf.RoundToInt(h * scale), true);
        }
    }

    public static void Vibrate()
    {
        BestieSettings s = Instance;
        if (s == null || !s.Vibration || !Application.isMobilePlatform) return;
        if (Time.unscaledTime - s.lastVibrate < 0.25f) return;
        s.lastVibrate = Time.unscaledTime;
        Handheld.Vibrate();
    }

    private void OnApplicationPause(bool paused) { if (paused) Save(); }
    private void OnApplicationQuit() { Save(); }
}
