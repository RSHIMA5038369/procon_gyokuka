using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Rotate : MonoBehaviour
{


    public bool isTrue=false;
    
    // Start is called before the first frame update
    void Start()
    {
        
    }

    void Update ()
    {
        /*
        // Aキーで左でZ軸回転
        if (Input.GetKey("s")) {
            transform.Rotate(0, 0, -2.0f, Space.Self);
        }
        // Sキーで左でZ軸回転
        if (Input.GetKey("a")) {
            transform.Rotate(0, 0, 2.0f, Space.Self);
        }
        */
        if(Input.GetKey("a"))
        {
            isTrue=true;
        }
        if(isTrue==true)
        {
            transform.Rotate(0, 0, 2.0f, Space.Self);
        }
        if(Input.GetKey("z"))
        {
            isTrue=false;
        }
    }
    

        
        
}
        
        
    

