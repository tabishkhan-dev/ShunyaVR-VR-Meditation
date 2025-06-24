using UnityEngine;

public class MicCheck : MonoBehaviour
{
    void Start()
    {
        if (Microphone.devices.Length > 0)
        {
            Debug.Log("🎤 Microphone found: " + Microphone.devices[0]);
        }
        else
        {
            Debug.LogError("❌ No microphone detected by Unity.");
        }
    }
}
