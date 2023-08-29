using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Guide_Script : MonoBehaviour
{
    public float timemax = 3;
    public float time = 0;
    private void OnTriggerEnter(Collider other)
    {
        Destroy(other.GetComponent<Rigidbody>());
        time = 0;
        StartCoroutine(on_guide(other.gameObject));
    }
    IEnumerator on_guide(GameObject star)
    {
        while(time<timemax)
        {
            star.transform.position = Vector3.Lerp(star.transform.position, this.transform.position, time / timemax);
            time += Time.deltaTime;
            yield return null;
        }
        
    }
}
