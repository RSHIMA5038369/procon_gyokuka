using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class CameraManager : MonoBehaviour
{
    private Ray camera_ray;
    int selectmask;
    int repumask;
    int otherplayermask;
    public GameObject MoveCanvas;
    //[System.NonSerialized]
    public GameObject tutorial;
    //[System.NonSerialized]
    public GameObject haigou;
    //[System.NonSerialized]
    public GameObject hyouka;
    public GameObject reputation_pnl;
    public GameObject pre_pnl;
    public TextMeshProUGUI TMPUGUI;
    private GameObject OnbuttonCanvas;
    // Start is called before the first frame update
    void Start()
    {
        selectmask = 1 << LayerMask.NameToLayer("Selectable");
        repumask = 1 << LayerMask.NameToLayer("Reputation");
        otherplayermask = ~(1 << LayerMask.NameToLayer("Player"));

        if(SceneManager.GetActiveScene().name=="Scene_Making")
        {
            tutorial = GameObject.Find("tutorial");
            haigou = GameObject.Find("haigou");
            hyouka = GameObject.Find("hyouka");
            //tutorial.gameObject.SetActive(false);
            //haigou.gameObject.SetActive(false);
            //hyouka.gameObject.SetActive(false);
        }
        OnbuttonCanvas = MoveCanvas.transform.Find("OnbuttonCanvas").gameObject;
        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;
        
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (Cursor.visible == false)
            {
                Cursor.visible = true;
                Cursor.lockState = CursorLockMode.None;
            }
            else
            {
                Cursor.visible = false;
                Cursor.lockState = CursorLockMode.Locked;
            }

        }
        //if(tutorial.gameObject.activeSelf)
        camera_ray = new Ray(Camera.main.transform.position, Camera.main.transform.forward);
        RaycastHit hit;
        if(OnbuttonCanvas.activeSelf==true)
            OnbuttonCanvas.SetActive(false);
        if (Physics.Raycast(camera_ray,out hit, Mathf.Infinity, otherplayermask))
        {
            Debug.Log("hit_collider:" + hit.collider.gameObject.name);
            switch (hit.collider.tag)
            {
                case "button":
                    OnbuttonCanvas.SetActive(true);
                    //foreach (var tmp in hit.collider.gameObject.GetComponentsInChildren<TextMeshProUGUI>())
                    //    TMPUGUI = tmp;
                    switch (hit.collider.name)
                    {
                        case "StartScene":
                            TMPUGUI.text = "É^ÉCÉgÉãÇ…à⁄ìÆÇ∑ÇÈ";
                            break;
                        case "Scene_Making":
                            TMPUGUI.text = "âŒñÚîzçáÇÃçHíˆÇ÷à⁄ìÆÇ∑ÇÈ";
                            break;
                        case "Scene_Mixing":
                            TMPUGUI.text = "ë¢ó±ÇÃçHíˆÇ÷à⁄ìÆÇ∑ÇÈ";
                            break;
                        case "Scene_Putting":
                            TMPUGUI.text = "ã çûÇﬂÇÃçHíˆÇ÷à⁄ìÆÇ∑ÇÈ";
                            break;
                        case "Scene_Pasting":
                            TMPUGUI.text = "ã ì\ÇËÇÃçHíˆÇ÷à⁄ìÆÇ∑ÇÈ";
                            break;
                        case "Scene_StarMine":
                            TMPUGUI.text = "ë≈Çøè„Ç∞ÇÃçHíˆÇ÷à⁄ìÆÇ∑ÇÈ";
                            break;
                        case "Reputation":
                            TMPUGUI.text = "ï]âøÇµÇƒÇ‡ÇÁÇ§";
                            break;

                    }
                    break;
                default:
                    //MoveCanvas.transform.Find("OnbuttonCanvas").gameObject.SetActive(false);
                    TMPUGUI.text = "Ç±ÇÃçHíˆÇ…à⁄ìÆÇ∑ÇÈ";
                    break;
            }
            //if (hit.collider.gameObject.layer == 1 << LayerMask.NameToLayer("Reputation"))
            //{
            //    OnbuttonCanvas.SetActive(true);
            //    TMPUGUI.text = "Ç±ÇÃçHíˆÇ…à⁄ìÆÇ∑ÇÈ";
            //}
        }
        if (Physics.Raycast(camera_ray, out hit, Mathf.Infinity, selectmask))
        {
            Debug.Log("hit_name:" + hit.collider.name);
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
            //if (hit.collider.gameObject.name == "collider_tutorial")
            //    tutorial.gameObject.SetActive(true);
            //if (hit.collider.gameObject.name == "collider_haigou")
            //    haigou.gameObject.SetActive(true);
            //if (hit.collider.gameObject.name == "collider_hyouka")
            //    hyouka.gameObject.SetActive(true);
        }
        if (Physics.Raycast(camera_ray, out hit, Mathf.Infinity, repumask))
        {
            Debug.Log("repu");
            if (MotionIsDesignatedMotion("thumbs_up"))
            {
                Debug.Log("thum_repu");   
                switch (SceneManager.GetActiveScene().name)
                {
                    case "Scene_Making":
                        pre_pnl.SetActive(false);
                        reputation_pnl.SetActive(true);
                        break;
                    case "Scene_Mixing":
                        reputation_pnl.transform.root.GetComponent<ReputationOfMixing>().Reputation();
                        break;
                    case "Scene_Putting":
                        reputation_pnl.transform.root.GetComponent<ReputationOfPutting>().Reputation();
                        break;
                    case "Scene_Pasting":
                        reputation_pnl.transform.root.GetComponent<ReputationOfPasting>().Reputation();
                        break;
                    case "Scene_StarMine":
                        reputation_pnl.transform.root.GetComponent<ReputationOfStarMine>().Reputation();
                        break;

                }
                GameObject.Find("slide_panel").SetActive(false);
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
