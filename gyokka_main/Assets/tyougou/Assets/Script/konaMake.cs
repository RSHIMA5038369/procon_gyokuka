using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class konaMake : MonoBehaviour {

    public GameObject prefabObj;
    public Transform origin;
    public Transform center;


    private void Start() {
        StartCoroutine(generate());
    }

    IEnumerator generate() {
        for (int i = 1; i <= 1000; i++) {
            //float n = Random.Range(10.0f,-10.0f);
            //// 生成位置
            //Vector3 pos = new Vector3(1.0f+n, 0.65f+n, -1.0f+n);
            //// プレハブを指定位置に生成
            var gb = Instantiate(prefabObj, center.position, Quaternion.identity);
            gb.transform.RotateAround(center.position,Vector3.up, i * 10);
            yield return new WaitForSeconds(0.1f);
        }
        
    }
    void Update() {
        // フレームカウントが10の倍数の時にオブジェクトを生成
        if (Time.frameCount % 1 == 0) {
            
        }
    }
}