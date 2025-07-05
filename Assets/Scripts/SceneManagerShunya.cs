using UnityEngine;

public class SceneManagerShunya : MonoBehaviour
{
    public GameObject introUI;
    public GameObject orb;
    public GameObject ambientWind;
    public GameObject tibetanBowlSound;
    public GameObject riverSound;
    public SoundModeController soundModeController;

    private bool meditationStarted = false;

    void Start()
    {
        ShowIntroUI();
    }

    public void OnBeginMeditation()
    {
        introUI.SetActive(false);
        orb.SetActive(true);
        StartEnvironmentSounds();
        meditationStarted = true;
    }

    public void OnStartSoundOnlyMode()
    {
        introUI.SetActive(false);
        orb.SetActive(false);
        StartEnvironmentSounds();
        meditationStarted = true;

        soundModeController.StartFadeToBlack();
    }

    public void GoBackToMainMenu()
    {
        ShowIntroUI();
        soundModeController.StartFadeToClear();
        meditationStarted = false;
    }

    void Update()
    {
        if (meditationStarted)
        {
            // Front triggers (index trigger) → toggle fade
            if (OVRInput.GetDown(OVRInput.Button.PrimaryIndexTrigger) ||
                OVRInput.GetDown(OVRInput.Button.SecondaryIndexTrigger))
            {
                soundModeController.ToggleSoundMode();
            }

            // Side grip buttons → return to main menu
            if (OVRInput.GetDown(OVRInput.Button.PrimaryHandTrigger) ||
                OVRInput.GetDown(OVRInput.Button.SecondaryHandTrigger))
            {
                GoBackToMainMenu();
            }

            // B (right controller) or Y (left controller) → quit app
            if (OVRInput.GetDown(OVRInput.Button.Two))
            {
                Application.Quit();
            }
        }
    }

    private void ShowIntroUI()
    {
        introUI.SetActive(true);
        orb.SetActive(false);
        ambientWind.SetActive(false);
        tibetanBowlSound.SetActive(false);
        riverSound.SetActive(false);
    }

    private void StartEnvironmentSounds()
    {
        ambientWind.SetActive(true);
        tibetanBowlSound.SetActive(true);
        riverSound.SetActive(true);
    }
}
