using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CatchController : MonoBehaviour
{
    public GameObject catchobj;
    public bool catchflag = false;
    public bool rotationflag = true;
    //private Transform firststate;
    private GloveController[] GC=new GloveController[2];
    public GameObject parentobj;
    private void Start()
    {
        var obj = GameObject.FindGameObjectsWithTag("Player");
        for (int i = 0; i < 2; i++)
            GC[i] = obj[i].GetComponent<GloveController>();
        //firststate = catchobj.transform;
    }
    private void OnTriggerStay(Collider other)
    {
        //Debug.Log("this:" + this.gameObject.name);
        if (other.gameObject.transform.root != GC[0].transform.root)
            return;
        //Debug.Log("other:" + other.gameObject.name);
        for(int i=0;i<2;i++)
        {
            if(GC[i].motiontype=="pseudo_grab"&&GC[i].grabObj==null&&catchflag==true)
            {
                GC[i].grabObj = catchobj;
                Debug.Log("catch:"+GC[i].grabObj.name);
                //GC[i].grabObj.gameObject.transform.SetParent(GC[i].ORObject.transform);

                //var c_obj = catchobj.transform.FindChild("grabpos").gameObject;
                //if (c_obj.gameObject!=null)
                //{

                //}
                if (GC[i].grabObj.tag == "fire_sphere")
                {
                    foreach (var rb in parentobj.GetComponentsInChildren<Rigidbody>())
                        rb.isKinematic = true;
                }
                else if (GC[i].grabObj.GetComponent<Rigidbody>() != null)
                {
                    GC[i].grabObj.GetComponent<Rigidbody>().isKinematic = true;
                }
                var grab_anchor = GC[i].grabObj.gameObject.transform.Find("grabpos");
                GC[i].grabObj.gameObject.transform.position = GC[i].ORObject.transform.Find("graboriginpos").position;
                GC[i].grabObj.gameObject.transform.position = GC[i].grabObj.gameObject.transform.position + GC[i].grabObj.gameObject.transform.position - grab_anchor.position;
                parentobj.transform.position = GC[i].grabObj.gameObject.transform.position;
                //GC[i].grabObj.gameObject.transform.rotation = Quaternion.identity;
                if (rotationflag)
                    GC[i].grabObj.gameObject.transform.rotation = GC[i].ORObject.transform.Find("graboriginpos").rotation;
                //GC[i].grabObj.gameObject.transform.rotation *= grab_anchor.rotation;
                //GC[i].grabObj.gameObject.transform.rotation = grab_anchor.rotation;
                var TTG=GC[i].grabObj.AddComponent<TrackToObject>();
                TTG.RegisterParent(GC[i].ORObject.transform);


            }
            if(GC[i].motiontype=="release"&&GC[i].grabObj == catchobj)
            {
                var g_obj = GC[i].grabObj;
                Debug.Log("unpair");
                //if (GC[i].grabObj.tag == "fire_sphere" || GC[i].grabObj.tag == "inside_sphere")
                //{

                //    foreach (var rb in parentobj?.GetComponentsInChildren<Rigidbody>())
                //        rb.isKinematic = false;
                //}
                //else if (GC[i].grabObj.GetComponent<Rigidbody>() != null)
                //{
                //    GC[i].grabObj.GetComponent<Rigidbody>().isKinematic = false;
                //}


                //GC[i].grabObj.transform.parent = null;
                if (GC[i].grabObj.GetComponent<fakerigidbody>() != null)
                {
                    //Debug.Log("fake");
                    GC[i].grabObj.GetComponent<fakerigidbody>().ToGround();
                }
                GC[i].grabObj = null;
                Destroy(g_obj.GetComponent<TrackToObject>());
                if(g_obj.TryGetComponent<ResetByRelease>(out var RBR))
                {
                    RBR.MoveToFirst();
                }
                //catchobj.transform.position = firststate.position;
                //catchobj.transform.rotation = firststate.rotation;
                
            }
        }
    }

}
