using System.Collections;
using System.Collections.Generic;
using UnityEngine;



public class Friction : MonoBehaviour
{

    public bool isTrue=false;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    
    void Update()
    {
        /*
        if (Input.GetKey("a"))
        {
            
            Vector3 pos = this.gameObject.transform.position;
    
            this.gameObject.transform.position = new Vector3(pos.x+0.0003f,pos.y,pos.z);
            /*
            isTrue=true;
            while(isTrue==true)
            {
                
                Vector3 pos = this.gameObject.transform.position;
    
                this.gameObject.transform.position = new Vector3(pos.x+0.003f,pos.y,pos.z);
                
                if(Input.GetKey("z"))
                {
                    isTrue=false;
                }
            }
            */
        if(Input.GetKey("a"))
        {
            isTrue=true;
        }
        if(isTrue==true)
        {
            Vector3 pos = this.gameObject.transform.position;
    
            this.gameObject.transform.position = new Vector3(pos.x+0.001f,pos.y+0.002f,pos.z);
        }
        if(Input.GetKey("z"))
        {
            isTrue=false;
        }
    }
    


}

