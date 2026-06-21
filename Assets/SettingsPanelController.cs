using UnityEngine;
using UnityEngine.UI;

public class SettingsPanelController : MonoBehaviour
{
    [SerializeField] private Slider mouseSensitivitySlider;
    [SerializeField] private Slider musicVolumeSlider;

    bool slidersWired;

    public void Configure(Slider mouseSlider, Slider musicSlider)
    {
        mouseSensitivitySlider = mouseSlider;
        musicVolumeSlider = musicSlider;
        EnsureReady();
    }

    void Awake()
    {
        ResolveSliders();
    }

    void OnEnable()
    {
        EnsureReady();
    }

    void EnsureReady()
    {
        ResolveSliders();
        WireSliders();
        RefreshFromSaved();
    }

    void ResolveSliders()
    {
        if (mouseSensitivitySlider == null)
            mouseSensitivitySlider = transform.Find("MouseSensitivitySlider")?.GetComponent<Slider>();

        if (musicVolumeSlider == null)
            musicVolumeSlider = transform.Find("MusicVolumeSlider")?.GetComponent<Slider>();
    }

    void WireSliders()
    {
        if (slidersWired)
            return;

        if (mouseSensitivitySlider != null)
        {
            mouseSensitivitySlider.onValueChanged.RemoveListener(OnMouseSensitivityChanged);
            mouseSensitivitySlider.onValueChanged.AddListener(OnMouseSensitivityChanged);
        }

        if (musicVolumeSlider != null)
        {
            musicVolumeSlider.onValueChanged.RemoveListener(OnMusicVolumeChanged);
            musicVolumeSlider.onValueChanged.AddListener(OnMusicVolumeChanged);
        }

        slidersWired = mouseSensitivitySlider != null || musicVolumeSlider != null;
    }

    public void RefreshFromSaved()
    {
        if (mouseSensitivitySlider != null)
            mouseSensitivitySlider.SetValueWithoutNotify(GameSettings.MouseSensitivityNormalized);

        if (musicVolumeSlider != null)
            musicVolumeSlider.SetValueWithoutNotify(GameSettings.MusicVolumeNormalized);
    }

    public void PersistToStorage()
    {
        if (mouseSensitivitySlider != null)
            GameSettings.MouseSensitivityNormalized = mouseSensitivitySlider.value;

        if (musicVolumeSlider != null)
            GameSettings.MusicVolumeNormalized = musicVolumeSlider.value;
    }

    void OnMouseSensitivityChanged(float value)
    {
        GameSettings.MouseSensitivityNormalized = value;
    }

    void OnMusicVolumeChanged(float value)
    {
        GameSettings.MusicVolumeNormalized = value;
    }
}
