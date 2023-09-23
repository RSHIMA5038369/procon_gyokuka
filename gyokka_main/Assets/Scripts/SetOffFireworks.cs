using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SetOffFireworks : MonoBehaviour
{
    public GameObject fuse;
    private FuseSelecter FS;
    // Start is called before the first frame update
    void Awake()
    {
        FS = GameObject.Find("fuse_positions").GetComponent<FuseSelecter>();
    }
    private void OnCollisionEnter(Collision collision)
    {
        if(collision.gameObject.transform.root.tag=="Player")
        {
            //FSでfuseが一致するものの番地のSSのトリガーにかかっているオブジェクト
            for (int i = 0; i < FS.fuses.Length; i++)
            {
                if (fuse == FS.fuses[i])
                {
                    var obj = FS.SS.transform.GetChild(i).GetComponent<PlaceAssistant>().place_obj;
                    foreach(var IObj in obj.GetComponentsInChildren<IncludeObjects>())
                    {
                        Debug.Log("fire");
                        IObj.OnFire();
                    }
                    //return;
                }
            }
        }
    }
}
