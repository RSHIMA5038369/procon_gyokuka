using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FireController : MonoBehaviour
{
    public IncludeObjects in_objects;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if(this.transform.rotation.eulerAngles.y>20)
        {
            in_objects.OnFire();
        }
    }
}
