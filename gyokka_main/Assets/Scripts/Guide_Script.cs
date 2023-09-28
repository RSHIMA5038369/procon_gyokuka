using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Guide_Script : MonoBehaviour
{
    public float timemax = 3;
    public float time = 0;
    public bool on_ball = false;
    private void OnTriggerEnter(Collider other)
    {
        if (!on_ball&& other.transform.parent?.transform.tag != "guide_ball"&&other.transform.tag=="gun_powder")
        {
            Debug.Log(other.name);
            //other.GetComponent<Rigidbody>().isKinematic = true;
            other.transform.SetParent(this.transform);
            on_ball = true;
            Destroy(other.GetComponent<Rigidbody>());
            
            //other.gameObject.GetComponent<Collider>().enabled = false;
            time = 0;
            StartCoroutine(on_guide(other.gameObject));
        }
    }
    IEnumerator on_guide(GameObject star)
    {
        while(time<timemax)
        {
            star.transform.position = Vector3.Lerp(star.transform.position, this.transform.position, time / timemax);
            time += Time.deltaTime;
            yield return null;
        }
        this.gameObject.GetComponent<MeshRenderer>().enabled = false;
        //star.GetComponent<Collider>().enabled = true;

    }
    private void OnTriggerExit(Collider other)
    {
        if (on_ball && other.transform.parent?.transform.tag == "guide_ball" && other.transform.tag == "gun_powder")
        {
            on_ball = false;
            this.gameObject.GetComponent<MeshRenderer>().enabled = true;
        }
        
    }
}
