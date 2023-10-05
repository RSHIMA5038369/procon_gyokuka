using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FuseSelecter : MonoBehaviour
{
    // 第二引数をTrueにするとHDRカラーパネルになる
    [ColorUsage(false, true)] public Color normal;
    [ColorUsage(false, true)] public Color tempselected;
    [ColorUsage(false, true)] public Color selected;
    private MeshRenderer[] MR;
    private GameObject[] shadows;
    public bool[] select_flag;
    private int tempselect = 0;
    public bool on_line = false;
    public GameObject[] fuses;
    public GameObject SS;
    // Start is called before the first frame update
    void Start()
    {
        SS = GameObject.Find("shadow_positions");
        System.Array.Resize(ref shadows, this.transform.childCount);
        System.Array.Resize(ref MR, this.transform.childCount);
        System.Array.Resize(ref select_flag, this.transform.childCount);
        if(fuses.Length==0)
            System.Array.Resize(ref fuses, this.transform.childCount);
        for (int i = 0; i < this.transform.childCount; i++)
        {
            shadows[i] = this.transform.GetChild(i).gameObject;
            MR[i] = shadows[i].GetComponent<MeshRenderer>();
            select_flag[i] = false;
            MR[i].material.EnableKeyword("_EMISSION");
            if(fuses[i]==null)
                fuses[i] = null;
        }
        this.gameObject.SetActive(false);

    }

    // Update is called once per frame
    void FixedUpdate()
    {
        for (int i = 0; i < this.transform.childCount; i++)
        {
            if (on_line == true && tempselect == i)
                continue;
            if(fuses[i]!=null)
            {
                MR[i].material.color = fuses[i].GetComponent<MeshRenderer>().material.color;//SetColor("_EmissionColor", fuses[i].GetComponent<MeshRenderer>().material.color);
            }
            else if (select_flag[i] == false)
            {
                MR[i].material.SetColor("_EmissionColor", normal);
            }
        }

        on_line = false;

    }

    public void OnEye(GameObject obj)
    {
        int obj_index = 0;
        for (int i = 0; i < this.transform.childCount; i++)
        {
            //if(select_flag[i]==true)
            //{
            //    return;
            //}
            if (obj == this.transform.GetChild(i).gameObject)
            {
                obj_index = i;
            }
        }
        MR[obj_index].material.SetColor("_EmissionColor", tempselected);
        tempselect = obj_index;
        on_line = true;
    }
    public void Selected(GameObject obj)
    {
        Debug.Log("selected");
        for (int i = 0; i < this.transform.childCount; i++)
        {
            if (obj == this.transform.GetChild(i).gameObject)
            {
                select_flag[i] = true;
                MR[i].material.SetColor("_EmissionColor", selected);
            }
        }

    }

    public void SetFuse(GameObject obj)
    {
        Debug.Log("setfuse");
        for (int i = 0; i < this.transform.childCount; i++)
        {
            if (select_flag[i]==true)
            {
                fuses[i] = obj;
                obj.GetComponent<FuseConnecter>().OnConnectedFuse();
                return;
            }
        }
    }

    public bool CheckHit(GameObject obj)
    {
        for (int i = 0; i < this.transform.childCount; i++)
        {
            if (obj == this.transform.GetChild(i).gameObject)
            {
                if (select_flag[i] == true)
                    return true;
                else
                    return false;
            }
        }
        return false;
    }
    public void Reset()
    {
        Debug.Log("select_reset");
        for (int i = 0; i < this.transform.childCount; i++)
        {
            select_flag[i] = false;
        }
    }
}
