using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SphereGuide : MonoBehaviour
{
    List<GameObject> guide = new List<GameObject>();
    public GameObject prefab;
    private float theta;
    public float theta_angle;
    private float phi;
    public float phi_angle;
    public GameObject[] guide_balls;

    //x^2+y^2=r1^2
    //(x-a)^2+(y-b)^2=r2^2
    //-2ax+a^2-2by+b^2-r1^2+r2^2=0

    // Start is called before the first frame update
    void Start()
    {
        //GameObject.FindGameObjectsWithTag("")
        //for(theta=0;theta<85;theta+=theta_angle)
        //{  
        //    for(phi=0;phi<360;phi+=phi_angle)
        //    {
        //        var guide_object = Instantiate(prefab, this.transform.position+new Vector3(0,-this.transform.localScale.x,0), Quaternion.identity);
        //        guide_object.transform.RotateAround(this.gameObject.transform.position, Vector3.forward, theta);
        //        guide_object.transform.RotateAround(this.gameObject.transform.position, Vector3.up, phi);
                
        //    }
        //}
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
