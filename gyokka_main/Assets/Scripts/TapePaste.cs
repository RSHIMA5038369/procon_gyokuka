using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TapePaste : MonoBehaviour
{
    private GameObject tape_clone_pos;
    // Start is called before the first frame update
    void Start()
    {
        tape_clone_pos = GameObject.Find("tape_clone_pos");
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.name == "tape")
        {
            //if(other.gameObject.TryGetComponent<TrackToObject>(out var D_TTO))
            //{
            //    Destroy(D_TTO);
            //}
            Debug.Log("hit");
            Destroy(other.GetComponent<HingeJoint>());
            Destroy(other.GetComponent<Rigidbody>());
            //hj.connectedBody = null;
            other.GetComponent<BoxCollider>().enabled = false;
            other.GetComponent<MeshRenderer>().enabled = false;
            var TTO = other.gameObject.AddComponent<TrackToObject>();
            TTO.RegisterParent(this.transform.root);

            tape_clone_pos.GetComponent<GenerateParticles>().Generate_Objects();
        }
    }
}
