#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;
using System.IO;

public class AutoSpriteAnimationBuilder : MonoBehaviour
{
    [MenuItem("Tools/Generate Sprite Animation")]
    static void GenerateAnimation()
    {
        // Ask for folder containing sprites
        string path = EditorUtility.OpenFolderPanel("Select Sprite Folder", Application.dataPath, "");
        if (string.IsNullOrEmpty(path)) return;

        // Get relative path
        string relativePath = "Assets" + path.Substring(Application.dataPath.Length);
        string[] guids = AssetDatabase.FindAssets("t:Sprite", new[] { relativePath });

        if (guids.Length == 0)
        {
            Debug.LogWarning("No sprites found in folder!");
            return;
        }

        // Sort by name
        System.Array.Sort(guids, (a, b) => AssetDatabase.GUIDToAssetPath(a).CompareTo(AssetDatabase.GUIDToAssetPath(b)));

        // Create AnimationClip
        AnimationClip clip = new AnimationClip();
        clip.frameRate = 60; // standard

        EditorCurveBinding spriteBinding = new EditorCurveBinding
        {
            type = typeof(SpriteRenderer),
            path = "",
            propertyName = "m_Sprite"
        };

        ObjectReferenceKeyframe[] keyframes = new ObjectReferenceKeyframe[guids.Length];

        float totalTime = 15f;
        float frameTime = totalTime / guids.Length;

        for (int i = 0; i < guids.Length; i++)
        {
            string spritePath = AssetDatabase.GUIDToAssetPath(guids[i]);
            Sprite sprite = AssetDatabase.LoadAssetAtPath<Sprite>(spritePath);
            keyframes[i] = new ObjectReferenceKeyframe
            {
                time = i * frameTime,
                value = sprite
            };
        }

        AnimationUtility.SetObjectReferenceCurve(clip, spriteBinding, keyframes);

        string savePath = EditorUtility.SaveFilePanelInProject("Save Animation", "IntroSequenceAnim", "anim", "Save animation");
        if (!string.IsNullOrEmpty(savePath))
        {
            AssetDatabase.CreateAsset(clip, savePath);
            AssetDatabase.SaveAssets();
            Debug.Log("Animation generated successfully!");
        }
    }
}
#endif
