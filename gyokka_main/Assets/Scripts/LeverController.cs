using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LeverController : MonoBehaviour
{
    public GameObject kiln;
    // Start is called before the first frame update
    void Start()
    {
        kiln = GameObject.FindGameObjectWithTag("kiln");
    }

    // Update is called once per frame
    void Update()
    {
        if(this.transform.rotation.eulerAngles.x>80)
        {
            kiln.transform.Rotate(0, 2.0f, 0, Space.Self);
        }
    }
}
