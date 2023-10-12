using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StartController : MonoBehaviour
{
    Ray camera_ray;
    int selectmask;
    public Color selectmaterial;
    private MeshRenderer[] start_buttons;
    private Color noselectmaterial;
    public Collider[] ignore_ray;
    public SceneChanger SC;
    public GameObject Quit_obj;
    public GameObject Start_obj;
    // Start is called before the first frame update
    void Start()
    {
        selectmask = 1 << LayerMask.NameToLayer("Selectable");
        start_buttons = this.GetComponentsInChildren<MeshRenderer>();
        noselectmaterial = start_buttons[0].material.color;
        for(int i=0;i<ignore_ray.Length;i++)
            ignore_ray[i].enabled = false;
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        for(int i = 0; i < start_buttons.Length; i++)
        {
            start_buttons[i].material.color=noselectmaterial;
        }
        camera_ray = new Ray(Camera.main.transform.position, Camera.main.transform.forward);
        RaycastHit hit;
        if (Physics.Raycast(camera_ray, out hit, Mathf.Infinity, selectmask))
        {
            if (hit.collider.tag == "start_button")
            {

                hit.collider.GetComponent<MeshRenderer>().material.color = selectmaterial;
                if (MotionIsDesignatedMotion("thumbs_up"))
                {
                    switch (hit.collider.name)
                    {
                        case "select":
                            for (int i = 0; i < ignore_ray.Length; i++)
                                ignore_ray[i].enabled = true;
                            this.gameObject.SetActive(false);
                            break;
                        case "howto":
                            SC.Change_Scene(hit.collider.gameObject.name);
                            break;
                        case "quit":
                            Quit_obj.SetActive(true);
                            this.gameObject.SetActive(false);
                            break;
                        case "yes":
#if UNITY_EDITOR
                            UnityEditor.EditorApplication.isPlaying = false;//ゲームプレイ終了
#else
                                                        Application.Quit();//ゲームプレイ終了
#endif
                            break;
                        case "no":
                            Start_obj.SetActive(true);
                            this.gameObject.SetActive(false);
                            break;
                    }
                }
            }
        }
    }
    bool MotionIsDesignatedMotion(string d_motion)
    {
        foreach (var gloves in GameObject.FindGameObjectsWithTag("Player"))
        {
            //Debug.Log("find_player");
            if (gloves.TryGetComponent<GloveController>(out var GC))
            {
                //Debug.Log("G_motiontype:" + GC.motiontype);
                if (GC.motiontype == d_motion)
                {
                    return true;
                }
            }
        }
        return false;
    }
}
