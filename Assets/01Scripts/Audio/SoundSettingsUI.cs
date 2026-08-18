using UnityEngine;
using UnityEngine.UI;

public class SoundSettingsUI : MonoBehaviour
{
    [Header("Settings Window")]
    [SerializeField] private GameObject settingsPanel;
    [SerializeField] private bool pauseGameWhileOpen = true;
    [SerializeField] private KeyCode settingsKey = KeyCode.Escape;

    [Header("Volume Sliders")]
    [SerializeField] private Slider masterSlider;
    [SerializeField] private Slider bgmSlider;
    [SerializeField] private Slider sfxSlider;

    private float _timeScaleBeforePause = 1f;
    private bool _pausedByThisMenu;

    private void Start()
    {
        SetupSlider(masterSlider);
        SetupSlider(bgmSlider);
        SetupSlider(sfxSlider);
        RefreshSliders();

        if (masterSlider != null) masterSlider.onValueChanged.AddListener(SetMasterVolume);
        if (bgmSlider != null) bgmSlider.onValueChanged.AddListener(SetBgmVolume);
        if (sfxSlider != null) sfxSlider.onValueChanged.AddListener(SetSfxVolume);
    }

    private void Update()
    {
        if (Input.GetKeyDown(settingsKey))
            ToggleSettings();
    }
    private void OnDestroy()
    {
        if (masterSlider != null) masterSlider.onValueChanged.RemoveListener(SetMasterVolume);
        if (bgmSlider != null) bgmSlider.onValueChanged.RemoveListener(SetBgmVolume);
        if (sfxSlider != null) sfxSlider.onValueChanged.RemoveListener(SetSfxVolume);
    }

    private void SetupSlider(Slider slider)
    {
        if (slider == null) return;
        slider.minValue = 0f;
        slider.maxValue = 1f;
        slider.wholeNumbers = false;
    }

    private void RefreshSliders()
    {
        if (GameAudio.Instance == null) return;
        if (masterSlider != null) masterSlider.SetValueWithoutNotify(GameAudio.Instance.MasterVolume);
        if (bgmSlider != null) bgmSlider.SetValueWithoutNotify(GameAudio.Instance.BgmVolume);
        if (sfxSlider != null) sfxSlider.SetValueWithoutNotify(GameAudio.Instance.SfxVolume);
    }

    public void OpenSettings()
    {
        if (settingsPanel != null) settingsPanel.SetActive(true);
        RefreshSliders();
        if (pauseGameWhileOpen && !_pausedByThisMenu)
        {
            _timeScaleBeforePause = Time.timeScale > 0f ? Time.timeScale : 1f;
            Time.timeScale = 0f;
            _pausedByThisMenu = true;
        }
    }

    public void CloseSettings()
    {
        if (settingsPanel != null) settingsPanel.SetActive(false);
        RestoreTimeScale();
        PlayerPrefs.Save();
    }

    private void OnDisable()
    {
        RestoreTimeScale();
    }

    private void RestoreTimeScale()
    {
        if (!_pausedByThisMenu)
            return;

        Time.timeScale = _timeScaleBeforePause;
        _pausedByThisMenu = false;
    }
    public void ToggleSettings()
    {
        if (settingsPanel != null && settingsPanel.activeSelf) CloseSettings();
        else OpenSettings();
    }

    public void SetMasterVolume(float value) => GameAudio.Instance?.SetMasterVolume(value);
    public void SetBgmVolume(float value) => GameAudio.Instance?.SetBgmVolume(value);
    public void SetSfxVolume(float value) => GameAudio.Instance?.SetSfxVolume(value);
}
