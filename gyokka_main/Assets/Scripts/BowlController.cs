using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BowlController : MonoBehaviour
{
    public GameObject parentObj;
    private List<GloveController> GC = new List<GloveController>();
    private float inclination_threshold=0.3f;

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
    }

    private void FixedUpdate()
    {
        if(Vector3.Dot(this.transform.up,Vector3.down)>inclination_threshold)
        {
            for(int i=0;i< parentObj.transform.childCount;i++)
            {
                if(parentObj.transform.GetChild(i).tag=="gun_powder")
                {
                    parentObj.transform.GetChild(i).GetComponent<Rigidbody>().isKinematic = false;
                }
            }
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "gun_powder" && IsNotGrab(other.gameObject) && other.transform.root.tag != "fire_sphere")
            other.gameObject.transform.SetParent(parentObj.transform);
        //var gb = GameObject.FindGameObjectsWithTag("Player");
        //foreach (var gc in gb)
        //{
        //    GC.Add(gc.GetComponent<GloveController>());
        //}

    }
    private void OnTriggerExit(Collider other)
    {
        if(other.gameObject.tag== "gun_powder")
        {
            if ((Vector3.Dot(this.transform.up, Vector3.down) <= inclination_threshold))
            {
                other.gameObject.transform.position = this.gameObject.transform.position;
            }
            else
            {
                other.gameObject.transform.parent = null;
            }
        }
        
    }
    private bool IsNotGrab(GameObject gb) //TrackToObject‚ª‚Â‚¢‚Ä‚¢‚È‚¢‚Æ‚«‚É‚·‚é
    {
        for (int i = 0; i < GC.Count; i++)
        {
            if (GC[i].grabObj == gb)
                return false;
        }
        return true;
    }
}
