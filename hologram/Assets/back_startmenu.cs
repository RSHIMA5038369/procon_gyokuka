using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Video;

public class back_startmenu : MonoBehaviour
{
    // Start is called before the first frame update
    [SerializeField]
    VideoPlayer videoPlayer;
 
    void Start()
    {
        videoPlayer.loopPointReached += LoopPointReached;
        videoPlayer.Play();
    }

    public void LoopPointReached(VideoPlayer vp)
    {
        SceneManager.LoadScene("start_menu");
    }
}
