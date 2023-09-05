using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ShowSceneChange : MonoBehaviour
{
    public void OnClickButtonMake() {
        SceneManager.LoadScene("ShowScene");
    }
}
