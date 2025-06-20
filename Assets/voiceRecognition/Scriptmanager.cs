using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Networking;
using TMPro;

public class HuggingFaceSpeechRecognizer : MonoBehaviour
{
    [Header("Settings")]
    public string huggingFaceToken = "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";
    public int recordDuration = 5;
    public float apiTimeout = 20f;
    public float retryDelay = 5f;
    public string triggerPhrase = "start meditation";
    public string nextSceneName = "SampleScene";

    [Header("UI")]
    public TMP_Text statusText;

    void Start()
    {
        StartCoroutine(RecordAndTranscribe());
    }

    IEnumerator RecordAndTranscribe()
    {
        if (statusText != null)
            statusText.text = "Listening...";

        AudioClip clip = Microphone.Start(null, false, recordDuration, 44100);
        yield return new WaitForSeconds(recordDuration);
        Microphone.End(null);

        if (statusText != null)
            statusText.text = "Processing...";

        byte[] wavData = SavWav.ToByteArray(clip);
        yield return StartCoroutine(SendToHuggingFace(wavData));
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

        if (request.result == UnityWebRequest.Result.Success)
        {
            string response = request.downloadHandler.text;
            string responseLower = response.ToLower();

            if (statusText != null)
                statusText.text = "You said: " + responseLower;

            if (responseLower.Contains(triggerPhrase))
            {
                SceneManager.LoadScene(nextSceneName);
            }
            else
            {
                if (statusText != null)
                    statusText.text = "Did not catch the trigger. Listening again...";
                yield return new WaitForSeconds(retryDelay);
                StartCoroutine(RecordAndTranscribe());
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
