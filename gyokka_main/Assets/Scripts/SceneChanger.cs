using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class SceneChanger : MonoBehaviour
{
    //　非同期動作で使用するAsyncOperation
    private AsyncOperation async;
    //　シーンロード中に表示するUI画面
    [SerializeField]
    private GameObject loadUI;
    //　読み込み率を表示するスライダー
    [SerializeField]
    private Slider slider;
    public void Change_Scene(string scene_name)
    {
        //　ロード画面UIをアクティブにする
        if(loadUI!=null)
            loadUI.SetActive(true);

        //　コルーチンを開始
        StartCoroutine("LoadData",scene_name);
    }
    IEnumerator LoadData(string scene)
    {
        // シーンの読み込みをする
        async = SceneManager.LoadSceneAsync(scene);

        //　読み込みが終わるまで進捗状況をスライダーの値に反映させる
        while (!async.isDone)
        {
            if (loadUI != null)
            {
                var progressVal = Mathf.Clamp01(async.progress / 0.9f);
                slider.value = progressVal;
            }
            yield return null;
        }
    }
}
