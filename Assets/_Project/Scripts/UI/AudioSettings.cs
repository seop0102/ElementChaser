using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;
using TMPro;

public class AudioSettings : MonoBehaviour
{
    [Header("Audio Mixer")]
    [SerializeField] private AudioMixer audioMixer;

    [Header("Sliders")]
    [SerializeField] private Slider bgmSlider;
    [SerializeField] private Slider sfxSlider;

    [Header("Volume Text (Optional)")]
    [SerializeField] private TMP_Text bgmValueText;
    [SerializeField] private TMP_Text sfxValueText;

    private const string BGMKey = "BGMVolume";
    private const string SFXKey = "SFXVolume";

    private const float DefaultBGM = 0.5f;
    private const float DefaultSFX = 0.5f;

    private void Start()
    {
        float bgm = Mathf.Clamp01(
            PlayerPrefs.GetFloat(BGMKey, DefaultBGM));

        float sfx = Mathf.Clamp01(
            PlayerPrefs.GetFloat(SFXKey, DefaultSFX));

        if (bgmSlider != null)
        {
            bgmSlider.SetValueWithoutNotify(bgm);
            bgmSlider.onValueChanged.AddListener(SetBGMVolume);
        }

        if (sfxSlider != null)
        {
            sfxSlider.SetValueWithoutNotify(sfx);
            sfxSlider.onValueChanged.AddListener(SetSFXVolume);
        }

        SetBGMVolume(bgm);
        SetSFXVolume(sfx);
    }

    public void SetBGMVolume(float value)
    {
        value = Mathf.Clamp01(value);

        if (audioMixer != null)
            audioMixer.SetFloat(BGMKey, ToDecibel(value));

        if (bgmValueText != null)
            bgmValueText.text =
                $"{Mathf.RoundToInt(value * 100)}%";

        PlayerPrefs.SetFloat(BGMKey, value);
    }

    public void SetSFXVolume(float value)
    {
        value = Mathf.Clamp01(value);

        if (audioMixer != null)
            audioMixer.SetFloat(SFXKey, ToDecibel(value));

        if (sfxValueText != null)
            sfxValueText.text =
                $"{Mathf.RoundToInt(value * 100)}%";

        PlayerPrefs.SetFloat(SFXKey, value);
    }

    private float ToDecibel(float value)
    {
        if (value <= 0.0001f)
            return -80f;

        return Mathf.Log10(value) * 20f;
    }

    private void OnApplicationPause(bool paused)
    {
        if (paused)
            PlayerPrefs.Save();
    }

    private void OnApplicationQuit()
    {
        PlayerPrefs.Save();
    }

    private void OnDisable()
    {
        PlayerPrefs.Save();
    }

    private void OnDestroy()
    {
        if (bgmSlider != null)
            bgmSlider.onValueChanged.RemoveListener(SetBGMVolume);

        if (sfxSlider != null)
            sfxSlider.onValueChanged.RemoveListener(SetSFXVolume);

        PlayerPrefs.Save();
    }
}