using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class IncludeObjects : MonoBehaviour
{
    public GameObject firesphere;
    public GameObject uchiage_gun_powder;
    private LineRenderer lineR;
    private Color fuse_material;
    public AudioClip sound;
    private AudioSource audioSource;

    private void Start()
    {
        lineR = this.gameObject.GetComponent<LineRenderer>();
        if(lineR!=null)
        {
            lineR.startWidth = 0.01f;
            lineR.endWidth = 0.01f;
        }
            
    }
    private void Update()
    {
        if(uchiage_gun_powder!=null&&lineR!=null)
        {
            lineR.SetPosition(0, this.gameObject.transform.GetChild(0).position);
            lineR.SetPosition(1, this.gameObject.transform.GetChild(1).position);
            lineR.material.color = fuse_material;
        }
        //if(Input.GetKeyDown(KeyCode.Space))
        //{
        //    OnFire();
        //}
    }


    public void OnFire()
    {
        if (firesphere == null || uchiage_gun_powder == null)
            return;
        audioSource = this.GetComponent<AudioSource>();
        if(audioSource!=null&&audioSource.enabled!=false)
            audioSource.PlayOneShot(sound);
        Destroy(firesphere.GetComponent<TrackToObject>());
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
        if (other.gameObject.GetComponent<TrackToObject>() != null)
            return;
        if (other.gameObject.transform.tag == "fire_sphere"&&firesphere==null)
        {
            firesphere = other.gameObject;
            //other.gameObject.transform.SetParent(this.transform,true);
            other.gameObject.GetComponent<Rigidbody>().isKinematic = true;
            other.gameObject.transform.position = this.transform.position;
            var TTO = firesphere.gameObject.AddComponent<TrackToObject>();
            Debug.Log("add");
            TTO.RegisterParent(this.transform);

            if (uchiage_gun_powder!=null)
            {
                lineR.material.color = fuse_material;
            }
            //Time.timeScale = 0;
        }
        else if (other.gameObject.transform.root.tag == "gun_powder"&&other.gameObject.name=="black_gun_powder"&& uchiage_gun_powder==null)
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
            if(remove.Count>0)
            {
                fuse_material=remove[0].GetComponent<MeshRenderer>().material.color;
            }
            foreach (var r in remove)
            {
                Destroy(r);
            }
            //other.gameObject.transform.SetParent(this.transform,true);
            other.gameObject.GetComponent<Rigidbody>().isKinematic = true;
            other.gameObject.transform.position = this.gameObject.transform.position;
            other.gameObject.transform.rotation = Quaternion.Euler(new Vector3(90, 0, 0));
            other.gameObject.GetComponent<Collider>().enabled=false;
            var TTO = other.gameObject.AddComponent<TrackToObject>();
            TTO.RegisterParent(this.transform);
            


        }
            
    }
}
