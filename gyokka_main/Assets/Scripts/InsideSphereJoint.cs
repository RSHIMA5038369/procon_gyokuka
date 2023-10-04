using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InsideSphereJoint : MonoBehaviour
{
    public float timemax = 3;
    public float time = 0;
    private bool flag = false;
    private Vector3 offset = new Vector3(0, 0.01f, 0);

    private void OnTriggerEnter(Collider other)
    {
        //Debug.Log("enter:"+other.gameObject.name);
        if (other.gameObject.transform.root.tag == "inside_sphere" && flag == false)
        {
            if(other.gameObject.transform.root.TryGetComponent<TrackToObject>(out var TTO))
            {
                Destroy(TTO);
            }
            other.transform.root.rotation = this.transform.parent.parent.rotation;
            
            var SG = other.GetComponent<SphereGuide>();
            if(SG!=null)
            {
                SG.enabled = true;
            }
            flag = true;
            StartCoroutine(on_guide(other.gameObject.transform.root.gameObject));
        }
        //else if(other.gameObject.transform.root.tag == "Player")
        //{
        //    var GC = other.gameObject.GetComponent<GloveController>();
        //    if (GC.grabObj.tag=="inside_sphere")
        //    {
        //        GC.grabObj = null;
        //        other.transform.root.rotation = this.transform.parent.parent.rotation;

        //        var SG = other.GetComponent<SphereGuide>();
        //        if (SG != null)
        //        {
        //            SG.enabled = true;
        //        }
        //        StartCoroutine(on_guide(other.gameObject));
        //    }
            
        //}
    }
    IEnumerator on_guide(GameObject sphere)
    {
        while (time < timemax)
        {
            sphere.transform.root.position = Vector3.Lerp(sphere.transform.root.position, this.transform.root.position+offset, time / timemax);
            time += Time.deltaTime;
            yield return null;
        }
        if(sphere.TryGetComponent<SphereGuide>(out var SG))
        {
            SG.enabled = true;
        }
        this.transform.parent.GetComponent<MeshRenderer>().enabled = false;
        sphere.transform.root.SetParent(this.transform);
        this.enabled = false;

    }
}
