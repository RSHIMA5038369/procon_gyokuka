using System.Collections;
using System.Collections.Generic;
using UnityEngine;



public class Operate_tama : MonoBehaviour
{

    HingeJoint hj;
    public GameObject obj;
    private GameObject tape_clone_pos;
    // Start is called before the first frame update
    void Start()
    {
        hj = GetComponent<HingeJoint>();
        tape_clone_pos = GameObject.Find("tape_clone_pos");
        //HingeJoint hingeJoint= GetComponent<HingeJoint>();
    }
        

    // Update is called once per frame
    void Update()
    {
        
    }
    
    void OnCollisionEnter(Collision collision) //trigger‚É‚·‚é?
    {

            
        if(collision.gameObject.name=="Sphere")
        {
            
            Debug.Log("hit"); 
            Destroy(this.gameObject.GetComponent<HingeJoint>());
            Destroy(this.gameObject.GetComponent<Rigidbody>());
                //hj.connectedBody = null;
            GetComponent<BoxCollider>().enabled = false;
            GetComponent<MeshRenderer>().enabled = false;
            var TTO=this.gameObject.AddComponent<TrackToObject>();
            TTO.RegisterParent(collision.gameObject.transform);

            tape_clone_pos.GetComponent<GenerateParticles>().Generate_Objects();
            //var tape=Instantiate(obj,tape_clone_pos.position,Quaternion.identity);
            //tape.transform.position = tape_clone_pos.position;
            //Debug.Log("pos:" + tape_clone_pos.position);

                // var pos=this.transform.position-collision.transform.position;
                // this.gameObject.transform.SetParent(collision.transform,false);
                // StartCoroutine(ModifyPos(pos));
                // Debug.Log("pos:"+(Vector3.zero+pos));
        }
            

    }
    
        

}

    //     IEnumerator ModifyPos(Vector3 pos)
    //     {
    //         yield return new WaitForSeconds(0.25f);
    //         this.transform.localPosition=Vector3.zero+pos;
    //         yield return null;
    //     }

