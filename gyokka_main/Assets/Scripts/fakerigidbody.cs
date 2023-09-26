using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class fakerigidbody : MonoBehaviour
{
    int layermask;
    public Transform default_point;
    public Vector3 offset_pos;
    private Vector3 firstpos;
    private Quaternion firstrot;
    private void Start()
    {
        layermask = 1 << LayerMask.NameToLayer("Obstacle");
        firstpos = this.transform.position;
        firstrot = this.transform.rotation;
    }
    public void ToGround()
    {
        Debug.Log("Toground"+this.transform.position);
        this.gameObject.transform.rotation = Quaternion.LookRotation(Vector3.Scale(this.transform.forward,new Vector3(1,0,1)), Vector3.up);
        Ray ray = new Ray(this.gameObject.transform.position,-Vector3.up); // Rayを生成;
        Debug.DrawRay(this.gameObject.transform.position, -Vector3.up, Color.green, 10f);

        RaycastHit hit;
        if (Physics.Raycast(ray, out hit, Mathf.Infinity,layermask)) // もしRayを投射して何らかのコライダーに衝突したら
        {
            //Debug.Log("hit:" + hit.collider.gameObject.name+" pos:"+hit.point);
            StartCoroutine(gravity(hit.point+offset_pos));
            
        }
        else if(default_point!=null)
        {
            //Debug.Log("nohit");
            StartCoroutine(gravity(default_point.position));
        }
        else
        {
            StartCoroutine(gravity(firstpos + offset_pos, true));
        }
    }
    IEnumerator gravity(Vector3 groundpos,bool reset_rotation_flag=false)
    {
        //Debug.Log(this.transform.lossyScale);
        var targetpos = new Vector3(groundpos.x, groundpos.y + this.transform.lossyScale.y, groundpos.z);
        //Debug.Log("targetpos:" + targetpos);
        var prepos = this.transform.position;
        float time = 0;
        if (reset_rotation_flag)
            this.transform.rotation = firstrot;
        while(this.transform.position!=targetpos)
        {
            //Debug.Log("time:" + time);
            this.transform.position = Vector3.Lerp(prepos, targetpos, time+5*time);
            time += Time.deltaTime;
            yield return null;
        }
        
    }
}
