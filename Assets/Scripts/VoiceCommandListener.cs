using UnityEngine;
using UnityEngine.Windows.Speech;
using System.Collections.Generic;

public class VoiceCommandListener : MonoBehaviour
{
    private KeywordRecognizer recognizer;
    private Dictionary<string, System.Action> keywords = new Dictionary<string, System.Action>();

    public Animator orbAnimator;  // Assign in inspector

    void Start()
    {
        keywords.Add("start breathing", () =>
        {
            Debug.Log("Voice: Start Breathing");
            orbAnimator.SetBool("IsBreathing", true);  // We'll set this up in Animator
        });

        keywords.Add("stop breathing", () =>
        {
            Debug.Log("Voice: Stop Breathing");
            orbAnimator.SetBool("IsBreathing", false);
        });

        recognizer = new KeywordRecognizer(new List<string>(keywords.Keys).ToArray());
        recognizer.OnPhraseRecognized += OnCommand;
        recognizer.Start();
    }

    void OnCommand(PhraseRecognizedEventArgs args)
    {
        keywords[args.text].Invoke();
    }
}
