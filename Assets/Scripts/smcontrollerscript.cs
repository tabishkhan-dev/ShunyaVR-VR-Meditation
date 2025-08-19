using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class SoundModeController : MonoBehaviour
{
    public Image blackOverlay;
    public float fadeDuration = 5f;

    private bool isBlack = false;
    private bool isFading = false;

    public void ToggleSoundMode()
    {
        if (!isFading)
        {
            if (isBlack)
                StartCoroutine(FadeToClear());
            else
                StartCoroutine(FadeToBlack());
        }
    }

    public void StartFadeToBlack()
    {
        StopAllCoroutines();
        StartCoroutine(FadeToBlack());
    }

    public void StartFadeToClear()
    {
        StopAllCoroutines();
        StartCoroutine(FadeToClear());
    }

    private IEnumerator FadeToBlack()
    {
        isFading = true;
        float elapsed = 0f;
        Color color = blackOverlay.color;

        while (elapsed < fadeDuration)
        {
            elapsed += Time.deltaTime;
            float alpha = Mathf.Clamp01(elapsed / fadeDuration);
            color.a = alpha;
            blackOverlay.color = color;
            Debug.Log("Fading to Black — alpha: " + alpha);  // 👈 NEW debug line
            yield return null;
        }

        color.a = 1f;
        blackOverlay.color = color;
        isBlack = true;
        isFading = false;
        Debug.Log("Fade to Black complete — alpha: 1");
    }

    private IEnumerator FadeToClear()
    {
        isFading = true;
        float elapsed = 0f;
        Color color = blackOverlay.color;

        while (elapsed < fadeDuration)
        {
            elapsed += Time.deltaTime;
            float alpha = 1f - Mathf.Clamp01(elapsed / fadeDuration);
            color.a = alpha;
            blackOverlay.color = color;
            Debug.Log("Fading to Clear — alpha: " + alpha);  // 👈 NEW debug line
            yield return null;
        }

        color.a = 0f;
        blackOverlay.color = color;
        isBlack = false;
        isFading = false;
        Debug.Log("Fade to Clear complete — alpha: 0");
    }
}
