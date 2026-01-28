using UnityEngine;
using UnityEngine.Video;
using UnityEngine.SceneManagement;

public class IntroManager : MonoBehaviour
{
    public VideoPlayer videoPlayer;
    public GameObject skipButton;

    void Start()
    {
        videoPlayer.loopPointReached += OnVideoEnd;
    }

    void OnVideoEnd(VideoPlayer vp)
    {
        LoadGame();
    }

    public void SkipIntro()
    {
        LoadGame();
    }

    void LoadGame()
    {
        SceneManager.LoadScene("GameScene");
    }
}
