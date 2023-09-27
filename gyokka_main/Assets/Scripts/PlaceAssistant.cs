using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlaceAssistant : MonoBehaviour
{
    ShadowSelecter SS;
    public GameObject place_obj;

    private void Start()
    {
        SS = this.transform.root.gameObject.GetComponent<ShadowSelecter>();
    }

    private void OnTriggerStay(Collider other)
    {
        if (other.gameObject.transform.root.name=="tutu"&&IsNotGrab(other.gameObject)&&SS.CheckHit(this.gameObject)&&place_obj!=other.gameObject.transform.root.gameObject)
        {
            other.transform.root.position = this.transform.position;
            other.transform.root.rotation = this.transform.rotation;
            SS.Reset();
            place_obj = other.gameObject.transform.root.gameObject;
            //this.gameObject.SetActive(false);
        }
    

    }
    private void OnTriggerExit(Collider other)
    {
        //if (other.gameObject.transform.root.name == "tutu")
        //{
        //    Debug.Log("Exit");
        //    place_obj = null;
        //    //this.gameObject.SetActive(false);
        //}
    }
    private bool IsNotGrab(GameObject obj)
    {
        if(obj.transform.root.gameObject.GetComponent<TrackToObject>()==null)
            return true;
        return false;
    }
}
