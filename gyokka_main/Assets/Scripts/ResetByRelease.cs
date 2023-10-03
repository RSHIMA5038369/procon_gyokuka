using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ResetByRelease : MonoBehaviour
{
    Vector3 first_pos;
    Quaternion first_rot;

    // Start is called before the first frame update
    void Start()
    {
        first_pos = this.transform.position;
        first_rot = this.transform.rotation;
    }
    public void MoveToFirst()
    {
        this.transform.position = first_pos;
        this.transform.rotation = first_rot;
        if(this.TryGetComponent<Rigidbody>(out var rb))
        {
            rb.isKinematic = true;
        }
    }
}
