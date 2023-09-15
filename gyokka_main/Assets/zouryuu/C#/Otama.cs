using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Otama : MonoBehaviour
{

    public Fukusei fukusei;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    

    // Update is called once per frame
    void Update()
    {
        
        if (Input.GetKey(KeyCode.UpArrow))
        {
            Vector3 pos = this.gameObject.transform.position;
    
            this.gameObject.transform.position = new Vector3(pos.x,pos.y+0.01f,pos.z);
        }

        if (Input.GetKey(KeyCode.DownArrow))
        {
            Vector3 pos = this.gameObject.transform.position;
    
            this.gameObject.transform.position = new Vector3(pos.x,pos.y-0.01f,pos.z);
        }

        if (Input.GetKey(KeyCode.RightArrow))
        {
            Vector3 pos = this.gameObject.transform.position;
    
            this.gameObject.transform.position = new Vector3(pos.x-0.01f,pos.y,pos.z);
        }

        if (Input.GetKey(KeyCode.LeftArrow))
        {
            Vector3 pos = this.gameObject.transform.position;
    
            this.gameObject.transform.position = new Vector3(pos.x+0.01f,pos.y,pos.z);
        }

        if (Input.GetMouseButton(0))
        {
            Vector3 pos = this.gameObject.transform.position;
    
            this.gameObject.transform.position = new Vector3(pos.x,pos.y,pos.z-0.01f);
        }

        if (Input.GetMouseButton(1))
        {
            Vector3 pos = this.gameObject.transform.position;
    
            this.gameObject.transform.position = new Vector3(pos.x,pos.y,pos.z+0.01f);
        }
        /*
        if(Input.GetKeyUp(KeyCode.Return))
        {
            transform.Rotate(new Vector3(0,-180,0));
        }
        */

        if (Input.GetKey(KeyCode.Return))
        {
           transform.Rotate(new Vector3(0,1,0));
        }

        if (Input.GetKey(KeyCode.RightShift))
        {
           transform.Rotate(new Vector3(0,-1,0));
        }
    
    }

    void OnTriggerEnter(Collider collision)
    {
        /*
        Debug.Log("Hit");
        fukusei.Add_sphere();
        */

        if(collision.gameObject.name=="box")
        {
            Debug.Log("Hit");
            fukusei.Add_sphere();
        }

    }
    
}
