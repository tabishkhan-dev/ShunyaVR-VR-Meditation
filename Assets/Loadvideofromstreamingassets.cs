using UnityEngine;
using UnityEngine.Video;

public class LoadVideoFromStreamingAssets : MonoBehaviour
{
    public VideoPlayer videoPlayer;
    public string videoFileName = "6k-milky-way-stars-at-sunset-in-mountains-virtual-reality-360-degree-video-elements-SBV-312396090-4K.mp4";  // Change this to your actual file name

    void Start()
    {
        string path = System.IO.Path.Combine(Application.streamingAssetsPath, videoFileName);
        videoPlayer.url = path;
        videoPlayer.Play();
    }
}
