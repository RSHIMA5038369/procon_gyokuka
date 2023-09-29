using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraManager : MonoBehaviour
{
    private Ray camera_ray;
    int selectmask;
    int repumask;
    int otherplayermask;
    public GameObject MoveCanvas;
    // Start is called before the first frame update
    void Start()
    {
        selectmask = 1 << LayerMask.NameToLayer("Selectable");
        repumask = 1 << LayerMask.NameToLayer("Reputation");
        otherplayermask = ~(1 << LayerMask.NameToLayer("Player"));
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        camera_ray= new Ray(Camera.main.transform.position, Camera.main.transform.forward);
        RaycastHit hit;
        if(Physics.Raycast(camera_ray,out hit, Mathf.Infinity, otherplayermask))
        {
            switch (hit.collider.tag)
            {
                case "button":
                    MoveCanvas.transform.Find("On" + hit.collider.tag + "Canvas").gameObject.SetActive(true);
                    Debug.Log("button_hit");
                    break;
            }
        }
        else
        {
            MoveCanvas.transform.Find("OnbuttonCanvas").gameObject.SetActive(false);
        }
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
        }
        if (Physics.Raycast(camera_ray, out hit, Mathf.Infinity, repumask))
        {
            if (MotionIsDesignatedMotion("thumbs_up"))
            {

            }
        }
    }
    bool MotionIsDesignatedMotion(string d_motion)
    {
        foreach (var gloves in GameObject.FindGameObjectsWithTag("Player"))
        {
            if(gloves.TryGetComponent<GloveController>(out var GC))
            {
                if(GC.motiontype==d_motion)
                {
                    return true;
                }
            }
        }
        return false;
    }
}
