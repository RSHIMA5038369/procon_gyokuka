using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class JointFuse : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "fuse")
        {
            this.GetComponent<HingeJoint>().connectedBody = other.gameObject.transform.parent.GetComponent<Rigidbody>();
        }
    }
    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject.tag == "fuse")
        {
            this.GetComponent<HingeJoint>().connectedBody = null;
        }
    }
}
