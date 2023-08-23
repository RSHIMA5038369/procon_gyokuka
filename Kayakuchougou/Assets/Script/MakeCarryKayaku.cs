using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MakeCarryKayaku : MonoBehaviour
{

    bool flag = false;
    //インスタンス化するプレハブを指定する
    public GameObject CarryKayaku;
    public GameObject Shovel;
    public GameObject Obj;

    // Start is called before the first frame update
    void Start()
    {
        Shovel = GameObject.Find("柄");
    }

    void OnCollisionEnter(Collision collision) {
        // 衝突した相手にKayakuタグが付いているとき
        if (collision.gameObject.tag == "Kayaku") {
            if (!flag) {
                flag = true;
                Obj = Instantiate(CarryKayaku, this.gameObject.transform.position,Quaternion.identity);
                Obj.transform.SetParent(Shovel.transform);
            }
            
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
