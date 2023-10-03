using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ContainerController : MonoBehaviour
{
    private float inclination_threshold = 0.3f;
    public OtamaController OC;
    // Start is called before the first frame update
    void Start()
    {
        
    }
    private void FixedUpdate()
    {
    }
    private void OnTriggerStay(Collider other)
    {
        //Debug.Log("other_atom:" + other.gameObject.transform.tag+ (Vector3.Dot(this.transform.up, Vector3.down) > inclination_threshold)+ OC.is_coroutine+ other.gameObject.transform.root.tag);
        if(other.gameObject.transform.tag=="inside_sphere"&&Vector3.Dot(this.transform.up, Vector3.down) > inclination_threshold&&OC.is_coroutine==true&& other.gameObject.transform.root.tag == "fire_sphere")
        {
            Debug.Log("other_name:" + other.gameObject.name);
            other.gameObject.transform.parent.Find("break_gun_powder")?.gameObject.SetActive(true);
            other.gameObject.transform.parent.Find("break_gun_powder_guide")?.gameObject.SetActive(false);
        }
    }
}
