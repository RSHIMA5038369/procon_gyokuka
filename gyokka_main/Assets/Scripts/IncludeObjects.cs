using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class IncludeObjects : MonoBehaviour
{
    public GameObject firesphere;
    public GameObject uchiage_gun_powder;


    private void Update()
    {
        if(Input.GetKeyDown(KeyCode.Space))
        {
            OnFire();
        }
    }


    public void OnFire()
    {
        var rb = firesphere.GetComponent<Rigidbody>();
        Vector3 force = new Vector3(0, 85, 0);
        rb.isKinematic = false;
        rb.AddForce(force, ForceMode.Impulse);
        firesphere.GetComponent<display>().Burn();
        firesphere = null;
        uchiage_gun_powder = null;
    }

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
