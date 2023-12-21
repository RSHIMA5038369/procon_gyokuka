using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PackFire : MonoBehaviour
{
    public float explosion_power = 0.4f;
    public float delay_time = 0f;
    // Start is called before the first frame update
    void Start()
    {
        Invoke("calcorbit", delay_time);
    }
    private void calcorbit()
    {
        Transform transform = this.GetComponent<Transform>();
        for (int i = 0; i < this.gameObject.transform.childCount; i++)
        {
            var obj = this.transform.GetChild(i);
            Vector3 force = obj.position - transform.position;
            force = explosion_power * force;
            Rigidbody rb = obj.GetComponent<Rigidbody>();
            rb.isKinematic = false;
            rb.AddForce(force, ForceMode.Impulse);
            obj.SetParent(null);
        }
        //Destroy(this.gameObject);
    }
}
