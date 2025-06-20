using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Networking;
using TMPro;

public class HuggingFaceSpeechRecognizer : MonoBehaviour
{
    [Header("Settings")]
    public string huggingFaceToken = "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";
    public int recordDuration = 4;
    public float apiTimeout = 20f;
    public float retryDelay = 5f; //times before it retries
    public string triggerPhrase = "start meditation";
    public string nextSceneName = "SampleScene";

    [Header("UI")]
    public TMP_Text statusText;

    private bool isListening = false;
    private Coroutine listeningDotsCoroutine = null;


    [System.Serializable]
    public class WhisperResponse
    {
        public string text;
    }


    void Start()
    {
        StartCoroutine(RecordAndTranscribe());
    }

    IEnumerator RecordAndTranscribe()
    {
        if (isListening)
            yield break;

        isListening = true;

        if (statusText != null)
            statusText.text = "Listening...";

        listeningDotsCoroutine = StartCoroutine(AnimateListeningDots());

        AudioClip clip = Microphone.Start(null, false, recordDuration, 44100);
        yield return new WaitForSeconds(recordDuration);
        Microphone.End(null);

        if (listeningDotsCoroutine != null)
        {
            StopCoroutine(listeningDotsCoroutine);
            listeningDotsCoroutine = null;
        }

        if (statusText != null)
            statusText.text = "Processing...";

        byte[] wavData = SavWav.ToByteArray(clip);
        yield return StartCoroutine(SendToHuggingFace(wavData));

        isListening = false;
    }

    IEnumerator AnimateListeningDots()
    {
        string baseText = "Listening";
        int dotCount = 0;

        while (true)
        {
            if (statusText != null)
            {
                statusText.text = baseText + new string('.', dotCount);
                dotCount = (dotCount + 1) % 4;
            }
            yield return new WaitForSeconds(0.5f);
        }
    }

    IEnumerator DelayedRestart(float delay)
    {
        yield return new WaitForSeconds(delay);
        StartCoroutine(RecordAndTranscribe());
    }

    IEnumerator SendToHuggingFace(byte[] audioData)
    {
        string model = "openai/whisper-large-v3";
        string url = "https://api-inference.huggingface.co/models/" + model;

        UnityWebRequest request = new UnityWebRequest(url, "POST");
        request.uploadHandler = new UploadHandlerRaw(audioData);
        request.downloadHandler = new DownloadHandlerBuffer();
        request.SetRequestHeader("Authorization", "Bearer " + huggingFaceToken);
        request.SetRequestHeader("Content-Type", "audio/wav");

        float timer = 0f;
        var async = request.SendWebRequest();

        while (!async.isDone)
        {
            if (timer > apiTimeout)
            {
                Debug.LogError("Request timed out.");
                if (statusText != null)
                    statusText.text = "Timed out. Retrying...";
                yield return new WaitForSeconds(retryDelay);
                StartCoroutine(RecordAndTranscribe());
                yield break;
            }
            timer += Time.deltaTime;
            yield return null;
        }

        if (listeningDotsCoroutine != null)
        {
            StopCoroutine(listeningDotsCoroutine);
            listeningDotsCoroutine = null;
        }

        if (request.result == UnityWebRequest.Result.Success)
        {
            string response = request.downloadHandler.text;
            WhisperResponse parsed = JsonUtility.FromJson<WhisperResponse>(response);
            string responseLower = parsed.text.ToLower();


            if (statusText != null)
                statusText.text = "You said: " + responseLower;

            if (responseLower.Contains(triggerPhrase))
            {
                yield return new WaitForSeconds(3f);
                SceneManager.LoadScene(nextSceneName);
            }
            else
            {
                StartCoroutine(DelayedRestart(retryDelay));
            }
        }
        else
        {
            Debug.LogError("API Error: " + request.error);
            if (statusText != null)
                statusText.text = "API error. Retrying...";
            yield return new WaitForSeconds(retryDelay);
            StartCoroutine(RecordAndTranscribe());
        }
    }
}
