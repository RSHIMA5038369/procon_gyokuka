using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class IncludeObjects : MonoBehaviour
{
    public GameObject firesphere;
    public GameObject uchiage_gun_powder;
    private LineRenderer lineR;

    private void Start()
    {
        //lineR = this.gameObject.GetComponent<LineRenderer>();
        //lineR.SetWidth(0.01f, 0.01f);
    }
    private void Update()
    {
        if(Input.GetKeyDown(KeyCode.Space))
        {
            OnFire();
        }
    }


    public void OnFire()
    {
        if (firesphere == null || uchiage_gun_powder == null)
            return;
        
        Debug.Log("firesphere:" + firesphere.name);
        var rb = firesphere.GetComponent<Rigidbody>();
        Vector3 force = new Vector3(0, 85, 0);
        Destroy(uchiage_gun_powder);
        rb.isKinematic = false;
        rb.AddForce(force, ForceMode.Impulse);
        firesphere.GetComponent<display>().Burn();
        Invoke("Delete", 1);
    }

    public void Delete()
    {
        firesphere = null;
        uchiage_gun_powder = null;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.transform.tag == "fire_sphere"&&firesphere==null)
        {
            firesphere = other.gameObject;
            other.gameObject.transform.SetParent(this.transform);
            other.gameObject.GetComponent<Rigidbody>().isKinematic = true;
        }
        else if (other.gameObject.transform.root.tag == "gun_powder"&& uchiage_gun_powder==null)
        {
            uchiage_gun_powder = other.gameObject;
            List<GameObject> remove = new List<GameObject>();
            for (int i = 0; i < other.gameObject.transform.root.childCount; i++)
            {
                if (other.gameObject.transform.root.GetChild(i).name != "black_gun_powder")
                {
                    remove.Add(other.gameObject.transform.root.GetChild(i).gameObject);
                }

            }
            foreach (var r in remove)
            {
                Destroy(r);
            }
            other.gameObject.transform.SetParent(this.transform);
            other.gameObject.GetComponent<Rigidbody>().isKinematic = true;
            
            
        }
            
    }
}
