using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class KilnContentsController : MonoBehaviour
{
    public GameObject parentObj;
    private List<GloveController> GC = new List<GloveController>();
    private float inclination_threshold = 0.3f;
    public LeverController LC;
    private GameEventController GEC;
    private bool GEC_flag=false;
    public CatchController CC;
    private Vector3 offset=new Vector3(0,-1.75f,0);

    private void Start()
    {
        if(parentObj==null)
            parentObj = this.gameObject.transform.parent.gameObject;
        foreach (var gb in GameObject.FindGameObjectsWithTag("Player"))
        {
            if (gb.activeSelf == true)
            {
                GC.Add(gb.GetComponent<GloveController>());
            }
        }
        GEC = GameObject.Find("GameEventController")?.GetComponent<GameEventController>();
    }

    private void FixedUpdate()
    {
        if (Vector3.Dot(this.transform.up, Vector3.down) > inclination_threshold)
        {
            for (int i = 0; i < parentObj.transform.childCount; i++)
            {
                if (parentObj.transform.GetChild(i).tag == "gun_powder")
                {
                    parentObj.transform.GetChild(i).GetComponent<Rigidbody>().isKinematic = false;
                }
            }
        }
    }

    private void OnTriggerStay(Collider other)
    {
        if (other.gameObject.tag == "gun_powder" && IsNotGrab(other.gameObject) && other.transform.root.tag != "fire_sphere")
        {
            other.gameObject.layer = LayerMask.NameToLayer("IgnoreObject");
            //Debug.Log("layer:" + (LayerMask.NameToLayer("Default")));
            other.gameObject.transform.SetParent(parentObj.transform);
            if(GEC_flag==false && GEC != null)
            {
                GEC_flag = true;
                GEC.PhaseChange();
            }
            CC.catchflag = true;
        }
        //var gb = GameObject.FindGameObjectsWithTag("Player");
        //foreach (var gc in gb)
        //{
        //    GC.Add(gc.GetComponent<GloveController>());
        //}

    }
    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject.transform.root.gameObject == parentObj.gameObject.transform.root.gameObject&&LC.is_rotating==false)
        {
            other.gameObject.layer = LayerMask.NameToLayer("Default");
            other.gameObject.transform.parent = null;
        }
        else if (other.gameObject.transform.root.gameObject == parentObj.gameObject.transform.root.gameObject && LC.is_rotating == true)
        {
            other.gameObject.transform.position = this.transform.position+offset;
        }

    }
    private bool IsNotGrab(GameObject gb)
    {
        for (int i = 0; i < GC.Count; i++)
        {
            if (GC[i].grabObj == gb)
                return false;
        }
        return true;
    }
}
