using System.Collections;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class PauseMenu : MonoBehaviour
{
    [SerializeField] private GameObject pauseMenu;
    private bool isPaused;
    [SerializeField] UnityEvent OnPause;
    [SerializeField] UnityEvent OnResume;
    [SerializeField] Slider masterVolumeSlider;
    [SerializeField] Slider sfxVolumeSlider;
    [SerializeField] Slider musicVolumeSlider;
    [SerializeField] AudioManager audioManager;
    [SerializeField] bool showQuitButton = true;
    [SerializeField] Button quitButton;

    void Start()
    {
        masterVolumeSlider.onValueChanged.AddListener(audioManager.SetMasterVolume);
        musicVolumeSlider.onValueChanged.AddListener(audioManager.SetMusicVolume);
        sfxVolumeSlider.onValueChanged.AddListener(audioManager.SetSFXVolume);
    }
    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (isPaused)
                Resume();
            else
                Pause();
        }
    }

    public void Pause()
    {
        isPaused = true;
        pauseMenu.SetActive(true);
        Time.timeScale = 0f;
        masterVolumeSlider.value = audioManager.GetNormalizedVolume("MasterVolume");
        sfxVolumeSlider.value = audioManager.GetNormalizedVolume("SFXVolume");
        musicVolumeSlider.value = audioManager.GetNormalizedVolume("MusicVolume");
        if (!showQuitButton)
            quitButton.gameObject.SetActive(false);
        OnPause?.Invoke();
    }

    public void Resume()
    {
        isPaused = false;
        pauseMenu.SetActive(false);
        Time.timeScale = 1f;
        OnResume?.Invoke();
    }

    public void BackToMainMenu()
    {
        Resume();
        SceneManager.LoadScene("MainMenu");
    }
}
