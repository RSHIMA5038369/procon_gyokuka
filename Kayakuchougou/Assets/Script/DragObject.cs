using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DragObject : MonoBehaviour {
    private Vector3 mOffset;
    private float mZCoord;
    private Vector3 velocity;
    float speed;
    private Vector3 _prevPosition;
    public GameObject showobj;
    int amount = 0;
    bool act;

    private void Start() {
        // 初期位置を保持
        _prevPosition = transform.position;
    }

    private void Update() {
        // deltaTimeが0の場合は何もしない
        if (Mathf.Approximately(Time.deltaTime, 0))
            return;

        // 現在位置取得
        var position = transform.position;

        // 現在速度計算
        velocity = (position - _prevPosition) / Time.deltaTime;

        // 現在速度をログ出力
        //print($"velocity = {velocity}");

        // 前フレーム位置を更新
        _prevPosition = position;

        speed = (velocity.x* velocity.x + velocity.y* velocity.y + velocity.z* velocity.z)/10;
        //Debug.Log(speed);

        if (showobj.active == true) {
            if (speed > 2000) {
                amount--;
            }
        }
        Debug.Log(amount);
    }

    void OnMouseDown() {
        mZCoord = Camera.main.WorldToScreenPoint(gameObject.transform.position).z;
        mOffset = gameObject.transform.position - GetMouseWorldPos();
    }

    private Vector3 GetMouseWorldPos() {
        Vector3 mousePoint = Input.mousePosition;
        mousePoint.z = mZCoord;

        return Camera.main.ScreenToWorldPoint(mousePoint);
    }

    void OnMouseDrag() {
        transform.position = GetMouseWorldPos() + mOffset;
    }

    void OnCollisionEnter(Collision collision) {
        // 衝突した相手にKayakuタグが付いているとき
        if (collision.gameObject.tag == "Kayaku") {
            showobj.SetActive(true);
            amount = 100;
        }
    }
}