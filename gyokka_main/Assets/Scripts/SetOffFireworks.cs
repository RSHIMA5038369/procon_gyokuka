using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SetOffFireworks : MonoBehaviour
{
    public GameObject fuse;
    private FuseSelecter FS;
    private ShadowSelecter SS;
    // Start is called before the first frame update
    void Start()
    {
        FS = GameObject.Find("fuse_positions").GetComponent<FuseSelecter>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    private void OnCollisionEnter(Collision collision)
    {
        if(collision.gameObject.tag=="Player")
        {
            //FSでfuseが一致するものの番地のSSのトリガーにかかっているオブジェクト
        }
    }
}
