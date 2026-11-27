using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;


public class OptionsMenuLogic : MonoBehaviour
{

    public Slider volumeSlider;
    public Toggle fullscreenToggle;
    public TMP_Dropdown resolutionDropdown;

    private List<Resolution> resolutions = new List<Resolution>();

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // Volume
        float volume = PlayerPrefs.GetFloat("MasterVolume", 0.5f);
        volumeSlider.value = volume;
        AudioListener.volume = volume;

        // Plein ecran
        bool fullscreen = PlayerPrefs.GetInt("Fullscreen", 1) == 1;
        fullscreenToggle.isOn = fullscreen;
        Screen.fullScreen = fullscreen;

        // Resolutions (on garde une seule fois chaque taille)
        List<string> options = new List<string>();
        int currentIndex = 0;

        foreach (Resolution r in Screen.resolutions)
        {
            if (resolutions.Count > 0 && resolutions[resolutions.Count - 1].width == r.width && resolutions[resolutions.Count - 1].height == r.height)
            {
                continue;
            }

            resolutions.Add(r);
            options.Add(r.width + " x " + r.height);

            if (r.width == Screen.width && r.height == Screen.height)
            {
                currentIndex = resolutions.Count - 1;
            }
        }

        resolutionDropdown.ClearOptions();
        resolutionDropdown.AddOptions(options);
        resolutionDropdown.value = PlayerPrefs.GetInt("Resolution", currentIndex);
        resolutionDropdown.RefreshShownValue();

        // On branche les evenements apres avoir mis les valeurs de depart
        volumeSlider.onValueChanged.AddListener(SetVolume);
        fullscreenToggle.onValueChanged.AddListener(SetFullscreen);
        resolutionDropdown.onValueChanged.AddListener(SetResolution);
    }

    public void SetVolume(float value)
    {
        AudioListener.volume = value;
        PlayerPrefs.SetFloat("MasterVolume", value);
    }

    public void SetFullscreen(bool isFullscreen)
    {
        Screen.fullScreen = isFullscreen;
        PlayerPrefs.SetInt("Fullscreen", isFullscreen ? 1 : 0);
    }

    public void SetResolution(int index)
    {
        Resolution r = resolutions[index];
        Screen.SetResolution(r.width, r.height, Screen.fullScreen);
        PlayerPrefs.SetInt("Resolution", index);
    }


}