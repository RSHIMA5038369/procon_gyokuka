using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class OtamaController : MonoBehaviour
{
    private float inclination_threshold = 0.3f;
    public GameObject carryobj;
    public GameObject kilnparent;
    private bool inside_kiln = false;
    public LeverController LC;
    private GameEventController GEC;
    private bool GEC_flag = false;
    // Start is called before the first frame update
    void Start()
    {
        //carryobj = GameObject.Find("carryobj");
        GEC = GameObject.Find("GameEventController").GetComponent<GameEventController>();
    }

    // Update is called once per frame
    void Update()
    {
        if (Vector3.Dot(this.transform.up, Vector3.down) > inclination_threshold)
        {
            if (inside_kiln == true&&carryobj.activeSelf==true&&LC.is_rotating==true)
            {
                if(GEC_flag==false)
                {
                    GEC_flag = true;
                    GEC.PhaseChange();
                }
                for (int i = 0; i < kilnparent.transform.childCount; i++)
                {
                    kilnparent.transform.GetChild(i).transform.localScale += 0.01f * Vector3.one;
                }
            }
            carryobj.SetActive(false);
            
        }
    }
    private void OnTriggerEnter(Collider other)
    {
        if(other.gameObject.tag=="liquid_powder")
        {
            Debug.Log("trigger");
            carryobj.SetActive(true);
        }
        if (other.gameObject.tag == "kiln")
            inside_kiln=true;
        

    }
    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject.tag == "kiln")
            inside_kiln = false;
    }
}
