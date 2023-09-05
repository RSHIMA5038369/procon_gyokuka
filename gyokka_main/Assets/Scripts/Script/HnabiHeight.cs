using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HnabiHeight : MonoBehaviour
{
    [SerializeField]
    private Gousu HanabiSize;
    private double Speed=5.0;

    private enum Gousu {
        Gou_3,
        Gou_4,
        Gou_5,
        Gou_6,
        Gou_7,
        Gou_8,
        Gou_10,
        Gou_20,
        Gou_30
    }
    

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        Input.GetKey(KeyCode.Space);
        {    //スペースキー入力
            
        }
    }
}
