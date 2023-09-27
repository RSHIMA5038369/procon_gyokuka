using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MoveCamera : MonoBehaviour
{
    public LayerMask layermask;
    private GameObject preobj;
    private bool iscoroutine = false;
    private GameObject[] gloves;
    // Start is called before the first frame update
    void Start()
    {
        layermask = 1 << LayerMask.NameToLayer("Selectable");
        preobj = GameObject.Find("FirstPos");
        preobj.SetActive(false);
        gloves = GameObject.FindGameObjectsWithTag("Player");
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
    public void OnThumbsUp(GameObject hit,bool activeflag=false)
    {
        if (iscoroutine == false)
        {
            StartCoroutine(MoveCameraPos(hit,activeflag));
        }
    }


    IEnumerator MoveCameraPos(GameObject other,bool active_flag)
    {
        iscoroutine = true;
        float time = 0;
        for(int i=0;i<gloves.Length;i++)
        {
            gloves[i].SetActive(false);
        }
        while (Camera.main.transform.root.position!=other.transform.position)
        {
            //Debug.Log("time:" + time);
            Camera.main.transform.root.position = Vector3.Lerp(Camera.main.transform.root.position, other.transform.position,time);
            time += Time.deltaTime;
            yield return null;
        }
        other.SetActive(active_flag);
        preobj.SetActive(true);
        preobj = other;
        iscoroutine = false;
        if(other.gameObject.TryGetComponent<InactiveByMoving>(out var IBM))
        {
            for(int i=0;i<IBM.inactives.Length;i++)
            {
                IBM.inactives[i].SetActive(false);
            }
            for (int i = 0; i < IBM.actives.Length; i++)
            {
                IBM.actives[i].SetActive(true);
            }
        }
        for (int i = 0; i < gloves.Length; i++)
        {
            gloves[i].SetActive(true);
        }
    }
}
