using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MakeSceneChange : MonoBehaviour
{
    public void OnClickButtonMake() {
        SceneManager.LoadScene("MakeScene");
    }
}
