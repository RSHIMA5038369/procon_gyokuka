using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraManager : MonoBehaviour
{
    private Ray camera_ray;
    public bool selected = false;
    int selectmask;
    // Start is called before the first frame update
    void Start()
    {
        selectmask = 1 << LayerMask.NameToLayer("Selectable");
    }

    // Update is called once per frame
    void Update()
    {
        camera_ray= new Ray(Camera.main.transform.position, Camera.main.transform.forward);
        RaycastHit hit;
        if (Physics.Raycast(camera_ray, out hit, Mathf.Infinity, selectmask)) // thumbs_up‚Å“®‚­‚æ‚¤‚É‚·‚é
        {
            if (hit.collider.gameObject.tag == "select_shadow" && selected == false)
            {
                //Debug.Log(hit.collider.name);
                hit.collider.gameObject.transform.root.GetComponent<ShadowSelecter>().OnEye(hit.collider.gameObject);
            }
        }
    }
}
