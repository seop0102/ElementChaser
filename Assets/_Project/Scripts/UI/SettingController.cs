using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SettingController : MonoBehaviour
{
    [SerializeField] private TMP_Dropdown _resolutionDropdown;
    [SerializeField] private Toggle _fullscreenToggle;
    [SerializeField] private Toggle _windowedToggle;

    private Resolution[] _resolutions;

    private void Start()
    {
        SetUpResolutionDropdown();
        SetUpScreenModeToggles();
    }

    private void SetUpResolutionDropdown()
    {
        Resolution[] availableResolutions = Screen.resolutions;

        List<Resolution> uniqueResolutions = new List<Resolution>();
        HashSet<Vector2Int> addedResolutions = new HashSet<Vector2Int>();

        // 동일한 가로, 세로 해상도 중복 제거
        foreach (Resolution resolution in availableResolutions)
        {
            Vector2Int size = new Vector2Int(
                resolution.width,
                resolution.height
            );

            if (addedResolutions.Add(size))
            {
                uniqueResolutions.Add(resolution);
            }
        }

        _resolutions = uniqueResolutions.ToArray();

        _resolutionDropdown.ClearOptions();

        List<string> options = new List<string>();

        int currentResolutionIndex = 0;

        for (int i = 0; i < _resolutions.Length; i++)
        {
            Resolution resolution = _resolutions[i];

            options.Add(
                $"{resolution.width} X {resolution.height}"
            );

            if (resolution.width == Screen.width &&
                resolution.height == Screen.height)
            {
                currentResolutionIndex = i;
            }
        }

        _resolutionDropdown.AddOptions(options);

        _resolutionDropdown.SetValueWithoutNotify(
            currentResolutionIndex
        );

        _resolutionDropdown.RefreshShownValue();
    }

    private void SetUpScreenModeToggles()
    {
        bool isFullscreen = Screen.fullScreen;

        _fullscreenToggle.SetIsOnWithoutNotify(isFullscreen);
        _windowedToggle.SetIsOnWithoutNotify(!isFullscreen);
    }

    public void SetResolution(int resolutionIndex)
    {
        if (_resolutions == null ||
            resolutionIndex < 0 ||
            resolutionIndex >= _resolutions.Length)
        {
            return;
        }

        Resolution resolution = _resolutions[resolutionIndex];

        Screen.SetResolution(
            resolution.width,
            resolution.height,
            Screen.fullScreenMode
        );
    }

    public void SetFullscreen(bool isOn)
    {
        if (!isOn)
            return;

        _windowedToggle.SetIsOnWithoutNotify(false);

        Screen.fullScreenMode =
            FullScreenMode.FullScreenWindow;
    }

    public void SetWindowed(bool isOn)
    {
        if (!isOn)
            return;

        _fullscreenToggle.SetIsOnWithoutNotify(false);

        Screen.fullScreenMode =
            FullScreenMode.Windowed;
    }
}