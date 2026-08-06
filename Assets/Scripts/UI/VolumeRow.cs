using UnityEngine;
using UnityEngine.UIElements;

/// <summary>
/// One "Master [-] ====slider==== [+] 100% [Mute]" row bound to an audio channel.
/// Reads and writes AudioManager directly, so every row that exists anywhere
/// shows the same values.
/// </summary>
public class VolumeRow
{
    const float StepSize = 0.1f;

    readonly AudioChannel channel;
    readonly Slider slider;
    readonly Label valueLabel;
    readonly Button muteButton;

    public VolumeRow(VisualElement parent, AudioChannel channel)
    {
        this.channel = channel;

        var row = new VisualElement();
        row.AddToClassList("volume-row");

        var nameLabel = new Label(channel.ToString());
        nameLabel.AddToClassList("volume-name");

        slider = new Slider(0f, 1f);
        slider.AddToClassList("volume-slider");
        slider.RegisterValueChangedCallback(evt => SetVolume(evt.newValue));

        valueLabel = new Label();
        valueLabel.AddToClassList("volume-value");

        muteButton = new Button(ToggleMute);
        muteButton.AddToClassList("volume-mute");

        row.Add(nameLabel);
        row.Add(StepButton("-", -StepSize));
        row.Add(slider);
        row.Add(StepButton("+", StepSize));
        row.Add(valueLabel);
        row.Add(muteButton);

        parent.Add(row);
        Refresh();
    }

    Button StepButton(string text, float delta)
    {
        var button = new Button(() => SetVolume(AudioManager.Instance.GetVolume(channel) + delta)) { text = text };
        button.AddToClassList("volume-step");
        return button;
    }

    void SetVolume(float volume)
    {
        AudioManager.Instance.SetVolume(channel, volume);
        Refresh();
    }

    void ToggleMute()
    {
        AudioManager.Instance.SetMuted(channel, !AudioManager.Instance.IsMuted(channel));
        Refresh();
    }

    void Refresh()
    {
        float volume = AudioManager.Instance.GetVolume(channel);
        bool muted = AudioManager.Instance.IsMuted(channel);

        // Without-notify, otherwise setting the slider re-enters SetVolume.
        slider.SetValueWithoutNotify(volume);
        valueLabel.text = $"{Mathf.RoundToInt(volume * 100f)}%";
        muteButton.text = muted ? "Unmute" : "Mute";
        muteButton.EnableInClassList("muted", muted);
    }
}
