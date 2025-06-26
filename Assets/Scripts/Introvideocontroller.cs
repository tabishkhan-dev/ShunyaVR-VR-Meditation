using UnityEngine;

public class IntroVideoController : MonoBehaviour
{
    public GameObject introQuad; // Assign your quad here

    void Start()
    {
        // Start coroutine to disable after 15 seconds
        StartCoroutine(HideIntroAfterSeconds(15f));
    }

    System.Collections.IEnumerator HideIntroAfterSeconds(float seconds)
    {
        yield return new WaitForSeconds(seconds);
        introQuad.SetActive(false);
    }
}
