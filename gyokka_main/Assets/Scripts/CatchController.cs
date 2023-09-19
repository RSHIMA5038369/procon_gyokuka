using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CatchController : MonoBehaviour
{
    public GameObject catchobj;
    public bool catchflag = false;
    private GloveController[] GC=new GloveController[2];
    private void Start()
    {
        var obj = GameObject.FindGameObjectsWithTag("Player");
        for (int i = 0; i < 2; i++)
            GC[i] = obj[i].GetComponent<GloveController>();
    }
    private void OnTriggerStay(Collider other)
    {
        //Debug.Log("other:" + other.gameObject.name);
        for(int i=0;i<2;i++)
        {
            if(GC[i].motiontype=="pseudo_grab"&&GC[i].grabObj==null&&catchflag==true)
            {
                GC[i].grabObj = catchobj;
                Debug.Log("catch:"+GC[i].grabObj.name);
                GC[i].grabObj.gameObject.transform.SetParent(GC[i].ORObject.transform);

                //var c_obj = catchobj.transform.FindChild("grabpos").gameObject;
                //if (c_obj.gameObject!=null)
                //{

                //}
                var grab_anchor = GC[i].grabObj.gameObject.transform.Find("grabpos");
                GC[i].grabObj.gameObject.transform.position = GC[i].ORObject.transform.Find("graboriginpos").position;
                GC[i].grabObj.gameObject.transform.position = GC[i].grabObj.gameObject.transform.position + GC[i].grabObj.gameObject.transform.position - grab_anchor.position;
                GC[i].grabObj.gameObject.transform.rotation = Quaternion.identity;
                GC[i].grabObj.gameObject.transform.rotation = grab_anchor.rotation;
                if (GC[i].grabObj.tag == "fire_sphere")
                {
                    foreach (var rb in GC[i].grabObj.GetComponentsInChildren<Rigidbody>())
                        rb.isKinematic = true;
                }
                else if (GC[i].grabObj.GetComponent<Rigidbody>() != null)
                {
                    GC[i].grabObj.GetComponent<Rigidbody>().isKinematic = true;
                }
            }
        }
    }

}
