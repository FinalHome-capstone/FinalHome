using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

[RequireComponent(typeof(UIDocument))]
public class SurvivalHud : MonoBehaviour
{
    const string LowClass = "low";
    const string PulseClass = "pulse";
    const string AlertClass = "alert";
    const string TickClass = "meter-tick";
    const float LowThreshold = 0.25f;
    const float PoisonVignetteStart = 0.4f;
    const float PulseSpeed = 2.5f;
    const float FlashSeconds = 0.3f;
    const int TickCount = 10;
    const int VignetteSize = 128;

    static readonly string[] BubbleRows =
    {
        "....####....",
        "..##....##..",
        ".#.ww.....#.",
        ".#.w......#.",
        "#..........#",
        "#..........#",
        "#..........#",
        "#..........#",
        ".#........#.",
        ".#........#.",
        "..##....##..",
        "....####...."
    };

    static readonly string[] SkullRows =
    {
        "............",
        "..ssssssss..",
        ".ssssssssss.",
        "ssssssssssss",
        "ss..ssss..ss",
        "ss..ssss..ss",
        "ssssssssssss",
        ".ssss..ssss.",
        "..ssssssss..",
        "...s.ss.s...",
        "...ssssss...",
        "............"
    };

    static readonly Color OxygenVignette = new Color(0.6f, 0.62f, 0.65f);
    static readonly Color PoisonVignette = new Color(0.1f, 0.35f, 0.12f);

    // testing - fake values you can change in the inspector while playing
    [SerializeField, Range(0f, 1f)] float oxygen = 1f;
    [SerializeField, Range(0f, 1f)] float poison = 0.25f;
    [SerializeField] bool co2Warning;

    VisualElement oxygenTrack;
    VisualElement poisonTrack;
    VisualElement oxygenFill;
    VisualElement poisonFill;
    VisualElement vignette;
    Label oxygenValue;
    Label poisonValue;
    Label warning;
    Texture2D vignetteTexture;
    Texture2D bubbleTexture;
    Texture2D skullTexture;
    float flashUntil;

    void OnEnable()
    {
        var root = GetComponent<UIDocument>().rootVisualElement;

        oxygenTrack = root.Q("oxygen-track");
        poisonTrack = root.Q("poison-track");
        oxygenFill = root.Q("oxygen-fill");
        poisonFill = root.Q("poison-fill");
        vignette = root.Q("vignette");
        oxygenValue = root.Q<Label>("oxygen-value");
        poisonValue = root.Q<Label>("poison-value");
        warning = root.Q<Label>("co2-warning");

        AddTicks(oxygenTrack);
        AddTicks(poisonTrack);

        vignetteTexture = CreateVignetteTexture();
        vignette.style.backgroundImage = Background.FromTexture2D(vignetteTexture);

        bubbleTexture = PixelArt.FromRows(BubbleRows, new Dictionary<char, Color32>
        {
            ['#'] = new Color32(120, 190, 235, 255),
            ['w'] = new Color32(255, 255, 255, 255)
        });
        skullTexture = PixelArt.FromRows(SkullRows, new Dictionary<char, Color32>
        {
            ['s'] = new Color32(225, 232, 220, 255)
        });

        root.Q("oxygen-icon").style.backgroundImage = Background.FromTexture2D(bubbleTexture);
        root.Q("poison-icon").style.backgroundImage = Background.FromTexture2D(skullTexture);

        Apply();
    }

    void OnDisable()
    {
        if (vignetteTexture != null) Destroy(vignetteTexture);
        if (bubbleTexture != null) Destroy(bubbleTexture);
        if (skullTexture != null) Destroy(skullTexture);
    }

    void OnValidate()
    {
        if (Application.isPlaying && oxygenFill != null) Apply();
    }

    void Update()
    {
        float pulse = Mathf.Sin(Time.unscaledTime * PulseSpeed * Mathf.PI) * 0.5f + 0.5f;

        oxygenFill.EnableInClassList(PulseClass, oxygen <= LowThreshold && pulse > 0.5f);
        poisonTrack.EnableInClassList(AlertClass, Time.unscaledTime < flashUntil);

        float oxygenTerm = Mathf.InverseLerp(LowThreshold, 0f, oxygen);
        float poisonTerm = Mathf.InverseLerp(PoisonVignetteStart, 1f, poison);

        vignette.style.opacity = Mathf.Max(oxygenTerm, poisonTerm) * (0.55f + 0.45f * pulse);
        vignette.style.unityBackgroundImageTintColor = oxygenTerm >= poisonTerm ? OxygenVignette : PoisonVignette;
    }

    // logic - call SetOxygen with current and max from the oxygen system
    public void SetOxygen(float current, float max)
    {
        oxygen = Normalize(current, max);
        Apply();
    }

    // logic - call SetPoison with current and max - the bar flashes when it goes up
    public void SetPoison(float current, float max)
    {
        float next = Normalize(current, max);
        if (next > poison) flashUntil = Time.unscaledTime + FlashSeconds;

        poison = next;
        Apply();
    }

    // logic - call SetCo2Warning true when the player is in co2 or the tether breaks
    public void SetCo2Warning(bool active)
    {
        co2Warning = active;
        Apply();
    }

    static float Normalize(float current, float max) => Mathf.Clamp01(current / Mathf.Max(0.0001f, max));

    static void AddTicks(VisualElement track)
    {
        for (int i = 1; i < TickCount; i++)
        {
            var tick = new VisualElement { pickingMode = PickingMode.Ignore };
            tick.AddToClassList(TickClass);
            tick.style.bottom = Length.Percent(i * 100f / TickCount);
            track.Add(tick);
        }
    }

    static Texture2D CreateVignetteTexture()
    {
        var texture = new Texture2D(VignetteSize, VignetteSize, TextureFormat.RGBA32, false)
        {
            wrapMode = TextureWrapMode.Clamp,
            filterMode = FilterMode.Bilinear,
            hideFlags = HideFlags.HideAndDontSave
        };

        var pixels = new Color32[VignetteSize * VignetteSize];

        for (int y = 0; y < VignetteSize; y++)
        {
            for (int x = 0; x < VignetteSize; x++)
            {
                float dx = (x + 0.5f) / VignetteSize * 2f - 1f;
                float dy = (y + 0.5f) / VignetteSize * 2f - 1f;
                float distance = Mathf.Sqrt(dx * dx + dy * dy) / Mathf.Sqrt(2f);
                byte alpha = (byte)(Mathf.SmoothStep(0.4f, 0.95f, distance) * 255f);

                pixels[y * VignetteSize + x] = new Color32(255, 255, 255, alpha);
            }
        }

        texture.SetPixels32(pixels);
        texture.Apply();

        return texture;
    }

    void Apply()
    {
        oxygenFill.style.height = Length.Percent(oxygen * 100f);
        oxygenFill.EnableInClassList(LowClass, oxygen <= LowThreshold);
        oxygenValue.text = $"{Mathf.RoundToInt(oxygen * 100f)}%";

        poisonFill.style.height = Length.Percent(poison * 100f);
        poisonValue.text = $"{Mathf.RoundToInt(poison * 100f)}%";

        warning.style.display = co2Warning ? DisplayStyle.Flex : DisplayStyle.None;
    }
}
