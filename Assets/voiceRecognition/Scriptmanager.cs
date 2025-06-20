using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Networking;

public class HuggingFaceSpeechRecognizer : MonoBehaviour
{
    [Header("Settings")]
    public string huggingFaceToken = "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";
    public int recordDuration = 5;
    public string triggerPhrase = "start meditation";
    public string nextSceneName = "SampleScene";

    void Start()
    {
        StartCoroutine(RecordAndTranscribe());
    }

    IEnumerator RecordAndTranscribe()
    {
        Debug.Log("Recording started...");
        AudioClip clip = Microphone.Start(null, false, recordDuration, 44100);
        yield return new WaitForSeconds(recordDuration);
        Microphone.End(null);
        Debug.Log("Recording complete.");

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

        Debug.Log("Sending request to Hugging Face...");
        yield return request.SendWebRequest();

        if (request.result == UnityWebRequest.Result.Success)
        {
            string response = request.downloadHandler.text;
            Debug.Log("Transcription response: " + response.ToLower());

            if (response.ToLower().Contains(triggerPhrase))
            {
                Debug.Log("Trigger phrase detected. Loading next scene...");
                SceneManager.LoadScene(nextSceneName);
            }
            else
            {
                Debug.Log("Trigger phrase not found. Listening again...");
                StartCoroutine(RecordAndTranscribe());
            }
        }
        else
        {
            Debug.LogError("Error calling Hugging Face API: " + request.error);
        }
    }
}
