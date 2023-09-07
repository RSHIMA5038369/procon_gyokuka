using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class IncludeObjects : MonoBehaviour
{
    public GameObject firesphere;
    public GameObject uchiage_gun_powder;
    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.transform.root.tag == "fire_sphere")
        {
            firesphere = other.gameObject;
            other.gameObject.transform.SetParent(this.transform);
            other.gameObject.GetComponent<Rigidbody>().isKinematic = true;
        }
        else if (other.gameObject.transform.root.tag == "gun_powder")
        {
            uchiage_gun_powder = other.gameObject;
            other.gameObject.transform.SetParent(this.transform);
            other.gameObject.GetComponent<Rigidbody>().isKinematic = true;
        }
            
    }
}
