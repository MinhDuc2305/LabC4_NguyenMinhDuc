using UnityEngine;
using UnityEngine.Video;

public class VideoEventHandler : MonoBehaviour
{
    public VideoPlayer videoPlayer;
    public GameObject endPanel;

    void Start()
    {
        videoPlayer.prepareCompleted += OnPrepared;
        videoPlayer.loopPointReached += OnVideoEnd;

        videoPlayer.Prepare();
    }

    void OnPrepared(VideoPlayer vp)
    {
        vp.Play();
    }

    void OnVideoEnd(VideoPlayer vp)
    {
        endPanel.SetActive(true);
    }
}
