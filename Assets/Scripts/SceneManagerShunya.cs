using UnityEngine;
using UnityEngine.XR;
using UnityEngine.Video;
using UnityEngine.SceneManagement;
using System.Collections;

public class SceneManagerShunya : MonoBehaviour
{
    public GameObject introUI;
    public GameObject orb;
    public GameObject ambientWind;
    public GameObject tibetanBowlSound;
    public GameObject riverSound;
    public SoundModeController soundModeController;

    public AudioSource introVoiceOverSource;
    public AudioSource introMusicSource;

    public VideoPlayer meditationVideoPlayer;

    public GameObject endcanvas;
    public AudioSource endmusicSource;
    public AudioSource endvoSource;
    public GameObject backSoundSource;


    private bool meditationStarted = false;
    private bool exitSequenceTriggered = false;

    void Start()
    {
        XRSettings.eyeTextureResolutionScale = 1.0f;
        ShowIntroUI();

        introMusicSource.volume = 0.3f;
        introVoiceOverSource.volume = 1.0f;
        endmusicSource.volume = 0.3f;
        endvoSource.volume = 1.0f;

        introMusicSource.Play();
        Invoke(nameof(PlayIntroVoiceover), 7f);

        meditationVideoPlayer.isLooping = true;  // Continuous video loop
        meditationVideoPlayer.Prepare();
        meditationVideoPlayer.prepareCompleted += (vp) => meditationVideoPlayer.Play();

        endcanvas.SetActive(false);
    }

    private void PlayIntroVoiceover()
    {
        introVoiceOverSource.Play();
    }

    public void OnBeginMeditation()
    {
        // Cancel intro VO if pending or playing
        CancelInvoke(nameof(PlayIntroVoiceover));
        introVoiceOverSource.Stop();

        introUI.SetActive(false);
        orb.SetActive(true);
        StartEnvironmentSounds();
        meditationStarted = true;

        introMusicSource.Stop();
    }

    public void OnStartSoundOnlyMode()
    {
        if (!meditationStarted)
        {
            // Cancel intro VO if pending or playing
            CancelInvoke(nameof(PlayIntroVoiceover));
            introVoiceOverSource.Stop();

            introUI.SetActive(false);
            orb.SetActive(false);
            StartEnvironmentSounds();
            meditationStarted = true;

            introMusicSource.Stop();
            soundModeController.StartFadeToBlack();
            // NEW SOUND BEHIND USER
            backSoundSource.SetActive(true);
            backSoundSource.GetComponent<AudioSource>().Play();
        }
    }

    public void GoBackToMainMenu()
    {
        // Stop any end sounds to prevent overlap
        if (endmusicSource.isPlaying)
        {
            endmusicSource.Stop();
        }

        if (endvoSource.isPlaying)
        {
            endvoSource.Stop();
        }

        ShowIntroUI();
        soundModeController.StartFadeToClear();
        meditationStarted = false;
        exitSequenceTriggered = false;
        endcanvas.SetActive(false);

        // Let video continue looping naturally
        backSoundSource.SetActive(false);
        introMusicSource.Play();
        Invoke(nameof(PlayIntroVoiceover), 7f);
    }

    private void Update()
    {
        if (OVRInput.GetDown(OVRInput.Button.Two) || OVRInput.GetDown(OVRInput.Button.Three))
        {
            Application.Quit();
        }

        if (meditationStarted && !exitSequenceTriggered)
        {
            if (OVRInput.GetDown(OVRInput.Button.PrimaryHandTrigger) ||
                OVRInput.GetDown(OVRInput.Button.SecondaryHandTrigger))
            {
                StartCoroutine(PlayEndAndReturn());
                exitSequenceTriggered = true;
            }

            if (OVRInput.GetDown(OVRInput.Button.PrimaryIndexTrigger) ||
                OVRInput.GetDown(OVRInput.Button.SecondaryIndexTrigger))
            {
                soundModeController.ToggleSoundMode();
            }
        }
    }

    private IEnumerator PlayEndAndReturn()
    {
        meditationStarted = false;

        // Stop environment sounds
        ambientWind.SetActive(false);
        tibetanBowlSound.SetActive(false);
        riverSound.SetActive(false);

        // Hide orb
        orb.SetActive(false);

        // Show end canvas
        endcanvas.SetActive(true);

        // Play end VO + music
        if (endvoSource != null && endvoSource.clip != null)
        {
            endvoSource.Play();
        }

        if (endmusicSource != null && endmusicSource.clip != null)
        {
            endmusicSource.Play();
        }

        float endVODuration = (endvoSource != null && endvoSource.clip != null) ? endvoSource.clip.length : 0f;
        yield return new WaitForSeconds(endVODuration + 3.5f);

        GoBackToMainMenu();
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
