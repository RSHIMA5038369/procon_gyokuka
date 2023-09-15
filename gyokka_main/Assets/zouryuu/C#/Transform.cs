using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Transform : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {

        
        if (Input.GetKey("x"))
        {
            Vector3 pos = this.gameObject.transform.position;
    
            this.gameObject.transform.position = new Vector3(pos.x-0.5f,pos.y,pos.z);
        }
        if (Input.GetKey("c"))
        {
            Vector3 pos = this.gameObject.transform.position;
    
            this.gameObject.transform.position = new Vector3(pos.x,pos.y,pos.z+0.5f);
        }
        if (Input.GetKey("v"))
        {
            Vector3 pos = this.gameObject.transform.position;
    
            this.gameObject.transform.position = new Vector3(pos.x,pos.y,pos.z-0.5f);
        }
    }
    
}
