using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MoveCamera : MonoBehaviour
{
    public LayerMask layermask;
    private GameObject preobj;
    private bool iscoroutine = false;
    // Start is called before the first frame update
    void Start()
    {
        layermask = 1 << LayerMask.NameToLayer("Selectable");
        preobj = GameObject.Find("FirstPos");
        preobj.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        //Ray ray = new Ray(Camera.main.transform.position, Camera.main.transform.forward); // Ray‚ð¶¬;


        //RaycastHit hit;
        //if (Physics.Raycast(ray, out hit, Mathf.Infinity, layermask)) // thumbs_up‚Å“®‚­‚æ‚¤‚É‚·‚é
        //{
            
            
        //}
    }
    public void OnThumbsUp(GameObject hit)
    {
        if (iscoroutine == false)
        {
            StartCoroutine(MoveCameraPos(hit));
        }
    }


    IEnumerator MoveCameraPos(GameObject other)
    {
        iscoroutine = true;
        float time = 0;
        while (Camera.main.transform.root.position!=other.transform.position)
        {
            //Debug.Log("time:" + time);
            Camera.main.transform.root.position = Vector3.Lerp(Camera.main.transform.root.position, other.transform.position,time);
            time += Time.deltaTime;
            yield return null;
        }
        other.SetActive(false);
        preobj.SetActive(true);
        preobj = other;
        iscoroutine = false;
    }
}
