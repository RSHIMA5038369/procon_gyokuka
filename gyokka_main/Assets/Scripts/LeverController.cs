using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LeverController : MonoBehaviour
{
    public GameObject kiln;
    public float anglethreshold = 35;
    public bool is_rotating = false;
    // Start is called before the first frame update
    void Start()
    {
        kiln = GameObject.FindGameObjectWithTag("kiln");
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        if(this.transform.rotation.eulerAngles.x>anglethreshold)
        {
            kiln.transform.Rotate(0, 2.0f, 0, Space.Self);
            is_rotating = true;
        }
        else
        {
            is_rotating = false;
        }
    }
}
