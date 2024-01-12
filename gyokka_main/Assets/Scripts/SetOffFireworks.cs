using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SetOffFireworks : MonoBehaviour
{
    public GameObject fuse;
    private FuseSelecter FS;
    private GameObject subCameraPos;
    private Vector3 pre_pos=Vector3.zero;
    private bool is_connecting = false;
    private DayController DC;
    public PlaceAssistant[] PA;
    public float delay_time=0.5f;
    public bool enable_space_key = false;
    // Start is called before the first frame update
    void Awake()
    {
        FS = GameObject.Find("fuse_positions").GetComponent<FuseSelecter>();
        PA = GameObject.Find("shadow_positions").GetComponentsInChildren<PlaceAssistant>();
        subCameraPos = GameObject.Find("subCamera");
        DC = GameObject.Find("Directional Light").GetComponent<DayController>();
    }
    private void Update()
    {
        Debug.Log("pos:" + subCameraPos.transform.position);
        if(pre_pos!=Vector3.zero)
        {
            foreach(var pl in GameObject.FindGameObjectsWithTag("Player"))
            {
                if(pl.GetComponent<GloveController>().motiontype=="thumbs_up")
                {
                    Camera.main.transform.position = pre_pos;
                    pre_pos = Vector3.zero;
                }
            }
        }
        is_connecting = true;
        for (int i = 0; i < FS.fuses.Length; i++)
        {
            if (FS.fuses[i] == null||PA[i].place_obj==null)
            {
                is_connecting = false;
                break;
            }
        }
        if (is_connecting)
        {
            //DC.ChangeNight();
        }
        if ((Input.GetKeyDown(KeyCode.Space)|| Input.GetKeyDown(KeyCode.Keypad1)) &&enable_space_key==true)
        {
            for (int i = 0; i < FS.fuses.Length; i++)
            {
                if (fuse == FS.fuses[i])
                {
                    StartCoroutine(SetOff(i));
                    return;
                }
            }
        }
    }
    private void OnTriggerEnter(Collider other)
    {
        //Debug.Log("col:" + other.gameObject.name);
        if (other.gameObject.transform.root.gameObject==GameObject.FindWithTag("Player").gameObject.transform.root.gameObject)
        {
            //Debug.Log("col:" + other.gameObject.name);
            //pre_pos = Camera.main.transform.root.position;
            //Camera.main.transform.root.position = subCameraPos.transform.position;

            //fire
            for (int i = 0; i < FS.fuses.Length; i++)
            {
                if (fuse == FS.fuses[i])
                {
                    StartCoroutine(SetOff(i));
                    return;
                }
            }
        }
    }

    IEnumerator SetOff(int index)
    {
        DC.ChangeNight();
        //pre_pos = Camera.main.transform.root.position;
        //Camera.main.transform.root.position = subCameraPos.transform.position;
        var obj = FS.SS.transform.GetChild(index).GetComponent<PlaceAssistant>().place_obj;
        foreach (var IObj in obj.GetComponentsInChildren<IncludeObjects>())
        {
            Debug.Log("fire_obj:" + obj);
            IObj.OnFire();
            yield return new WaitForSeconds(delay_time);
        }
        
        
    }
}
