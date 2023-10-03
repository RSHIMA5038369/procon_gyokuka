using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraManager : MonoBehaviour
{
    private Ray camera_ray;
    int selectmask;
    int[] countpage = {1,1};
    [System.NonSerialized]
    public GameObject tutorial;
    [System.NonSerialized]
    public GameObject haigou;
    [System.NonSerialized]
    public GameObject hyouka;

    // Start is called before the first frame update
    void Start()
    {
        selectmask = 1 << LayerMask.NameToLayer("Selectable");

        tutorial = GameObject.Find("tutorial");
        haigou = GameObject.Find("haigou");
        hyouka = GameObject.Find("hyouka");
    }

    // Update is called once per frame
    void Update()
    {
        camera_ray= new Ray(Camera.main.transform.position, Camera.main.transform.forward);
        RaycastHit hit;
        if (Physics.Raycast(camera_ray, out hit, Mathf.Infinity, selectmask))
        {
            if (hit.collider.gameObject.tag == "select_shadow"&& !hit.collider.gameObject.transform.root.GetComponent<ShadowSelecter>().CheckHit(hit.collider.gameObject))
            {
                //Debug.Log(hit.collider.name);
                hit.collider.gameObject.transform.root.GetComponent<ShadowSelecter>().OnEye(hit.collider.gameObject);
            }
            else if (hit.collider.gameObject.tag == "select_fuse" && !hit.collider.gameObject.transform.root.GetComponent<FuseSelecter>().CheckHit(hit.collider.gameObject))
            {
                Debug.Log("fuse:" + hit.collider.name);
                hit.collider.gameObject.transform.root.GetComponent<FuseSelecter>().OnEye(hit.collider.gameObject);
            }

            if (hit.collider.gameObject.name == "collider_tutorial")
                tutorial.gameObject.SetActive(true);
            if (hit.collider.gameObject.name == "collider_haigou")
                haigou.gameObject.SetActive(true);
            if (hit.collider.gameObject.name == "collider_haigou")
                hyouka.gameObject.SetActive(true);


        }
    }
}
