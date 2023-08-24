using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PareToFireSphere : MonoBehaviour
{
    public GameObject parentObj;
    public GloveController[] GC;

    private void OnTriggerStay(Collider other)
    {
        if (other.gameObject.tag == "grabbable"&&IsNotGrab(other.gameObject)&&other.transform.root.tag!="fire_sphere")
            other.gameObject.transform.SetParent(parentObj.transform);
    }
    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject.transform.root.gameObject==this.gameObject.transform.root.gameObject)
            other.gameObject.transform.parent = null;
    }
    private bool IsNotGrab(GameObject gb)
    {
        for(int i=0;i<GC.Length;i++)
        {
            if (GC[i].grabObj == gb)
                return false;
        }
        return true;
    }
}
