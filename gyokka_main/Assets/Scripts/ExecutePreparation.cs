using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ExecutePreparation : MonoBehaviour
{
    public GameObject IsDemo_obj;
    public GameObject[] sphere_obj;
    public GameObject[] powder_obj;
    public GameObject[] spot;
    public GameObject tutu;
    public PlaceAssistant PA;
    public GameObject[] p_fuses;
    private FuseSelecter FS;
    public MoveCamera MC;
    public GameObject s_pos;
    private void Start()
    {
        
        FS = GameObject.Find("fuse_positions").GetComponent<FuseSelecter>();
        if (IsDemo_obj.activeSelf==true)
        {
            tutu.transform.position = new Vector3(-23.64f, 0.91f, -8.203f);
            tutu.transform.rotation = Quaternion.identity;
            PA.place_obj = tutu;
            StartCoroutine(delay_start());
        }
            
    }

    public void Execute()
    {
        for(int i = 0; i < spot.Length; i++)
        {
            bool p = false;
            bool s = false;
            for(int j=0; j < sphere_obj.Length; j++)
            {
                if(spot[i].TryGetComponent<IncludeObjects>(out var IObj))
                {
                    var TTO = powder_obj[j]?.GetComponent<TrackToObject>();
                    var TTO_s = sphere_obj[j]?.GetComponent<TrackToObject>();
                    if (IObj.uchiage_gun_powder == null&&TTO?.VirtualParent.gameObject.layer!=LayerMask.NameToLayer("Catchable")&&p==false&&powder_obj[j]!=null)
                    {
                        ////Debug.Log("spot:" + spot[i].name + powder_obj[j].name);
                        //if (powder_obj[j].transform.parent != null)
                        //{

                        //}

                        foreach(var rb in powder_obj[j].transform.parent.GetComponentsInChildren<Rigidbody>())
                        {
                            rb.isKinematic = true;
                        }
                        powder_obj[j].transform.position = spot[i].transform.position;
                        powder_obj[j] = null;
                        p = true;
                    }
                    if (IObj.firesphere == null && TTO_s?.VirtualParent.gameObject.layer !=LayerMask.NameToLayer("Catchable")&&s==false && sphere_obj[j] != null)
                    {
                        foreach (var rb in sphere_obj[j].transform.GetComponentsInChildren<Rigidbody>())
                        {
                            rb.isKinematic = true;
                        }
                        sphere_obj[j].transform.position = spot[i].transform.position;
                        sphere_obj[j] = null;
                        s = true;
                    }
                }
            }
        }
        //if (IsDemo_obj.activeSelf==true)
        //{
        //    for (int i = 0; i < FS.fuses.Length; i++)
        //    {
        //        FS.fuses[i] = p_fuses[i];
        //    }
        //}
        
    }
    IEnumerator delay_start()
    {
        yield return new WaitForSeconds(1);
        //MC.OnThumbsUp(s_pos);
        Execute();
    }
}
