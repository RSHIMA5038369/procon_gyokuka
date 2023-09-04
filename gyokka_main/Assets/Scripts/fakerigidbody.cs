using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class fakerigidbody : MonoBehaviour
{
    int layermask;
    private void Start()
    {
        layermask = 1 << LayerMask.NameToLayer("Obstacle");
    }
    public void ToGround()
    {
        this.gameObject.transform.rotation = Quaternion.LookRotation(Vector3.forward, Vector3.up);
        Ray ray = new Ray(this.gameObject.transform.position,-Vector3.up); // Rayを生成;


        RaycastHit hit;
        if (Physics.Raycast(ray, out hit, Mathf.Infinity,layermask)) // もしRayを投射して何らかのコライダーに衝突したら
        {
            StartCoroutine(gravity(hit.point));
            Debug.Log(hit.collider.gameObject.name);
        }
    }
    IEnumerator gravity(Vector3 groundpos)
    {
        var targetpos = new Vector3(groundpos.x, groundpos.y + this.transform.lossyScale.x, groundpos.z);
        var prepos = this.transform.position;
        float time = 0;
        while(this.transform.position!=targetpos)
        {
            Debug.Log("time:" + time);
            this.transform.position = Vector3.Lerp(prepos, targetpos, time+5*time);
            time += Time.deltaTime;
            yield return null;
        }
        
    }
}
