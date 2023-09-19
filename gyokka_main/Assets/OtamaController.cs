using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class OtamaController : MonoBehaviour
{
    private float inclination_threshold = 0.3f;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Vector3.Dot(this.transform.up, Vector3.down) > inclination_threshold)
        {
            
        }
    }
    private void OnTriggerEnter(Collider other)
    {
        
    }
}
