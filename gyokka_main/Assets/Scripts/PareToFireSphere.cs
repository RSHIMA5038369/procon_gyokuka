using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PareToFireSphere : MonoBehaviour
{
    public GameObject parentObj;
    private List<GloveController> GC=new List<GloveController>();

    private void Start()
    {
        parentObj = this.gameObject.transform.parent.gameObject;
        foreach(var gb in GameObject.FindGameObjectsWithTag("Player"))
        {
            if(gb.activeSelf==true)
            {
                GC.Add(gb.GetComponent<GloveController>());
            }
        }
    }

    private void OnTriggerStay(Collider other)
    {
        if (other.gameObject.tag == "gun_powder"&&IsNotGrab(other.gameObject)&&other.transform.root.tag!="fire_sphere")
            other.gameObject.transform.SetParent(parentObj.transform);
        var gb = GameObject.FindGameObjectsWithTag("Player");
        foreach(var gc in gb)
        {
            GC.Add(gc.GetComponent<GloveController>());
        }
        
    }
    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject.transform.root.gameObject==this.gameObject.transform.root.gameObject)
            other.gameObject.transform.parent = null;
    }
    private bool IsNotGrab(GameObject gb)
    {
        for(int i=0;i<GC.Count;i++)
        {
            if (GC[i].grabObj == gb)
                return false;
        }
        return true;
    }
}
